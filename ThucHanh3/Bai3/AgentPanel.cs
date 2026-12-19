using System.Diagnostics;

namespace ThucHanh3.Bai3;

internal sealed partial class AgentPanel : UserControl
{
    private const int GioiHanBai3 = 128 * 1024;
    private readonly BoGhiPhim boGhiPhim = new();

    private MayChuTcp? server;
    private KenhTcp? controller;
    private KenhTcp? kenhKeylog;

    public AgentPanel()
    {
        InitializeComponent();

        Load += AgentPanel_Load;
        btnBatAgent.Click += BtnBatAgent_Click;
        btnDungAgent.Click += BtnDungAgent_Click;
        btnCaiDatRdp.Click += BtnCaiDatRdp_Click;
    }

    private void AgentPanel_Load(object? sender, EventArgs e)
    {
        if (DesignMode) return;
        lblIpLan.Text = $"IP LAN máy này: {DiaChiLan()}";
        rtbNhatKy.GhiNhatKy("Bấm \"Khởi động agent\" để nhận lệnh hệ thống và keylog. Desktop kết nối riêng bằng Windows Remote Desktop (RDP).");
    }

    private void BtnBatAgent_Click(object? sender, EventArgs e)
    {
        KhoiDong();
    }

    private void BtnDungAgent_Click(object? sender, EventArgs e)
    {
        Dung();
    }

    private void BtnCaiDatRdp_Click(object? sender, EventArgs e)
    {
        MoCaiDatRdp();
    }

    public void KhoiDong()
    {
        if (server != null) return;
        try
        {
            int soCong = (int)numCong.Value;
            bool lan = chkLan.Checked;
            server = new MayChuTcp(
                soCong,
                lan,
                "TH3-RDP-1",
                PhucVuAsync,
                GhiLoiAgent,
                GioiHanBai3);
            CapNhatTrangThai(true, 0);

            if (lan)
            {
                var dsIp = CacDiaChiLan();
                string chuoiIp = TaoChuoiDiaChiLan(dsIp);
                lblIpLan.Text = $"IP LAN máy này: {DiaChiLan()}";
                rtbNhatKy.GhiNhatKy($"Agent đã chạy trên cổng {soCong}. IP LAN: {chuoiIp}", Xanh);
            }
            else
            {
                rtbNhatKy.GhiNhatKy($"Agent đã chạy trên 127.0.0.1:{soCong} (chỉ cùng máy).", Xanh);
            }
        }
        catch (Exception loi)
        {
            CapNhatTrangThai(false, 0, KenhTcp.BaoLoi(loi));
            rtbNhatKy.GhiNhatKy(KenhTcp.BaoLoi(loi), Do);
        }
    }

    private void GhiLoiAgent(string loi)
    {
        rtbNhatKy.GhiNhatKy(loi, Do);
    }

    private static string TaoChuoiDiaChiLan(
        List<(string Ip, string TenCard)> dsIp)
    {
        if (dsIp.Count == 0) return "127.0.0.1";

        var cacDiaChi = new List<string>();
        foreach (var diaChi in dsIp)
        {
            cacDiaChi.Add($"{diaChi.Ip} ({diaChi.TenCard})");
        }
        return string.Join(", ", cacDiaChi);
    }

    public void Dung()
    {
        TatKeylog();
        controller?.Dispose();
        controller = null;
        if (server != null)
        {
            var cu = server;
            server = null;
            cu.Dispose();
            if (!IsDisposed) rtbNhatKy.GhiNhatKy("Đã dừng agent.");
        }
        if (!IsDisposed) CapNhatTrangThai(false, 0);
    }

