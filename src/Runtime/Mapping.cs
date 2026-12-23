using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text.Json;

namespace EventForge
{
    /// <summary>
    /// Loads mapping.json (LHFX v1.1 subset) and turns extracted game events into motor
    /// pulses. Rules match on the event definition id (e.g. "VM.TakeDamage"), optionally
    /// guarded by an expression over the captured parameters and the player pose
    /// (px/py/pz, fwd_x/fwd_z, hp, max_hp, hp_frac). Hot-reloaded on file change.
    /// </summary>
    internal static partial class Mapper
    {
        static JsonDocument _doc;
        static string _path;
        static DateTime _mtime;
        static long _lastCheckMs;
        static readonly Dictionary<string, long> _lastFire = new Dictionary<string, long>(32, StringComparer.Ordinal);
        static readonly Dictionary<string, long> _lastMutex = new Dictionary<string, long>(8, StringComparer.Ordinal);
        static int _ruleCount;
        static readonly HashSet<string> _missingVars = new HashSet<string>(StringComparer.Ordinal);

        public static int RuleCount => _ruleCount;

        public static void Load(string path, string defaultJson)
        {
            _path = path;
            try
            {
                if (!File.Exists(path) && defaultJson != null)
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(path));
                    File.WriteAllText(path, defaultJson);
                    RT.Log.LogInfo($"[mapping] wrote default mapping to {path}");
                }
            }
            catch (Exception ex) { RT.Log.LogError($"[mapping] cannot write default mapping: {ex.Message}"); }
            Reload(force: true);
        }

        public static bool Reload(bool force = false)
        {
            try
            {
                if (!File.Exists(_path))
                {
                    RT.Log.LogError($"[mapping] missing {_path}");
                    return false;
                }
                var mtime = File.GetLastWriteTimeUtc(_path);
                if (!force && mtime == _mtime) return true;

                var doc = JsonDocument.Parse(File.ReadAllText(_path),
                    new JsonDocumentOptions { CommentHandling = JsonCommentHandling.Skip, AllowTrailingCommas = true });
                _doc?.Dispose();
                _doc = doc;
                _mtime = mtime;
                _ruleCount = _doc.RootElement.TryGetProperty("rules", out var rules) && rules.ValueKind == JsonValueKind.Array
                    ? rules.GetArrayLength() : 0;
                _lastFire.Clear();
                RT.Log.LogInfo($"[mapping] loaded {_ruleCount} rule(s) from {_path}");
                return true;
            }
            catch (Exception ex)
            {
                RT.Log.LogError($"[mapping] parse failed, keeping previous mapping: {ex.Message}");
                return false;
            }
        }

        public static void Dispatch(Evt e)
        {
            if (_doc == null) return;

            long now = RT.NowMs;
            if (now - _lastCheckMs > 2000)
            {
                _lastCheckMs = now;
                if (File.Exists(_path) && File.GetLastWriteTimeUtc(_path) != _mtime) Reload();
            }

            if (!_doc.RootElement.TryGetProperty("rules", out var rules) || rules.ValueKind != JsonValueKind.Array) return;

            int index = -1;
            foreach (var rule in rules.EnumerateArray())
            {
                index++;
                try
                {
                    if (!rule.TryGetProperty("on", out var on) || on.ValueKind != JsonValueKind.String) continue;
                    if (!string.Equals(on.GetString(), e.Id, StringComparison.OrdinalIgnoreCase)) continue;

                    if (rule.TryGetProperty("when", out var when) && when.ValueKind == JsonValueKind.String)
                    {
                        string expr = when.GetString();
                        if (!string.IsNullOrWhiteSpace(expr) && SafeEval(expr, e.Num, "when") == 0) continue;
                    }

                    int cooldown = 0;
                    if (rule.TryGetProperty("cooldown_ms", out var cd) && cd.ValueKind == JsonValueKind.Number)
                        cooldown = cd.GetInt32();
                    string ruleKey = index.ToString(CultureInfo.InvariantCulture);
                    if (cooldown > 0 && _lastFire.TryGetValue(ruleKey, out long last) && now - last < cooldown) continue;

                    // mutex: rules sharing a group cannot fire within mutex_ms of each other,
                    // so one physical hit never produces stacked effects from several rules.
                    string mutex = null;
                    int mutexMs = 150;
                    if (rule.TryGetProperty("mutex", out var mx) && mx.ValueKind == JsonValueKind.String)
                    {
                        mutex = mx.GetString();
                        if (rule.TryGetProperty("mutex_ms", out var mm) && mm.ValueKind == JsonValueKind.Number)
                            mutexMs = mm.GetInt32();
                        if (_lastMutex.TryGetValue(mutex, out long lastMutex) && now - lastMutex < mutexMs) continue;
                    }

                    if (!rule.TryGetProperty("lhfx", out var asset)) continue;
#if VARIANT_LHNATIVE
                    var packets = RenderNative(asset, e);
                    if (packets.Count == 0) continue;

                    _lastFire[ruleKey] = now;
                    if (mutex != null) _lastMutex[mutex] = now;
                    if (RT.LogEffects)
                        RT.Log.LogInfo($"[fx] rule#{index} {e.Id} -> {packets.Count} packet(s)");
                    foreach (var p in packets) RT.NativeSink?.Send(p);
#else
                    var messages = Render(asset, e);
                    if (messages.Count == 0) continue;

                    _lastFire[ruleKey] = now;
                    if (mutex != null) _lastMutex[mutex] = now;
                    if (RT.LogEffects)
                        RT.Log.LogInfo($"[fx] rule#{index} {e.Id} -> {messages.Count} msg");
                    foreach (var m in messages) RT.HapticsSink?.Enqueue(m);
#endif
                }
                catch (Exception ex)
                {
                    RT.Log.LogError($"[mapping] rule #{index} for {e.Id}: {ex.Message}");
                }
            }
        }

        // ---------------------------------------------------------------- render

        /// <summary>Shared preamble: event parameters + player pose as variables, telemetry_bindings
        /// resolved in order, and the effect key = metadata.id (falls back to the event id).</summary>
        static Dictionary<string, double> PrepareVars(JsonElement asset, Evt e, out string key)
        {
            var vars = new Dictionary<string, double>(e.Num, StringComparer.Ordinal);
            key = e.Id;
            if (asset.TryGetProperty("metadata", out var md) && md.ValueKind == JsonValueKind.Object)
            {
                if (md.TryGetProperty("id", out var id) && id.ValueKind == JsonValueKind.String) key = id.GetString();
            }

            // telemetry_bindings: name -> expression, resolved in order, available to layers
            if (asset.TryGetProperty("telemetry_bindings", out var tb) && tb.ValueKind == JsonValueKind.Object)
            {
                foreach (var b in tb.EnumerateObject())
                {
                    if (b.Value.ValueKind != JsonValueKind.String) continue;
                    vars[b.Name] = SafeEval(b.Value.GetString(), vars, b.Name);
                }
            }
            return vars;
        }

