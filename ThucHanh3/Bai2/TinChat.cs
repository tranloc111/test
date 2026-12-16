namespace ThucHanh3.Bai2;

// Server luôn tự điền Tu dựa trên kết nối đã đăng ký.
internal record TinChat(string Loai, string Den = "", string NoiDung = "", string Tu = "",
    string[]? DanhSach = null, Guid Ma = default, string TenTep = "", long KichThuoc = 0,
    byte[]? DuLieu = null)
{
    public const int CoKhoi = 32 * 1024;

    public static bool TenHopLe(string ten) => !string.IsNullOrWhiteSpace(ten) && ten.Length <= 24 &&
        !ten.Equals("Server", StringComparison.OrdinalIgnoreCase) &&
        !ten.Equals("Tất cả", StringComparison.OrdinalIgnoreCase) &&
        !ten.Equals("Tất cả Client", StringComparison.OrdinalIgnoreCase) &&
        ten.All(c => char.IsLetterOrDigit(c) || c is ' ' or '_' or '-');

    public bool TepHopLe() => Ma != Guid.Empty && KichThuoc >= 0 &&
        !string.IsNullOrWhiteSpace(TenTep) && TenTep.Length <= 255 && TenTep != "." && TenTep != ".." &&
        TenTep.IndexOfAny(Path.GetInvalidFileNameChars()) < 0;
}
