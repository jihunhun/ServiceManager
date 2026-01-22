using System.Collections.ObjectModel;
using System.ServiceProcess;
using FileIOHelper;
using Newtonsoft.Json;
using ServiceManager.Models.Service;
using ServiceManager.Services.Interface;
using SingletonManager;

namespace ServiceManager.Services
{
    public class ServiceRegistry : IServiceRegistry
    {
        private ObservableCollection<ServiceInfo> _services = new ObservableCollection<ServiceInfo>();

        private readonly IIOHelper _regManager;
        private readonly IIOHelper _logManager;
        private string _regSectionString = "service";

        public ServiceRegistry(IIOHelper regHelper, IIOHelper logHelper)
        {
            _regManager = regHelper;
            _logManager = logHelper;
        }

        /// <summary>
        /// 서비스 리스트 반환
        /// </summary>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public List<ServiceInfo> Rtn_ServiceList()
        {
            try
            {
                // 외부에서 리스트 조회 시 얕은 복사 사용
                return _services.ToList();
            }
            catch (Exception e)
            {
                _logManager.WriteValue("", "", $"[{DateTime.Now}] [Rtn_ServiceList] : {e.Message}");
                throw;
            }
        }

        /// <summary>
        /// 서비스 목록 불러오기
        /// </summary>
        public Task<(bool success, string message)> RegLoadServiceList()
        {
            try
            {
                _services.Clear();

                string list = _regManager.ReadValue(_regSectionString, "ServiceList", "");

                if (string.IsNullOrEmpty(list))
                    return Task.FromResult((false, "서비스 목록이 없습니다."));

                var ObjectList = JsonConvert.DeserializeObject<ObservableCollection<ServiceInfo>>(list);

                _services = ObjectList;
                return Task.FromResult((true, "Success"));
            }
            catch (Exception e)
            {
                _logManager.WriteValue("", "", $"[{DateTime.Now}] [RegLoadServiceList] : {e.Message}");
                throw;
            }
        }

        /// <summary>
        /// 서비스 목록 저장하기
        /// </summary>
        public Task<(bool success, string message)> RegSaveServiceList()
        {
            try
            {
                string service = JsonConvert.SerializeObject(_services);
                _regManager.WriteValue(_regSectionString, "ServiceList", service);
                return Task.FromResult((true, "Success"));
            }
            catch (Exception e)
            {
                _logManager.WriteValue("", "", $"[{DateTime.Now}] [RegSaveServiceList] : {e.Message}");
                throw;
            }
        }

        /// <summary>
        /// 서비스 삭제
        /// </summary>
        /// <param name="serviceName"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public Task<(bool success, string message)> RegDelService(string serviceName)
        {
            try
            {
                if (serviceName != null)
                {
                    for (int i = 0; i < _services.Count; i++)
                    {
                        if (_services[i].Name == serviceName)
                        {
                            _services.Remove(_services[i]);
                            return Task.FromResult((true, "Success"));
                        }
                    }
                }
                return Task.FromResult((false, "서비스를 찾을 수 없습니다."));
            }
            catch (Exception e)
            {
                _logManager.WriteValue("", "", $"[{DateTime.Now}] [RegDelService] : {e.Message}");
                throw;
            }
        }

        /// <summary>
        /// 서비스 추가
        /// </summary>
        /// <param name="registryInfo"></param>
        /// <param name="servicePath"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public Task<(bool success, string message)> RegInsService(ServiceRegistryInfo? registryInfo, string servicePath)
        {
            if (registryInfo == null || !registryInfo.IsValid)
                return Task.FromResult((false, "유효하지 않은 서비스 정보입니다."));

            if (string.IsNullOrEmpty(servicePath))
                return Task.FromResult((false, "서비스 경로가 필요합니다."));

            if (IsDuplicate(registryInfo.ServiceName))
                return Task.FromResult((false, "이미 등록된 서비스입니다."));

            try
            {
                var displayName = !string.IsNullOrEmpty(registryInfo.DisplayName) ? registryInfo.DisplayName : registryInfo.ServiceName!;

                using var sc = new ServiceController(registryInfo.ServiceName);
                var status = sc.Status;

                var service = new ServiceInfo();
                service.Init(
                    displayName,
                    registryInfo.Description ?? string.Empty,
                    status,
                    registryInfo.StartTypeString,  // DTO의 속성 활용
                    servicePath,
                    registryInfo.ServiceName!
                );

                _services.Add(service);
                return Task.FromResult((true, "Success"));
            }
            catch (InvalidOperationException e)
            {
                _logManager.WriteValue("", "", $"[{DateTime.Now}] [RegInsService] : {e.Message}");
                return Task.FromResult((false, "서비스를 찾을 수 없습니다."));
            }
        }

        #region 내부 메서드

        /// <summary>
        /// 서비스 이름으로 중복 체크
        /// </summary>
        private bool IsDuplicate(string? serviceName)
        {
            if (string.IsNullOrEmpty(serviceName))
                return false;

            return _services.Any(s =>
                string.Equals(s.ServiceName, serviceName, StringComparison.OrdinalIgnoreCase));
        }

        #endregion
    }
}
