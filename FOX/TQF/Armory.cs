using System.IO;

namespace FOX.TQF
{
    public class Armory
    {
        private static readonly Lazy<Armory> _instance = new( () => new Armory());
        public static Armory Agent => _instance.Value;
        private static string MOTHER_BASE = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        public string DEFAULT_PATH { get; } = Path.Combine(MOTHER_BASE, "FOX");
        public string FOX_PATH { get; set; } = Path.Combine(MOTHER_BASE, "FOX");
        public Hexagram.Miskatonic.Grimoire? Grimoire { get; private set; }

        public void Initialize()
        {
            var university = new Hexagram.Miskatonic(FOX_PATH);
            Grimoire = university.grimoire;
        }
    }
}
