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

        private IIOHelper _regManager = Singletons.Instance.GetKeyedSingleton<IIOHelper>(App._iReg);
        private string _regSectionString = "service";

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
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        /// <summary>
        /// 서비스 목록 불러오기
        /// </summary>
        public async Task<(bool success, string message)> RegLoadServiceList()
        {
            try
            {
                _services.Clear();

                string list = _regManager.ReadValue(_regSectionString, "ServiceList", "");

                if (string.IsNullOrEmpty(list))
                    return (false, "List is null");

                var ObjectList = JsonConvert.DeserializeObject<ObservableCollection<ServiceInfo>>(list);

                _services = ObjectList;
                return (true, "Success");
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        /// <summary>
        /// 서비스 목록 저장하기
        /// </summary>
        public async Task<(bool success, string message)> RegSaveServiceList()
        {
            try
            {
                string service = JsonConvert.SerializeObject(_services);
                _regManager.WriteValue(_regSectionString, "ServiceList", service);
                return (true, "Success");
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        /// <summary>
        /// 서비스 삭제
        /// </summary>
        /// <param name="serviceName"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<(bool success, string message)> RegDelService(string serviceName)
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
                            return (true, "Success");
                        }
                    }
                }
                return (false, "serviceName is null");
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        /// <summary>
        /// 서비스 추가
        /// </summary>
        /// <param name="serviceInfo"></param>
        /// <param name="servicePath"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<(bool success, string message)> RegInsService(string serviceInfo, string servicePath)
        {
            try
            {
                if (serviceInfo != null && servicePath != null)
                {
                    string[] tmp = serviceInfo.Split('|');
                    string displayName = tmp[0];
                    string discriptino = tmp[1];
                    string startOption = string.Empty;
                    string ServiceName = tmp[3];

                    switch (tmp[2])
                    {
                        case "2":
                            startOption = "AutoMatic";
                            break;
                        case "3":
                            startOption = "Manual";
                            break;
                        case "4":
                            startOption = "Disabled";
                            break;
                        default:
                            startOption = "Unknown";
                            break;
                    }

                    if (displayName == "" || displayName == null)
                    {
                        displayName = ServiceName;
                    }
                    ServiceController sc = new ServiceController(displayName);
                    ServiceControllerStatus Status = sc.Status;

                    ServiceInfo service = new ServiceInfo();
                    service.Init(displayName, discriptino, Status, startOption, servicePath, ServiceName);

                    _services.Add(service);

                    return (true, "Success");
                }
                return (false, "Parameter is null");
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}
