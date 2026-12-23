using System;
using System.Collections.Generic;
using System.Globalization;

namespace EventForge
{
    /// <summary>
    /// Minimal recursive-descent expression evaluator used by the mapping file.
    /// Supports numbers, variables, + - * / % ^, comparisons, &amp;&amp; || !, and
    /// functions: min max abs clamp sqrt pow floor round lerp sign log exp if.
    /// Variable values are looked up in a dictionary; unknown names evaluate to 0
    /// and are reported once through the missing-name callback.
    /// </summary>
    internal static class Expr
    {
        public static double Eval(string expression, IReadOnlyDictionary<string, double> vars,
            Action<string> onMissing = null)
        {
            if (string.IsNullOrWhiteSpace(expression)) return 0;
            var p = new Parser(expression, vars, onMissing);
            double v = p.ParseLogicalOr();
            p.ExpectEnd();
            return v;
        }

        public static bool Test(string expression, IReadOnlyDictionary<string, double> vars)
            => Eval(expression, vars) != 0;

        private sealed class Parser
        {
            private readonly string _s;
            private readonly IReadOnlyDictionary<string, double> _vars;
            private readonly Action<string> _onMissing;
            private int _i;

            public Parser(string s, IReadOnlyDictionary<string, double> vars, Action<string> onMissing)
            {
                _s = s; _vars = vars; _onMissing = onMissing;
            }

            private void SkipWs()
            {
                while (_i < _s.Length && char.IsWhiteSpace(_s[_i])) _i++;
            }

            public void ExpectEnd()
            {
                SkipWs();
                if (_i < _s.Length) throw new FormatException($"unexpected '{_s.Substring(_i)}' in '{_s}'");
            }

            private bool Take(string op)
            {
                SkipWs();
                if (_i + op.Length <= _s.Length && string.CompareOrdinal(_s, _i, op, 0, op.Length) == 0)
                {
                    _i += op.Length;
                    return true;
                }
                return false;
            }

            public double ParseLogicalOr()
            {
                double l = ParseAnd();
                while (true)
                {
                    if (Take("||")) { double r = ParseAnd(); l = (l != 0 || r != 0) ? 1 : 0; }
                    else return l;
                }
            }

            private double ParseAnd()
            {
                double l = ParseCompare();
                while (true)
                {
                    if (Take("&&")) { double r = ParseCompare(); l = (l != 0 && r != 0) ? 1 : 0; }
                    else return l;
                }
            }

            private double ParseCompare()
            {
                double l = ParseAdd();
                while (true)
                {
                    SkipWs();
                    if (Take("<=")) l = l <= ParseAdd() ? 1 : 0;
                    else if (Take(">=")) l = l >= ParseAdd() ? 1 : 0;
                    else if (Take("==")) l = Math.Abs(l - ParseAdd()) < 1e-9 ? 1 : 0;
                    else if (Take("!=")) l = Math.Abs(l - ParseAdd()) >= 1e-9 ? 1 : 0;
                    else if (Take("<")) l = l < ParseAdd() ? 1 : 0;
                    else if (Take(">")) l = l > ParseAdd() ? 1 : 0;
                    else return l;
                }
            }

            private double ParseAdd()
            {
                double l = ParseMul();
                while (true)
                {
                    if (Take("+")) l += ParseMul();
                    else if (Take("-")) l -= ParseMul();
                    else return l;
                }
            }

            private double ParseMul()
            {
                double l = ParsePow();
                while (true)
                {
                    if (Take("*")) l *= ParsePow();
                    else if (Take("/")) { double r = ParsePow(); l = Math.Abs(r) < 1e-12 ? 0 : l / r; }
                    else if (Take("%")) { double r = ParsePow(); l = Math.Abs(r) < 1e-12 ? 0 : l % r; }
                    else return l;
                }
            }

            private double ParsePow()
            {
                double l = ParseUnary();
                if (Take("^")) l = Math.Pow(l, ParsePow());
                return l;
            }

            private double ParseUnary()
            {
                if (Take("-")) return -ParseUnary();
                if (Take("+")) return ParseUnary();
                if (Take("!")) return ParseUnary() == 0 ? 1 : 0;
                return ParseAtom();
            }

            private double ParseAtom()
            {
                SkipWs();
                if (_i >= _s.Length) throw new FormatException($"unexpected end of '{_s}'");

                char c = _s[_i];
                if (c == '(')
                {
                    _i++;
                    double v = ParseLogicalOr();
                    SkipWs();
                    if (_i >= _s.Length || _s[_i] != ')') throw new FormatException($"missing ')' in '{_s}'");
                    _i++;
                    return v;
                }
                if (char.IsDigit(c) || (c == '.' && _i + 1 < _s.Length && char.IsDigit(_s[_i + 1])))
                {
                    int start = _i;
                    while (_i < _s.Length && (char.IsDigit(_s[_i]) || _s[_i] == '.')) _i++;
                    return double.Parse(_s.Substring(start, _i - start), CultureInfo.InvariantCulture);
                }
                if (char.IsLetter(c) || c == '_')
                {
                    int start = _i;
                    while (_i < _s.Length && (char.IsLetterOrDigit(_s[_i]) || _s[_i] == '_' || _s[_i] == '.')) _i++;
                    string name = _s.Substring(start, _i - start);
                    SkipWs();
                    if (_i < _s.Length && _s[_i] == '(') return ParseCall(name);
                    if (_vars != null && _vars.TryGetValue(name, out double v)) return v;
                    _onMissing?.Invoke(name);
                    return 0;
                }
                throw new FormatException($"unexpected '{c}' in '{_s}'");
            }

            private double ParseCall(string name)
            {
                _i++; // (
                var args = new List<double>(4);
                SkipWs();
                if (_i < _s.Length && _s[_i] == ')') { _i++; }
                else
                {
                    while (true)
                    {
                        args.Add(ParseLogicalOr());
                        SkipWs();
                        if (_i >= _s.Length) throw new FormatException($"unterminated call '{name}'");
                        if (_s[_i] == ',') { _i++; continue; }
                        if (_s[_i] == ')') { _i++; break; }
                        throw new FormatException($"bad argument list in '{name}'");
                    }
                }
                return Call(name, args);
            }

            private static double Call(string name, List<double> a)
            {
                double A(int i) => i < a.Count ? a[i] : 0;
                switch (name.ToLowerInvariant())
                {
                    case "min": return Math.Min(A(0), A(1));
                    case "max": return Math.Max(A(0), A(1));
                    case "abs": return Math.Abs(A(0));
                    case "sqrt": return Math.Sqrt(Math.Max(0, A(0)));
                    case "pow": return Math.Pow(A(0), A(1));
                    case "floor": return Math.Floor(A(0));
                    case "ceil": return Math.Ceiling(A(0));
                    case "round": return Math.Round(A(0));
                    case "sign": return Math.Sign(A(0));
                    case "log": return A(0) > 0 ? Math.Log(A(0)) : 0;
                    case "exp": return Math.Exp(A(0));
                    case "clamp": return Math.Min(Math.Max(A(0), A(1)), A(2));
                    case "lerp": return A(0) + (A(1) - A(0)) * A(2);
                    case "if": return A(0) != 0 ? A(1) : A(2);
                    default: throw new FormatException($"unknown function '{name}'");
                }
            }
        }
    }
}