#if !VARIANT_LHNATIVE
        // The vendor variants (bHaptics dot mode / TrueGear) render LHFX layers to motor pulses
        // and serialize them into WebSocket frames. The LhNative variant renders packets directly
        // in NativeMapping.cs instead, so this block is not compiled into it.
        static List<string> Render(JsonElement asset, Evt e)
        {
            var result = new List<string>();
            if (RT.CaptureOnly) return result;

            var vars = PrepareVars(asset, e, out string key);

            if (!asset.TryGetProperty("layers", out var layers) || layers.ValueKind != JsonValueKind.Array) return result;

            var pulses = new List<Pulse>(32);
            int li = 0;
            foreach (var layer in layers.EnumerateArray())
            {
                try { AppendLayer(layer, e, vars, pulses, li++); }
                catch (Exception ex) { RT.Log.LogError($"[mapping] layer {li - 1} of {key}: {ex.Message}"); }
            }

            if (pulses.Count == 0) return result;
            result.AddRange(Protocol.BuildMessages(key, pulses));
            return result;
        }

        static void AppendLayer(JsonElement layer, Evt e, Dictionary<string, double> vars, List<Pulse> pulses, int layerIndex)
        {
            if (layer.TryGetProperty("enabled", out var en) && en.ValueKind == JsonValueKind.False) return;

            int offset = 0;
            float attack = 2, decay = 200, sustain = 0f, release = 0;
            if (layer.TryGetProperty("envelope", out var env) && env.ValueKind == JsonValueKind.Object)
            {
                attack = (float)Num(env, "attack_ms", 2);
                decay = (float)Num(env, "decay_ms", 200);
                sustain = (float)Num(env, "sustain_level", 0);
                release = (float)Num(env, "release_ms", 0);
            }

            float intensity = 1f;
            string fill = "both";
            float gain = 1f;
            int sector = -1;
            float positionX = float.NaN, positionY = 0, positionZ = float.NaN;

            if (layer.TryGetProperty("parameters", out var prm) && prm.ValueKind == JsonValueKind.Object)
            {
                offset = (int)Num(prm, "time_offset_ms", 0, vars);
                gain = (float)Num(prm, "gain", 1, vars);

                if (prm.TryGetProperty("fill", out var f) && f.ValueKind == JsonValueKind.String)
                    fill = f.GetString() ?? "both";

                if (prm.TryGetProperty("intensity", out var ie))
                    intensity = (float)Resolve(ie, vars, 1);
                else if (vars.TryGetValue("intensity", out double bi))
                    intensity = (float)bi;

                if (prm.TryGetProperty("sector_source", out var ss) && ss.ValueKind == JsonValueKind.String)
                {
                    string fld = ss.GetString();
                    if (!string.IsNullOrEmpty(fld) && e.Num.TryGetValue(fld, out double sv)) sector = (int)Math.Round(sv);
                }

                if (prm.TryGetProperty("position", out var posEl))
                {
                    if (posEl.ValueKind == JsonValueKind.String)
                    {
                        var parts = (posEl.GetString() ?? "").Split(',');
                        if (parts.Length >= 3)
                        {
                            positionX = (float)SafeEval(parts[0], vars, "position");
                            positionY = (float)SafeEval(parts[1], vars, "position");
                            positionZ = (float)SafeEval(parts[2], vars, "position");
                        }
                    }
                }

                // explicit per-motor values: LHFX simple mode
                if (prm.TryGetProperty("motor_intensities", out var mi) && mi.ValueKind == JsonValueKind.Object)
                {
                    foreach (var motor in mi.EnumerateObject())
                    {
                        if (!int.TryParse(motor.Name, NumberStyles.Integer, CultureInfo.InvariantCulture, out int idx)) continue;
                        float v = (float)Resolve(motor.Value, vars, 1);
                        if (v <= 0.01f) continue;
                        pulses.Add(new Pulse(idx, offset, (int)(attack + decay), Clamp(v * intensity * gain),
                            Clamp(sustain * v * intensity * gain)));
                    }
                    return;
                }

                // multi-frame sequences (crash, rumble patterns)
                if (prm.TryGetProperty("motor_frames", out var mf) && mf.ValueKind == JsonValueKind.Array)
                {
                    foreach (var frame in mf.EnumerateArray())
                    {
                        if (frame.ValueKind != JsonValueKind.Object) continue;
                        int fs = (int)Num(frame, "start_ms", 0);
                        int fd = (int)Num(frame, "duration_ms", 180);
                        if (!frame.TryGetProperty("motor_intensities", out var fm) || fm.ValueKind != JsonValueKind.Object) continue;
                        foreach (var motor in fm.EnumerateObject())
                        {
                            if (!int.TryParse(motor.Name, NumberStyles.Integer, CultureInfo.InvariantCulture, out int idx)) continue;
                            float v = (float)Resolve(motor.Value, vars, 1);
                            if (v <= 0.01f) continue;
                            pulses.Add(new Pulse(idx, offset + fs, fd, Clamp(v * intensity * gain), Clamp(v * intensity * gain * sustain)));
                        }
                    }
                    return;
                }
            }

            if (intensity <= 0.01f) return;

            // spatial placement -> torso sector
            if (sector < 0 && !float.IsNaN(positionX)) sector = PoseSector(e, positionX, positionZ);
            if (sector < 0 && e.Num.TryGetValue("src_x", out double sx) && e.Num.TryGetValue("src_z", out double sz))
                sector = PoseSector(e, (float)sx, (float)sz);
            if (sector < 0) sector = 8;

            int dur = (int)Math.Max(20, attack + decay);
            foreach (int idx in Protocol.SectorIndices(sector, fill))
                pulses.Add(new Pulse(idx, offset, dur, Clamp(intensity * gain), Clamp(intensity * gain * sustain)));
        }

