using FOX.Consul;
using System;
using System.Collections.Generic;
using System.Text;

namespace FOX.TQF
{
    class Section3
    {
        public static void Engage(string[] args)
        {
            Logistics.SetConfig();
            var mainWindow = new FOX.Consul.MainWindow();
            mainWindow.Show();
        }

        public static void Disengage()
        {

        }

    }
}