    private async Task PhucVuAsync(KenhTcp kenh)
    {
        if (controller != null)
        {
            await kenh.GuiAsync(new TinDieuKhien("KET_QUA", ThanhCong: false,
                NoiDung: "Agent đang kết nối với một Controller khác."));
            return;
        }

        controller = kenh;
        CapNhatTrangThai(true, 1);
        rtbNhatKy.GhiNhatKy($"Controller đã kết nối từ {kenh.DiaChi}.", Xanh);

        try
        {
            var (rong, cao) = HoTroHeThong.KichThuocManHinh();
            await kenh.GuiAsync(new TinDieuKhien("THONG_TIN",
                NoiDung: Environment.MachineName, Rong: rong, Cao: cao));

            while (!kenh.DaDong && kenh == controller)
            {
                var tin = await kenh.NhanAsync<TinDieuKhien>();
                if (kenh != controller || kenh.DaDong) break;
                await XuLyTinAsync(kenh, tin);
            }
        }
        finally
        {
            // Một phiên cũ hoàn tất sau khi Agent khởi động lại không được
            // dừng bộ ghi phím hoặc đổi trạng thái của phiên mới.
            if (controller == kenh)
            {
                boGhiPhim.Tat();
                controller = null;
                if (!IsDisposed && !Disposing && server != null)
                {
                    CapNhatTrangThai(true, 0);
                    rtbNhatKy.GhiNhatKy("Controller đã ngắt kết nối.", Phu);
                }
            }
        }
    }

    private async Task XuLyTinAsync(KenhTcp kenh, TinDieuKhien tin)
    {
        switch (tin.Loai)
        {
            case "LENH":
                var (ok, thongBao) = await Task.Factory.StartNew<(bool Ok, string ThongBao)>(
                    ThucHienLenhTrenThreadPool,
                    tin.Lenh,
                    CancellationToken.None,
                    TaskCreationOptions.DenyChildAttach,
                    TaskScheduler.Default);
                if (kenh != controller || kenh.DaDong || IsDisposed || Disposing) return;
                rtbNhatKy.GhiNhatKy($"Lệnh {tin.Lenh}: {thongBao}", ok ? Muc : Do);
                await kenh.GuiAsync(new TinDieuKhien("KET_QUA", tin.Lenh, thongBao, ok));
                break;

            case "KEYLOG_BAT":
                kenhKeylog = kenh;
                boGhiPhim.Bat(KhiCoPhim);
                rtbNhatKy.GhiNhatKy("Controller đã bật keylog.", Xanh);
                await kenh.GuiAsync(new TinDieuKhien("KET_QUA", "keylog", "Đã bật keylog trên agent."));
                break;

            case "KEYLOG_TAT":
                TatKeylog();
                rtbNhatKy.GhiNhatKy("Controller đã tắt keylog.", Phu);
                await kenh.GuiAsync(new TinDieuKhien("KET_QUA", "keylog", "Đã tắt keylog trên agent."));
                break;

            default:
                await kenh.GuiAsync(new TinDieuKhien("KET_QUA", ThanhCong: false,
                    NoiDung: "Bản tin không hỗ trợ. Desktop và chuột/bàn phím sử dụng kết nối RDP riêng."));
                break;
        }
    }

    private static (bool Ok, string ThongBao) ThucHienLenhTrenThreadPool(object? trangThai)
    {
        string lenh = (string)trangThai!;
        return HoTroHeThong.ThucHienLenh(lenh);
    }

    private void KhiCoPhim(string text)
    {
        KenhTcp? kenh = kenhKeylog;
        if (kenh == null) return;
        _ = GuiKeylogAsync(kenh, text);
    }

    private void TatKeylog()
    {
        boGhiPhim.Tat();
        kenhKeylog = null;
    }

    private async Task GuiKeylogAsync(KenhTcp kenh, string text)
    {
        if (kenh != controller || kenh.DaDong) return;
        try { await kenh.GuiAsync(new TinDieuKhien("KEYLOG", NoiDung: text)); }
        catch (Exception) { }
    }

    private void CapNhatTrangThai(bool dangChay, int soController, string? loi = null)
    {
        numCong.Enabled = !dangChay;
        chkLan.Enabled = !dangChay;
        btnBatAgent.Enabled = !dangChay;
        btnDungAgent.Enabled = dangChay;
        lblTrangThai.ForeColor = loi != null ? Do : dangChay ? Xanh : Phu;
        lblTrangThai.Text = loi ?? (dangChay
            ? $"Đang chạy - cổng {numCong.Value}   Controller: {soController}"
            : "Chưa chạy");
    }

    private void MoCaiDatRdp()
    {
        try
        {
            Process.Start(new ProcessStartInfo("ms-settings:remotedesktop")
            {
                UseShellExecute = true
            });
        }
        catch (Exception loi)
        {
            rtbNhatKy.GhiNhatKy($"Không mở được cài đặt Remote Desktop: {loi.Message}", Do);
        }
    }
}
