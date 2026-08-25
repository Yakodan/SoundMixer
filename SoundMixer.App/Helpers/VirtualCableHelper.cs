using SoundMixer.Core.Audio;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;

namespace SoundMixer.App.Helpers;

/// <summary>
/// VB-Cable 虚拟声卡：检测是否安装 + 解压随包驱动 + 提权运行官方安装程序。
/// 注意：VB-Cable 是 donationware，授权禁止把它的包整合进其他软件安装流程，
/// 因此这里只“引导用户运行其官方 Setup.exe”，不静默安装。
/// </summary>
public static class VirtualCableHelper
{
    /// <summary>随程序分发的驱动包文件名（需与发布物放在一起）。</summary>
    public const string DriverPackFileName = "VBCABLE_Driver_Pack43.zip";

    /// <summary>检测系统是否已安装 VB-Cable 虚拟声卡（按设备名含 CABLE/Virtual/VB-Audio 判断）。</summary>
    public static bool IsInstalled(AudioDeviceManager deviceManager)
        => deviceManager.FindVirtualCable() != null;

    /// <summary>
    /// 解压驱动包到 %TEMP%\SoundMixerVBCable（幂等：已解压且 Setup 存在则跳过），
    /// 返回官方安装程序路径（64 位系统用 VBCABLE_Setup_x64.exe，32 位用 VBCABLE_Setup.exe）。
    /// 驱动包不存在或损坏时返回 null。
    /// </summary>
    public static string? ExtractDriverPack(string? driverZipPath)
    {
        try
        {
            if (string.IsNullOrEmpty(driverZipPath) || !File.Exists(driverZipPath))
                return null;

            var dest = Path.Combine(Path.GetTempPath(), "SoundMixerVBCable");
            string setupName = Environment.Is64BitOperatingSystem ? "VBCABLE_Setup_x64.exe" : "VBCABLE_Setup.exe";
            var setupPath = Path.Combine(dest, setupName);

            if (!File.Exists(setupPath))
            {
                if (Directory.Exists(dest))
                    Directory.Delete(dest, recursive: true);
                Directory.CreateDirectory(dest);
                ZipFile.ExtractToDirectory(driverZipPath, dest, overwriteFiles: true);
            }

            return File.Exists(setupPath) ? setupPath : null;
        }
        catch
        {
            return null;
        }
    }

    /// <summary>提权（UAC runas）运行官方安装程序；用户拒绝 UAC 时返回 false。</summary>
    public static bool LaunchInstaller(string setupPath)
    {
        try
        {
            var psi = new ProcessStartInfo(setupPath)
            {
                UseShellExecute = true,
                Verb = "runas" // 管理员权限：安装驱动必须
            };
            Process.Start(psi);
            return true;
        }
        catch
        {
            return false;
        }
    }
}