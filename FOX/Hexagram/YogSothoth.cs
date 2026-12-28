namespace FOX.Hexagram
{
    public sealed record GrimoireEntry(string Name, string FileName, string Invocation);

    public static class YogSothoth
    {
        public static readonly GrimoireEntry Alazif = new(
            "ALAZIF",
            "GetSetting.json",
            "That is not dead which can eternal lie And with strange aeons even death may die.");

        public static readonly GrimoireEntry Celaeno = new(
            "CELAENO",
            "Intellisense.json",
            "Beware the knowledge of the Great Library, for it was not meant for mortal minds.");

        public static readonly GrimoireEntry Eibon = new(
            "EIBON",
            "Syntax.json",
            "In the archaic tongue of Hyperborea are written the rites of Tsathoggua and the gates between worlds.");

        public static readonly GrimoireEntry Pnakotic = new(
            "PNAKOTIC",
            "Format.json",
            "Forged before the dawn of mankind, preserving the elder lore of Lomar and the Great Race of Yith.");

        public static readonly GrimoireEntry Lemegeton = new(
            "LEMEGETON",
            "ProgramPattern.json",
            "Thee I invoke, the Bornless one.\r\nThee that didst create the Earth and the Heavens: Thee that didst create the Night and the Day.");

        public static readonly GrimoireEntry[] All = [Alazif, Celaeno, Eibon, Pnakotic, Lemegeton];
    }
}