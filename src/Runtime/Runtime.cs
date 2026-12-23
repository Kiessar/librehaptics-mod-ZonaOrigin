using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using BepInEx.Logging;
using UnityEngine;
#if VARIANT_LHNATIVE
using LibreHaptics.Sdk;
#endif

namespace EventForge
{
    /// <summary>Runtime configuration + global rate limiting. Filled in by the generated Plugin.</summary>
    internal static class RT
    {
        public static ManualLogSource Log;
        public static string VariantName = "TrueGear";
        public static string UuidPrefix = "ef";
        public static bool Enabled = true;
        public static bool DebugEvents = true;
        public static bool CaptureOnly;
        public static bool LogEffects;
        public static int MaxEventsPerSecond = 200;
        public static int MinIntervalMs;
        public static bool ForwardSourceCamera = true;
#if VARIANT_LHNATIVE
        public static NativeSink NativeSink;
#else
        public static Sink HapticsSink;
#endif

        static long[] _lastByDef = new long[0];
        static int _secBucket = -1;
        static int _secCount;
        static readonly System.Diagnostics.Stopwatch _clock = System.Diagnostics.Stopwatch.StartNew();

        /// <summary>Monotonic milliseconds. Mono/netstandard2.1 has no Environment.TickCount64.</summary>
        public static long NowMs
        {
#if UNITY_MONO
            get { return _clock.ElapsedMilliseconds; }
#else
            get { return System.Environment.TickCount64; }
#endif
        }

        public static void Init(int defCount) { _lastByDef = new long[defCount]; }

        public static bool Admit(int idx, long now)
        {
            if (MaxEventsPerSecond > 0)
            {
                int sec = (int)(now / 1000);
                if (sec != _secBucket) { _secBucket = sec; _secCount = 0; }
                if (++_secCount > MaxEventsPerSecond) return false;
            }
            if (MinIntervalMs > 0 && idx >= 0 && idx < _lastByDef.Length)
            {
                if (now - _lastByDef[idx] < MinIntervalMs) return false;
                _lastByDef[idx] = now;
            }
            return true;
        }

        /// <summary>Self-test: one pulse per torso quadrant, bypassing the mapping file.</summary>
        public static void SendTestPattern()
        {
#if VARIANT_LHNATIVE
            if (NativeSink == null) return;
            try
            {
                uint hash = LhHash.ComputeFnv1a32("TestPattern");
                var batch = new LhEventPacket[4];
                float[,] pos = { { 0f, 0.2f, 1f }, { 1f, 0.2f, 0f }, { 0f, 0.2f, -1f }, { -1f, 0.2f, 0f } };
                for (int i = 0; i < 4; i++)
                {
                    batch[i] = LhEventPacket.CreateParametric(
                        LhBusId.UiFeedback, LhZoneHint.Torso, LhFlags.SuppressEms,
                        pos[i, 0], pos[i, 1], pos[i, 2], spreadRadius: 0.35f, energy: 0.45f,
                        attackSharpness: 0.5f, baseFreqHz: 120f, freqGlideHz: 0f, decayMs: 260f,
                        waveShape: LhWaveShape.Sine, effectHash: hash);
                }
                NativeSink.SendBatch(batch, 4);
                Log.LogInfo("[test] sent F/R/B/L test packets (LH Native).");
            }
            catch (Exception ex) { Log.LogError("[test] test pattern failed: " + ex.Message); }
#else
            try
            {
                var pulses = new List<Pulse>();
                foreach (int sector in new[] { 0, 2, 4, 6 })
                    foreach (int idx in Protocol.SectorIndices(sector, "both"))
                        pulses.Add(new Pulse(idx, 0, 260, 0.45f, 0.2f));
                foreach (var m in Protocol.BuildMessages("testpattern", pulses)) HapticsSink?.Enqueue(m);
                Log.LogInfo("[test] queued F/R/B/L test pattern.");
            }
            catch (Exception ex) { Log.LogError("[test] pulse build failed: " + ex.Message); }
#endif
        }

        public static long PointerOf(object o)
        {
            if (o == null) return 0;
#if UNITY_MONO
            // Mono has no il2cpp pointer: a per-session identity hash groups events by instance.
            try { return System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(o); }
            catch { return 0; }
#else
            try { return Il2CppInterop.Runtime.IL2CPP.Il2CppObjectBaseToPtr(
                    (Il2CppInterop.Runtime.InteropTypes.Il2CppObjectBase)o).ToInt64(); }
            catch { return 0; }
#endif
        }
    }

    /// <summary>Reads the local player pose (position, forward, hp) through the interop proxy
    /// of the tracked instance, so mappings can compute hit direction with px/pz/fwd_x/fwd_z.</summary>
    internal static class PlayerTracker
    {
        static object _instance;
        static PropertyInfo _transformProp;
        static MemberInfo _hpMember, _maxHpMember;
        static bool _resolved;

        static long _poseMs = -1000, _speedMs = -1;
        static bool _hasPose;
        static double _px, _py, _pz, _fx, _fz, _hp, _maxHp, _speed;
        static double _lastX, _lastZ;

        public static void Track(object owner)
        {
            if (owner == null) return;
            _instance = owner;
            if (_resolved) return;
            _resolved = true;
            try
            {
                var t = owner.GetType();
                _transformProp = t.GetProperty("transform") ?? t.GetProperty("Transform");
                if (!string.IsNullOrEmpty(Defs.PlayerHpField)) _hpMember = FindMember(t, Defs.PlayerHpField);
                if (!string.IsNullOrEmpty(Defs.PlayerMaxHpField)) _maxHpMember = FindMember(t, Defs.PlayerMaxHpField);
            }
            catch { }
        }

