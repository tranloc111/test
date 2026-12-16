using System.Net;
using System.Net.Sockets;

namespace ThucHanh3.Chung;

// Mỗi lần bật Server tạo một đối tượng mới. Các hàm phía giao diện chạy trên
// luồng WinForms. Trong lúc await chờ mạng, các kết nối khác vẫn được phục vụ.
internal sealed class MayChuTcp : IDisposable
{
    private readonly TcpListener listener;
    private readonly HashSet<KenhTcp> cacKenh = new();
    private readonly string bai;
    private readonly Func<KenhTcp, Task> phucVu;
    private readonly Action<string> ghi;
    private readonly int gioiHan;
    private bool daDung;

    public MayChuTcp(int cong, bool lan, string bai, Func<KenhTcp, Task> phucVu, Action<string> ghi,
        int gioiHan = 128 * 1024)
    {
        this.bai = bai;
        this.phucVu = phucVu;
        this.ghi = ghi;
        this.gioiHan = gioiHan;
        listener = new TcpListener(lan ? IPAddress.Any : IPAddress.Loopback, cong);
        listener.ExclusiveAddressUse = true;
        listener.Start();
        _ = ChoKetNoiAsync();
    }

    private async Task ChoKetNoiAsync()
    {
        while (!daDung)
        {
            try
            {
                var socket = await listener.AcceptTcpClientAsync();
                if (daDung || cacKenh.Count >= 64) socket.Dispose();
                else _ = PhucVuMotKhachAsync(new KenhTcp(socket, gioiHan));
            }
            catch (Exception loi)
            {
                if (daDung) break;
                ghi(KenhTcp.BaoLoi(loi));
                await Task.Delay(500);
            }
        }
    }

    private async Task PhucVuMotKhachAsync(KenhTcp kenh)
    {
        cacKenh.Add(kenh);
        try
        {
            await kenh.GuiAsync(bai);
            await phucVu(kenh);
        }
        catch (EndOfStreamException) { } // Client đóng cửa sổ bình thường.
        catch (Exception loi)
        {
            if (!daDung) ghi(KenhTcp.BaoLoi(loi));
        }
        finally
        {
            cacKenh.Remove(kenh);
            kenh.Dispose();
        }
    }

    public void Dispose()
    {
        daDung = true;
        listener.Stop();
        foreach (var kenh in cacKenh.ToArray()) kenh.Dispose();
    }
}
