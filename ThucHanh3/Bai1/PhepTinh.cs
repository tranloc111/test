using System.Globalization;

namespace ThucHanh3.Bai1;

internal record YeuCau(string Lenh, string A = "", string Phep = "", string B = "");
internal record KetQua(bool ThanhCong, string NoiDung);

// Chỉ Server gọi lớp này. Client chỉ gửi dữ liệu rồi hiển thị câu trả lời.
internal static class PhepTinh
{
    public static KetQua XuLy(YeuCau tin)
    {
        switch (tin.Lenh)
        {
            case "TIN":
                if (string.IsNullOrWhiteSpace(tin.A) || tin.A.Length > 2000)
                    return new(false, "Nhập tin nhắn từ 1 đến 2.000 ký tự.");
                return new(true, $"Đã nhận {tin.A.Length} ký tự • {tin.A}");
            case "TINH":
                return Tinh(tin.A, tin.Phep, tin.B);
            case "SO":
                if (!int.TryParse(tin.A, out int n))
                    return new(false, "Nhập số nguyên từ -2147483648 đến 2147483647.");
                string chanLe = n % 2 == 0 ? "chẵn" : "lẻ";
                string nguyenTo = LaNguyenTo(n) ? "là số nguyên tố" : "không phải số nguyên tố";
                return new(true, $"{n} là số {chanLe} và {nguyenTo}.");
            case "PING":
                return new(true, "PONG • Máy chủ đang hoạt động.");
            default:
                return new(false, "Chức năng không hợp lệ.");
        }
    }

    private static bool DocSo(string s, out decimal so)
    {
        // Chấp nhận cả 2,5 và 2.5. Không dùng dấu phân cách hàng nghìn.
        return decimal.TryParse(s.Trim().Replace(',', '.'),
            NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign,
            CultureInfo.InvariantCulture, out so);
    }

    private static KetQua Tinh(string dau, string phep, string cuoi)
    {
        if (!DocSo(dau, out decimal a) || !DocSo(cuoi, out decimal b))
            return new(false, "Cần nhập hai số hợp lệ.");
        if (phep == "/" && b == 0) return new(false, "Không thể chia cho 0.");
        try
        {
            decimal kq;
            switch (phep)
            {
                case "+": kq = a + b; break;
                case "-": kq = a - b; break;
                case "*": kq = a * b; break;
                case "/": kq = a / b; break;
                default: return new(false, "Chỉ hỗ trợ +, -, * và /.");
            }
            return new(true, $"{a:G29} {phep} {b:G29} = {kq:G29}");
        }
        catch (OverflowException) { return new(false, "Kết quả vượt giới hạn kiểu decimal."); }
    }

    private static bool LaNguyenTo(int n)
    {
        if (n < 2) return false;
        // Dừng ở căn bậc hai. Ép sang long để i * i không bị tràn số.
        for (int i = 2; (long)i * i <= n; i++)
            if (n % i == 0) return false;
        return true;
    }
}
