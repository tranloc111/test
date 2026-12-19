using System.Buffers.Binary;
using System.Net;
using System.Net.Sockets;
using System.Text.Json;

namespace ThucHanh3.Chung;

// Mỗi bản tin gồm 4 byte độ dài và đúng chừng ấy byte JSON UTF-8.
// TCP có thể chia một tin thành nhiều lần đọc hoặc gộp nhiều tin một lần.
internal sealed class KenhTcp : IDisposable
{
    private readonly int gioiHan;
    private readonly TcpClient socket;
    private readonly NetworkStream luong;
    private readonly SemaphoreSlim khoaGui = new(1, 1);
    public string DiaChi { get; }
    public bool DaDong { get; private set; }

    public KenhTcp(TcpClient socket, int gioiHan = 128 * 1024)
    {
        this.socket = socket;
        this.gioiHan = gioiHan;
        socket.NoDelay = true;
        DiaChi = socket.Client.RemoteEndPoint!.ToString()!;
        luong = socket.GetStream();
    }

    public static IPAddress DocIP(string ip)
    {
        ip = ip.Trim();
        if (ip.Equals("localhost", StringComparison.OrdinalIgnoreCase)) return IPAddress.Loopback;
        if (ip.Split('.').Length != 4 || !IPAddress.TryParse(ip, out var diaChi) ||
            diaChi.AddressFamily != AddressFamily.InterNetwork || diaChi.ToString() != ip ||
            diaChi.Equals(IPAddress.Any) || diaChi.GetAddressBytes()[0] >= 224)
            throw new ArgumentException("Nhập IPv4 hợp lệ, ví dụ 127.0.0.1.");
        return diaChi;
    }

    public static async Task<KenhTcp> KetNoiAsync(string ip, int cong, string bai,
        CancellationToken huy = default, int gioiHan = 128 * 1024)
    {
        using var han = CancellationTokenSource.CreateLinkedTokenSource(huy);
        han.CancelAfter(TimeSpan.FromSeconds(6));
        var socket = new TcpClient();
        try
        {
            await socket.ConnectAsync(DocIP(ip), cong, han.Token);
            var kenh = new KenhTcp(socket, gioiHan);
            // Nhận tên dịch vụ trước để báo ngay nếu chọn nhầm cổng giữa các bài.
            if (await kenh.NhanAsync<string>(han.Token) != bai)
                throw new InvalidDataException("Nhầm dịch vụ. Hãy kiểm tra lại cổng của bài.");
            return kenh;
        }
        catch
        {
            socket.Dispose();
            throw;
        }
    }

    public async Task GuiAsync<T>(T tin)
    {
        byte[] duLieu = JsonSerializer.SerializeToUtf8Bytes(tin);
        if (duLieu.Length > gioiHan) throw new InvalidDataException("Bản tin quá dài.");
        byte[] doDai = new byte[4];
        BinaryPrimitives.WriteInt32BigEndian(doDai, duLieu.Length);

        // Nhiều người có thể gửi tới cùng một Client. Không để các tin xen vào nhau.
        await khoaGui.WaitAsync();
        try
        {
            using var han = new CancellationTokenSource(TimeSpan.FromSeconds(15));
            await luong.WriteAsync(doDai, han.Token);
            await luong.WriteAsync(duLieu, han.Token);
        }
        catch
        {
            Dispose();
            throw;
        }
        finally { khoaGui.Release(); }
    }

    public async Task<T> NhanAsync<T>(CancellationToken huy = default) where T : class
    {
        byte[] doDai = new byte[4];
        await luong.ReadExactlyAsync(doDai, huy);
        int n = BinaryPrimitives.ReadInt32BigEndian(doDai);
        if (n <= 0 || n > gioiHan) throw new InvalidDataException("Độ dài bản tin không hợp lệ.");
        byte[] duLieu = new byte[n];
        await luong.ReadExactlyAsync(duLieu, huy);
        return JsonSerializer.Deserialize<T>(duLieu) ?? throw new InvalidDataException("Bản tin rỗng.");
    }

    public void Dispose()
    {
        DaDong = true;
        socket.Dispose();
    }

    public static string BaoLoi(Exception loi)
    {
        if (loi is SocketException socketLoi &&
            socketLoi.SocketErrorCode == SocketError.AddressAlreadyInUse)
        {
            return "Cổng đang được dùng. Hãy dừng Server cũ hoặc chọn cổng khác.";
        }

        if (loi is SocketException loiKetNoi &&
            loiKetNoi.SocketErrorCode == SocketError.ConnectionRefused)
        {
            return "Không kết nối được. Hãy bật Server và kiểm tra IP, cổng.";
        }

        if (loi is OperationCanceledException || loi is TimeoutException)
        {
            return "Đã hết thời gian chờ phản hồi.";
        }

        if (loi is EndOfStreamException || loi is ObjectDisposedException)
        {
            return "Đầu bên kia đã ngắt kết nối.";
        }

        if (loi is JsonException)
        {
            return "Sai định dạng bản tin. Hãy kiểm tra cổng kết nối.";
        }

        if (loi is IOException ioLoi && ioLoi.InnerException is SocketException)
        {
            return "Kết nối TCP bị gián đoạn.";
        }

        return loi.Message;
    }
}
