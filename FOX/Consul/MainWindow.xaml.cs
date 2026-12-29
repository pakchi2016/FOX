using FOX.TQF;
using System.Collections.Concurrent;
using System.ComponentModel;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;

namespace FOX.Consul
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        public readonly record struct ComboItem(string DisplayName, object Tag);

        public MainWindow()
        {
            InitializeComponent();
            //LanguagePattern.ItemsSource = SetLanguageList();
            //LanguageVersion.ItemsSource = Version[Pattern.CSharp];
        }

        /*
        private List<ComboItem> SetLanguageList()
        {
            return Enum.GetValues<Pattern>().Select(p => new ComboItem( p.Description, p)).ToList();
        }
        */
        // LanguagePatternが変わった時
        private void LanguagePattern_Change(object sender, SelectionChangedEventArgs e)
        {
        }



    }
}