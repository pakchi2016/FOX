using System;
using System.Text;
using System.Windows;
using System.Windows.Threading;

namespace FOX
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // .NET（Core以降）で Shift-JIS を扱うための登録
            // ※ .NET Framework 4.8 ならこの1行は不要
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

            // UIスレッドの未処理例外を受け止める入口
            DispatcherUnhandledException += OnDispatcherUnhandledException;

            // 将来ここに TQF / CentralCommand の初期化や e.Args の受け渡しを接続する
            TQF.CentralCommand.Engage(e.Args);

            var mainWindow = new MainWindow();
            mainWindow.Show();
        }

        protected override void OnExit(ExitEventArgs e)
        {
            // 将来ここに排他ロック解放やバックアップログの確定処理を接続する
            TQF.CentralCommand.Disengage();
            base.OnExit(e);
        }

        private void OnDispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
        {
            // 将来はログ出力や非常退避処理へ差し替える
            MessageBox.Show(
                "予期しないエラーが発生しました。\n\n" + e.Exception.Message,
                "FOX",
                MessageBoxButton.OK,
                MessageBoxImage.Error);

            // 状態が壊れたまま続行するのを避けるため、通常は未処理のまま終了させる判断もアリ
            e.Handled = false;
        }
    }
}
