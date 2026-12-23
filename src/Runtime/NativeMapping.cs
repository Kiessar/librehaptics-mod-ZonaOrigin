#if VARIANT_LHNATIVE
using System;
using System.Collections.Generic;
using System.Text.Json;
using LibreHaptics.Sdk;

namespace EventForge
{
    /// <summary>
    /// LhNative renderer: turns LHFX v1.1 layers into LH_EventPacket (ABI v1.1+) packets instead
    /// of vendor motor pulses. Layer fields used: modality (vibro -> SuppressEms, ems -> PreferEms),
    /// zone_hint, envelope.attack_ms/decay_ms, parameters.gain/intensity/fill plus the optional
    /// native fields base_freq_hz, freq_glide_hz, sharpness, wave_shape, spread_radius, position.
    /// metadata.id is the effect tag: its FNV-1a hash goes into the packet so .lhfxpack overrides
    /// in user_overrides/ or packs/&lt;gameId&gt;/ can replace or mute the effect.
    /// </summary>
    internal static partial class Mapper
    {
        static List<LhEventPacket> RenderNative(JsonElement asset, Evt e)
        {
            var result = new List<LhEventPacket>();
            if (RT.CaptureOnly) return result;

            var vars = PrepareVars(asset, e, out string key);
            uint hash = LhHash.ComputeFnv1a32(key);

            LhBusId bus = ParseBus(asset);
            float spread = 0.35f;
            bool hasPinnedPosition = false;
            float pinX = 0f, pinY = 0.2f, pinZ = 1f;
            if (asset.TryGetProperty("spatial", out var sp) && sp.ValueKind == JsonValueKind.Object)
            {
                spread = (float)Num(sp, "spread_radius", spread);
                if (sp.TryGetProperty("default_position", out var dp) && dp.ValueKind == JsonValueKind.Object)
                {
                    pinX = (float)Num(dp, "x", 0);
                    pinY = (float)Num(dp, "y", 0.2);
                    pinZ = (float)Num(dp, "z", 1);
                    hasPinnedPosition = true;
                }
            }

            if (!asset.TryGetProperty("layers", out var layers) || layers.ValueKind != JsonValueKind.Array) return result;

            int li = 0;
            foreach (var layer in layers.EnumerateArray())
            {
                try { AppendNativeLayer(layer, e, vars, hash, bus, spread, hasPinnedPosition, pinX, pinY, pinZ, result); }
                catch (Exception ex) { RT.Log.LogError($"[mapping] layer {li} of {key}: {ex.Message}"); }
                li++;
            }
            return result;
        }

