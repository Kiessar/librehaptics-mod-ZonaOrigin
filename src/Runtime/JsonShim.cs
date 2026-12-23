#if UNITY_MONO
// Mono (BepInEx 5) has no System.Text.Json in Unity's .NET profile. The game ships
// Newtonsoft.Json.dll (Managed), so the small JsonDocument/JsonElement surface that
// Mapping.cs uses is shimmed over JToken. The IL2CPP build ignores this file.
using System;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;

namespace System.Text.Json
{
    public enum JsonValueKind { Undefined, Object, Array, String, Number, True, False, Null }

    public enum JsonCommentHandling { Skip, Allow, Disallow }

    public struct JsonDocumentOptions
    {
        public JsonCommentHandling CommentHandling;
        public bool AllowTrailingCommas;
    }

    public readonly struct JsonProperty
    {
        public readonly string Name;
        public readonly JsonElement Value;
        internal JsonProperty(string name, JsonElement value) { Name = name; Value = value; }
    }

    public readonly struct JsonElement
    {
        readonly JToken _token;
        internal JsonElement(JToken token) { _token = token; }

        public JsonValueKind ValueKind
        {
            get
            {
                if (_token == null) return JsonValueKind.Undefined;
                switch (_token.Type)
                {
                    case JTokenType.Object: return JsonValueKind.Object;
                    case JTokenType.Array: return JsonValueKind.Array;
                    case JTokenType.String: return JsonValueKind.String;
                    case JTokenType.Integer:
                    case JTokenType.Float: return JsonValueKind.Number;
                    case JTokenType.Boolean: return (bool)_token ? JsonValueKind.True : JsonValueKind.False;
                    case JTokenType.Null:
                    case JTokenType.Undefined: return JsonValueKind.Null;
                    default: return JsonValueKind.Undefined;
                }
            }
        }

        public bool TryGetProperty(string name, out JsonElement value)
        {
            if (_token is JObject obj)
            {
                JToken child;
                if (obj.TryGetValue(name, out child))
                {
                    value = new JsonElement(child);
                    return true;
                }
            }
            value = default(JsonElement);
            return false;
        }

        public int GetArrayLength() => _token is JArray arr ? arr.Count : 0;

        public IEnumerable<JsonElement> EnumerateArray()
        {
            if (_token is JArray arr)
                foreach (var item in arr) yield return new JsonElement(item);
        }

        public IEnumerable<JsonProperty> EnumerateObject()
        {
            if (_token is JObject obj)
                foreach (var kv in obj) yield return new JsonProperty(kv.Key, new JsonElement(kv.Value));
        }

        public string GetString() => _token == null ? null : _token.Value<string>();

        public double GetDouble() => _token == null ? 0d : _token.Value<double>();

        public int GetInt32() => _token == null ? 0 : _token.Value<int>();
    }

    public sealed class JsonDocument : IDisposable
    {
        readonly JToken _root;
        JsonDocument(JToken root) { _root = root; }

        public JsonElement RootElement => new JsonElement(_root);

        public static JsonDocument Parse(string json, JsonDocumentOptions options = default(JsonDocumentOptions))
        {
            // Newtonsoft ignores // and /* */ comments and trailing commas by default
            return new JsonDocument(JToken.Parse(json));
        }

        public void Dispose() { }
    }
}
#endif
