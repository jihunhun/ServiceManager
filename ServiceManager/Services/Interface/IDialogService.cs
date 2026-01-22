using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using ServiceManager.Models.Service;

namespace ServiceManager.Services.Interface
{
    public interface IDialogService
    {
        /// <summary>
        /// 에러 메시지를 표시합니다.
        /// </summary>
        /// <param name="message"></param>
        void ShowError(string message);
        /// <summary>
        /// 성공 메시지를 표시합니다.
        /// </summary>
        /// <param name="message"></param>
        void ShowSuccess(string message);
        /// <summary>
        /// 정보 메시지를 표시합니다.
        /// </summary>
        /// <param name="message"></param>
        void ShowInfo(string message);
        /// <summary>
        /// 파일 열기 대화 상자를 표시합니다.
        /// </summary>
        string? ShowOpenFileDialog();
        // 새로 추가
        /// <summary>
        /// 서비스 선택 대화 상자를 표시합니다.
        /// </summary>
        /// <returns>선택된 서비스 정보, 취소 시 null</returns>
        ServiceRegistryInfo? ShowServiceSelectDialog();
        /// <summary>
        /// 서비스 생성 다이얼로그 표시
        /// </summary>
        ServiceRegistryInfo? ShowServiceCreateDialog(string exePath);
    }
}
