#if !VARIANT_LHNATIVE
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace EventForge
{
    /// <summary>One motor pulse in protocol-independent form.
    /// Index follows the TrueGear vest layout: 0..19 front rows/cols, 100..119 back.</summary>
    internal struct Pulse
    {
        public int Index;
        public int StartMs;
        public int DurationMs;
        public float Intensity;    // 0..1 peak
        public float EndIntensity; // 0..1 value at the end of the pulse

        public Pulse(int index, int startMs, int durationMs, float intensity, float endIntensity = -1f)
        {
            Index = index; StartMs = startMs; DurationMs = durationMs;
            Intensity = intensity;
            EndIntensity = endIntensity < 0 ? intensity : endIntensity;
        }
    }

    /// <summary>Writes pulses in the wire format of the selected variant
    /// (VARIANT_TG = TrueGear ME02 WebSocket, VARIANT_LH = bHaptics dot mode).</summary>
    internal static class Protocol
    {
#if VARIANT_LH
        public const int MaxIntensity = 100;
#else
        public const int MaxIntensity = 150;
#endif

        public static List<string> BuildMessages(string key, List<Pulse> pulses)
        {
            var msgs = new List<string>();
            if (pulses == null || pulses.Count == 0) return msgs;

            // merge duplicates per motor, keeping the strongest
            var peak = new Dictionary<int, Pulse>();
            foreach (var p in pulses)
            {
                if (p.Index < 0 || p.Intensity <= 0.01f) continue;
                if (!peak.TryGetValue(p.Index, out var cur) || p.Intensity > cur.Intensity) peak[p.Index] = p;
            }
            if (peak.Count == 0) return msgs;

#if VARIANT_LH
            // bHaptics SDK1 dot mode: one Submit with a dot part per intensity group.
            var byIntensity = new Dictionary<int, List<int>>();
            foreach (var kv in peak)
            {
                int i = Math.Min(MaxIntensity, Math.Max(1, (int)Math.Round(kv.Value.Intensity * MaxIntensity)));
                if (!byIntensity.TryGetValue(i, out var list)) byIntensity[i] = list = new List<int>();
                list.Add(kv.Key);
            }
            var parts = new StringBuilder();
            parts.Append("{\"Submit\":[");
            bool firstPart = true;
            foreach (var grp in byIntensity)
            {
                foreach (int position in new[] { 0, 1 })
                {
                    var dots = new List<int>();
                    foreach (int idx in grp.Value)
                    {
                        bool back = idx >= 100;
                        if ((position == 0 && back) || (position == 1 && !back)) continue;
                        if (idx >= 40 && idx < 100) continue; // arms: no dot channel
                        dots.Add(back ? idx - 100 : idx);
                    }
                    if (dots.Count == 0) continue;
                    if (!firstPart) parts.Append(',');
                    firstPart = false;
                    parts.Append("{\"type\":\"dot\",\"key\":").Append(Json.Str(key))
                         .Append(",\"Position\":").Append(Json.Str(position == 0 ? "VestFront" : "VestBack"))
                         .Append(",\"DotPoints\":[");
                    for (int i = 0; i < dots.Count; i++)
                    {
                        if (i > 0) parts.Append(',');
                        parts.Append("{\"index\":").Append(dots[i]).Append(",\"intensity\":").Append(grp.Key).Append('}');
                    }
                    parts.Append("]}");
                }
            }
            parts.Append("]}");
            if (!firstPart) msgs.Add(parts.ToString());
#else
            // TrueGear: group motors by identical timing + intensity into tracks.
            var tracks = new Dictionary<string, (int start, int dur, int startI, int endI, List<int> idx)>();
            foreach (var kv in peak)
            {
                int startI = Math.Min(MaxIntensity, Math.Max(1, (int)Math.Round(kv.Value.Intensity * MaxIntensity)));
                int endI = Math.Min(startI, Math.Max(1, (int)Math.Round(kv.Value.EndIntensity * MaxIntensity)));
                int start = Math.Max(0, kv.Value.StartMs);
                int dur = Math.Max(20, kv.Value.DurationMs);
                string gk = $"{start}/{dur}/{startI}/{endI}";
                if (!tracks.TryGetValue(gk, out var t)) t = (start, dur, startI, endI, new List<int>());
                t.idx.Add(kv.Key);
                tracks[gk] = t;
            }

            var sb = new StringBuilder(512);
            string uuid = key.IndexOf('.') >= 0 ? key : RT.UuidPrefix + "." + key;
            sb.Append("{\"name\":").Append(Json.Str(key))
              .Append(",\"uuid\":").Append(Json.Str(uuid))
              .Append(",\"keep\":\"False\",\"priority\":0,\"tracks\":[");
            bool firstTrack = true;
            foreach (var t in tracks.Values)
            {
                if (!firstTrack) sb.Append(',');
                firstTrack = false;
                sb.Append("{\"start_time\":").Append(t.start)
                  .Append(",\"end_time\":").Append(t.start + t.dur)
                  .Append(",\"stop_name\":\"\",\"start_intensity\":").Append(t.startI)
                  .Append(",\"end_intensity\":").Append(t.endI)
                  .Append(",\"intensity_mode\":\"Fade\",\"action_type\":\"Shake\",\"once\":\"False\",\"interval\":0,\"index\":[");
                for (int i = 0; i < t.idx.Count; i++)
                {
                    if (i > 0) sb.Append(',');
                    sb.Append(t.idx[i].ToString(CultureInfo.InvariantCulture));
                }
                sb.Append("]}");
            }
            sb.Append("]}");
            string body = Convert.ToBase64String(Encoding.UTF8.GetBytes(sb.ToString()));
            long req = System.Threading.Interlocked.Increment(ref _reqId);
            msgs.Add("{\"Method\":\"play_effect_by_content\",\"Body\":\"" + body + "\",\"ReqId\":\"" + req + "\"}");
#endif
            return msgs;
        }

#if !VARIANT_LH
        static long _reqId;
#endif

        /// <summary>TrueGear/bHaptics motor indices for a torso sector.
        /// Grid is 4 columns x 5 rows, index = row*4 + col, row 0 = top.
        /// Sectors: 0=F 1=FR 2=R 3=BR 4=B 5=BL 6=L 7=FL, anything else = whole torso.</summary>
        public static List<int> SectorIndices(int sector, string fill)
        {
            int[] left = { 0, 1 };
            int[] right = { 2, 3 };
            int[] mid = { 1, 2 };
            int[] all = { 0, 1, 2, 3 };

            bool front = fill == "both" || fill == "all" || fill == "front";
            bool back = fill == "both" || fill == "all" || fill == "back";
            var l = new List<int>(24);

            void Rows(int offset, int[] cols)
            {
                for (int r = 0; r <= 2; r++)
                    foreach (int c in cols) l.Add(offset + r * 4 + c);
            }

            switch (sector)
            {
                case 0: Rows(0, mid); break;                        // F
                case 1: Rows(0, right); break;                      // FR
                case 2: Rows(0, right); Rows(100, right); break;    // R
                case 3: Rows(100, right); break;                    // BR
                case 4: Rows(100, mid); break;                      // B
                case 5: Rows(100, left); break;                     // BL
                case 6: Rows(0, left); Rows(100, left); break;      // L
                case 7: Rows(0, left); break;                       // FL
                default:
                    Rows(0, all);
                    Rows(100, all);
                    break;
            }

            if (!front) l.RemoveAll(i => i < 100);
            if (!back) l.RemoveAll(i => i >= 100);
            return l;
        }
    }
}
#endif
