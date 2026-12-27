using System.IO;
using System.Text;

namespace FOX.Hexagram
{
    public readonly record struct ConfigValue(string Value, bool IsQuoted = false);
    public static class Lovecraft
    {
        /// <summary>
        /// 設定ファイルを読み込んでパースするメソッド
        /// </summary>
        public static Dictionary<string, ConfigValue[]> Decipher(StreamReader reader)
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
                    // エスケープ（\"）を考慮したい場合は直前が '\' でないかを見る
                    if (c == '"' && (i == 0 || span[i - 1] != '\\'))
                    {
                        inQuotes = !inQuotes;
                    }
                    else if (c == '#' && !inQuotes)
                    {
                        // クォーテーションの「外側」で # を見つけたらコメント開始位置として確定
                        commentIndex = i;
                        break;
                    }
                }

                if (commentIndex >= 0) span = span[..commentIndex];

                span = span.Trim();
                if (!span.IsEmpty) sb.Append(span).Append('\n');
            }

            var result = new Dictionary<string, List<ConfigValue>>();
            int pos = 0;
            ParseBlock(sb.ToString().AsSpan(), ref pos, "", result);

            return result.ToDictionary(kv => kv.Key, kv => kv.Value.ToArray());
        }


        /// <summary>
        /// Decipherのヘルパーメソッド
        /// </summary>
        private static void ParseBlock(ReadOnlySpan<char> span, ref int pos, string currentPath, Dictionary<string, List<ConfigValue>> result)
        {
            int tokenStart = pos;

            while (pos < span.Length)
            {
                char c = span[pos];

                if (c == '{')
                {
                    // '{' の直前にある文字列をキー名として取得
                    string key = span[tokenStart..pos].Trim().ToString();
                    pos++; // '{' をスキップ

                    string nextPath = string.IsNullOrEmpty(currentPath) ? key : $"{currentPath}.{key}";

                    // 子ブロックを再帰的に解析
                    ParseBlock(span, ref pos, nextPath, result);

                    // 子ブロックが終わった位置から次のトークンを開始
                    tokenStart = pos;
                }
                else if (c == '}')
                {
                    // '}' の直前までに子ブロックが無く、中身（値）が書かれていた場合
                    ReadOnlySpan<char> rawValue = span[tokenStart..pos].Trim();
                    if (!rawValue.IsEmpty && !string.IsNullOrEmpty(currentPath))
                    {
                        if (!result.TryGetValue(currentPath, out var list))
                        {
                            list = [];
                            result[currentPath] = list;
                        }

                        // 改行ごとに分割し、空行を除外して追加
                        foreach (Range lineRange in rawValue.Split('\n'))
                        {
                            ReadOnlySpan<char> line = rawValue[lineRange].Trim();

                            // 2. さらにカンマ ',' で分割（1要素だけの行でもそのまま1回ループする）
                            foreach (Range itemRange in line.Split(','))
                            {
                                ReadOnlySpan<char> item = line[itemRange].Trim();
                                bool isQuoted = item.Length >= 2 && item[0] == '"' && item[^1] == '"';
                                if (isQuoted) item = item[1..^1];
                                list.Add(new ConfigValue(item.ToString(), isQuoted));
                            }
                        }
                    }


                    pos++; // '}' をスキップ
                    return; // 現在の階層を終了して親へ戻る
                }
                else
                {
                    pos++;
                }
            }
        }

        public static Dictionary<string, ConfigValue[]> MergeConfig(Dictionary<string, ConfigValue[]> newTemplate, Dictionary<string, ConfigValue[]> oldUserConfig)
        {
            // 1. 新しいテンプレートをコピーして土台にする（新規項目のデフォルト値がすべて入る）
            var merged = new Dictionary<string, ConfigValue[]>(newTemplate);

            // 2. 古い設定を走査し、新しいテンプレートにも存在するキーだけ値を上書きする
            foreach (var (key, oldValues) in oldUserConfig)
            {
                if (merged.ContainsKey(key)) merged[key] = oldValues;
            }

            return merged;
        }


        /// <summary>
        /// ツリー構造を表すデータクラス
        /// </summary>
        private sealed class ConfigNode
        {
            public Dictionary<string, ConfigNode> Children { get; } = new();
            public ConfigValue[]? Values { get; set; }
        }

        public static void Save(string filePath, Dictionary<string, ConfigValue[]> config)
        {
            // 1. ドット区切りのキーを階層ツリーに組み立てる
            var root = new ConfigNode();
            foreach (var (fullKey, values) in config)
            {
                string[] parts = fullKey.Split('.');
                var current = root;

                foreach (string part in parts)
                {
                    if (!current.Children.TryGetValue(part, out var next))
                    {
                        next = new ConfigNode();
                        current.Children[part] = next;
                    }
                    current = next;
                }

                current.Values = values;
            }

            // 2. ツリーを再帰的に走査して文字列（StringBuilder）へ書き出す
            var sb = new StringBuilder();
            WriteChildren(root, sb, indentLevel: 0);
            string text = sb.ToString();
            File.WriteAllText(filePath, text, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
        }

        private static void WriteChildren(ConfigNode node, StringBuilder sb, int indentLevel)
        {
            static string Format(ConfigValue v) => v.IsQuoted ? $"\"{v.Value}\"" : v.Value;

            string indent = new(' ', indentLevel * 4); // スペース4つでインデント

            foreach (var (name, child) in node.Children)
            {
                // 子ノード（入れ子）がある場合
                if (child.Children.Count > 0)
                {
                    sb.AppendLine($"{indent}{name} {{");
                    WriteChildren(child, sb, indentLevel + 1);
                    sb.AppendLine($"{indent}}}");
                }
                // 末端（値のみ）の場合
                else if (child.Values is { Length: > 0 } values)
                {
                    // 値が1つなら1行で出力: Key { Value }
                    if (values.Length == 1) sb.AppendLine($"{indent}{name} {{ {Format(values[0])} }}");
                    else
                    {
                        // 値が複数なら複数行で出力
                        sb.AppendLine($"{indent}{name} {{");
                        string innerIndent = new(' ', (indentLevel + 1) * 4);
                        foreach (ConfigValue val in values) sb.AppendLine($"{innerIndent}{Format(val)}");
                        sb.AppendLine($"{indent}}}");
                    }
                }
                // 値が空配列の場合
                else sb.AppendLine($"{indent}{name} {{ }}");
            }
        }
    }
}