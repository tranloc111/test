global using static ThucHanh3.Chung.GiaoDien;
using System.Net.NetworkInformation;
using System.Net.Sockets;

namespace ThucHanh3.Chung;

// Các hàm tiện ích dùng chung cho giao diện và mạng LAN.
internal static class GiaoDien
{
    public static readonly Color Nen = Color.FromArgb(241, 246, 249);
    public static readonly Color Muc = Color.FromArgb(17, 42, 63);
    public static readonly Color Phu = Color.FromArgb(79, 101, 120);
    public static readonly Color Xanh = Color.FromArgb(0, 118, 105);
    public static readonly Color Nhat = Color.FromArgb(222, 246, 240);
    public static readonly Color Bac = Color.FromArgb(215, 226, 233);
    public static readonly Color Do = Color.FromArgb(176, 50, 63);
    public static readonly Color Bia = Color.FromArgb(16, 42, 63);

    private static readonly string[] TuKhoaAo =
    [
        "virtual", "vmware", "virtualbox", "vbox", "hyper-v",
        "vethernet", "wsl", "docker", "loopback", "tunnel", "tap", "teredo"
    ];

    public static void GanBieuTuong(Form f)
    {
        try
        {
            var icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            if (icon != null) f.Icon = icon;
        }
        catch (Exception) { }
    }

    public static void GhiNhatKy(this RichTextBox rtb, string noiDung, Color? mau = null)
    {
        if (rtb.IsDisposed || rtb.Disposing) return;
        if (rtb.TextLength > 80000)
        {
            rtb.Select(0, 20000);
            rtb.SelectedText = "";
        }
        rtb.Select(rtb.TextLength, 0);
        rtb.SelectionColor = Phu;
        rtb.AppendText($"{DateTime.Now:HH:mm:ss}    ");
        rtb.SelectionColor = mau ?? Muc;
        rtb.AppendText(noiDung + "\n");
        rtb.ScrollToCaret();
    }

    public static void ChenTinChat(this RichTextBox rtb, DateTime gio, string nguoiGui, string noiDung, bool cuaMinh)
    {
        if (rtb.IsDisposed || rtb.Disposing) return;
        rtb.Select(rtb.TextLength, 0);
        rtb.SelectionFont = new Font(rtb.Font, FontStyle.Bold);
        rtb.SelectionColor = cuaMinh ? Xanh : Muc;
        rtb.AppendText($"[{gio:HH:mm:ss}] {nguoiGui}\n");

        rtb.SelectionFont = new Font(rtb.Font, FontStyle.Regular);
        rtb.SelectionColor = Muc;
        rtb.AppendText(noiDung + "\n\n");
        rtb.ScrollToCaret();
    }

    public static string DiaChiLan()
    {
        var ds = CacDiaChiLan();
        return ds.Count > 0 ? ds[0].Ip : "127.0.0.1";
    }

    public static List<(string Ip, string TenCard)> CacDiaChiLan()
    {
        var ketQua = new List<(string Ip, string TenCard)>();
        try
        {
            var danhSach = NetworkInterface.GetAllNetworkInterfaces()
                .Where(x => x.OperationalStatus == OperationalStatus.Up &&
                            x.NetworkInterfaceType != NetworkInterfaceType.Loopback)
                .OrderBy(x => LaCardAo(x) ? 1 : 0)
                .ThenByDescending(x => x.GetIPProperties().GatewayAddresses.Count > 0)
                .ThenBy(x => x.NetworkInterfaceType is NetworkInterfaceType.Ethernet or NetworkInterfaceType.Wireless80211 ? 0 : 1);

            foreach (var card in danhSach)
            {
                foreach (var ip in card.GetIPProperties().UnicastAddresses)
                {
                    if (ip.Address.AddressFamily == AddressFamily.InterNetwork)
                        ketQua.Add((ip.Address.ToString(), card.Name));
                }
            }
        }
        catch (NetworkInformationException) { }
        return ketQua;
    }

    private static bool LaCardAo(NetworkInterface card)
    {
        string moTa = $"{card.Name} {card.Description}".ToLowerInvariant();
        return TuKhoaAo.Any(k => moTa.Contains(k));
    }
}
