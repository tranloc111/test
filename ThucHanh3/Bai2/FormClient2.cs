namespace ThucHanh3.Bai2;

internal sealed partial class FormClient2 : Form
{
    private readonly SoChat soChat;
    private KenhTcp? kenh;
    private TruyenTep? truyenTep;
    private CancellationTokenSource? phien;
    private string tenCuaToi = "";

    public FormClient2()
    {
        InitializeComponent();
        soChat = new SoChat(lstDoiTac, rtbChat, lblDangChat);

        Load += FormClient2_Load;
        btnBatTat.Click += BtnBatTat_Click;
        lstDoiTac.SelectedIndexChanged += LstDoiTac_SelectedIndexChanged;
        btnGuiTin.Click += BtnGuiTin_Click;
        txtTinNhan.KeyDown += TxtTinNhan_KeyDown;
        btnGuiFile.Click += BtnGuiFile_Click;
        btnHuyFile.Click += BtnHuyFile_Click;
        FormClosed += FormClient2_FormClosed;
    }

    private void FormClient2_Load(object? sender, EventArgs e)
    {
        if (DesignMode) return;
        GanBieuTuong(this);
        CapNhatGiaoDien(false);
    }

    private async void BtnBatTat_Click(object? sender, EventArgs e)
    {
        if (kenh == null)
        {
            await KetNoiAsync();
        }
        else
        {
            Ngat();
        }
    }

    private void LstDoiTac_SelectedIndexChanged(object? sender, EventArgs e)
    {
        soChat.KhiDoiMucChon();
        CapNhatNutGuiVaTep();
    }

    private async void BtnGuiTin_Click(object? sender, EventArgs e)
    {
        await ThucHienGuiAsync();
    }

