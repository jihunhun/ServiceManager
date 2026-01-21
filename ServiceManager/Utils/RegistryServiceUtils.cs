using System.ServiceProcess;

using Microsoft.Win32;
using ServiceManager.Models.Service;

namespace ServiceManager.Utils
{
    public static class RegistryServiceUtils
    {
        private const string ServicesRegistryPath = @"SYSTEM\CurrentControlSet\Services";

        /// <summary>
        /// 실행 파일 경로로 레지스트리에서 서비스 정보를 조회합니다.
        /// </summary>
        /// <param name="exeFilePath">서비스 실행 파일 경로</param>
        /// <returns>서비스 정보 DTO, 찾지 못하면 null</returns>
        public static ServiceRegistryInfo? GetServiceInfoByExecutablePath(string exeFilePath)
        {
            if (string.IsNullOrWhiteSpace(exeFilePath))
                return null;

            using var servicesKey = Registry.LocalMachine.OpenSubKey(ServicesRegistryPath);
            if (servicesKey == null)
                return null;

            // 등록된 하위 서비스를 순회
            foreach (string serviceName in servicesKey.GetSubKeyNames())
            {
                using var serviceKey = servicesKey.OpenSubKey(serviceName);
                if (serviceKey == null)
                    continue;

                // 서비스의 실행 파일 경로
                var imagePath = serviceKey.GetValue("ImagePath")?.ToString();
                if (string.IsNullOrEmpty(imagePath))
                    continue;

                // 경로 정규화: 따옴표 제거 및 공백 제거
                var normalizedPath = NormalizeImagePath(imagePath);

                if (string.Equals(normalizedPath, exeFilePath, StringComparison.OrdinalIgnoreCase))
                {
                    return new ServiceRegistryInfo
                    {
                        ServiceName = serviceName,
                        DisplayName = serviceKey.GetValue("DisplayName")?.ToString(),
                        Description = serviceKey.GetValue("Description")?.ToString(),
                        StartType = serviceKey.GetValue("Start") is int startValue ? startValue : null,
                        ImagePath = normalizedPath
                    };
                }
            }

            return null;
        }

        /// <summary>
        /// Windows 서비스에 등록된 서비스 목록 조회
        /// </summary>
        /// <returns></returns>
        public static List<ServiceRegistryInfo> GetAllRegisteredServices()
        {
            var services = new List<ServiceRegistryInfo>();

            using var servicesKey = Registry.LocalMachine.OpenSubKey(ServicesRegistryPath);
            if (servicesKey == null) return services;

            foreach (var sc in ServiceController.GetServices())
            {
                try
                {
                    using var serviceKey = servicesKey.OpenSubKey(sc.ServiceName);
                    if (serviceKey == null) continue;

                    var imagePath = serviceKey.GetValue("ImagePath")?.ToString();

                    services.Add(new ServiceRegistryInfo
                    {
                        ServiceName = sc.ServiceName,
                        DisplayName = sc.DisplayName,
                        Description = serviceKey.GetValue("Description")?.ToString(),
                        ImagePath = imagePath != null ? NormalizeImagePath(imagePath) : null,
                        StartType = serviceKey.GetValue("Start") as int?
                    });
                }
                catch { /* 접근 불가 서비스 스킵 */ }
            }

            return services.OrderBy(s => s.DisplayName).ToList();
        }

        #region 내부 메서드

        private static string NormalizeImagePath(string imagePath)
        {
            // 따옴표 제거 및 공백 제거
            var normalized = imagePath.Replace("\"", "").Trim();

            // 인자가 있는 경우 실행 파일 경로만 추출 (예: "C:\path\service.exe -arg1")
            var spaceIndex = normalized.IndexOf(' ');
            if (spaceIndex > 0 && normalized.EndsWith(".exe", StringComparison.OrdinalIgnoreCase) == false)
            {
                // .exe로 끝나는 부분까지만 추출
                var exeIndex = normalized.IndexOf(".exe", StringComparison.OrdinalIgnoreCase);
                if (exeIndex > 0)
                    normalized = normalized.Substring(0, exeIndex + 4);
            }

            return normalized;
        }

        #endregion
    }
}