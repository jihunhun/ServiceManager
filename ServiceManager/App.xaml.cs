using System.Threading;
using System.Windows;
using FileIOHelper.Helpers;
using FileIOHelper;
using ServiceManager.Services;
using ServiceManager.ViewModels;
using SingletonManager;
using System.IO;

namespace ServiceManager
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private static Mutex? _mutex;
        private readonly string _regPath = @"software\secuidea";

        protected override void OnStartup(StartupEventArgs e)
        {
            const string appName = "ServiceManager";

            _mutex = new Mutex(true, appName, out bool isNewInstance);

            if (!isNewInstance)
            {
                MessageBox.Show(
                    "이미 실행 중인 프로그램이 있습니다.",
                    "중복 실행 방지",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                Environment.Exit(0);
                return;
            }

            base.OnStartup(e);

            // 로그 파일 경로
            string basePath = AppDomain.CurrentDomain.BaseDirectory;
            string month = DateTime.Now.ToString("yyyy-MM");
            string day = DateTime.Now.ToString("yyyy-MM-dd");
            string logPath = Path.Combine(basePath, "Log", month, day + ".log");

            // 서비스 등록
            var logManager = new LogFileHelper(logPath);
            var regManager = new RegistryHelper(_regPath, Microsoft.Win32.RegistryHive.LocalMachine);
            var serviceControlService = new ServiceControlService(logManager);
            var serviceRegistry = new ServiceRegistry(regManager, logManager);
            var dialogService = new DialogService();

            // ViewModel 생성 (생성자 주입)
            var viewModel = new MainWindowViewModel(
                serviceControlService,
                serviceRegistry,
                dialogService,
                logManager);

            // View 생성 및 표시
            var mainWindow = new MainWindow(viewModel);
            mainWindow.Show();
        }
    }

}
