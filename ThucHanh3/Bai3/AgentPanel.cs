using System.Diagnostics;

namespace ThucHanh3.Bai3;

internal sealed partial class AgentPanel : UserControl
{
    private const int GioiHanBai3 = 128 * 1024;
    private readonly BoGhiPhim boGhiPhim = new();

    private MayChuTcp? server;
    private KenhTcp? controller;

    public AgentPanel()
    {
        InitializeComponent();

        Load += (_, _) =>
        {
            if (DesignMode) return;
            lblIpLan.Text = $"IP LAN máy này: {DiaChiLan()}";
            rtbNhatKy.GhiNhatKy("Bấm \"Khởi động agent\" để nhận lệnh hệ thống và keylog. Desktop kết nối riêng bằng Windows Remote Desktop (RDP).");
        };

        btnBatAgent.Click += (_, _) => KhoiDong();
        btnDungAgent.Click += (_, _) => Dung();
        btnCaiDatRdp.Click += (_, _) => MoCaiDatRdp();
    }

    public void KhoiDong()
    {
        if (server != null) return;
        try
        {
            int soCong = (int)numCong.Value;
            bool lan = chkLan.Checked;
            server = new MayChuTcp(soCong, lan, "TH3-RDP-1", PhucVuAsync,
                loi => rtbNhatKy.GhiNhatKy(loi, Do), GioiHanBai3);
            CapNhatTrangThai(true, 0);

            if (lan)
            {
                var dsIp = CacDiaChiLan();
                string chuoiIp = dsIp.Count > 0
                    ? string.Join(", ", dsIp.Select(x => $"{x.Ip} ({x.TenCard})"))
                    : "127.0.0.1";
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

    public void Dung()
    {
        boGhiPhim.Tat();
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
                var (ok, thongBao) = await Task.Run(() => HoTroHeThong.ThucHienLenh(tin.Lenh));
                if (kenh != controller || kenh.DaDong || IsDisposed || Disposing) return;
                rtbNhatKy.GhiNhatKy($"Lệnh {tin.Lenh}: {thongBao}", ok ? Muc : Do);
                await kenh.GuiAsync(new TinDieuKhien("KET_QUA", tin.Lenh, thongBao, ok));
                break;

            case "KEYLOG_BAT":
                boGhiPhim.Bat(text => _ = GuiKeylogAsync(kenh, text));
                rtbNhatKy.GhiNhatKy("Controller đã bật keylog.", Xanh);
                await kenh.GuiAsync(new TinDieuKhien("KET_QUA", "keylog", "Đã bật keylog trên agent."));
                break;

            case "KEYLOG_TAT":
                boGhiPhim.Tat();
                rtbNhatKy.GhiNhatKy("Controller đã tắt keylog.", Phu);
                await kenh.GuiAsync(new TinDieuKhien("KET_QUA", "keylog", "Đã tắt keylog trên agent."));
                break;

            default:
                await kenh.GuiAsync(new TinDieuKhien("KET_QUA", ThanhCong: false,
                    NoiDung: "Bản tin không hỗ trợ. Desktop và chuột/bàn phím sử dụng kết nối RDP riêng."));
                break;
        }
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
