namespace ThucHanh3.Bai3;

internal sealed partial class ControllerPanel : UserControl
{
    private const int GioiHanBai3 = 128 * 1024;
    private readonly Button[] cacNutLenh;
    private KenhTcp? kenh;
    private CancellationTokenSource? phien;
    private bool dangKeylog;

    public ControllerPanel()
    {
        InitializeComponent();
        cacNutLenh = [btnKhoiDongLai, btnTatMay, btnHuyHenGio, btnKhoaManHinh,
            btnTatTieng, btnBatTieng, btnGiamAmLuong, btnTangAmLuong, btnPing];
        GanSuKien();
        CapNhatTrangThaiNut();
    }

    private void GanSuKien()
    {
        btnKetNoi.Click += async (_, _) => await KetNoiAsync();
        btnNgatKetNoi.Click += (_, _) => NgatAgent();
        btnKetNoiRdp.Click += (_, _) => KetNoiRdp();
        btnNgatRdp.Click += (_, _) => manHinhRdp.Ngat();
        btnBatKeylog.Click += async (_, _) => await DatKeylogAsync(true);
        btnDungKeylog.Click += async (_, _) => await DatKeylogAsync(false);
        btnXoaKeylog.Click += (_, _) => txtKeylog.Clear();
        btnKhoiDongLai.Click += async (_, _) => await GuiLenhHeThongAsync("restart");
        btnTatMay.Click += async (_, _) => await GuiLenhHeThongAsync("shutdown");
        btnHuyHenGio.Click += async (_, _) => await GuiLenhHeThongAsync("cancel_shutdown");
        btnKhoaManHinh.Click += async (_, _) => await GuiLenhHeThongAsync("lock");
        btnTatTieng.Click += async (_, _) => await GuiLenhHeThongAsync("mute");
        btnBatTieng.Click += async (_, _) => await GuiLenhHeThongAsync("unmute");
        btnGiamAmLuong.Click += async (_, _) => await GuiLenhHeThongAsync("vol_down");
        btnTangAmLuong.Click += async (_, _) => await GuiLenhHeThongAsync("vol_up");
        btnPing.Click += async (_, _) => await GuiLenhHeThongAsync("ping");
        manHinhRdp.TrangThaiThayDoi += (thongBao, laLoi) =>
        {
            if (IsDisposed || Disposing) return;
            lblTrangThaiRdp.Text = thongBao;
            lblTrangThaiRdp.ForeColor = laLoi ? Do : manHinhRdp.DaKetNoi ? Xanh : Phu;
            rtbNhatKy.GhiNhatKy(thongBao, laLoi ? Do : Muc);
            CapNhatTrangThaiNut();
        };
        manHinhRdp.KetThuc += () =>
        {
            if (!IsDisposed && !Disposing) CapNhatTrangThaiNut();
        };
    }

    private void KetNoiRdp()
    {
        if (manHinhRdp.DangHoatDong) return;
        string mayDich = txtMayRdp.Text.Trim();
        string taiKhoan = txtTaiKhoanRdp.Text.Trim();
        if (mayDich.Length == 0 || taiKhoan.Length == 0)
        {
            lblTrangThaiRdp.ForeColor = Do;
            lblTrangThaiRdp.Text = "Nhập máy đích và tài khoản Windows để kết nối RDP.";
            (mayDich.Length == 0 ? txtMayRdp : txtTaiKhoanRdp).Focus();
            return;
        }
        // Mật khẩu chỉ chuyển cho ActiveX trong bộ nhớ, không lưu cấu hình/nhật ký.
        try
        {
            manHinhRdp.KetNoi(mayDich, (int)numCongRdp.Value, taiKhoan,
                txtMatKhauRdp.Text, txtMienRdp.Text.Trim());
        }
        finally
        {
            txtMatKhauRdp.Clear();
            CapNhatTrangThaiNut();
        }
    }

    public async Task KetNoiAsync()
    {
        if (phien != null) return;
        string diaChi = txtIp.Text.Trim();
        int soCong = (int)numCong.Value;
        var hienTai = new CancellationTokenSource();
        phien = hienTai;
        CapNhatTrangThaiNut();
        lblTrangThai.ForeColor = Phu;
        lblTrangThai.Text = "Đang kết nối Agent…";
        rtbNhatKy.GhiNhatKy($"Đang kết nối Agent {diaChi}:{soCong}…");
        try
        {
            var moi = await KenhTcp.KetNoiAsync(diaChi, soCong, "TH3-RDP-1", hienTai.Token, GioiHanBai3);
            if (phien != hienTai || IsDisposed || Disposing) { moi.Dispose(); return; }
            kenh = moi;
            lblTrangThai.ForeColor = Xanh;
            lblTrangThai.Text = $"Agent: {diaChi}:{soCong}";
            rtbNhatKy.GhiNhatKy($"Đã kết nối Agent {diaChi}:{soCong} (lệnh/keylog).", Xanh);
            CapNhatTrangThaiNut();
            _ = DocTinAsync(moi);
        }
        catch (Exception loi)
        {
            if (phien == hienTai) NgatAgent(KenhTcp.BaoLoi(loi));
        }
    }

