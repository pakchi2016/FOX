using System.IO;
using System.Reflection;
using System.Text.Json.Nodes;

namespace FOX.Hexagram
{
    public class Miskatonic
    {
        public Grimoire grimoire { get; set; } = new();
        public const string ResourcePrefix = "FOX.Library.";
        public const string extension = ".json";
        public Miskatonic(string foxPath)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(foxPath);
            Directory.CreateDirectory(foxPath);
            grimoire.Load(foxPath);
        }
        public class Grimoire
        {
            public Dictionary<string, JsonObject> EmbeddedDictionary { get; } = new(StringComparer.OrdinalIgnoreCase);
            public Dictionary<string, JsonObject> DeployedDictionary { get; } = new(StringComparer.OrdinalIgnoreCase);
            public void Load(string foxPath)
            {
                EmbeddedDictionary.Clear();
                DeployedDictionary.Clear();
                Assembly assembly = Assembly.GetExecutingAssembly();
                string[] EmbeddedTomes = assembly.GetManifestResourceNames()
                    .Where(name => name.StartsWith(ResourcePrefix, StringComparison.Ordinal) && name.EndsWith(extension, StringComparison.OrdinalIgnoreCase))
                    .ToArray();
                foreach(string tome in EmbeddedTomes)
                {
                    string tomeName = tome[ResourcePrefix.Length..];
                    string DeployedTomeFullName = Path.Combine(foxPath, tomeName);
                    using Stream EmbeddedStream = assembly.GetManifestResourceStream(tome) ?? throw new FileNotFoundException($"埋め込みリソースが見つかりません {tome}");
                    EmbeddedDictionary[tomeName] = Lovecraft.Wormius.Museum(EmbeddedStream, tome);
                    if(File.Exists(DeployedTomeFullName)) DeployedDictionary[tomeName] = Lovecraft.Wormius.Museum(DeployedTomeFullName);
                }
            }
        }
    }
}
