namespace ThucHanh3.Bai2;

// Server luôn tự điền Tu dựa trên kết nối đã đăng ký.
internal record TinChat(string Loai, string Den = "", string NoiDung = "", string Tu = "",
    string[]? DanhSach = null, Guid Ma = default, string TenTep = "", long KichThuoc = 0,
    byte[]? DuLieu = null)
{
    public const int CoKhoi = 32 * 1024;

    public static bool TenHopLe(string ten)
    {
        if (string.IsNullOrWhiteSpace(ten)) return false;
        if (ten.Length > 24) return false;
        if (ten.Equals("Server", StringComparison.OrdinalIgnoreCase)) return false;
        if (ten.Equals("Tất cả", StringComparison.OrdinalIgnoreCase)) return false;
        if (ten.Equals("Tất cả Client", StringComparison.OrdinalIgnoreCase)) return false;

        foreach (char kyTu in ten)
        {
            bool laChuHoacSo = char.IsLetterOrDigit(kyTu);
            bool laKyTuChoPhep = kyTu is ' ' or '_' or '-';
            if (!laChuHoacSo && !laKyTuChoPhep) return false;
        }
        return true;
    }

    public bool TepHopLe()
    {
        if (Ma == Guid.Empty) return false;
        if (KichThuoc < 0) return false;
        if (string.IsNullOrWhiteSpace(TenTep)) return false;
        if (TenTep.Length > 255) return false;
        if (TenTep == "." || TenTep == "..") return false;
        return TenTep.IndexOfAny(Path.GetInvalidFileNameChars()) < 0;
    }
}
