namespace FOX.TQF
{
    class Section3
    {
        public static void Engage(string[] args)
        {
            Logistics.SetConfig();
            Armory.Agent.Initialize();
            var mainWindow = new Consul.MainWindow();
            mainWindow.Show();
        }

        public static void Disengage()
        {

        }

    }
}
