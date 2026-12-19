namespace ThucHanh3.Bai2;

// Mỗi Client có một kết nối và tên riêng. Server chỉ chuyển tiếp tin tới đúng người nhận.
internal sealed class PhongChat : IDisposable
{
    private readonly MayChuTcp server;
    private readonly Dictionary<string, KenhTcp> online = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<Guid, LuotGui> dangTruyen = new();
    private readonly Action<string[]> capNhat;
    private readonly Action<string, string> nhanTin;
    private readonly Action<string> ghi;
    private bool daDung;

    public PhongChat(int cong, bool lan, Action<string[]> capNhat, Action<string, string> nhanTin,
        Action<string> ghi)
    {
        this.capNhat = capNhat;
        this.nhanTin = nhanTin;
        this.ghi = ghi;
        server = new MayChuTcp(cong, lan, "TH2", PhucVuAsync, ghi);
    }

    private async Task PhucVuAsync(KenhTcp kenh)
    {
        using var han = new CancellationTokenSource(TimeSpan.FromSeconds(10));
        var chao = await kenh.NhanAsync<TinChat>(han.Token);
        string ten = chao.NoiDung.Trim().Normalize();
        if (chao.Loai != "VAO" || !TinChat.TenHopLe(ten) || online.ContainsKey(ten))
        {
            await kenh.GuiAsync(new TinChat("LOI", NoiDung: "Tên không hợp lệ hoặc đã có người dùng. Hãy chọn tên khác."));
            return;
        }

        online.Add(ten, kenh);
        try
        {
            await kenh.GuiAsync(new TinChat("OK", NoiDung: ten));
            if (daDung) return;
            ghi($"{ten} đã vào từ {kenh.DiaChi}.");
            await PhatDanhSachAsync();
            while (!daDung)
            {
                var tin = await kenh.NhanAsync<TinChat>();
                if (daDung) return;
                await XuLyAsync(tin with { Tu = ten }, kenh);
            }
        }
        finally
        {
            online.Remove(ten);
            if (!daDung)
            {
                ghi($"{ten} đã rời phòng.");
                foreach (var (ma, luot) in dangTruyen.ToArray())
                {
                    if (!luot.CoMat(ten)) continue;
                    dangTruyen.Remove(ma);
                    string conLai = ten == luot.Gui ? luot.Nhan : luot.Gui;
                    if (online.TryGetValue(conLai, out var dich))
                        await GuiNeuConAsync(dich, new TinChat("HUY", Tu: ten, Ma: ma, NoiDung: "Đối tác đã ngắt kết nối."));
                }
                await PhatDanhSachAsync();
            }
        }
    }

    private async Task PhatDanhSachAsync()
    {
        if (daDung) return;
        string[] ten = online.Keys.ToArray();
        Array.Sort(ten);
        capNhat(ten);
        var ds = new TinChat("DANH_SACH", DanhSach: ten);
        KenhTcp[] cacKenh = online.Values.ToArray();
        var cacViec = new Task[cacKenh.Length];
        for (int i = 0; i < cacKenh.Length; i++)
        {
            cacViec[i] = GuiNeuConAsync(cacKenh[i], ds);
        }
        await Task.WhenAll(cacViec);
    }

    // Khi một kết nối hỏng, chỉ đóng kết nối đó. Vòng nhận của nó sẽ cập nhật danh sách.
    private static async Task GuiNeuConAsync(KenhTcp kenh, TinChat tin)
    {
        try { await kenh.GuiAsync(tin); }
        catch (Exception) { kenh.Dispose(); }
    }

    public Task GuiTuServerAsync(string den, string noiDung)
    {
        if (!online.TryGetValue(den, out var kenh)) throw new IOException("Client đã rời phòng.");
        return kenh.GuiAsync(new TinChat("CHAT", den, noiDung, "Server"));
    }

