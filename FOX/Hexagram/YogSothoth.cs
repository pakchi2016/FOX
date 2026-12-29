using System.Text.Json.Serialization;
using static FOX.Hexagram.GrimoireEntry;

namespace FOX.Hexagram
{
    public static class GrimoireEntry
    {
        public sealed record AlazifFile(
            [property: JsonPropertyName("schemaVersion")] int SchemaVersion,
            [property: JsonPropertyName("grimoires")] IReadOnlyDictionary<string, GrimoireMeta> Grimoires);

        public sealed record GrimoireMeta(
            [property: JsonPropertyName("fileName")] string FileName,
            [property: JsonPropertyName("invocation")] string Invocation);

        public sealed record IntellisenseFile(
            [property: JsonPropertyName("schemaVersion")] int SchemaVersion,
            [property: JsonPropertyName("intellisense")]
            IReadOnlyDictionary<string, IReadOnlyDictionary<string, IReadOnlyDictionary<string, string[]>>> Intellisense);

        public sealed record ProgramPatternFile(
            [property: JsonPropertyName("schemaVersion")] int SchemaVersion,
            [property: JsonPropertyName("languages")] IReadOnlyDictionary<string, LanguageEntry> Languages);

        public sealed record LanguageEntry(
            [property: JsonPropertyName("displayName")] string DisplayName,
            [property: JsonPropertyName("defaultVersion")] string DefaultVersion,
            [property: JsonPropertyName("versions")] IReadOnlyDictionary<string, VersionEntry> Versions);

        public sealed record VersionEntry(
            [property: JsonPropertyName("displayName")] string DisplayName);
    }

    public static class YogSothoth
    {
        public const int CurrentSchemaVersion = 1;

        public static class GrimoireKeys
        {
            public const string Alazif = "alazif";
            public const string Celaeno = "celaeno";
            public const string Eibon = "eibon";
            public const string Pnakotic = "pnakotic";
            public const string Lemegeton = "lemegeton";
        }

        public static class AlazifInfo
        {
            public static readonly GrimoireMeta Alazif = new(
                "GetSetting.json",
                "That is not dead which can eternal lie And with strange aeons even death may die.");

            public static readonly GrimoireMeta Celaeno = new(
                "Intellisense.json",
                "Beware the knowledge of the Great Library, for it was not meant for mortal minds.");

            public static readonly GrimoireMeta Eibon = new(
                "Syntax.json",
                "In the archaic tongue of Hyperborea are written the rites of Tsathoggua and the gates between worlds.");

            public static readonly GrimoireMeta Pnakotic = new(
                "Format.json",
                "Forged before the dawn of mankind, preserving the elder lore of Lomar and the Great Race of Yith.");

            public static readonly GrimoireMeta Lemegeton = new(
                "ProgramPattern.json",
                "Thee I invoke, the Bornless one.\nThee that didst create the Earth and the Heavens: Thee that didst create the Night and the Day.");

            public static readonly AlazifFile Template = new(
                CurrentSchemaVersion,
                new Dictionary<string, GrimoireMeta>
                {
                    [GrimoireKeys.Alazif] = Alazif,
                    [GrimoireKeys.Celaeno] = Celaeno,
                    [GrimoireKeys.Eibon] = Eibon,
                    [GrimoireKeys.Pnakotic] = Pnakotic,
                    [GrimoireKeys.Lemegeton] = Lemegeton
                });
        }

        public static class CelaenoInfo
        {
            // 1. 基本データ型・特殊型
            public static readonly IReadOnlyDictionary<string, string[]> DataType = new Dictionary<string, string[]>
            {
                [" s"] = ["string", "short", "struct", "static"],
                [" i"] = ["int", "interface", "internal"],
                [" b"] = ["bool", "byte"],
                [" d"] = ["double", "decimal", "DateTime", "Dictionary<"],
                [" l"] = ["long", "List<"],
                [" f"] = ["float"],
                [" c"] = ["char", "class", "const"],
                [" v"] = ["var", "void"],
                [" o"] = ["object"],
                [" r"] = ["record", "readonly", "ReadOnlySpan<char>"],
                [" e"] = ["enum"],
                [" T"] = ["Task", "Task<"]
            };

            // 2. アクセス修飾子・クラス修飾子
            public static readonly IReadOnlyDictionary<string, string[]> Modifiers = new Dictionary<string, string[]>
            {
                [" pu"] = ["public"],
                [" pr"] = ["private", "protected"],
                [" in"] = ["internal"],
                [" st"] = ["static"],
                [" re"] = ["readonly", "required"],
                [" se"] = ["sealed"],
                [" ab"] = ["abstract"],
                [" vi"] = ["virtual"],
                [" ov"] = ["override"],
                [" as"] = ["async"]
            };

