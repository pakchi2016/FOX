using System.Collections.Concurrent;
using System.ComponentModel;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace FOX.Consul
{
    public enum Pattern { [Description("C#")] CSharp, [Description("PowerShell")] PowerShell, [Description("CommandPrompt")] CMD, [Description("VisualBasic for Application(Excel VBA)")] VBA, [Description("Tactical Quarter Command")] TQC };
    public enum CSharp { [Description(".NET Framework 4.7.2(C# 5.0)")] v5, [Description(".NET 10")] v14, [Description(".NET 11")] v15 }
    public enum PS { [Description("5.1")] v5_1, [Description("7.1")] v7_1 }
    public enum NoVersion { [Description("Default")] Default }
    public enum TQC { [Description("Version 1.0")] v1 }
    public static class EnumExtensions
    {
        private static readonly ConcurrentDictionary<Enum, string> _cache = new();
        // すべての Enum 型に対して拡張プロパティを定義
        extension(Enum value)
        {
            public string Description => _cache.GetOrAdd(value, static v =>
            {
                var fieldInfo = v.GetType().GetField(v.ToString());
                var attr = fieldInfo?.GetCustomAttribute<DescriptionAttribute>();
                return attr?.Description ?? v.ToString();
            });
        }
    }


    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        public readonly record struct ComboItem(string DisplayName, object Tag);
        private readonly Dictionary<Pattern, List<ComboItem>> Version = new()
        {
            [Pattern.CSharp] = new() { new(".NET Framework 4.7.2(C# 5.0)", "5"), new(".NET 10.0", "14"), new(".NET 11.0", "15") },
            [Pattern.PowerShell] = new() { new("5.1", PS.v5_1), new("7.1", PS.v7_1) },
            [Pattern.CMD] = new() { new("Default", 0)},
            [Pattern.VBA] = new() { new("Default", 0)},
            [Pattern.TQC] = new() { new("v 1.0", TQC.v1)}
        };

        public MainWindow()
        {
            InitializeComponent();
            LanguagePattern.ItemsSource = SetLanguageList();
            LanguageVersion.ItemsSource = Version[Pattern.CSharp];
        }

        private List<ComboItem> SetLanguageList()
        {
            return Enum.GetValues<Pattern>().Select(p => new ComboItem( p.Description, p)).ToList();
        }
        // LanguagePatternが変わった時
        private void LanguagePattern_Change(object sender, SelectionChangedEventArgs e)
        {
            if(LanguagePattern.SelectedValue is Pattern Tag)
            {
                LanguageVersion.ItemsSource = Version[Tag];
                LanguageVersion.SelectedIndex = 0;
            }
        }




    }
}