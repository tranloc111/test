namespace ThucHanh3.Bai2;

// Quản lý danh sách đối tác, số tin chưa đọc và lịch sử hội thoại cho các control chuẩn WinForms.
internal sealed class SoChat
{
    private readonly ListBox danhSach;
    private readonly RichTextBox khungChat;
    private readonly Label tieuDeChat;
    private readonly List<string> danhSachGoc = new();
    private readonly Dictionary<string, List<(DateTime Gio, string Tu, string NoiDung, bool CuaMinh)>> lichSu =
        new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, int> chuaDoc = new(StringComparer.OrdinalIgnoreCase);

    public string? DangChon
    {
        get
        {
            int idx = danhSach.SelectedIndex;
            return idx >= 0 && idx < danhSachGoc.Count ? danhSachGoc[idx] : null;
        }
    }

    public SoChat(ListBox danhSach, RichTextBox khungChat, Label tieuDeChat)
    {
        this.danhSach = danhSach;
        this.khungChat = khungChat;
        this.tieuDeChat = tieuDeChat;
    }

    public void KhiDoiMucChon()
    {
        string? chon = DangChon;
        if (chon != null && chuaDoc.Remove(chon))
            CapNhatNhanDanhSach();
        HienThiHoiThoai();
    }

    public void DatDanhSach(IEnumerable<string> mucMoi)
    {
        string? truoc = DangChon;
        danhSachGoc.Clear();
        danhSachGoc.AddRange(mucMoi);

        danhSach.BeginUpdate();
        try
        {
            danhSach.Items.Clear();
            foreach (string ten in danhSachGoc)
                danhSach.Items.Add(NhanMuc(ten));

            if (truoc != null)
            {
                int idx = -1;
                for (int i = 0; i < danhSachGoc.Count; i++)
                {
                    if (!danhSachGoc[i].Equals(truoc, StringComparison.OrdinalIgnoreCase)) continue;
                    idx = i;
                    break;
                }
                if (idx >= 0) danhSach.SelectedIndex = idx;
            }
            if (danhSach.SelectedIndex < 0 && danhSachGoc.Count > 0)
                danhSach.SelectedIndex = 0;
        }
        finally { danhSach.EndUpdate(); }

        if (DangChon != null && chuaDoc.Remove(DangChon))
            CapNhatNhanDanhSach();
        HienThiHoiThoai();
    }

    public void ThemTin(string doiTac, string nguoiGui, string noiDung, bool cuaMinh)
    {
        if (!lichSu.TryGetValue(doiTac, out var ds))
            lichSu[doiTac] = ds = new();

        var muc = (DateTime.Now, nguoiGui, noiDung, cuaMinh);
        ds.Add(muc);

        if (DangChon != null && DangChon.Equals(doiTac, StringComparison.OrdinalIgnoreCase))
        {
            khungChat.ChenTinChat(muc.Item1, muc.nguoiGui, muc.noiDung, muc.cuaMinh);
        }
        else if (!cuaMinh)
        {
            chuaDoc[doiTac] = chuaDoc.GetValueOrDefault(doiTac) + 1;
            CapNhatNhanDanhSach();
        }
    }

    private string NhanMuc(string ten)
    {
        if (chuaDoc.TryGetValue(ten, out int dem) && dem > 0)
        {
            return $"{ten} ({dem})";
        }
        return ten;
    }

    private void CapNhatNhanDanhSach()
    {
        int chon = danhSach.SelectedIndex;
        danhSach.BeginUpdate();
        try
        {
            for (int i = 0; i < danhSachGoc.Count && i < danhSach.Items.Count; i++)
            {
                string nhan = NhanMuc(danhSachGoc[i]);
                if (!Equals(danhSach.Items[i], nhan))
                    danhSach.Items[i] = nhan;
            }
            if (chon >= 0 && chon < danhSach.Items.Count && danhSach.SelectedIndex != chon)
                danhSach.SelectedIndex = chon;
        }
        finally { danhSach.EndUpdate(); }
    }

    private void HienThiHoiThoai()
    {
        string? dich = DangChon;
        khungChat.Clear();
        if (dich == null)
        {
            tieuDeChat.Text = "Chưa chọn đối tác trò chuyện.";
            return;
        }

        tieuDeChat.Text = dich == "Tất cả Client"
            ? "Đang chat với Tất cả Client (gửi đồng loạt)"
            : $"Đang chat với {dich}";

        if (!lichSu.TryGetValue(dich, out var ds)) return;
        foreach (var muc in ds)
            khungChat.ChenTinChat(muc.Gio, muc.Tu, muc.NoiDung, muc.CuaMinh);
    }
}