            // 3. 制御構文・例外処理
            public static readonly IReadOnlyDictionary<string, string[]> ControlFlow = new Dictionary<string, string[]>
            {
                [" if"] = ["if ()", "if ()\n{\n\n}"],
                [" el"] = ["else", "else if ()"],
                [" sw"] = ["switch ()", "switch"],
                [" fo"] = ["for (int i = 0; i < ; i++)", "foreach (var item in )"],
                [" wh"] = ["while ()"],
                [" tr"] = ["try\n{\n\n}\ncatch (Exception ex)\n{\n\n}"],
                [" th"] = ["throw new "],
                [" re"] = ["return", "return;"],
                [" br"] = ["break;"],
                [" co"] = ["continue;"],
                [" us"] = ["using", "using var "],
                [" aw"] = ["await "]
            };

            // 4. よく使うクラス・メソッド（標準ライブラリ）
            public static readonly IReadOnlyDictionary<string, string[]> CommonApi = new Dictionary<string, string[]>
            {
                ["Console."] = ["WriteLine()", "Write()", "ReadLine()"],
                ["File."] = ["ReadAllText()", "ReadLines()", "WriteAllText()", "AppendAllText()", "Exists()", "Delete()", "Copy()"],
                ["Directory."] = ["CreateDirectory()", "Exists()", "GetFiles()", "GetDirectories()"],
                ["Path."] = ["Combine()", "GetFileName()", "GetFileNameWithoutExtension()", "GetDirectoryName()", "GetExtension()"],
                ["string."] = ["IsNullOrWhiteSpace()", "IsNullOrEmpty()", "Join()", "Format()", "Empty"],
                ["JsonSerializer."] = ["Serialize()", "Deserialize<>()"],
                ["Enum."] = ["GetValues<>()", "GetNames<>()", "TryParse<>()"],
                ["Regex."] = ["Match()", "Matches()", "Replace()", "IsMatch()"],
                ["Environment."] = ["NewLine", "GetFolderPath()", "CurrentDirectory", "Exit()"]
            };

            // 5. ドット（.）の後ろでよく使うメソッド（LINQ・文字列・コレクション）
            public static readonly IReadOnlyDictionary<string, string[]> MemberMethods = new Dictionary<string, string[]>
            {
                [".Se"] = ["Select(x => )", "SelectMany(x => )"],
                [".Wh"] = ["Where(x => )"],
                [".Fi"] = ["FirstOrDefault()", "First()"],
                [".An"] = ["Any()", "Any(x => )"],
                [".Al"] = ["All(x => )"],
                [".To"] = ["ToArray()", "ToList()", "ToDictionary()", "ToString()"],
                [".Co"] = ["Count()", "Contains()", "CopyTo()"],
                [".Or"] = ["OrderBy(x => )", "OrderByDescending(x => )"],
                [".Sp"] = ["Split()", "AsSpan()"],
                [".Tr"] = ["Trim()", "TrimStart()", "TrimEnd()", "TryGetValue()"],
                [".St"] = ["StartsWith()", "EndsWith()"],
                [".Su"] = ["Substring()"],
                [".Re"] = ["Replace()", "Remove()"],
                [".Ap"] = ["Append()", "AppendLine()"],
                [".Ad"] = ["Add()", "AddRange()"]
            };

            // 6. C# 12〜15 モダン構文・属性
            public static readonly IReadOnlyDictionary<string, string[]> ModernFeatures = new Dictionary<string, string[]>
            {
                [" ex"] = ["extension()"],
                [" na"] = ["nameof()"],
                [" is"] = ["is not null", "is null", "is not "],
                ["[De"] = ["[Description(\"\")]"],
                ["[Js"] = ["[JsonIgnore]", "[JsonPropertyName(\"\")]"],
                ["new"] = ["new()", "new StringBuilder()", "new Dictionary<,>()", "new List<>()"]
            };

            public static readonly IntellisenseFile Template = new(
                CurrentSchemaVersion,
                new Dictionary<string, IReadOnlyDictionary<string, IReadOnlyDictionary<string, string[]>>>
                {
                    ["csharp"] = new Dictionary<string, IReadOnlyDictionary<string, string[]>>
                    {
                        ["dataType"] = DataType,
                        ["modifiers"] = Modifiers,
                        ["controlFlow"] = ControlFlow,
                        ["commonApi"] = CommonApi,
                        ["memberMethods"] = MemberMethods,
                        ["modernFeatures"] = ModernFeatures
                    }
                });
        }

