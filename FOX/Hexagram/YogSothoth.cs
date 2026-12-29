using System.Text.Json.Serialization;
using static FOX.Hexagram.GrimoireEntry;

namespace FOX.Hexagram
{
    public static class GrimoireEntry
    {
        public sealed record Alazif(
            [property: JsonPropertyName("name")] string Name,
            [property: JsonPropertyName("fileName")] string FileName,
            [property: JsonPropertyName("invocation")] string Invocation);

        public sealed record Celaeno(
            [property: JsonPropertyName("intellisenseType")] (string KeyWord, string[] CompleteWord)[] IntellisenseType);

        public sealed record Lemegeton(
            [property: JsonPropertyName("displayName")] string DisplayName,
            [property: JsonPropertyName("versions")] IReadOnlyDictionary<string, string> Versions);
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
            public static readonly IReadOnlyDictionary<string, Lemegeton> Languages = new Dictionary<string, Lemegeton>
            {
                ["csharp"] = new("C#", new Dictionary<string, string>
                {
                    ["csharp-14"] = "C# 14 (.NET 10)",
                    ["csharp-13"] = "C# 13 (.NET 9)",
                    ["csharp-12"] = "C# 12 (.NET 8)",
                    ["csharp-11"] = "C# 11 (.NET 7)",
                    ["csharp-10"] = "C# 10 (.NET 6)",
                    ["csharp-7.3"] = "C# 7.3 (.NET Framework 4.8 / Roslyn)",
                    ["csharp-5-csc"] = "C# 5 (Windows標準 csc.exe / .NET Framework 4.x)"
                }),
                ["fsharp"] = new("F#", new Dictionary<string, string>
                {
                    ["fsharp-10"] = "F# 10 (.NET 10)",
                    ["fsharp-9"] = "F# 9 (.NET 9)",
                    ["fsharp-8"] = "F# 8 (.NET 8)"
                }),
                ["vbnet"] = new("Visual Basic (.NET)", new Dictionary<string, string>
                {
                    ["vb-16.9"] = "VB 16.9 (.NET 8 / 9 / 10)",
                    ["vb-16.0"] = "VB 16.0 (.NET Framework 4.8 / Roslyn)",
                    ["vb-11-vbc"] = "VB 11 (Windows標準 vbc.exe / .NET Framework 4.x)"
                }),
                ["vba"] = new("VBA (Visual Basic for Applications)", new Dictionary<string, string>
                {
                    ["vba-7.1"] = "VBA 7.1 (Office 2013 - 2024 / Microsoft 365)",
                    ["vba-7.0"] = "VBA 7.0 (Office 2010)"
                }),
                ["vbs"] = new("VBScript", new Dictionary<string, string>
                {
                    ["vbs-5.8-wsh"] = "VBScript 5.8 (Windows標準 cscript.exe / wscript.exe)"
                }),
                ["python"] = new("Python", new Dictionary<string, string>
                {
                    ["python-3.14"] = "Python 3.14",
                    ["python-3.13"] = "Python 3.13",
                    ["python-3.12"] = "Python 3.12",
                    ["python-3.11"] = "Python 3.11",
                    ["python-3.10"] = "Python 3.10"
                }),
                ["java"] = new("Java", new Dictionary<string, string>
                {
                    ["java-25"] = "Java 25 (LTS)",
                    ["java-21"] = "Java 21 (LTS)",
                    ["java-17"] = "Java 17 (LTS)",
                    ["java-11"] = "Java 11 (LTS)",
                    ["java-8"] = "Java 8 (LTS)"
                }),
                ["javascript"] = new("JavaScript", new Dictionary<string, string>
                {
                    ["es2025"] = "ECMAScript 2025 (ES16)",
                    ["es2024"] = "ECMAScript 2024 (ES15)",
                    ["es2023"] = "ECMAScript 2023 (ES14)",
                    ["es2022"] = "ECMAScript 2022 (ES13)",
                    ["es2015"] = "ECMAScript 2015 (ES6)",
                    ["jscript-5.8-wsh"] = "JScript 5.8 (Windows標準 cscript.exe / wscript.exe)",
                    ["jscript-net-jsc"] = "JScript .NET (Windows標準 jsc.exe)"
                }),
                ["cmd"] = new("コマンドプロンプト (Batch)", new Dictionary<string, string>
                {
                    ["cmd-win11"] = "Windows 11 (cmd.exe)",
                    ["cmd-win10"] = "Windows 10 (cmd.exe)"
                }),
                ["powershell"] = new("PowerShell", new Dictionary<string, string>
                {
                    ["pwsh-7.5"] = "PowerShell 7.5",
                    ["pwsh-7.4"] = "PowerShell 7.4 (LTS)",
                    ["powershell-5.1"] = "Windows PowerShell 5.1 (標準搭載)"
                }),
                ["bash"] = new("Bash", new Dictionary<string, string>
                {
                    ["bash-5.2"] = "GNU Bash 5.2",
                    ["bash-5.1"] = "GNU Bash 5.1",
                    ["bash-4.4"] = "GNU Bash 4.4",
                    ["bash-3.2"] = "GNU Bash 3.2 (macOS標準)"
                }),
                ["awk"] = new("AWK", new Dictionary<string, string>
                {
                    ["gawk-5.3"] = "GNU AWK (gawk) 5.3",
                    ["gawk-5.2"] = "GNU AWK (gawk) 5.2",
                    ["mawk-1.3"] = "mawk 1.3.4",
                    ["nawk"] = "nawk (BSD / One True AWK)"
                })
            };
        }
    }
}
