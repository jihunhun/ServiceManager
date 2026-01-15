using System.Threading;
using System.Windows;
using FileIOHelper.Helpers;
using FileIOHelper;

using ServiceManager.Services;
using ServiceManager.ViewModels;

using SingletonManager;

namespace ServiceManager
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public static string _iService = "IService";
        public static string _iServiceReg = "IServiceReg";
        public static string _iReg = "IReg";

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

            // 서비스 등록
            Singletons.Instance.AddKeyedSingleton<IIOHelper>(_iReg, new RegistryHelper(_regPath, Microsoft.Win32.RegistryHive.LocalMachine));

            var serviceControlService = new ServiceControlService();
            var serviceRegistry = new ServiceRegistry();
            var dialogService = new DialogService();

            // ViewModel 생성 (생성자 주입)
            var viewModel = new MainWindowViewModel(
                serviceControlService,
                serviceRegistry,
                dialogService);

            // View 생성 및 표시
            var mainWindow = new MainWindow(viewModel);
            mainWindow.Show();
        }
    }

}
