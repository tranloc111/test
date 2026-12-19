using System.Diagnostics;
using System.Runtime.InteropServices;

namespace ThucHanh3.Bai3;

// Thông tin màn hình và các lệnh hệ thống phía Agent.
// Desktop cùng chuột/bàn phím do Windows Remote Desktop xử lý qua RDP.
internal static class HoTroHeThong
{
    public static (int Rong, int Cao) KichThuocManHinh()
    {
        try
        {
            using var g = Graphics.FromHwnd(IntPtr.Zero);
            IntPtr hdc = g.GetHdc();
            try
            {
                int w = GetDeviceCaps(hdc, 118); // DESKTOPHORZRES
                int h = GetDeviceCaps(hdc, 117); // DESKTOPVERTRES
                if (w > 0 && h > 0) return (w, h);
            }
            finally { g.ReleaseHdc(hdc); }
        }
        catch (Exception) { }
        var b = Screen.PrimaryScreen?.Bounds ?? new Rectangle(0, 0, 1920, 1080);
        return (b.Width, b.Height);
    }

    public static (bool Ok, string ThongBao) ThucHienLenh(string lenh)
    {
        switch (lenh)
        {
            case "restart":
                ChayLenh("shutdown", "/r /t 15");
                return (true, "Đã hẹn giờ khởi động lại máy sau 15 giây (bấm Hủy hẹn giờ để hủy).");
            case "shutdown":
                ChayLenh("shutdown", "/s /t 15");
                return (true, "Đã hẹn giờ tắt máy sau 15 giây (bấm Hủy hẹn giờ để hủy).");
            case "cancel_shutdown":
                int ma = ChayLenh("shutdown", "/a");
                return ma == 0
                    ? (true, "Đã hủy hẹn giờ tắt/khởi động lại máy.")
                    : (false, "Không có lịch hẹn giờ nào đang chờ.");
            case "lock":
                bool ok = LockWorkStation();
                return (ok, ok ? "Đã khóa màn hình Agent." : "Không thể khóa màn hình.");
            case "mute":
                return DatAmThanh(mute: true);
            case "unmute":
                return DatAmThanh(mute: false);
            case "vol_down":
                return DoiAmLuong(-0.10f);
            case "vol_up":
                return DoiAmLuong(0.10f);
            case "ping":
                return (true, $"Pong lúc {DateTime.Now:HH:mm:ss}");
            default:
                return (false, $"Lệnh không hỗ trợ: {lenh}");
        }
    }

    private static int ChayLenh(string file, string args)
    {
        using var p = Process.Start(new ProcessStartInfo(file, args)
        {
            CreateNoWindow = true,
            UseShellExecute = false
        });
        p?.WaitForExit(3000);
        return p?.ExitCode ?? -1;
    }

    private static (bool Ok, string ThongBao) DatAmThanh(bool mute)
    {
        try
        {
            return DungAmThanh(DatTrangThaiMute, mute);
        }
        catch (Exception loi)
        {
            return (false, $"Lỗi điều chỉnh âm thanh: {loi.Message}");
        }
    }

    private static (bool Ok, string ThongBao) DoiAmLuong(float delta)
    {
        try
        {
            return DungAmThanh(ThayDoiAmLuongTrenEndpoint, delta);
        }
        catch (Exception loi)
        {
            return (false, $"Lỗi điều chỉnh âm lượng: {loi.Message}");
        }
    }

    private static (bool Ok, string ThongBao) DatTrangThaiMute(
        IAudioEndpointVolume endpoint,
        bool mute)
    {
        Guid ctx = Guid.Empty;
        endpoint.SetMute(mute, ref ctx);
        string thongBao = mute
            ? "Đã tắt tiếng (Mute)."
            : "Đã bật tiếng (Unmute).";
        return (true, thongBao);
    }

