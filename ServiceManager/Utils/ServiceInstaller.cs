using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace ServiceManager.Utils;

public static class ServiceInstaller
{
    /// <summary>
    /// 관리자 권한 확인
    /// </summary>
    public static bool IsRunningAsAdmin()
    {
        using var identity = WindowsIdentity.GetCurrent();
        var principal = new WindowsPrincipal(identity);
        return principal.IsInRole(WindowsBuiltInRole.Administrator);
    }

    /// <summary>
    /// sc create 명령어로 Windows 서비스 등록
    /// </summary>
    public static async Task<(bool success, string message)> CreateServiceAsync(
        string serviceName,
        string displayName,
        string description,
        string exePath,
        string startType)  // auto, demand, disabled
    {
        if (!IsRunningAsAdmin())
        {
            return (false, "서비스 등록에는 관리자 권한이 필요합니다.");
        }

        try
        {
            // 1. sc create 실행
            var createResult = await RunScCommandAsync(
                $"create \"{serviceName}\" binPath= \"\\\"{exePath}\\\"\" " +
                $"start= {startType} DisplayName= \"{displayName}\"");

            if (!createResult.success)
                return createResult;

            // 2. 설명 추가 (선택사항)
            if (!string.IsNullOrEmpty(description))
            {
                await RunScCommandAsync($"description \"{serviceName}\" \"{description}\"");
            }

            return (true, "서비스가 성공적으로 등록되었습니다.");
        }
        catch (Exception ex)
        {
            return (false, $"서비스 등록 실패: {ex.Message}");
        }
    }

    #region 내부 메서드

    /// <summary>
    /// sc.exe를 비동기적으로 실행
    /// </summary>
    /// <param name="arguments"></param>
    /// <returns></returns>
    private static async Task<(bool success, string message)> RunScCommandAsync(string arguments)
    {
        var startInfo = new ProcessStartInfo
        {
            FileName = "sc.exe",
            Arguments = arguments,
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            CreateNoWindow = true
        };

        using var process = new Process { StartInfo = startInfo };
        process.Start();

        var output = await process.StandardOutput.ReadToEndAsync();
        var error = await process.StandardError.ReadToEndAsync();

        await process.WaitForExitAsync();

        if (process.ExitCode == 0)
        {
            return (true, output);
        }

        return (false, string.IsNullOrEmpty(error) ? output : error);

        #endregion
    }
}
