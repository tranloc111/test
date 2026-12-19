using System.Security.Cryptography;

namespace ThucHanh3.Bai2;

// Mỗi cửa sổ có tối đa một lượt gửi hoặc nhận. Không đọc cả tệp vào RAM.
internal sealed class TruyenTep : IDisposable
{
    private readonly KenhTcp kenh;
    private readonly Func<TinChat, string?> chonNoiLuu;
    private readonly Action<string, int> bao;
    private Guid ma;
    private string doiTac = "", ten = "", tam = "", dich = "";
    private FileStream? tep;
    private IncrementalHash? bam;
    private long tong, daTruyen;
    private bool laBenGui;
    public bool DangBan
    {
        get
        {
            return ma != Guid.Empty;
        }
    }

    public TruyenTep(KenhTcp kenh, Func<TinChat, string?> chonNoiLuu, Action<string, int> bao)
    {
        this.kenh = kenh;
        this.chonNoiLuu = chonNoiLuu;
        this.bao = bao;
    }

    public async Task MoiAsync(string nguoiNhan, string duongDan)
    {
        if (DangBan) return;
        try
        {
            tep = File.OpenRead(duongDan);
            tong = tep.Length;
            ten = Path.GetFileName(duongDan);
            doiTac = nguoiNhan;
            ma = Guid.NewGuid();
            laBenGui = true;
            bao($"Đang chờ {doiTac} nhận {ten}…", 0);
            await kenh.GuiAsync(new TinChat("MOI", doiTac, Ma: ma, TenTep: ten, KichThuoc: tong));
        }
        catch (Exception loi) { KetThuc(KenhTcp.BaoLoi(loi)); }
    }

    public async Task NhanAsync(TinChat tin)
    {
        if (tin.Loai == "MOI")
        {
            if (DangBan || !tin.TepHopLe())
            {
                await kenh.GuiAsync(new TinChat("HUY", tin.Tu, "Không thể nhận tệp.", Ma: tin.Ma));
                return;
            }
            ma = tin.Ma;
            doiTac = tin.Tu;
            ten = tin.TenTep;
            tong = tin.KichThuoc;
            laBenGui = false;
        }
        if (!DangBan || ma != tin.Ma || (tin.Tu != doiTac && tin.Loai != "HUY")) return;
        try
        {
            switch (tin.Loai)
            {
                case "MOI":
                    // Người nhận tự chọn đích. Chỉ thay thế tệp đích sau khi kiểm tra xong.
                    string? noiLuu = chonNoiLuu(tin);
                    if (ma != tin.Ma) return;
                    if (noiLuu == null) { await HuyAsync("Đã từ chối nhận tệp."); return; }
                    dich = noiLuu;
                    string duongDanTam = Path.Combine(Path.GetDirectoryName(dich)!, $".{Guid.NewGuid():N}.part");
                    tep = new FileStream(duongDanTam, FileMode.CreateNew, FileAccess.Write, FileShare.None);
                    tam = duongDanTam;
                    bam = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
                    bao($"Đang nhận {ten}…", 0);
                    await kenh.GuiAsync(new TinChat("DONG_Y", doiTac, Ma: ma));
                    break;
                case "DONG_Y" when laBenGui && tep != null:
                    // Để vòng nhận vẫn đọc được chat và yêu cầu hủy trong lúc gửi.
                    _ = GuiCacKhoiAsync(ma, tep);
                    break;
                case "KHOI" when !laBenGui && tep != null:
                    if (tin.DuLieu == null || tin.DuLieu.Length is 0 or > TinChat.CoKhoi ||
                        tin.DuLieu.Length > tong - daTruyen)
                        throw new InvalidDataException("Khối dữ liệu không đúng kích thước.");
                    await tep.WriteAsync(tin.DuLieu);
                    if (ma != tin.Ma) return;
                    bam!.AppendData(tin.DuLieu);
                    TienDo(tin.DuLieu.Length);
                    break;
                case "HET" when !laBenGui && tep != null:
                    tep.Dispose();
                    if (daTruyen != tong || Convert.ToHexString(bam!.GetHashAndReset()) != tin.NoiDung)
                        throw new InvalidDataException("Nội dung tệp không khớp. Đã hủy bản tạm.");
                    File.Move(tam, dich, true);
                    tam = "";
                    var xacNhan = new TinChat("DA_LUU", doiTac, Ma: ma);
                    KetThuc($"Đã lưu và kiểm tra SHA-256 • {dich}", 100);
                    await kenh.GuiAsync(xacNhan);
                    break;
                case "DA_LUU" when laBenGui:
                    KetThuc($"{doiTac} đã lưu và kiểm tra {ten}.", 100);
                    break;
                case "HUY":
                    KetThuc(string.IsNullOrEmpty(tin.NoiDung) ? "Đã hủy truyền tệp." : tin.NoiDung);
                    break;
            }
        }
        catch (Exception loi)
        {
            if (ma == tin.Ma) await HuyAsync(KenhTcp.BaoLoi(loi));
        }
    }

    private async Task GuiCacKhoiAsync(Guid id, FileStream doc)
    {
        try
        {
            using var sha = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
            byte[] boDem = new byte[TinChat.CoKhoi];
            while (ma == id)
            {
                int n = await doc.ReadAsync(boDem);
                if (ma != id) return;
                if (n == 0) break;
                sha.AppendData(boDem, 0, n);
                await kenh.GuiAsync(new TinChat("KHOI", doiTac, Ma: id, DuLieu: boDem[..n]));
                if (ma != id) return;
                TienDo(n);
                await Task.Yield();
            }
            if (ma != id) return;
            doc.Dispose();
            tep = null;
            bao("Đã gửi hết. Đang chờ xác nhận lưu tệp…", 100);
            string maBam = Convert.ToHexString(sha.GetHashAndReset());
            await kenh.GuiAsync(new TinChat("HET", doiTac, maBam, Ma: id));
        }
        catch (Exception loi) { if (ma == id) await HuyAsync(KenhTcp.BaoLoi(loi)); }
    }

    private void TienDo(int n)
    {
        daTruyen += n;
        int phanTram = (int)(100.0 * daTruyen / tong);
        bao($"{(laBenGui ? "Gửi" : "Nhận")} {ten} • {phanTram}%", phanTram);
    }

    public async Task HuyAsync(string lyDo = "Đã hủy truyền tệp.")
    {
        if (!DangBan) return;
        var tin = new TinChat("HUY", doiTac, "Đối tác đã hủy truyền tệp.", Ma: ma);
        KetThuc(lyDo);
        try { await kenh.GuiAsync(tin); }
        catch (Exception) { kenh.Dispose(); }
    }

    private void KetThuc(string thongBao, int muc = 0)
    {
        Dispose();
        bao(thongBao, muc);
    }

    public void Dispose()
    {
        ma = Guid.Empty;
        daTruyen = 0;
        tep?.Dispose();
        tep = null;
        bam?.Dispose();
        bam = null;
        if (tam == "") return;
        try { File.Delete(tam); }
        catch (IOException) { bao($"Chưa xóa được tệp tạm {tam}.", 0); }
        catch (UnauthorizedAccessException) { bao($"Không có quyền xóa tệp tạm {tam}.", 0); }
        tam = "";
    }
}
