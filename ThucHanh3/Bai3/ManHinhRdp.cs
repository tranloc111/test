using System.ComponentModel;
using System.Runtime.InteropServices;
using AxMSTSCLib;

namespace ThucHanh3.Bai3;

// Microsoft RDP Client Control v7 (mstscax.dll), như gợi ý trong đề bài.
internal sealed class ManHinhRdp : UserControl
{
    private sealed record KetThucRdpYeuCau(
        AxMsRdpClient7NotSafeForScripting Client,
        string ThongBao,
        bool LaLoi);

    private readonly Label goiY;
    private readonly System.Windows.Forms.Timer hanKetNoi = new() { Interval = 20000 };
    private AxMsRdpClient7NotSafeForScripting? client;
    public bool DangHoatDong { get; private set; }
    public bool DaKetNoi { get; private set; }
    public event Action<string, bool>? TrangThaiThayDoi;
    public event Action? KetThuc;

    public ManHinhRdp()
    {
        BackColor = Color.FromArgb(16, 42, 63);
        goiY = new Label
        {
            Dock = DockStyle.Fill,
            ForeColor = Color.White,
            TextAlign = ContentAlignment.MiddleCenter,
            Padding = new Padding(18),
            Text = "Microsoft RDP Client Control\n\nBật Remote Desktop trên máy đích, nhập tài khoản Windows rồi bấm Nối RDP.\nBấm trong màn hình RDP để dùng chuột và bàn phím."
        };
        Controls.Add(goiY);
        hanKetNoi.Tick += HanKetNoi_Tick;
    }

    private void HanKetNoi_Tick(object? sender, EventArgs e)
    {
        hanKetNoi.Stop();
        if (!DangHoatDong || DaKetNoi) return;
        DonClient();
        BaoTrangThai("RDP chưa kết nối sau 20 giây. Kiểm tra Remote Desktop, IP, cổng và mạng máy đích.", true);
        KetThuc?.Invoke();
    }

    public void KetNoi(string mayDich, int cong, string taiKhoan, string matKhau, string mien)
    {
        if (DangHoatDong || IsDisposed || Disposing) return;
        try
        {
            // Chỉ tạo COM khi người dùng kết nối, không tạo trong Designer/khởi động app.
            var moi = new AxMsRdpClient7NotSafeForScripting { Dock = DockStyle.Fill, TabIndex = 0 };
            client = moi;
            ((ISupportInitialize)moi).BeginInit();
            Controls.Add(moi);
            ((ISupportInitialize)moi).EndInit();
            moi.CreateControl();
            moi.BringToFront();
            moi.OnConnecting += KhiDangKetNoi;
            moi.OnConnected += KhiDaKetNoi;
            moi.OnLoginComplete += KhiDangNhap;
            moi.OnDisconnected += KhiNgat;
            moi.OnFatalError += KhiLoi;
            moi.OnLogonError += KhiLoiDangNhap;
            moi.Server = mayDich;
            moi.UserName = taiKhoan;
            moi.Domain = mien;
            moi.ColorDepth = 32;
            moi.DesktopWidth = Math.Clamp(ClientSize.Width, 1024, 4096);
            moi.DesktopHeight = Math.Clamp(ClientSize.Height, 768, 2160);
            moi.AdvancedSettings7.RDPPort = cong;
            moi.AdvancedSettings7.EnableCredSspSupport = true;
            moi.AdvancedSettings7.AuthenticationLevel = 2;
            moi.AdvancedSettings7.SmartSizing = true;
            moi.AdvancedSettings7.overallConnectionTimeout = 15;
            moi.AdvancedSettings7.singleConnectionTimeout = 15;
            moi.AdvancedSettings7.ClearTextPassword = matKhau;
            DangHoatDong = true;
            hanKetNoi.Start();
            BaoTrangThai($"Đang kết nối RDP {mayDich}:{cong}…");
            moi.Connect();
        }
        catch (Exception loi)
        {
            DonClient();
            string thongBao = loi is COMException { HResult: unchecked((int)0x80040154) }
                ? "Chưa có Microsoft RDP Client Control (mstscax.dll) trên Windows này."
                : $"Không mở được RDP: {loi.Message}";
            BaoTrangThai(thongBao, true);
            KetThuc?.Invoke();
        }
    }

