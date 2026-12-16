namespace ThucHanh3.Bai1;

internal sealed partial class FormClient1 : Form
{
    private KenhTcp? kenh;
    private CancellationTokenSource? phien;

    public FormClient1()
    {
        InitializeComponent();
        cboPhep.SelectedIndex = 0;

        Load += (_, _) =>
        {
            if (DesignMode) return;
            GanBieuTuong(this);
            CapNhatKetNoi(false);
        };

        btnBatTat.Click += async (_, _) =>
        {
            if (kenh == null) await KetNoiAsync();
            else Ngat();
        };
        btnGuiTin.Click += async (_, _) => await GuiAsync(new YeuCau("TIN", txtTin.Text));
        btnTinh.Click += async (_, _) => await GuiAsync(new YeuCau("TINH", txtA.Text, cboPhep.Text, txtB.Text));
        btnKiemTra.Click += async (_, _) => await GuiAsync(new YeuCau("SO", txtSo.Text));
        btnPing.Click += async (_, _) => await GuiAsync(new YeuCau("PING"));
        btnSongSong.Click += async (_, _) => await ThuSongSongAsync();
        btnXoa.Click += (_, _) => rtbKetQua.Clear();

        txtTin.KeyDown += (_, e) => KhiEnter(e, btnGuiTin);
        txtA.KeyDown += (_, e) => KhiEnter(e, btnTinh);
        txtB.KeyDown += (_, e) => KhiEnter(e, btnTinh);
        txtSo.KeyDown += (_, e) => KhiEnter(e, btnKiemTra);
        FormClosed += (_, _) => Ngat();
    }

    public FormClient1(string ip, int cong) : this()
    {
        txtIp.Text = ip;
        numCong.Value = Math.Clamp(cong, (int)numCong.Minimum, (int)numCong.Maximum);
    }

    private static void KhiEnter(KeyEventArgs e, Button nut)
    {
        if (e.KeyCode != Keys.Enter) return;
        e.SuppressKeyPress = true;
        nut.PerformClick();
    }

    private void CapNhatKetNoi(bool bat, string? loi = null)
    {
        txtIp.Enabled = !bat;
        numCong.Enabled = !bat;
        btnBatTat.Enabled = true;
        btnBatTat.Text = bat ? "Ngắt kết nối" : "Kết nối";
        btnBatTat.BackColor = bat ? Do : Xanh;
        lblTrangThai.ForeColor = loi != null ? Do : bat ? Xanh : Phu;
        lblTrangThai.Text = loi ?? (bat ? $"Đã kết nối tới {txtIp.Text}:{numCong.Value}" : "Chưa kết nối");
        ChoGui(bat);
    }

    private void ChoGui(bool bat)
    {
        btnGuiTin.Enabled = btnTinh.Enabled = btnKiemTra.Enabled = btnPing.Enabled = btnSongSong.Enabled = bat;
    }

    public async Task KetNoiAsync()
    {
        if (phien != null) return;
        txtIp.Enabled = numCong.Enabled = btnBatTat.Enabled = false;
        lblTrangThai.ForeColor = Phu;
        lblTrangThai.Text = "Đang kết nối…";
        phien = new CancellationTokenSource();
        try
        {
            var moi = await KenhTcp.KetNoiAsync(txtIp.Text, (int)numCong.Value, "TH1", phien.Token);
            if (IsDisposed) { moi.Dispose(); return; }
            kenh = moi;
            CapNhatKetNoi(true);
            _ = DocKetQuaAsync(moi);
        }
        catch (Exception loi)
        {
            Ngat(KenhTcp.BaoLoi(loi));
        }
    }

    private void Ngat(string? lyDo = null)
    {
        phien?.Cancel();
        phien?.Dispose();
        phien = null;
        kenh?.Dispose();
        kenh = null;
        if (IsDisposed) return;
        CapNhatKetNoi(false, lyDo);
    }

    private async Task DocKetQuaAsync(KenhTcp hienTai)
    {
        try
        {
            while (hienTai == kenh)
            {
                var kq = await hienTai.NhanAsync<KetQua>();
                if (hienTai != kenh) return;
                rtbKetQua.GhiNhatKy(kq.NoiDung, kq.ThanhCong ? Xanh : Do);
            }
        }
        catch (Exception loi)
        {
            if (hienTai == kenh) Ngat(KenhTcp.BaoLoi(loi));
        }
    }

    private async Task GuiAsync(YeuCau yc)
    {
        var hienTai = kenh;
        if (hienTai == null) return;
        try { await hienTai.GuiAsync(yc); }
        catch (Exception loi) { if (hienTai == kenh) Ngat(KenhTcp.BaoLoi(loi)); }
    }

    private async Task ThuSongSongAsync()
    {
        if (phien == null) return;
        var huy = phien.Token;
        string ip = txtIp.Text;
        int cong = (int)numCong.Value;
        btnSongSong.Enabled = false;
        rtbKetQua.GhiNhatKy("Đang mở 10 kết nối TCP độc lập…");
        var viec = Enumerable.Range(1, 10).Select(i => GuiMotLanAsync(ip, cong, i, huy));
        bool[] xong = await Task.WhenAll(viec);
        if (huy.IsCancellationRequested) return;
        rtbKetQua.GhiNhatKy($"Hoàn tất {xong.Count(ok => ok)}/10 yêu cầu.", Xanh);
        btnSongSong.Enabled = true;
    }

    private async Task<bool> GuiMotLanAsync(string ip, int cong, int i, CancellationToken huy)
    {
        try
        {
            using var rieng = await KenhTcp.KetNoiAsync(ip, cong, "TH1", huy);
            await rieng.GuiAsync(new YeuCau("TINH", i.ToString(), "*", i.ToString()));
            using var han = CancellationTokenSource.CreateLinkedTokenSource(huy);
            han.CancelAfter(6000);
            var kq = await rieng.NhanAsync<KetQua>(han.Token);
            if (!huy.IsCancellationRequested) rtbKetQua.GhiNhatKy($"#{i}   {kq.NoiDung}");
            return kq.ThanhCong;
        }
        catch (Exception loi)
        {
            if (!huy.IsCancellationRequested) rtbKetQua.GhiNhatKy($"#{i}   {KenhTcp.BaoLoi(loi)}", Do);
            return false;
        }
    }
}
