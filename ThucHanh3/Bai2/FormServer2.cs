namespace ThucHanh3.Bai2;

internal sealed partial class FormServer2 : Form
{
    private const string TatCaClient = "Tất cả Client";
    private readonly SoChat soChat;
    private PhongChat? phong;

    public FormServer2()
    {
        InitializeComponent();
        soChat = new SoChat(lstClients, rtbChat, lblDangChat);

        Load += (_, _) =>
        {
            if (DesignMode) return;
            GanBieuTuong(this);
            CapNhatGiaoDien(false);
        };

        btnBatTat.Click += (_, _) => { if (phong == null) Bat(); else Dung(); };
        lstClients.SelectedIndexChanged += (_, _) =>
        {
            soChat.KhiDoiMucChon();
            CapNhatNutGui();
        };
        btnGuiTin.Click += async (_, _) => await ThucHienGuiAsync();
        txtTinNhan.KeyDown += async (_, e) =>
        {
            if (e.KeyCode != Keys.Enter || e.Shift) return;
            e.SuppressKeyPress = true;
            await ThucHienGuiAsync();
        };
        FormClosed += (_, _) => Dung();
    }

    public FormServer2(int cong, bool lan) : this()
    {
        numCong.Value = Math.Clamp(cong, (int)numCong.Minimum, (int)numCong.Maximum);
        chkLan.Checked = lan;
    }

    public void Bat()
    {
        if (phong != null) return;
        try
        {
            phong = new PhongChat(
                (int)numCong.Value,
                chkLan.Checked,
                CapNhatDanhSach,
                NhanTinTuClient,
                tin => rtbNhatKy.GhiNhatKy(tin));
            CapNhatGiaoDien(true);
            CapNhatDanhSach([]);
            rtbNhatKy.GhiNhatKy(lblTrangThai.Text, Xanh);
        }
        catch (Exception loi)
        {
            CapNhatGiaoDien(false, KenhTcp.BaoLoi(loi));
            rtbNhatKy.GhiNhatKy(KenhTcp.BaoLoi(loi), Do);
        }
    }

    private void Dung()
    {
        if (phong != null)
        {
            phong.Dispose();
            phong = null;
            if (!IsDisposed) rtbNhatKy.GhiNhatKy("Đã dừng Server.");
        }
        if (IsDisposed) return;
        CapNhatGiaoDien(false);
        lblTieuDeDanhSach.Text = "Client online (0)";
        soChat.DatDanhSach([]);
        CapNhatNutGui();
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
        CapNhatNutGui();
    }

    private void CapNhatNutGui()
    {
        bool bat = phong != null && soChat.DangChon != null;
        txtTinNhan.Enabled = bat;
        btnGuiTin.Enabled = bat;
    }

    private void CapNhatDanhSach(string[] online)
    {
        if (IsDisposed) return;
        lblTieuDeDanhSach.Text = $"Client online ({online.Length})";
        soChat.DatDanhSach([TatCaClient, .. online]);
        CapNhatNutGui();
    }

    private void NhanTinTuClient(string tu, string noiDung)
    {
        if (IsDisposed) return;
        soChat.ThemTin(tu, tu, noiDung, cuaMinh: false);
    }

    private async Task ThucHienGuiAsync()
    {
        string? dich = soChat.DangChon;
        string noiDung = txtTinNhan.Text.Trim();
        if (phong == null || dich == null || string.IsNullOrEmpty(noiDung)) return;
        txtTinNhan.Clear();
        await GuiTinAsync(dich, noiDung);
        txtTinNhan.Focus();
    }

    private async Task GuiTinAsync(string den, string noiDung)
    {
        if (phong == null) return;
        try
        {
            if (den == TatCaClient)
            {
                int soNguoi = await phong.GuiTatCaTuServerAsync(noiDung);
                if (soNguoi == 0)
                {
                    rtbNhatKy.GhiNhatKy("Chưa có Client nào online để gửi tin nhắn chung.", Phu);
                    return;
                }
                soChat.ThemTin(TatCaClient, $"Bạn (Server -> Tất cả {soNguoi} Client)", noiDung, cuaMinh: true);
                return;
            }

            await phong.GuiTuServerAsync(den, noiDung);
            soChat.ThemTin(den, "Bạn (Server)", noiDung, cuaMinh: true);
        }
        catch (Exception loi)
        {
            rtbNhatKy.GhiNhatKy($"Không gửi được cho {den}: {KenhTcp.BaoLoi(loi)}", Do);
        }
    }
}
