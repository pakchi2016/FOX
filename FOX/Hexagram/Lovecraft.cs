using System.IO;
using System.Text;

namespace FOX.Hexagram
{
    public readonly record struct Index(string Tome, ConfigNode Arcana);
    public readonly record struct ConfigValue(string Value, bool IsQuoted = false);

    /// <summary>
    /// 階層構造をそのまま辞書として辿れる設定ノード
    /// </summary>
    public sealed class ConfigNode : Dictionary<string, ConfigNode>
    {
        public ConfigValue[] Values { get; set; } = [];
    }

    public static class Lovecraft
    {
        /// <summary>
        /// 設定ファイルを読み込んで階層ノードとして返すメソッド
        /// </summary>
        public static ConfigNode Decipher(StreamReader reader)
        {
            StringBuilder sb = new();
            while (reader.ReadLine() is string line)
            {
                ReadOnlySpan<char> span = line.AsSpan();
                bool inQuotes = false;
                int commentIndex = -1;

                for (int i = 0; i < span.Length; i++)
                {
                    char c = span[i];
                    if (c == '"' && (i == 0 || span[i - 1] != '\\'))
                    {
                        inQuotes = !inQuotes;
                    }
                    else if (c == '#' && !inQuotes)
                    {
                        commentIndex = i;
                        break;
                    }
                }

                if (commentIndex >= 0) span = span[..commentIndex];

                span = span.Trim();
                if (!span.IsEmpty) sb.Append(span).Append('\n');
            }

            ConfigNode root = new();
            int pos = 0;
            ParseBlock(sb.ToString().AsSpan(), ref pos, root, isRoot: true);
            return root;
        }

        private static void ParseBlock(ReadOnlySpan<char> span, ref int pos, ConfigNode current, bool isRoot = false)
        {
            int tokenStart = pos;

            while (pos < span.Length)
            {
                char c = span[pos];

                if (c == '{')
                {
                    string key = span[tokenStart..pos].Trim().ToString();
                    pos++;

                    if (!current.TryGetValue(key, out var child))
                    {
                        child = new ConfigNode();
                        current[key] = child;
                    }

                    ParseBlock(span, ref pos, child);
                    tokenStart = pos;
                }
                else if (c == '}')
                {
                    if (isRoot)
                    {
                        pos++;
                        tokenStart = pos;
                        continue;
                    }

                    ReadOnlySpan<char> rawValue = span[tokenStart..pos].Trim();
                    if (!rawValue.IsEmpty)
                    {
                        var list = new List<ConfigValue>(current.Values);

                        foreach (Range lineRange in rawValue.Split('\n'))
                        {
                            ReadOnlySpan<char> line = rawValue[lineRange].Trim();

                            foreach (Range itemRange in line.Split(','))
                            {
                                ReadOnlySpan<char> item = line[itemRange].Trim();
                                if (item.IsEmpty) continue;

                                bool isQuoted = item.Length >= 2 && item[0] == '"' && item[^1] == '"';
                                if (isQuoted) item = item[1..^1];
                                list.Add(new ConfigValue(item.ToString(), isQuoted));
                            }
                        }

                        current.Values = list.ToArray();
                    }

                    pos++;
                    return;
                }
                else
                {
                    pos++;
                }
            }
        }

        public static ConfigNode MergeConfig(ConfigNode newTemplate, ConfigNode oldUserConfig)
{
    ConfigNode merged = new();

    // 1. テンプレートにあるキーを土台にする
    foreach (var (key, templateChild) in newTemplate)
    {
        if (oldUserConfig.TryGetValue(key, out var oldChild))
        {
            bool templateHasChildren = templateChild.Count > 0;
            bool oldHasChildren = oldChild.Count > 0;
            bool templateIsEmpty = !templateHasChildren && templateChild.Values.Length == 0;

            if (templateHasChildren)
            {
                // テンプレートが親ブロックなら、子階層も再帰的にマージする
                merged[key] = oldHasChildren
                    ? MergeConfig(templateChild, oldChild)
                    : Clone(templateChild);
            }
            else if (oldHasChildren)
            {
                // テンプレート側が空ブロック { } のままなら、ユーザーが足した子項目を残す
                merged[key] = templateIsEmpty
                    ? Clone(oldChild)
                    : Clone(templateChild);
            }
            else
            {
                // 両方とも値ブロックなら、ユーザーの設定値を引き継ぐ
                merged[key] = new ConfigNode { Values = oldChild.Values.ToArray() };
            }
        }
        else
        {
            merged[key] = Clone(templateChild);
        }
    }

    // 2. テンプレートに無い「ユーザー独自のキー」も残す
    foreach (var (key, oldChild) in oldUserConfig)
    {
        if (!merged.ContainsKey(key))
        {
            merged[key] = Clone(oldChild);
        }
    }

    return merged;
}

private static ConfigNode Clone(ConfigNode source)
{
    ConfigNode copy = new()
    {
        Values = source.Values.ToArray()
    };

    foreach (var (key, child) in source)
    {
        copy[key] = Clone(child);
    }

    return copy;
}
        public static void Save(string filePath, ConfigNode root)
        {
            StringBuilder sb = new();
            WriteChildren(root, sb, indentLevel: 0);
            File.WriteAllText(filePath, sb.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
        }

        private static void WriteChildren(ConfigNode node, StringBuilder sb, int indentLevel)
        {
            static string Format(ConfigValue v) => v.IsQuoted ? $"\"{v.Value}\"" : v.Value;

            string indent = new(' ', indentLevel * 4);

            foreach (var (name, child) in node)
            {
                if (child.Count > 0)
                {
                    sb.AppendLine($"{indent}{name} {{");
                    WriteChildren(child, sb, indentLevel + 1);
                    sb.AppendLine($"{indent}}}");
                }
                else if (child.Values is { Length: > 0 } values)
                {
                    if (values.Length == 1)
                    {
                        sb.AppendLine($"{indent}{name} {{ {Format(values[0])} }}");
                    }
                    else
                    {
                        sb.AppendLine($"{indent}{name} {{");
                        string innerIndent = new(' ', (indentLevel + 1) * 4);
                        foreach (ConfigValue val in values) sb.AppendLine($"{innerIndent}{Format(val)}");
                        sb.AppendLine($"{indent}}}");
                    }
                }
                else
                {
                    sb.AppendLine($"{indent}{name} {{ }}");
                }
            }
        }
    }
}
