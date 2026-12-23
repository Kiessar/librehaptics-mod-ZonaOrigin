using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace EventForge
{
    /// <summary>One extracted game event: flat numeric variables (exposed to mapping
    /// expressions under their own name), strings/bools are JSON-only, plus metadata
    /// from the generated definition table.</summary>
    internal sealed class Evt
    {
        public readonly int DefIndex;
        public readonly long TMs = RT.NowMs;
        public long Inst;                                     // native pointer of the object, 0 if static
        public readonly Dictionary<string, double> Num = new Dictionary<string, double>(16, StringComparer.Ordinal);
        public readonly List<KeyValuePair<string, object>> Raw = new List<KeyValuePair<string, object>>(16);

        public Evt(int defIndex) { DefIndex = defIndex; }

        public string Id => Defs.Ids[DefIndex];
        public string Category => Defs.Categories[DefIndex];

        public Evt N(string key, double v)
        {
            Num[key] = v;
            Raw.Add(new KeyValuePair<string, object>(key, v));
            return this;
        }

        public Evt B(string key, bool v)
        {
            Raw.Add(new KeyValuePair<string, object>(key, v));
            Num[key] = v ? 1 : 0;
            return this;
        }

        public Evt S(string key, string v)
        {
            Raw.Add(new KeyValuePair<string, object>(key, v ?? ""));
            return this;
        }

        public string ToJson()
        {
            var sb = new StringBuilder(384);
            sb.Append("{\"t\":").Append(TMs.ToString(CultureInfo.InvariantCulture));
            sb.Append(",\"id\":").Append(Json.Str(Id));
            sb.Append(",\"cat\":").Append(Json.Str(Category));
            if (Inst != 0) sb.Append(",\"inst\":").Append(Inst.ToString(CultureInfo.InvariantCulture));
            foreach (var kv in Raw)
            {
                sb.Append(',');
                sb.Append(Json.Str(kv.Key)).Append(':');
                if (kv.Value is double d) sb.Append(Json.Num(d));
                else if (kv.Value is bool b) sb.Append(b ? "true" : "false");
                else sb.Append(Json.Str(kv.Value.ToString()));
            }
            sb.Append('}');
            return sb.ToString();
        }
    }

    internal static class Json
    {
        public static string Num(double v)
        {
            if (double.IsNaN(v) || double.IsInfinity(v)) v = 0;
            return Math.Round(v, 4).ToString("0.####", CultureInfo.InvariantCulture);
        }

        public static string Str(string s)
        {
            if (s == null) return "\"\"";
            var sb = new StringBuilder(s.Length + 2);
            sb.Append('"');
            foreach (char c in s)
            {
                switch (c)
                {
                    case '"': sb.Append("\\\""); break;
                    case '\\': sb.Append("\\\\"); break;
                    case '\n': sb.Append("\\n"); break;
                    case '\r': sb.Append("\\r"); break;
                    case '\t': sb.Append("\\t"); break;
                    default:
                        if (c < 0x20) sb.Append("\\u").Append(((int)c).ToString("x4"));
                        else sb.Append(c);
                        break;
                }
            }
            sb.Append('"');
            return sb.ToString();
        }
    }
}
