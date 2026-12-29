using static FOX.Hexagram.GrimoireEntry;

namespace FOX.Hexagram
{
    public sealed class GrimoireEntry
    {
        public sealed record Alazif(string Name, string FileName, string Invocation);
        public sealed record Celaeno((string KeyWord, string[] CompleteWord)[] IntellisenseType);
        public sealed record Lemegeton(string ProgramLanguageKeyName, string ProgramLanguageDiscription, (string VersionKeyName, string VersionDiscription)[] Versions);


    }

    public static class YogSothoth
    {
        public static class AlazifInfo
        {

            public static readonly Alazif Alazif = new(
                "ALAZIF",
                "GetSetting.json",
                "That is not dead which can eternal lie And with strange aeons even death may die.");

            public static readonly Alazif Celaeno = new(
                "CELAENO",
                "Intellisense.json",
                "Beware the knowledge of the Great Library, for it was not meant for mortal minds.");

            public static readonly Alazif Eibon = new(
                "EIBON",
                "Syntax.json",
                "In the archaic tongue of Hyperborea are written the rites of Tsathoggua and the gates between worlds.");

            public static readonly Alazif Pnakotic = new(
                "PNAKOTIC",
                "Format.json",
                "Forged before the dawn of mankind, preserving the elder lore of Lomar and the Great Race of Yith.");

            public static readonly Alazif Lemegeton = new(
                "LEMEGETON",
                "ProgramPattern.json",
                "Thee I invoke, the Bornless one.\r\nThee that didst create the Earth and the Heavens: Thee that didst create the Night and the Day.");
        }
        public static class CelaenoInfo
        {
            // 1. 基本データ型・特殊型
            public static readonly Celaeno DataType = new(
            [
                (" s", ["string", "short", "struct", "static"]),
                (" i", ["int", "interface", "internal"]),
                (" b", ["bool", "byte"]),
                (" d", ["double", "decimal", "DateTime", "Dictionary<"]),
                (" l", ["long", "List<"]),
                (" f", ["float"]),
                (" c", ["char", "class", "const"]),
                (" v", ["var", "void"]),
                (" o", ["object"]),
                (" r", ["record", "readonly", "ReadOnlySpan<char>"]),
                (" e", ["enum"]),
                (" T", ["Task", "Task<"])
            ]);

            // 2. アクセス修飾子・クラス修飾子
            public static readonly Celaeno Modifiers = new(
            [
                (" pu", ["public"]),
                (" pr", ["private", "protected"]),
                (" in", ["internal"]),
                (" st", ["static"]),
                (" re", ["readonly", "required"]),
                (" se", ["sealed"]),
                (" ab", ["abstract"]),
                (" vi", ["virtual"]),
                (" ov", ["override"]),
                (" as", ["async"])
            ]);

            // 3. 制御構文・例外処理
            public static readonly Celaeno ControlFlow = new(
            [
                (" if", ["if ()", "if ()\r\n{\r\n\r\n}"]),
                (" el", ["else", "else if ()"]),
                (" sw", ["switch ()", "switch"]),
                (" fo", ["for (int i = 0; i < ; i++)", "foreach (var item in )"]),
                (" wh", ["while ()"]),
                (" tr", ["try\r\n{\r\n\r\n}\r\ncatch (Exception ex)\r\n{\r\n\r\n}"]),
                (" th", ["throw new "]),
                (" re", ["return", "return;"]),
                (" br", ["break;"]),
                (" co", ["continue;"]),
                (" us", ["using", "using var "]),
                (" aw", ["await "])
            ]);

            // 4. よく使うクラス・メソッド（標準ライブラリ）
            public static readonly Celaeno CommonApi = new(
            [
                ("Console.", ["WriteLine()", "Write()", "ReadLine()"]),
                ("File.", ["ReadAllText()", "ReadLines()", "WriteAllText()", "AppendAllText()", "Exists()", "Delete()", "Copy()"]),
                ("Directory.", ["CreateDirectory()", "Exists()", "GetFiles()", "GetDirectories()"]),
                ("Path.", ["Combine()", "GetFileName()", "GetFileNameWithoutExtension()", "GetDirectoryName()", "GetExtension()"]),
                ("string.", ["IsNullOrWhiteSpace()", "IsNullOrEmpty()", "Join()", "Format()", "Empty"]),
                ("JsonSerializer.", ["Serialize()", "Deserialize<>()"]),
                ("Enum.", ["GetValues<>()", "GetNames<>()", "TryParse<>()"]),
                ("Regex.", ["Match()", "Matches()", "Replace()", "IsMatch()"]),
                ("Environment.", ["NewLine", "GetFolderPath()", "CurrentDirectory", "Exit()"])
            ]);

            // 5. ドット（.）の後ろでよく使うメソッド（LINQ・文字列・コレクション）
            public static readonly Celaeno MemberMethods = new(
            [
                (".Se", ["Select(x => )", "SelectMany(x => )"]),
                (".Wh", ["Where(x => )"]),
                (".Fi", ["FirstOrDefault()", "First()"]),
                (".An", ["Any()", "Any(x => )"]),
                (".Al", ["All(x => )"]),
                (".To", ["ToArray()", "ToList()", "ToDictionary()", "ToString()"]),
                (".Co", ["Count()", "Contains()", "CopyTo()"]),
                (".Or", ["OrderBy(x => )", "OrderByDescending(x => )"]),
                (".Sp", ["Split()", "AsSpan()"]),
                (".Tr", ["Trim()", "TrimStart()", "TrimEnd()", "TryGetValue()"]),
                (".St", ["StartsWith()", "EndsWith()"]),
                (".Su", ["Substring()"]),
                (".Re", ["Replace()", "Remove()"]),
                (".Ap", ["Append()", "AppendLine()"]),
                (".Ad", ["Add()", "AddRange()"])
            ]);

            // 6. C# 12〜15 モダン構文・属性
            public static readonly Celaeno ModernFeatures = new(
            [
                (" ex", ["extension()"]),
                (" na", ["nameof()"]),
                (" is", ["is not null", "is null", "is not "]),
                ("[De", ["[Description(\"\")]"]),
                ("[Js", ["[JsonIgnore]", "[JsonPropertyName(\"\")]"]),
                ("new", ["new()", "new StringBuilder()", "new Dictionary<,>()", "new List<>()"])
            ]);
        }
        public static class LemegetonInfo
        {
            public static readonly Lemegeton CSharp = new(
                "CSharp",
                "C#",
                [
                    ("5.0", ".NET Framework 4.7.2"),
                    ("14.0", ".NET 10"),
                    ("15.0", ".NET 11")
                ]

                );
        }

    }
}