    public void Ngat()
    {
        bool coPhien = client != null || DangHoatDong;
        DonClient();
        if (coPhien && !IsDisposed && !Disposing)
        {
            BaoTrangThai("Đã ngắt RDP.");
            KetThuc?.Invoke();
        }
    }

    private void KhiDangKetNoi(object? sender, EventArgs e)
    {
        if (sender == client) BaoTrangThai("RDP đang kết nối…");
    }

    private void KhiDaKetNoi(object? sender, EventArgs e)
    {
        if (sender != client || client == null) return;
        DaKetNoi = true;
        hanKetNoi.Stop();
        BaoTrangThai("RDP đã kết nối, đang đăng nhập Windows…");
    }

    private void KhiDangNhap(object? sender, EventArgs e)
    {
        if (sender != client || client == null) return;
        DaKetNoi = true;
        client.Focus();
        BaoTrangThai("Đã đăng nhập RDP. Bấm màn hình để điều khiển chuột/bàn phím.");
    }

    private void KhiNgat(object? sender, IMsTscAxEvents_OnDisconnectedEvent e)
    {
        if (sender != client || client == null) return;
        string thongBao = $"RDP đã ngắt (mã {e.discReason}).";
        try
        {
            string chiTiet = client.GetErrorDescription((uint)e.discReason, (uint)client.ExtendedDisconnectReason);
            if (!string.IsNullOrWhiteSpace(chiTiet)) thongBao += " " + chiTiet.Trim();
        }
        catch (COMException) { }
        KetThucPhien(thongBao, e.discReason is not (1 or 2));
    }

    private void KhiLoi(object? sender, IMsTscAxEvents_OnFatalErrorEvent e)
    {
        if (sender == client) KetThucPhien($"Lỗi RDP (mã {e.errorCode}). Kiểm tra Remote Desktop, IP và cổng máy đích.", true);
    }

    private void KhiLoiDangNhap(object? sender, IMsTscAxEvents_OnLogonErrorEvent e)
    {
        if (sender == client) BaoTrangThai($"Thông báo đăng nhập RDP (mã {e.lError}). Kiểm tra tài khoản và mật khẩu Windows.", true);
    }

    private void KetThucPhien(string thongBao, bool laLoi)
    {
        // Rời callback COM trước khi giải phóng ActiveX. Tránh callback phiên cũ khi kết nối lại.
        var cu = client;
        if (cu == null) return;
        var yeuCau = new KetThucRdpYeuCau(cu, thongBao, laLoi);
        BeginInvoke(
            new Action<KetThucRdpYeuCau>(KetThucPhienTrenUi),
            new object[] { yeuCau });
    }

    private void KetThucPhienTrenUi(KetThucRdpYeuCau yeuCau)
    {
        if (IsDisposed || Disposing || client != yeuCau.Client) return;
        DonClient();
        BaoTrangThai(yeuCau.ThongBao, yeuCau.LaLoi);
        KetThuc?.Invoke();
    }

    private void BaoTrangThai(string thongBao, bool laLoi = false)
    {
        if (!IsDisposed && !Disposing) TrangThaiThayDoi?.Invoke(thongBao, laLoi);
    }

    private void DonClient()
    {
        hanKetNoi.Stop();
        var cu = client;
        client = null;
        DangHoatDong = false;
        DaKetNoi = false;
        if (cu == null) return;
        cu.OnConnecting -= KhiDangKetNoi;
        cu.OnConnected -= KhiDaKetNoi;
        cu.OnLoginComplete -= KhiDangNhap;
        cu.OnDisconnected -= KhiNgat;
        cu.OnFatalError -= KhiLoi;
        cu.OnLogonError -= KhiLoiDangNhap;
        try { if (cu.Connected != 0) cu.Disconnect(); }
        catch (COMException) { }
        catch (InvalidOperationException) { }
        catch (AxHost.InvalidActiveXStateException) { }
        finally
        {
            Controls.Remove(cu);
            cu.Dispose();
            goiY.BringToFront();
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            DonClient();
            hanKetNoi.Dispose();
        }
        base.Dispose(disposing);
    }
}
