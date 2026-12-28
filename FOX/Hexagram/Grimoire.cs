using System.IO;
using System.Reflection;

namespace FOX.Hexagram
{
    public readonly record struct Index(string Tome, ConfigNode Arcana);
    public readonly record struct ConfigValue(string Value, bool IsQuoted = false);
    public sealed class ConfigNode : Dictionary<string, ConfigNode>
    {
        public ConfigValue[] Values { get; set; } = [];
    }
    
    public class Grimoire
    {
        public static class PATH_LIST
        {
            public static string HOME_PATH, DEFAULT_PATH, INI_PATH, FOX_PATH;
            static PATH_LIST()
            {
                HOME_PATH = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
                DEFAULT_PATH = Path.Combine(HOME_PATH, "FOX");
                INI_PATH = Path.Combine(DEFAULT_PATH, "path.ini");
                FOX_PATH = DEFAULT_PATH;
            }
        }

        public Grimoire()
        {
            Initialize();
            DeploymentSettings();
        }
        // 初期化メソッド
        public void Initialize()
        {
            Directory.CreateDirectory(PATH_LIST.DEFAULT_PATH);
            if (File.Exists(PATH_LIST.INI_PATH))
            {
                string savedPath = File.ReadAllText(PATH_LIST.INI_PATH).Trim();
                if (!string.IsNullOrEmpty(savedPath)) PATH_LIST.FOX_PATH = savedPath;
            }
            Directory.CreateDirectory(PATH_LIST.FOX_PATH);
        }
        public Dictionary<string, ConfigNode> Tome = new();

        // 不足するファイルをデプロイするメソッド
        private void DeploymentSettings(string NewFOXPATH = "")
        {
            var assembly = Assembly.GetExecutingAssembly();
            string[] assemblyFiles = assembly.GetManifestResourceNames().Where(a => a.StartsWith("FOX.Library.") && a.EndsWith(".ini")).ToArray();
            string[] preFiles = Directory.GetFiles(PATH_LIST.FOX_PATH).Where(p => p.EndsWith(".ini")).ToArray();
            List<Index> index = new();
            foreach (string NewFile in assemblyFiles.Where(s => !preFiles.Any(t => t.EndsWith(s[12..]))))
            {
                using Stream stream = assembly.GetManifestResourceStream(NewFile) ?? throw new FileNotFoundException($"埋め込みリソースが見つかりません: {NewFile}");
                using StreamReader reader = new StreamReader(stream);
                index.Add(new Index(NewFile[12..], Lovecraft.Decipher(reader)));

            }
            
            foreach (string ExistsFile in assemblyFiles.Where(s => preFiles.Any(t => t.EndsWith(s[12..]))))
            {
                string preFile = preFiles.FirstOrDefault(s => s.EndsWith(ExistsFile[12..])) ?? throw new FileNotFoundException($"展開済みファイルが見つかりません: {ExistsFile[12..]}");
                using StreamReader preFileReader = new StreamReader(preFile);
                var preFileParam = Lovecraft.Decipher(preFileReader);

                using Stream stream = assembly.GetManifestResourceStream(ExistsFile) ?? throw new FileNotFoundException($"埋め込みリソースが見つかりません: {ExistsFile}");
                using StreamReader assemblyReader = new StreamReader(stream);
                var ExistsFileParam = Lovecraft.Decipher(assemblyReader);

                var MergeParam = Lovecraft.MergeConfig(ExistsFileParam, preFileParam);
                index.Add(new Index(ExistsFile[12..], MergeParam));
            }

            if (!string.IsNullOrWhiteSpace(NewFOXPATH))
            {
                string target = NewFOXPATH.Trim();
                Directory.CreateDirectory(target);
                PATH_LIST.FOX_PATH = target;
                File.WriteAllText(PATH_LIST.INI_PATH, target);
            }
            foreach (Index tome in index)
            {
                Tomes[tome.Tome] = tome.Arcana;
                Lovecraft.Save(Path.Combine(PATH_LIST.FOX_PATH, tome.Tome), tome.Arcana);
            }
        }
    }
}
