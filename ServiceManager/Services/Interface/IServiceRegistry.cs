using System.Collections.ObjectModel;
using ServiceManager.Models.Service;

namespace ServiceManager.Services.Interface
{
    public interface IServiceRegistry
    {
        /// <summary>
        /// 서비스 목록 불러오기
        /// </summary>
        /// <returns></returns>
        Task<(bool success, string message)> RegLoadServiceList();
        /// <summary>
        /// 서비스 목록에 저장하기
        /// </summary>
        /// <returns></returns>
        Task<(bool success, string message)> RegSaveServiceList();
        /// <summary>
        /// 서비스 리스트 반환
        /// </summary>
        /// <returns></returns>
        List<ServiceInfo> Rtn_ServiceList();
        /// <summary>
        /// 서비스 목록에서 삭제
        /// </summary>
        /// <param name="serviceName"></param>
        /// <returns></returns>
        Task<(bool success, string message)> RegDelService(string serviceName);
        /// <summary>
        /// 서비스 목록에 추가
        /// </summary>
        /// <param name="registryInfo"></param>
        /// <param name="servicePath"></param>
        /// <returns></returns>
        Task<(bool success, string message)> RegInsService(ServiceRegistryInfo? registryInfo, string servicePath);
    }
}