        /// <summary>Interop assemblies expose il2cpp fields as properties (get_/set_), so look
        /// for both a FieldInfo and a PropertyInfo — fields alone silently resolve to nothing.</summary>
        static MemberInfo FindMember(Type t, string name)
        {
            const BindingFlags flags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance;
            for (var x = t; x != null; x = x.BaseType)
            {
                var f = x.GetField(name, flags);
                if (f != null) return f;
                var p = x.GetProperty(name, flags);
                if (p != null && p.CanRead) return p;
            }
            return null;
        }

        static object ReadMember(MemberInfo m, object inst)
        {
            if (m is FieldInfo f) return f.GetValue(inst);
            if (m is PropertyInfo p) return p.GetValue(inst);
            return null;
        }

        public static void WritePose(Evt e)
        {
            if (_instance == null) return;
            Refresh();
            if (!_hasPose) return;
            e.N("px", _px).N("py", _py).N("pz", _pz).N("fwd_x", _fx).N("fwd_z", _fz).N("speed", _speed);
            if (!double.IsNaN(_hp)) e.N("hp", _hp).N("max_hp", _maxHp)
                .N("hp_frac", _maxHp > 0 ? _hp / _maxHp : 0);
        }

        static void Refresh()
        {
            long now = RT.NowMs;
            if (_hasPose && now - _poseMs < 15) return;
            try
            {
                var tr = _transformProp != null ? _transformProp.GetValue(_instance) as Transform : null;
                if (tr == null) return;
                Vector3 p = tr.position;
                Vector3 f = Vector3.forward;
                if (RT.ForwardSourceCamera)
                {
                    try { var cam = Camera.main; if (cam != null) f = cam.transform.forward; else f = tr.forward; }
                    catch { f = tr.forward; }
                }
                else f = tr.forward;
                double len = Math.Sqrt(f.x * f.x + f.z * f.z);
                if (len < 1e-4) { f = Vector3.forward; len = 1; }

                // planar speed (units/s) from consecutive pose samples, lightly smoothed
                if (_speedMs >= 0 && now > _speedMs)
                {
                    double dt = (now - _speedMs) / 1000.0;
                    double dx = p.x - _lastX, dz = p.z - _lastZ;
                    double inst = Math.Sqrt(dx * dx + dz * dz) / dt;
                    _speed = _speedMs < 0 ? inst : _speed * 0.5 + inst * 0.5;
                }
                _lastX = p.x; _lastZ = p.z; _speedMs = now;

                _px = p.x; _py = p.y; _pz = p.z;
                _fx = f.x / len; _fz = f.z / len;
                _hp = double.NaN; _maxHp = 0;
                if (_hpMember != null)
                {
                    _hp = Convert.ToDouble(ReadMember(_hpMember, _instance));
                    if (_maxHpMember != null) _maxHp = Convert.ToDouble(ReadMember(_maxHpMember, _instance));
                }
                _poseMs = now;
                _hasPose = true;
            }
            catch { }
        }
    }

    /// <summary>Event bus: opens the JSONL capture, attaches the player pose, runs the mapping.
    /// Callers (generated patches) use Tap.Begin/Tap.Send — one Evt per admitted event.</summary>
    internal static class Bus
    {
        static StreamWriter _jsonl;
        static readonly object _fileGate = new object();
        public static bool Capture;

        public static void OpenCapture(string path)
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                _jsonl = new StreamWriter(new FileStream(path, FileMode.Append, FileAccess.Write, FileShare.ReadWrite), new UTF8Encoding(false));
                _jsonl.AutoFlush = true;
                Capture = true;
                RT.Log.LogInfo($"[capture] appending events to {path}");
            }
            catch (Exception ex)
            {
                Capture = false;
                RT.Log.LogError($"[capture] cannot open {path}: {ex.Message}");
            }
        }

        public static void Emit(Evt e)
        {
            try
            {
                // pose always goes into the event: mappings use px/py/pz/fwd_x/fwd_z/speed/hp/hp_frac
                PlayerTracker.WritePose(e);
                if (Capture && _jsonl != null)
                {
                    string line = e.ToJson();
                    lock (_fileGate) { _jsonl.WriteLine(line); }
                }
                Mapper.Dispatch(e);
            }
            catch (Exception ex)
            {
                RT.Log.LogError($"[bus] {e.Id}: {ex.Message}");
            }
        }
    }

    /// <summary>Call site of every generated patch: rate-limit, capture, dispatch.</summary>
    internal static partial class Tap
    {
        public static Evt Begin(int defIndex)
        {
            if (!RT.Enabled || !Defs.Enabled[defIndex]) return null;
            if (!RT.Admit(defIndex, RT.NowMs)) return null;
            return new Evt(defIndex);
        }

        public static void Send(Evt e, object owner)
        {
            if (e == null) return;
            try
            {
                if (owner != null)
                {
                    long ptr = RT.PointerOf(owner);
                    if (ptr != 0) e.Inst = ptr;
                    if (Defs.PlayerType.Length > 0 && Defs.Types[e.DefIndex] == Defs.PlayerType)
                        PlayerTracker.Track(owner);
                }
                if (RT.DebugEvents)
                {
                    var sb = new StringBuilder(200);
                    sb.Append("[evt] ").Append(e.Id);
                    foreach (var kv in e.Raw)
                    {
                        sb.Append(' ').Append(kv.Key).Append('=');
                        if (kv.Value is double d) sb.Append(d.ToString("0.###", System.Globalization.CultureInfo.InvariantCulture));
                        else sb.Append(kv.Value);
                    }
                    RT.Log.LogInfo(sb.ToString());
                }
                Bus.Emit(e);
            }
            catch (Exception ex) { RT.Log.LogError("[tap] " + e.Id + ": " + ex.Message); }
        }
    }
}
