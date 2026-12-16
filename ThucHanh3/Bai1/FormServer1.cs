namespace ThucHanh3.Bai1;

internal sealed partial class FormServer1 : Form
{
    private MayChuTcp? server;
    private int soThuTu;
    private int soKhach;

    public FormServer1()
    {
        InitializeComponent();
        Load += (_, _) =>
        {
            if (DesignMode) return;
            GanBieuTuong(this);
            CapNhatGiaoDien(false);
        };
        btnXoaNhatKy.Click += (_, _) => rtbNhatKy.Clear();
        btnBatTat.Click += (_, _) => { if (server == null) Bat(); else Dung(); };
        FormClosed += (_, _) => Dung();
    }

    public FormServer1(int cong, bool lan) : this()
    {
        numCong.Value = Math.Clamp(cong, (int)numCong.Minimum, (int)numCong.Maximum);
        chkLan.Checked = lan;
    }

    public void Bat()
    {
        if (server != null) return;
        try
        {
            server = new MayChuTcp((int)numCong.Value, chkLan.Checked, "TH1", PhucVuAsync,
                loi => rtbNhatKy.GhiNhatKy(loi, Do));
            CapNhatGiaoDien(true);
            rtbNhatKy.GhiNhatKy(lblTrangThai.Text, Xanh);
        }
        catch (Exception loi)
        {
            CapNhatGiaoDien(false, KenhTcp.BaoLoi(loi));
        }
    }

    private void Dung()
    {
        if (server != null)
        {
            server.Dispose();
            server = null;
            if (!IsDisposed) rtbNhatKy.GhiNhatKy("Đã dừng Server.");
        }
        if (!IsDisposed) CapNhatGiaoDien(false);
    }

    private void CapNhatGiaoDien(bool bat, string? loi = null)
    {
        numCong.Enabled = !bat;
        chkLan.Enabled = !bat;
        btnBatTat.Text = bat ? "Dừng Server" : "Bật Server";
        btnBatTat.BackColor = bat ? Do : Xanh;
        lblTrangThai.ForeColor = loi != null ? Do : bat ? Xanh : Phu;
        string diaChi = chkLan.Checked ? DiaChiLan() : "127.0.0.1";
        lblTrangThai.Text = loi ?? (bat ? $"Đang lắng nghe tại {diaChi}:{numCong.Value}" : "Server chưa bật");
    }

    private async Task PhucVuAsync(KenhTcp kenh)
    {
        int ma = ++soThuTu;
        lblDemClient.Text = $"{++soKhach} Client đang kết nối";
        rtbNhatKy.GhiNhatKy($"Khách #{ma} đã vào từ {kenh.DiaChi}", Xanh);
        try
        {
            while (!kenh.DaDong)
            {
                var tin = await kenh.NhanAsync<YeuCau>();
                // Đưa phần tính toán sang ThreadPool để giữ giao diện luôn phản hồi.
                var kq = await Task.Run(() => PhepTinh.XuLy(tin));
                if (kenh.DaDong) break;
                rtbNhatKy.GhiNhatKy($"#{ma}   {tin.Lenh}   →   {kq.NoiDung}", kq.ThanhCong ? Muc : Do);
                await kenh.GuiAsync(kq);
            }
        }
        finally
        {
            soKhach--;
            if (!IsDisposed)
            {
                lblDemClient.Text = $"{soKhach} Client đang kết nối";
                rtbNhatKy.GhiNhatKy($"Khách #{ma} đã rời.", Phu);
            }
        }
    }
}