    private static (bool Ok, string ThongBao) ThayDoiAmLuongTrenEndpoint(
        IAudioEndpointVolume endpoint,
        float delta)
    {
        endpoint.GetMasterVolumeLevelScalar(out float hienTai);
        float moi = Math.Clamp(hienTai + delta, 0f, 1f);
        Guid ctx = Guid.Empty;
        endpoint.SetMasterVolumeLevelScalar(moi, ref ctx);
        int phanTram = (int)Math.Round(moi * 100);
        string huong = delta < 0
            ? "giảm âm lượng xuống"
            : "tăng âm lượng lên";
        return (true, $"Đã {huong} {phanTram}%.");
    }

    private static (bool Ok, string ThongBao) DungAmThanh<TState>(
        Func<IAudioEndpointVolume, TState, (bool Ok, string ThongBao)> thaoTac,
        TState trangThai)
    {
        IMMDeviceEnumerator? enumerator = null;
        IMMDevice? device = null;
        object? endpointObj = null;
        try
        {
            enumerator = (IMMDeviceEnumerator)new MMDeviceEnumerator();
            enumerator.GetDefaultAudioEndpoint(0, 1, out device);
            Guid iid = typeof(IAudioEndpointVolume).GUID;
            device.Activate(ref iid, 23, IntPtr.Zero, out endpointObj);
            return thaoTac((IAudioEndpointVolume)endpointObj, trangThai);
        }
        finally
        {
            if (endpointObj != null) Marshal.ReleaseComObject(endpointObj);
            if (device != null) Marshal.ReleaseComObject(device);
            if (enumerator != null) Marshal.ReleaseComObject(enumerator);
        }
    }

    [DllImport("gdi32.dll")]
    private static extern int GetDeviceCaps(IntPtr hdc, int nIndex);

    [DllImport("user32.dll")]
    private static extern bool LockWorkStation();

    [ComImport, Guid("BCDE0395-E52F-467C-8E3D-C4579291692E")]
    private class MMDeviceEnumerator { }

    [ComImport, Guid("A95664D2-9614-4F35-A746-DE8DB63617E6"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    private interface IMMDeviceEnumerator
    {
        void EnumAudioEndpoints(int dataFlow, int dwStateMask, out IntPtr ppDevices);
        void GetDefaultAudioEndpoint(int dataFlow, int role, out IMMDevice ppEndpoint);
    }

    [ComImport, Guid("D666063F-1587-4E43-81F1-B948E807363F"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    private interface IMMDevice
    {
        void Activate(ref Guid iid, int dwClsCtx, IntPtr pActivationParams,
            [MarshalAs(UnmanagedType.IUnknown)] out object ppInterface);
    }

    [ComImport, Guid("5CDF2C82-841E-4546-9722-0CF74078229A"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    private interface IAudioEndpointVolume
    {
        int RegisterControlChangeNotify(IntPtr pNotify);
        int UnregisterControlChangeNotify(IntPtr pNotify);
        int GetChannelCount(out uint pnChannelCount);
        int SetMasterVolumeLevel(float fLevelDB, ref Guid pguidEventContext);
        int SetMasterVolumeLevelScalar(float fLevel, ref Guid pguidEventContext);
        int GetMasterVolumeLevel(out float pfLevelDB);
        int GetMasterVolumeLevelScalar(out float pfLevel);
        int SetChannelVolumeLevel(uint nChannel, float fLevelDB, ref Guid pguidEventContext);
        int SetChannelVolumeLevelScalar(uint nChannel, float fLevel, ref Guid pguidEventContext);
        int GetChannelVolumeLevel(uint nChannel, out float pfLevelDB);
        int GetChannelVolumeLevelScalar(uint nChannel, out float pfLevel);
        int SetMute([MarshalAs(UnmanagedType.Bool)] bool bMute, ref Guid pguidEventContext);
        int GetMute([MarshalAs(UnmanagedType.Bool)] out bool pbMute);
    }
}
