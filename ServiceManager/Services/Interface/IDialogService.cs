using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
    }
}
