using ServiceManager.Models.Service;
using ServiceManager.Services.Interface;
using ServiceManager.ViewModels.Base;
using System;
using System.ServiceProcess;
using System.Threading.Tasks;

namespace ServiceManager.Services
{
    public class ServiceControlService : ViewModelBase, IServiceControlService
    {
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

        public ServiceControlService()
        {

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
            try
            {
                using (var service = new ServiceController(serviceName))
                {
                    await RefreshServiceStatusAsync(serviceName);

                    if (service.Status == ServiceControllerStatus.Running)
                    {
                        return (true, "Service is already running");
                    }

                    if (service.Status == ServiceControllerStatus.StartPending)
                    {
                        return (true, "Service is starting");
                    }

                    service.Start();
                    await RefreshServiceStatusAsync(serviceName);
                    await WaitForStatusAsync(service, ServiceControllerStatus.Running);
                    await RefreshServiceStatusAsync(serviceName);
                }

                return (true, "Service started successfully");
            }
            catch (InvalidOperationException)
            {
                StatusMessage = "Service not found";
                return (false, "Service not found");
            }
            catch (Exception e)
            {
                await RefreshServiceStatusAsync(serviceName);
                return (false, $"Failed to start service: {e.Message}");
            }
        }

        public async Task<(bool success, string message)> StopServiceAsync()
        {
            return await StopServiceAsync(ServiceName);
        }

        public async Task<(bool success, string message)> StopServiceAsync(string serviceName)
        {
            try
            {
                using (var service = new ServiceController(serviceName))
                {
                    await RefreshServiceStatusAsync(serviceName);

                    if (service.Status == ServiceControllerStatus.Stopped)
                    {
                        return (true, "Service is already stopped");
                    }

                    if (service.Status == ServiceControllerStatus.StopPending)
                    {
                        return (true, "Service is stopping");
                    }

                    service.Stop();
                    await RefreshServiceStatusAsync(serviceName);
                    await WaitForStatusAsync(service, ServiceControllerStatus.Stopped);
                    await RefreshServiceStatusAsync(serviceName);
                }

                return (true, "Service stopped successfully");
            }
            catch (InvalidOperationException)
            {
                StatusMessage = "Service not found";
                return (false, "Service not found");
            }
            catch (Exception e)
            {
                await RefreshServiceStatusAsync(serviceName);
                return (false, $"Failed to stop service: {e.Message}");
            }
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
                StatusMessage = $"Error: {e.Message}";
                return null;
            }
        }

        private async Task WaitForStatusAsync(ServiceController service, ServiceControllerStatus desiredStatus)
        {
            await Task.Run(() =>
            {
                service.WaitForStatus(desiredStatus, _timeout);
            });
        }

    }
}