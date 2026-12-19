namespace ThucHanh3.Bai1;

internal sealed partial class FormServer1 : Form
{
    private MayChuTcp? server;
    private int soThuTu;
    private int soKhach;

    public FormServer1()
    {
        InitializeComponent();
        Load += FormServer1_Load;
        btnXoaNhatKy.Click += BtnXoaNhatKy_Click;
        btnBatTat.Click += BtnBatTat_Click;
        FormClosed += FormServer1_FormClosed;
    }

    private void FormServer1_Load(object? sender, EventArgs e)
    {
        if (DesignMode) return;
        GanBieuTuong(this);
        CapNhatGiaoDien(false);
    }

    private void BtnXoaNhatKy_Click(object? sender, EventArgs e)
    {
        rtbNhatKy.Clear();
    }

    private void BtnBatTat_Click(object? sender, EventArgs e)
    {
        if (server == null)
        {
            Bat();
        }
        else
        {
            Dung();
        }
    }

    private void FormServer1_FormClosed(object? sender, FormClosedEventArgs e)
    {
        Dung();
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
            server = new MayChuTcp(
                (int)numCong.Value,
                chkLan.Checked,
                "TH1",
                PhucVuAsync,
                GhiLoiServer);
            CapNhatGiaoDien(true);
            rtbNhatKy.GhiNhatKy(lblTrangThai.Text, Xanh);
        }
        catch (Exception loi)
        {
            CapNhatGiaoDien(false, KenhTcp.BaoLoi(loi));
        }
    }

    private void GhiLoiServer(string loi)
    {
        rtbNhatKy.GhiNhatKy(loi, Do);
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
                var kq = await Task.Factory.StartNew<KetQua>(
                    XuLyYeuCauTrenThreadPool,
                    tin,
                    CancellationToken.None,
                    TaskCreationOptions.DenyChildAttach,
                    TaskScheduler.Default);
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

    private static KetQua XuLyYeuCauTrenThreadPool(object? trangThai)
    {
        var yeuCau = (YeuCau)trangThai!;
        return PhepTinh.XuLy(yeuCau);
    }
}
