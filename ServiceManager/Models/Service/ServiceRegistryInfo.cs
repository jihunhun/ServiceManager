using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceManager.Models.Service
{
    /// <summary>
    /// 레지스트리에서 조회한 서비스 정보 DTO
    /// </summary>
    public class ServiceRegistryInfo
    {
        /// <summary>
        /// 서비스 이름 (sc.exe에서 사용하는 실제 이름)
        /// </summary>
        public string? ServiceName { get; set; }

        /// <summary>
        /// 표시 이름 (services.msc에 보이는 이름)
        /// </summary>
        public string? DisplayName { get; set; }

        /// <summary>
        /// 서비스 설명
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// 시작 유형 (0=Boot, 1=System, 2=Automatic, 3=Manual, 4=Disabled)
        /// </summary>
        public int? StartType { get; set; }

        /// <summary>
        /// 실행 파일 경로
        /// </summary>
        public string? ImagePath { get; set; }

        /// <summary>
        /// 시작 유형 문자열
        /// </summary>
        public string StartTypeString => StartType switch
        {
            0 => "Boot",
            1 => "System",
            2 => "Automatic",
            3 => "Manual",
            4 => "Disabled",
            _ => "Unknown"
        };

        /// <summary>
        /// 유효한 정보인지 확인
        /// </summary>
        public bool IsValid => !string.IsNullOrEmpty(ServiceName);
    }
}
