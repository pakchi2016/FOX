using System.IO;
using FOX.Hexagram;

namespace FOX.TQF
{
    class Logistics
    {
        public static void SetConfig()
        {
        }
    }

    public class Armory
    {

        private static readonly Lazy<Armory> _instance = new( () => new Armory());
        public static Armory Agent => _instance.Value;
        private readonly Grimoire _config = new();
        public Grimoire Config => _config;
    }



}