#endif // !VARIANT_LHNATIVE

        /// <summary>Angle of (source - player) around the vertical axis, 0 = ahead, +90 = right.</summary>
        static int PoseSector(Evt e, float sx, float sz)
        {
            double px = e.Num.TryGetValue("px", out var v) ? v : 0;
            double pz = e.Num.TryGetValue("pz", out v) ? v : 0;
            double fx = e.Num.TryGetValue("fwd_x", out v) ? v : 0;
            double fz = e.Num.TryGetValue("fwd_z", out v) ? v : 1;
            double tx = sx - px, tz = sz - pz;
            double len = Math.Sqrt(tx * tx + tz * tz);
            if (len < 0.05) return 8;
            tx /= len; tz /= len;
            double dot = fx * tx + fz * tz;
            double cross = fz * tx - fx * tz;
            double ang = Math.Atan2(cross, dot) * 180.0 / Math.PI;
            int s = (int)Math.Round(ang / 45.0);
            return ((s % 8) + 8) % 8;
        }

        static float Clamp(float v) => v < 0 ? 0 : (v > 1 ? 1 : v);

        static double Num(JsonElement obj, string name, double def, Dictionary<string, double> vars = null)
        {
            if (!obj.TryGetProperty(name, out var p)) return def;
            if (p.ValueKind == JsonValueKind.Number) return p.GetDouble();
            if (p.ValueKind == JsonValueKind.String) return SafeEval(p.GetString(), vars, name);
            return def;
        }

        static double Resolve(JsonElement el, Dictionary<string, double> vars, double def)
        {
            if (el.ValueKind == JsonValueKind.Number) return el.GetDouble();
            if (el.ValueKind == JsonValueKind.String) return SafeEval(el.GetString(), vars, null);
            return def;
        }

        static double SafeEval(string expr, Dictionary<string, double> vars, string ctx)
        {
            try
            {
                if (expr != null && expr.StartsWith("$", StringComparison.Ordinal)) expr = expr.Substring(1);
                return Expr.Eval(expr, vars, name =>
                {
                    string tag = $"{ctx}:{name}";
                    if (_missingVars.Add(tag)) RT.Log.LogWarning($"[mapping] unknown variable '{name}' in expression '{expr}'");
                });
            }
            catch (Exception ex)
            {
                RT.Log.LogError($"[mapping] expression '{expr}' ({ctx}): {ex.Message}");
                return 0;
            }
        }
    }
}
