using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.Win32;

namespace ServiceManager.Utils
{
    public class RegistryServiceUtils
    {
        //서비스 파일 실행경로를 통해 레지스트리에서 서비스 정보 가져오기
        public static string GetServiceNameByExecutablePath(string exeFilePath)
        {
            try
            {
                string registryPath = @"SYSTEM\CurrentControlSet\Services";
                using (RegistryKey servicesKey = Registry.LocalMachine.OpenSubKey(registryPath))
                {
                    if (servicesKey != null)
                    {
                        foreach (string serviceName in servicesKey.GetSubKeyNames())
                        {
                            using (RegistryKey serviceKey = servicesKey.OpenSubKey(serviceName))
                            {
                                if (serviceKey != null)
                                {
                                    object imagePath = serviceKey.GetValue("ImagePath");
                                    if (imagePath != null)
                                    {
                                        // 경로에서 큰 따옴표 제거 및 공백 제거
                                        string imagePathString = imagePath.ToString().Replace("\"", "").Trim();

                                        // 실행 파일 경로가 일치하는지 확인
                                        if (string.Equals(imagePathString, exeFilePath, StringComparison.OrdinalIgnoreCase))
                                        {
                                            string displayName = serviceKey.GetValue("DisplayName")?.ToString();
                                            string description = serviceKey.GetValue("Description")?.ToString();
                                            string startValue = serviceKey.GetValue("Start")?.ToString();
                                            return displayName + "|" + description + "|" + startValue + "|" + serviceName;
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw;
            }

            return null;
        }
    }
}