        static void AppendNativeLayer(JsonElement layer, Evt e, Dictionary<string, double> vars,
            uint hash, LhBusId bus, float defaultSpread, bool hasPin, float pinX, float pinY, float pinZ,
            List<LhEventPacket> outList)
        {
            if (layer.TryGetProperty("enabled", out var en) && en.ValueKind == JsonValueKind.False) return;

            float attackMs = 2f, decayMs = 200f;
            if (layer.TryGetProperty("envelope", out var env) && env.ValueKind == JsonValueKind.Object)
            {
                attackMs = (float)Num(env, "attack_ms", 2);
                decayMs = (float)Num(env, "decay_ms", 200);
            }

            float intensity = 1f, gain = 1f;
            float spread = defaultSpread, baseFreq = 120f, glide = 0f, sharpness = -1f;
            float px = 0f, py = 0.2f, pz = 0f;
            bool hasLayerPos = false;
            string fill = "both";
            LhZoneHint zone = LhZoneHint.Torso;
            bool ems = false;
            LhWaveShape wave = LhWaveShape.Sine;

            if (layer.TryGetProperty("zone_hint", out var zh) && zh.ValueKind == JsonValueKind.String)
                zone = ParseZone(zh.GetString());
            if (layer.TryGetProperty("modality", out var md) && md.ValueKind == JsonValueKind.String)
                ems = string.Equals(md.GetString(), "ems", StringComparison.OrdinalIgnoreCase);

            if (layer.TryGetProperty("parameters", out var prm) && prm.ValueKind == JsonValueKind.Object)
            {
                gain = (float)Num(prm, "gain", 1, vars);
                if (prm.TryGetProperty("intensity", out var ie)) intensity = (float)Resolve(ie, vars, 1);
                else if (vars.TryGetValue("intensity", out double bi)) intensity = (float)bi;

                if (prm.TryGetProperty("fill", out var f) && f.ValueKind == JsonValueKind.String)
                    fill = f.GetString() ?? "both";

                spread = (float)Num(prm, "spread_radius", spread, vars);
                baseFreq = (float)Num(prm, "base_freq_hz", baseFreq, vars);
                glide = (float)Num(prm, "freq_glide_hz", glide, vars);
                if (prm.TryGetProperty("sharpness", out var sh)) sharpness = (float)Resolve(sh, vars, -1);
                if (prm.TryGetProperty("wave_shape", out var ws) && ws.ValueKind == JsonValueKind.String)
                    wave = ParseWave(ws.GetString());

                if (prm.TryGetProperty("position", out var posEl) && posEl.ValueKind == JsonValueKind.String)
                {
                    var parts = (posEl.GetString() ?? "").Split(',');
                    if (parts.Length >= 3)
                    {
                        px = (float)SafeEval(parts[0], vars, "position");
                        py = (float)SafeEval(parts[1], vars, "position");
                        pz = (float)SafeEval(parts[2], vars, "position");
                        hasLayerPos = true;
                    }
                }
            }

            // Direction of the effect: explicit position > concrete spatial.default_position >
            // fill (front = +z ahead, back = -z behind, both/all = no direction).
            if (!hasLayerPos)
            {
                if (hasPin) { px = pinX; py = pinY; pz = pinZ; }
                else
                {
                    bool front = fill == "both" || fill == "all" || fill == "front";
                    bool back = fill == "both" || fill == "all" || fill == "back";
                    pz = front && !back ? 1f : (back && !front ? -1f : 0f);
                }
            }

            float energy = Math.Min(2f, Math.Max(0f, intensity * gain));
            if (energy <= 0.01f) return;

            // Golden rule (docs ch. 03/06): every Parametric packet sets exactly one of the two.
            LhFlags flags = ems ? LhFlags.PreferEms : LhFlags.SuppressEms;

            // TrueGear torsos are ERM: one-shots need decay_ms >= 92 or only the first tick lands.
            if (!ems && zone == LhZoneHint.Torso && decayMs < 92f) decayMs = 92f;

            if (sharpness < 0f) sharpness = Clamp01(1f - attackMs / 120f);

            outList.Add(LhEventPacket.CreateParametric(
                bus, zone, flags, px, py, pz,
                spreadRadius: Math.Min(2.5f, Math.Max(0.01f, spread)),
                energy: energy,
                attackSharpness: sharpness,
                baseFreqHz: baseFreq,
                freqGlideHz: glide,
                decayMs: decayMs,
                waveShape: wave,
                effectHash: hash));
        }

        static float Clamp01(float v) => v < 0f ? 0f : (v > 1f ? 1f : v);

        static LhBusId ParseBus(JsonElement asset)
        {
            string raw = null;
            if (asset.TryGetProperty("metadata", out var md) && md.ValueKind == JsonValueKind.Object &&
                md.TryGetProperty("target_bus", out var tb) && tb.ValueKind == JsonValueKind.String)
                raw = tb.GetString();
            switch ((raw ?? "").Trim().ToUpperInvariant())
            {
                case "CRITICAL_IMPACT": return LhBusId.CriticalImpact;
                case "WEAPON_RECOIL": return LhBusId.WeaponRecoil;
                case "PLAYER_VITALS": return LhBusId.PlayerVitals;
                case "UI_FEEDBACK": return LhBusId.UiFeedback;
                default: return LhBusId.Environment;
            }
        }

        static LhZoneHint ParseZone(string raw)
        {
            switch ((raw ?? "").Trim().ToLowerInvariant())
            {
                case "head": return LhZoneHint.Head;
                case "armleft": case "arm_left": case "leftarm": return LhZoneHint.ArmLeft;
                case "armright": case "arm_right": case "rightarm": return LhZoneHint.ArmRight;
                case "handleft": case "hand_left": case "lefthand": return LhZoneHint.HandLeft;
                case "handright": case "hand_right": case "righthand": return LhZoneHint.HandRight;
                case "feet": return LhZoneHint.Feet;
                default: return LhZoneHint.Torso;
            }
        }

        static LhWaveShape ParseWave(string raw)
        {
            switch ((raw ?? "").Trim().ToLowerInvariant())
            {
                case "triangle": return LhWaveShape.Triangle;
                case "square": return LhWaveShape.Square;
                case "noise": return LhWaveShape.Noise;
                case "impulse": return LhWaveShape.Impulse;
                default: return LhWaveShape.Sine;
            }
        }
    }
}
#endif
