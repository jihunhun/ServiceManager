using System.Configuration;
using System.Data;
using System.Windows;
using ServiceManager.Services;
using SingletonManager;
using FileIOHelper;
using FileIOHelper.Helpers;
using ServiceManager.Service.Interface;
using ServiceManager.Service;

namespace ServiceManager
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {

        public static string IService = "IService";
        public static string IServiceReg = "IServiceReg";
        public static string IReg = "IReg";

        private static Mutex _mutex;
        private string RegPath = @"software\secuidea";

        protected override void OnStartup(StartupEventArgs e)
        {
            const string appName = "ServiceManager";
            bool isNewInstance;

            _mutex = new Mutex(true, appName, out isNewInstance);

            if (!isNewInstance)
            {
                MessageBox.Show("이미 실행 중인 프로그램이 있습니다.", "중복 실행 방지", MessageBoxButton.OK, MessageBoxImage.Warning);
                Environment.Exit(0);
                return;
            }

            base.OnStartup(e);

            Singletons.Instance.AddKeyedSingleton<IIOHelper>(IReg, new RegistryHelper(RegPath, Microsoft.Win32.RegistryHive.LocalMachine));
            Singletons.Instance.AddKeyedSingleton<IServiceControlService>(IService, new ServiceControlService());
            Singletons.Instance.AddKeyedSingleton<IServiceRegistry>(IServiceReg, new ServiceRegistry());
        }
    }

}
