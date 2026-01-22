using FileIOHelper;
using ServiceManager.Services.Interface;
using ServiceManager.ViewModels.Base;

using System.Diagnostics;
using System.ServiceProcess;

namespace ServiceManager.Services
{
    public class ServiceControlService : ViewModelBase, IServiceControlService
    {
        private readonly IIOHelper _logManager;

        private string ServiceName = string.Empty;
        private readonly TimeSpan _timeout = TimeSpan.FromSeconds(30);

        private ServiceControllerStatus _status = ServiceControllerStatus.Stopped;
        public ServiceControllerStatus Status
        {
            get => _status;
            private set => SetProperty(ref _status, value);
        }

        private string _statusMessage = string.Empty;
        public string StatusMessage
        {
            get => _statusMessage;
            set => SetProperty(ref _statusMessage, value);
        }

        public ServiceControlService(IIOHelper logHelper)
        {
            _logManager = logHelper;
        }
        public ServiceControlService(string serviceName)
        {
            ServiceName = serviceName;
        }

        public async Task<(bool success, string message)> StartServiceAsync()
        {
            return await StartServiceAsync(ServiceName);
        }

        public async Task<(bool success, string message)> StartServiceAsync(string serviceName)
        {
            return await Task.Run(async () =>
            {
                try
                {
                    using (var service = new ServiceController(serviceName))
                    {
                        service.Refresh();

                        if (service.Status == ServiceControllerStatus.Running)
                            return (true, "Service is already running");

                        if (service.Status == ServiceControllerStatus.StartPending)
                            return (true, "Service is starting");

                        service.Start();  // 이제 백그라운드 스레드에서 실행
                    }

                    await WaitForStatusWithPollingAsync(serviceName, ServiceControllerStatus.Running);

                    return (true, "Service started successfully");
                }
                catch (InvalidOperationException e)
                {
                    _logManager.WriteValue("", "", $"[{DateTime.Now}] [StartServiceAsync] : {e.Message}");
                    return (false, "Service not found");
                }
                catch (Exception e)
                {
                    _logManager.WriteValue("", "", $"[{DateTime.Now}] [StartServiceAsync] : {e.Message}");
                    return (false, $"Failed to start service: {e.Message}");
                }
            });
        }

        public async Task<(bool success, string message)> StopServiceAsync()
        {
            return await StopServiceAsync(ServiceName);
        }

        public async Task<(bool success, string message)> StopServiceAsync(string serviceName)
        {
            return await Task.Run(async () =>
            {
                try
                {
                    using (var service = new ServiceController(serviceName))
                    {
                        service.Refresh();

                        if (service.Status == ServiceControllerStatus.Stopped)
                            return (true, "Service is already stopped");

                        if (service.Status == ServiceControllerStatus.StopPending)
                            return (true, "Service is stopping");

                        service.Stop();  // 이제 백그라운드 스레드에서 실행
                    }

                    // 폴링은 UI 스레드로 돌아와서 실행 (상태 업데이트 필요)
                    await WaitForStatusWithPollingAsync(serviceName, ServiceControllerStatus.Stopped);

                    return (true, "Service stopped successfully");
                }
                catch (InvalidOperationException e)
                {
                    _logManager.WriteValue("", "", $"[{DateTime.Now}] [StopServiceAsync] : {e.Message}");
                    return (false, "Service not found");
                }
                catch (Exception e)
                {
                    _logManager.WriteValue("", "", $"[{DateTime.Now}] [StopServiceAsync] : {e.Message}");
                    return (false, $"Failed to stop service: {e.Message}");
                }
            });
        }
        /// <summary>
        /// 서비스 상태를 갱신
        /// </summary>
        /// <returns></returns>
        public async Task<ServiceControllerStatus?> RefreshServiceStatusAsync()
        {
            return await RefreshServiceStatusAsync(ServiceName);
        }
        public async Task<ServiceControllerStatus?> RefreshServiceStatusAsync(string ServiceName)
        {
            using (var service = new ServiceController(ServiceName))
            {
                await Task.Run(() => service.Refresh());
                Status = service.Status;
                StatusMessage = Status.ToString();

                return service.Status;
            }
        }

        /// <summary>
        /// 서비스 상태를 확인
        /// </summary>
        /// <returns></returns>
        public async Task<ServiceControllerStatus?> GetServiceStatusAsync()
        {
            return await GetServiceStatusAsync(ServiceName);
        }
        public async Task<ServiceControllerStatus?> GetServiceStatusAsync(string ServiceName)
        {
            try
            {
                return await RefreshServiceStatusAsync(ServiceName);
            }
            catch (Exception e)
            {
                _logManager.WriteValue("", "", $"[{DateTime.Now}] [GetServiceStatusAsync] : {e.Message}");
                StatusMessage = $"Error: {e.Message}";
                return null;
            }
        }

        // 블로킹 방식
        private async Task WaitForStatusAsync(ServiceController service, ServiceControllerStatus desiredStatus)
        {
            await Task.Run(() =>
            {
                service.WaitForStatus(desiredStatus, _timeout);
            });
        }

        // 폴링 방식
        private async Task<bool> WaitForStatusWithPollingAsync(string serviceName, ServiceControllerStatus desiredStatus, int pollingIntervalMs = 200, int timeoutMs = 30000)
        {
            var stopwatch = Stopwatch.StartNew();

            while (stopwatch.ElapsedMilliseconds < timeoutMs)
            {
                var currentStatus = await RefreshServiceStatusAsync(serviceName);

                if (currentStatus == desiredStatus)
                    return true;

                await Task.Delay(pollingIntervalMs); // UI 쓰레드 해제 + 상태 업데이트 기회 제공
            }

            return false; // 타임아웃
        }

    }
}