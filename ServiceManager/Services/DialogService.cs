using Microsoft.WindowsAPICodePack.Dialogs;
using ServiceManager.Models.Service;
using ServiceManager.Services.Interface;
using ServiceManager.Views;

namespace ServiceManager.Services
{
    // ViewModel에서 UI 관련 작업을 하지 않도록 분리
    public class DialogService : IDialogService
    {
        /// <summary>
        /// 에러 메시지를 표시합니다.
        /// </summary>
        /// <param name="message"></param>
        public void ShowError(string message)
        {
            var msgBox = new CustomMsgBox(message, false);
            msgBox.ShowDialog();
        }

        /// <summary>
        /// 성공 메시지를 표시합니다.
        /// </summary>
        /// <param name="message"></param>
        public void ShowSuccess(string message)
        {
            var msgBox = new CustomMsgBox(message, true);
            msgBox.ShowDialog();
        }

        /// <summary>
        /// 정보 메시지를 표시합니다.
        /// </summary>
        /// <param name="message"></param>
        public void ShowInfo(string message)
        {
            var msgBox = new CustomMsgBox(message, false);
            msgBox.ShowDialog();
        }

        /// <summary>
        /// 파일 열기 대화 상자를 표시합니다.
        /// </summary>
        /// <returns></returns>
        public string? ShowOpenFileDialog()
        {
            var dialog = new CommonOpenFileDialog { IsFolderPicker = false };
            return dialog.ShowDialog() == CommonFileDialogResult.Ok ? dialog.FileName : null;
        }

        /// <summary>
        /// 서비스 선택 대화 상자를 표시합니다.
        /// </summary>
        /// <returns></returns>
        public ServiceRegistryInfo? ShowServiceSelectDialog()
        {
            var dialog = new ServiceSelectDialog
            {
                Owner = System.Windows.Application.Current.MainWindow
            };

            return dialog.ShowDialog() == true ? dialog.SelectedService : null;
        }

        /// <summary>
        /// 서비스 생성 다이얼로그 표시
        /// </summary>
        /// <param name="exePath"></param>
        /// <returns></returns>
        public ServiceRegistryInfo? ShowServiceCreateDialog(string exePath)
        {
            var dialog = new ServiceCreateDialog(exePath);
            dialog.Owner = System.Windows.Application.Current.MainWindow;

            if (dialog.ShowDialog() == true)
            {
                return dialog.Result;
            }

            return null;
        }
    }
}