    private async void TxtTinNhan_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter || e.Shift) return;
        e.SuppressKeyPress = true;
        await ThucHienGuiAsync();
    }

    private async void BtnGuiFile_Click(object? sender, EventArgs e)
    {
        await ChonVaGuiTepAsync();
    }

    private async void BtnHuyFile_Click(object? sender, EventArgs e)
    {
        if (truyenTep != null)
        {
            await truyenTep.HuyAsync();
        }
    }

    private void FormClient2_FormClosed(object? sender, FormClosedEventArgs e)
    {
        Ngat();
    }

    public FormClient2(string ip, int cong, string ten) : this()
    {
        txtIp.Text = ip;
        numCong.Value = Math.Clamp(cong, (int)numCong.Minimum, (int)numCong.Maximum);
        txtTen.Text = ten;
    }

    public async Task KetNoiAsync()
    {
        if (phien != null) return;
        string ten = txtTen.Text.Trim().Normalize();
        if (!TinChat.TenHopLe(ten))
        {
            CapNhatGiaoDien(false, "Tên từ 1–24 ký tự (chữ, số, khoảng trắng, _, -) và không đặt là Server / Tất cả.");
            return;
        }

        txtIp.Enabled = numCong.Enabled = txtTen.Enabled = btnBatTat.Enabled = false;
        lblTrangThai.ForeColor = Phu;
        lblTrangThai.Text = "Đang kết nối…";
        phien = new CancellationTokenSource();

        try
        {
            var moi = await KenhTcp.KetNoiAsync(txtIp.Text, (int)numCong.Value, "TH2", phien.Token);
            if (IsDisposed) { moi.Dispose(); return; }

            await moi.GuiAsync(new TinChat("VAO", NoiDung: ten));
            var phanHoi = await moi.NhanAsync<TinChat>(phien.Token);
            if (phanHoi.Loai != "OK")
            {
                moi.Dispose();
                throw new InvalidDataException(string.IsNullOrEmpty(phanHoi.NoiDung)
                    ? "Không đăng ký được tên với Server."
                    : phanHoi.NoiDung);
            }

            tenCuaToi = phanHoi.NoiDung;
            kenh = moi;
            truyenTep = new TruyenTep(moi, ChonNoiLuu, BaoTruyenTep);
            Text = $"Bài 2  •  Client {tenCuaToi}";
            CapNhatGiaoDien(true);
            lblTieuDeDanhSach.Text = "Đích chat • 1 Client online";
            soChat.DatDanhSach(["Server"]);
            CapNhatNutGuiVaTep();
            rtbNhatKy.GhiNhatKy($"Đã kết nối với tên {tenCuaToi} tới {txtIp.Text}:{numCong.Value}.", Xanh);
            _ = DocTinAsync(moi);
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
        truyenTep?.Dispose();
        truyenTep = null;
        kenh?.Dispose();
        kenh = null;
        tenCuaToi = "";
        if (IsDisposed) return;

        Text = "Bài 2  •  Chat Client";
        CapNhatGiaoDien(false, lyDo);
        lblTieuDeDanhSach.Text = "Đích chat • 0 Client online";
        soChat.DatDanhSach([]);
        prgTienDo.Value = 0;
        lblTrangThaiFile.Text = lyDo ?? "Chọn một Client để gửi tệp.";
        CapNhatNutGuiVaTep();
        if (lyDo != null) rtbNhatKy.GhiNhatKy(lyDo, Do);
    }

    private void CapNhatGiaoDien(bool bat, string? loi = null)
    {
        txtIp.Enabled = numCong.Enabled = txtTen.Enabled = !bat;
        btnBatTat.Enabled = true;
        btnBatTat.Text = bat ? "Ngắt kết nối" : "Kết nối";
        btnBatTat.BackColor = bat ? Do : Xanh;
        lblTrangThai.ForeColor = loi != null ? Do : bat ? Xanh : Phu;
        lblTrangThai.Text = loi ?? (bat ? $"Đã kết nối tới {txtIp.Text}:{numCong.Value}" : "Chưa kết nối");
        CapNhatNutGuiVaTep();
    }

    private async Task DocTinAsync(KenhTcp hienTai)
    {
        try
        {
            while (hienTai == kenh)
            {
                var tin = await hienTai.NhanAsync<TinChat>();
                if (hienTai != kenh) return;
                switch (tin.Loai)
                {
                    case "DANH_SACH":
                        string[] tatCa = tin.DanhSach ?? [];
                        var khac = new List<string>();
                        foreach (string ten in tatCa)
                        {
                            if (!ten.Equals(tenCuaToi, StringComparison.OrdinalIgnoreCase))
                            {
                                khac.Add(ten);
                            }
                        }
                        lblTieuDeDanhSach.Text = $"Đích chat • {tatCa.Length} Client online";
                        var danhSachDoiTac = new List<string> { "Server" };
                        danhSachDoiTac.AddRange(khac);
                        soChat.DatDanhSach(danhSachDoiTac);
                        CapNhatNutGuiVaTep();
                        break;
                    case "CHAT":
                        if (tin.Tu == "Server")
                        {
                            string nguoi = tin.Den == "Tất cả" ? "Server (tới tất cả)" : "Server";
                            soChat.ThemTin("Server", nguoi, tin.NoiDung, cuaMinh: false);
                        }
                        else
                        {
                            soChat.ThemTin(tin.Tu, tin.Tu, tin.NoiDung, cuaMinh: false);
                        }
                        break;
                    case "LOI":
                        rtbNhatKy.GhiNhatKy(tin.NoiDung, Do);
                        break;
                    case "MOI" or "DONG_Y" or "KHOI" or "HET" or "DA_LUU" or "HUY":
                        if (truyenTep != null) await truyenTep.NhanAsync(tin);
                        break;
                }
            }
        }
        catch (Exception loi)
        {
            if (hienTai == kenh) Ngat(KenhTcp.BaoLoi(loi));
        }
    }

    private async Task ThucHienGuiAsync()
    {
        string? dich = soChat.DangChon;
        string noiDung = txtTinNhan.Text.Trim();
        if (kenh == null || dich == null || string.IsNullOrEmpty(noiDung)) return;
        txtTinNhan.Clear();
        await GuiTinAsync(dich, noiDung);
        txtTinNhan.Focus();
    }

    private async Task GuiTinAsync(string den, string noiDung)
    {
        var hienTai = kenh;
        if (hienTai == null) return;
        try
        {
            await hienTai.GuiAsync(new TinChat("CHAT", den, noiDung));
            soChat.ThemTin(den, "Bạn", noiDung, cuaMinh: true);
        }
        catch (Exception loi)
        {
            if (hienTai == kenh) Ngat(KenhTcp.BaoLoi(loi));
        }
    }

    private async Task ChonVaGuiTepAsync()
    {
        if (kenh == null || truyenTep == null || truyenTep.DangBan) return;
        string? dich = soChat.DangChon;
        if (dich == null || dich.Equals("Server", StringComparison.OrdinalIgnoreCase)) return;

        using var chon = new OpenFileDialog { Title = $"Chọn tệp gửi tới {dich}" };
        if (chon.ShowDialog(this) != DialogResult.OK) return;
        await truyenTep.MoiAsync(dich, chon.FileName);
    }

    private string? ChonNoiLuu(TinChat tin)
    {
        string moTa = $"{tin.Tu} muốn gửi tệp \"{tin.TenTep}\" ({DinhDangKichThuoc(tin.KichThuoc)}).\nBạn có muốn nhận không?";
        if (MessageBox.Show(this, moTa, "Nhận tệp từ Client", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return null;

        using var luu = new SaveFileDialog
        {
            Title = "Chọn nơi lưu tệp",
            FileName = tin.TenTep
        };
        return luu.ShowDialog(this) == DialogResult.OK ? luu.FileName : null;
    }

    private void BaoTruyenTep(string thongBao, int phanTram)
    {
        if (IsDisposed) return;
        lblTrangThaiFile.Text = thongBao;
        prgTienDo.Value = Math.Clamp(phanTram, 0, 100);
        CapNhatNutGuiVaTep();
        if (!thongBao.Contains('%'))
            rtbNhatKy.GhiNhatKy(thongBao, thongBao.StartsWith("Đã lưu") || thongBao.Contains("đã lưu") ? Xanh : Muc);
    }

    private void CapNhatNutGuiVaTep()
    {
        bool daKetNoi = kenh != null;
        bool coDich = daKetNoi && soChat.DangChon != null;
        bool dangBan = truyenTep?.DangBan == true;
        bool chonClient = coDich && !soChat.DangChon!.Equals("Server", StringComparison.OrdinalIgnoreCase);

        txtTinNhan.Enabled = coDich;
        btnGuiTin.Enabled = coDich;
        btnGuiFile.Enabled = chonClient && !dangBan;
        btnHuyFile.Enabled = daKetNoi && dangBan;
    }

    private static string DinhDangKichThuoc(long bytes)
    {
        if (bytes < 1024) return $"{bytes} B";
        if (bytes < 1024 * 1024) return $"{bytes / 1024.0:0.0} KB";
        return $"{bytes / (1024.0 * 1024.0):0.00} MB";
    }
}
