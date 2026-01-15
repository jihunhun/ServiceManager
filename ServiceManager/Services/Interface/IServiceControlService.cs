using System.ServiceProcess;
using System.Threading.Tasks;

namespace ServiceManager.Services.Interface
{
    public interface IServiceControlService
    {
        /// <summary>
        /// 서비스 상태
        /// </summary>
        ServiceControllerStatus Status { get; }
        /// <summary>
        /// 서비스 상태 메시지
        /// </summary>
        string StatusMessage { get; set; }
        /// <summary>
        /// 서비스 시작
        /// </summary>
        /// <returns></returns>
        Task<(bool success, string message)> StartServiceAsync();
        Task<(bool success, string message)> StartServiceAsync(string serviceName);
        /// <summary>
        /// 서비스 중지
        /// </summary>
        /// <returns></returns>
        Task<(bool success, string message)> StopServiceAsync();
        Task<(bool success, string message)> StopServiceAsync(string serviceName);
        /// <summary>
        /// 현재 서비스 상태 조회
        /// </summary>
        /// <returns></returns>
        Task<ServiceControllerStatus?> GetServiceStatusAsync();
        Task<ServiceControllerStatus?> GetServiceStatusAsync(string ServiceName);
    }
}