        public static class LemegetonInfo
        {
            public static readonly IReadOnlyDictionary<string, LanguageEntry> Languages = new Dictionary<string, LanguageEntry>
            {
                ["csharp"] = new("C#", "csharp-14", new Dictionary<string, VersionEntry>
                {
                    ["csharp-14"] = new("C# 14 (.NET 10)"),
                    ["csharp-13"] = new("C# 13 (.NET 9)"),
                    ["csharp-12"] = new("C# 12 (.NET 8)"),
                    ["csharp-11"] = new("C# 11 (.NET 7)"),
                    ["csharp-10"] = new("C# 10 (.NET 6)"),
                    ["csharp-7.3"] = new("C# 7.3 (.NET Framework 4.8 / Roslyn)"),
                    ["csharp-5-csc"] = new("C# 5 (Windows標準 csc.exe / .NET Framework 4.x)")
                }),
                ["fsharp"] = new("F#", "fsharp-10", new Dictionary<string, VersionEntry>
                {
                    ["fsharp-10"] = new("F# 10 (.NET 10)"),
                    ["fsharp-9"] = new("F# 9 (.NET 9)"),
                    ["fsharp-8"] = new("F# 8 (.NET 8)")
                }),
                ["vbnet"] = new("Visual Basic (.NET)", "vb-16.9", new Dictionary<string, VersionEntry>
                {
                    ["vb-16.9"] = new("VB 16.9 (.NET 8 / 9 / 10)"),
                    ["vb-16.0"] = new("VB 16.0 (.NET Framework 4.8 / Roslyn)"),
                    ["vb-11-vbc"] = new("VB 11 (Windows標準 vbc.exe / .NET Framework 4.x)")
                }),
                ["vba"] = new("VBA (Visual Basic for Applications)", "vba-7.1", new Dictionary<string, VersionEntry>
                {
                    ["vba-7.1"] = new("VBA 7.1 (Office 2013 - 2024 / Microsoft 365)"),
                    ["vba-7.0"] = new("VBA 7.0 (Office 2010)")
                }),
                ["vbs"] = new("VBScript", "vbs-5.8-wsh", new Dictionary<string, VersionEntry>
                {
                    ["vbs-5.8-wsh"] = new("VBScript 5.8 (Windows標準 cscript.exe / wscript.exe)")
                }),
                ["python"] = new("Python", "python-3.14", new Dictionary<string, VersionEntry>
                {
                    ["python-3.14"] = new("Python 3.14"),
                    ["python-3.13"] = new("Python 3.13"),
                    ["python-3.12"] = new("Python 3.12"),
                    ["python-3.11"] = new("Python 3.11"),
                    ["python-3.10"] = new("Python 3.10")
                }),
                ["java"] = new("Java", "java-25", new Dictionary<string, VersionEntry>
                {
                    ["java-25"] = new("Java 25 (LTS)"),
                    ["java-21"] = new("Java 21 (LTS)"),
                    ["java-17"] = new("Java 17 (LTS)"),
                    ["java-11"] = new("Java 11 (LTS)"),
                    ["java-8"] = new("Java 8 (LTS)")
                }),
                ["javascript"] = new("JavaScript", "es2025", new Dictionary<string, VersionEntry>
                {
                    ["es2025"] = new("ECMAScript 2025 (ES16)"),
                    ["es2024"] = new("ECMAScript 2024 (ES15)"),
                    ["es2023"] = new("ECMAScript 2023 (ES14)"),
                    ["es2022"] = new("ECMAScript 2022 (ES13)"),
                    ["es2015"] = new("ECMAScript 2015 (ES6)"),
                    ["jscript-5.8-wsh"] = new("JScript 5.8 (Windows標準 cscript.exe / wscript.exe)"),
                    ["jscript-net-jsc"] = new("JScript .NET (Windows標準 jsc.exe)")
                }),
                ["cmd"] = new("コマンドプロンプト (Batch)", "cmd-win11", new Dictionary<string, VersionEntry>
                {
                    ["cmd-win11"] = new("Windows 11 (cmd.exe)"),
                    ["cmd-win10"] = new("Windows 10 (cmd.exe)")
                }),
                ["powershell"] = new("PowerShell", "pwsh-7.5", new Dictionary<string, VersionEntry>
                {
                    ["pwsh-7.5"] = new("PowerShell 7.5"),
                    ["pwsh-7.4"] = new("PowerShell 7.4 (LTS)"),
                    ["powershell-5.1"] = new("Windows PowerShell 5.1 (標準搭載)")
                }),
                ["bash"] = new("Bash", "bash-5.2", new Dictionary<string, VersionEntry>
                {
                    ["bash-5.2"] = new("GNU Bash 5.2"),
                    ["bash-5.1"] = new("GNU Bash 5.1"),
                    ["bash-4.4"] = new("GNU Bash 4.4"),
                    ["bash-3.2"] = new("GNU Bash 3.2 (macOS標準)")
                }),
                ["awk"] = new("AWK", "gawk-5.3", new Dictionary<string, VersionEntry>
                {
                    ["gawk-5.3"] = new("GNU AWK (gawk) 5.3"),
                    ["gawk-5.2"] = new("GNU AWK (gawk) 5.2"),
                    ["mawk-1.3"] = new("mawk 1.3.4"),
                    ["nawk"] = new("nawk (BSD / One True AWK)")
                })
            };

            public static readonly ProgramPatternFile Template = new(CurrentSchemaVersion, Languages);
        }
    }
}