    // Đóng ứng dụng dọn cả hai kết nối. Nút Ngắt Agent chỉ đóng TCP.
    public void Ngat(string? lyDo = null)
    {
        NgatAgent(lyDo);
        manHinhRdp.Ngat();
        txtMatKhauRdp.Clear();
    }

    private void NgatAgent(string? lyDo = null)
    {
        var cu = phien;
        bool coPhien = cu != null || kenh != null;
        phien = null;
        cu?.Cancel();
        cu?.Dispose();
        kenh?.Dispose();
        kenh = null;
        dangKeylog = false;
        if (IsDisposed || Disposing) return;
        lblTrangThai.ForeColor = lyDo != null ? Do : Phu;
        lblTrangThai.Text = lyDo ?? "Agent: chưa kết nối";
        CapNhatTrangThaiNut();
        if (lyDo != null) rtbNhatKy.GhiNhatKy(lyDo, Do);
        else if (coPhien) rtbNhatKy.GhiNhatKy("Đã ngắt kết nối Agent.");
    }

    private async Task DocTinAsync(KenhTcp hienTai)
    {
        try
        {
            while (hienTai == kenh)
            {
                var tin = await hienTai.NhanAsync<TinDieuKhien>();
                if (hienTai != kenh || IsDisposed || Disposing) return;
                switch (tin.Loai)
                {
                    case "THONG_TIN":
                        lblTrangThai.Text = $"Agent: {tin.NoiDung}";
                        rtbNhatKy.GhiNhatKy($"Agent {tin.NoiDung}: {tin.Rong} x {tin.Cao}.");
                        break;
                    case "KEYLOG":
                        txtKeylog.AppendText(tin.NoiDung);
                        break;
                    case "KET_QUA":
                        if (tin.Lenh == "keylog" && !tin.ThanhCong) dangKeylog = false;
                        rtbNhatKy.GhiNhatKy($"Kết quả: {tin.NoiDung}", tin.ThanhCong ? Xanh : Do);
                        CapNhatTrangThaiNut();
                        break;
                }
            }
        }
        catch (Exception loi)
        {
            if (hienTai == kenh) NgatAgent(KenhTcp.BaoLoi(loi));
        }
    }

    private async Task GuiLenhHeThongAsync(string maLenh)
    {
        if (kenh == null) return;
        if (maLenh is "restart" or "shutdown")
        {
            string ten = maLenh == "restart" ? "khởi động lại" : "tắt máy";
            if (MessageBox.Show(this,
                $"Bạn muốn gửi lệnh hẹn giờ {ten} máy Agent sau 15 giây?\n(Có thể bấm \"Hủy hẹn giờ\" để hủy.)",
                "Xác nhận lệnh hệ thống", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
        }
        rtbNhatKy.GhiNhatKy($"Đã gửi lệnh: {maLenh}");
        await GuiTinAsync(new TinDieuKhien("LENH", maLenh));
    }

    private async Task DatKeylogAsync(bool bat)
    {
        if (kenh == null || dangKeylog == bat) return;
        dangKeylog = bat;
        CapNhatTrangThaiNut();
        await GuiTinAsync(new TinDieuKhien(bat ? "KEYLOG_BAT" : "KEYLOG_TAT"));
    }

    private async Task GuiTinAsync(TinDieuKhien tin)
    {
        var hienTai = kenh;
        if (hienTai == null) return;
        try { await hienTai.GuiAsync(tin); }
        catch (Exception loi) { if (hienTai == kenh) NgatAgent(KenhTcp.BaoLoi(loi)); }
    }

    private void CapNhatTrangThaiNut()
    {
        bool daKetNoi = kenh != null;
        txtIp.Enabled = phien == null;
        numCong.Enabled = phien == null;
        btnKetNoi.Enabled = phien == null;
        btnNgatKetNoi.Enabled = phien != null;
        foreach (var nut in cacNutLenh) nut.Enabled = daKetNoi;
        btnBatKeylog.Enabled = daKetNoi && !dangKeylog;
        btnDungKeylog.Enabled = daKetNoi && dangKeylog;
        bool rdpHoatDong = manHinhRdp.DangHoatDong;
        txtMayRdp.Enabled = !rdpHoatDong;
        numCongRdp.Enabled = !rdpHoatDong;
        txtTaiKhoanRdp.Enabled = !rdpHoatDong;
        txtMatKhauRdp.Enabled = !rdpHoatDong;
        txtMienRdp.Enabled = !rdpHoatDong;
        btnKetNoiRdp.Enabled = !rdpHoatDong;
        btnNgatRdp.Enabled = rdpHoatDong;
    }
}