    public async Task<int> GuiTatCaTuServerAsync(string noiDung)
    {
        var danhSach = online.Values.ToArray();
        if (danhSach.Length == 0) return 0;
        var tin = new TinChat("CHAT", "Tất cả", noiDung, "Server");
        var cacViec = new Task[danhSach.Length];
        for (int i = 0; i < danhSach.Length; i++)
        {
            cacViec[i] = GuiNeuConAsync(danhSach[i], tin);
        }
        await Task.WhenAll(cacViec);
        return danhSach.Length;
    }

    private async Task XuLyAsync(TinChat tin, KenhTcp nguon)
    {
        if (tin.Loai == "CHAT")
        {
            if (string.IsNullOrWhiteSpace(tin.NoiDung) || tin.NoiDung.Length > 4000) return;
            if (tin.Den == "Server") nhanTin(tin.Tu, tin.NoiDung);
            else if (online.TryGetValue(tin.Den, out var dich))
                await GuiNeuConAsync(dich, new TinChat("CHAT", tin.Den, tin.NoiDung, tin.Tu));
            else await nguon.GuiAsync(new TinChat("LOI", NoiDung: "Người nhận đã rời phòng."));
            return;
        }
        await ChuyenTepAsync(tin, nguon);
    }

    private sealed class LuotGui(string gui, string nhan, long kichThuoc)
    {
        public readonly string Gui = gui, Nhan = nhan;
        public long ConLai = kichThuoc;
        public bool DaDongY, DaGuiHet;
        public bool CoMat(string ten)
        {
            return Gui == ten || Nhan == ten;
        }
    }

    private async Task ChuyenTepAsync(TinChat tin, KenhTcp nguon)
    {
        // Chỉ cho truyền sau khi người nhận đồng ý. Mỗi lượt gắn với đúng một cặp Client.
        if (tin.Loai == "MOI")
        {
            bool coLuotTruyenLienQuan = false;
            foreach (var luotDangChay in dangTruyen.Values)
            {
                if (!luotDangChay.CoMat(tin.Tu) && !luotDangChay.CoMat(tin.Den)) continue;
                coLuotTruyenLienQuan = true;
                break;
            }

            bool nguoiNhanDangOnline = online.Keys.Contains(tin.Den, StringComparer.Ordinal);
            if (!tin.TepHopLe() || tin.Tu == tin.Den || !nguoiNhanDangOnline ||
                dangTruyen.ContainsKey(tin.Ma) || coLuotTruyenLienQuan)
            {
                await nguon.GuiAsync(new TinChat("HUY", Ma: tin.Ma, NoiDung: "Người nhận đang bận, đã rời hoặc tên tệp không hợp lệ."));
                return;
            }
            dangTruyen.Add(tin.Ma, new LuotGui(tin.Tu, tin.Den, tin.KichThuoc));
        }
        if (!dangTruyen.TryGetValue(tin.Ma, out var luot) || !luot.CoMat(tin.Tu)) return;
        bool benGui = tin.Tu == luot.Gui;
        string den = benGui ? luot.Nhan : luot.Gui;
        if (tin.Den != den || !online.TryGetValue(den, out var dich)) return;
        switch (tin.Loai)
        {
            case "MOI": break;
            case "DONG_Y" when !benGui && !luot.DaDongY:
                luot.DaDongY = true;
                break;
            case "KHOI" when benGui && luot.DaDongY && !luot.DaGuiHet:
                if (tin.DuLieu == null || tin.DuLieu.Length is 0 or > TinChat.CoKhoi || tin.DuLieu.Length > luot.ConLai)
                    throw new InvalidDataException("Kích thước khối tệp không hợp lệ.");
                luot.ConLai -= tin.DuLieu.Length;
                break;
            case "HET" when benGui && luot.DaDongY && luot.ConLai == 0 && !luot.DaGuiHet:
                luot.DaGuiHet = true;
                break;
            case "DA_LUU" when !benGui && luot.DaGuiHet:
            case "HUY":
                dangTruyen.Remove(tin.Ma);
                break;
            default: return;
        }
        await GuiNeuConAsync(dich, tin);
    }

    public void Dispose()
    {
        daDung = true;
        server.Dispose();
        dangTruyen.Clear();
    }
}
