# Tổng hợp lập trình mạng, socket, bất đồng bộ và RDP trong project

Tài liệu này lần theo những phần mạng trong toàn bộ project Bài 1–3, giải thích mã nguồn tại chỗ và nối từng đoạn với nơi gọi nó. Mỗi mục đưa code lên trước, rồi giải thích vị trí, mục đích, kiểu trả về và quan hệ với các phần khác ngay bên dưới.

Project có ba dịch vụ TCP tự xây dựng: tính toán/yêu cầu–đáp ứng ở Bài 1, chat/truyền tệp ở Bài 2, và agent điều khiển hệ thống ở Bài 3. Bài 3 còn có một kết nối Remote Desktop (RDP) riêng do Microsoft RDP Client Control đảm nhiệm. Phần lớn I/O mạng dùng `async/await`; mã nguồn không tạo một `Thread` riêng cho từng Client.

## 1. Slide được đối chiếu

| Tài liệu trong `slide/` | Nội dung dùng để đối chiếu |
| --- | --- |
| `Chương 1_K64_LTM.pdf` | IPC, mô hình OSI/TCP/IP, IP và cổng, Client/Server, thư viện mạng .NET. |
| `Chương 2_K64_LTM.pdf` | Socket, TCP stream và UDP datagram, mô hình Master/Slave và Worker, đồng bộ dữ liệu. |
| `Chương 2_LTM.pdf` | Các lớp socket .NET, `TcpClient`, `TcpListener`, `NetworkStream`, async/await, thread pool, xử lý lỗi và tài nguyên. |
| `Chương 3_K64_LTM-v3.pdf` và `Chuong 3_LTM.pdf` | ICMP, SMTP, HTTP và FTP. Đây là kiến thức giao thức ứng dụng; project không cài đặt các giao thức này. |
| `Chuong 4_LTM.pdf` | Kiến trúc Console–Agent, định dạng lệnh, framing TCP, truyền tệp/SHA-256, TLS, xác thực và ghi log. |

Trong phần giải thích bên dưới, các nội dung slide được dùng để làm rõ cách project hoạt động. Những giao thức có trong slide nhưng không có mã nguồn trong project được nêu riêng để tránh nhầm chúng với TCP/RDP đang dùng.

## 2. Mô hình mạng của project

### 2.1. Lớp nào làm việc gì?

| Lớp/khái niệm | Vai trò | Trong project |
| --- | --- | --- |
| IP | Định tuyến dữ liệu tới máy đích. | Bài 1/2/Agent dùng IPv4; Server bind vào `127.0.0.1` hoặc `IPAddress.Any`. |
| Port | Chọn dịch vụ đang nghe trên một máy. | Bài 1 mặc định `9001`, Bài 2 `9002`, Agent TCP `9003`, RDP `3389`. |
| TCP | Cung cấp kết nối dạng luồng byte tin cậy, có thứ tự. | `TcpClient`, `TcpListener`, `NetworkStream` trong `KenhTcp` và `MayChuTcp`. |
| Giao thức ứng dụng | Định nghĩa ý nghĩa từng bản tin. | JSON `YeuCau`/`KetQua`, `TinChat`, `TinDieuKhien`; mã loại tin như `CHAT`, `LENH`, `KHOI`. |
| RDP | Giao thức Remote Desktop của Windows. | Microsoft RDP Client Control trong `ManHinhRdp`; tách khỏi giao thức Agent TCP tự viết. |

Socket là điểm cuối giao tiếp mà chương trình dùng để gửi/nhận. IP cùng port xác định điểm cuối của dịch vụ: IP chọn máy, port chọn dịch vụ trên máy. Project dùng lớp hỗ trợ mức cao `TcpClient`/`TcpListener`, không thao tác trực tiếp với lớp `Socket` mức thấp.

### 2.2. TCP không giữ ranh giới của bản tin

TCP chỉ chuyển một luồng byte. Nếu bên gửi gọi `WriteAsync` hai lần, bên nhận có thể đọc thành nhiều mảnh hoặc nhận dữ liệu của hai lần ghi trong cùng một lần đọc. Vì vậy, project tự đặt khung bản tin: **4 byte độ dài theo thứ tự byte big-endian, tiếp theo là đúng số byte JSON UTF-8 đó**.

Đây là framing của giao thức ứng dụng do project định nghĩa; không phải một tính năng tự chia bản tin của TCP. Slide Chương 4 cũng nêu cách đóng khung bằng tiền tố độ dài 4 byte.

### 2.3. TCP và UDP trong phạm vi project

TCP phù hợp với chat, lệnh và tệp vì dữ liệu cần đến đủ và đúng thứ tự. UDP gửi từng datagram độc lập, ít bảo đảm hơn và thường dùng khi độ trễ thấp quan trọng hơn việc nhận đủ mọi gói. Slide có giới thiệu `UdpClient`, nhưng không có lớp nào trong project sử dụng `UdpClient` hoặc UDP socket. RDP dùng client Windows của Microsoft; project không tự triển khai UDP cho RDP.

## 3. Luồng gọi tổng quát

```text
Bài 1
FormChinh → mở FormServer1 → FormServer1.Bat()
  → MayChuTcp.AcceptTcpClientAsync()
  → KenhTcp nhận YeuCau → PhepTinh.XuLy() → gửi KetQua
FormClient1 → KenhTcp.KetNoiAsync() → gửi YeuCau → đọc KetQua

Bài 2
FormServer2.Bat() → PhongChat → MayChuTcp
FormClient2 → kết nối, gửi VAO → PhongChat đăng ký tên
  → CHAT được chuyển tới người nhận; tệp đi theo MOI/DONG_Y/KHOI/HET/DA_LUU

Bài 3: Agent TCP
ControllerPanel → KenhTcp.KetNoiAsync("TH3-RDP-1") → AgentPanel
  → nhận TinDieuKhien → chạy lệnh được hỗ trợ / bật tắt keylog → gửi kết quả

Bài 3: Desktop RDP (kết nối độc lập)
ControllerPanel.KetNoiRdp() → ManHinhRdp.KetNoi()
  → Microsoft RDP Client Control → Windows Remote Desktop trên máy đích
```

`MayChuTcp` và `KenhTcp` là phần dùng chung. Ba bài truyền các kiểu dữ liệu và mã nhận diện dịch vụ khác nhau qua cùng một cách framing TCP.

## 4. Địa chỉ, cổng và phạm vi lắng nghe

### 4.1. Cấu hình mặc định trên giao diện

```csharp
// FormChinh.Designer.cs
numCong1.Value = new decimal(new int[] { 9001, 0, 0, 0 });
txtIp1.Text = "127.0.0.1";

numCong2.Value = new decimal(new int[] { 9002, 0, 0, 0 });
txtIp2.Text = "127.0.0.1";
```

**Vị trí:** [`FormChinh.Designer.cs`](ThucHanh3/FormChinh.Designer.cs), phần khởi tạo control của hai tab đầu.

**Giải thích:**

- NumericUpDown giữ `Value` theo kiểu `decimal`, vì vậy code cast sang `int` khi truyền cổng vào constructor.
- `127.0.0.1` là địa chỉ loopback, chỉ máy đang chạy chương trình kết nối được với chính nó.
- Cổng `9001` dành cho dịch vụ Bài 1, `9002` dành cho Bài 2. Bài 3 cấu hình riêng cổng Agent `9003` và cổng RDP `3389`.
- Nếu dùng trong LAN, Client phải dùng địa chỉ LAN của máy chạy Server/Agent và firewall phải cho phép cổng tương ứng.

### 4.2. Lấy IP LAN để hiển thị

```csharp
public static string DiaChiLan()
{
    var ds = CacDiaChiLan();
    return ds.Count > 0 ? ds[0].Ip : "127.0.0.1";
}

public static List<(string Ip, string TenCard)> CacDiaChiLan()
{
    var ketQua = new List<(string Ip, string TenCard)>();
    var danhSach = NetworkInterface.GetAllNetworkInterfaces()
        .Where(x => x.OperationalStatus == OperationalStatus.Up &&
                    x.NetworkInterfaceType != NetworkInterfaceType.Loopback)
        .OrderBy(x => LaCardAo(x) ? 1 : 0)
        .ThenByDescending(x => x.GetIPProperties().GatewayAddresses.Count > 0)
        .ThenBy(x => x.NetworkInterfaceType is NetworkInterfaceType.Ethernet or
                     NetworkInterfaceType.Wireless80211 ? 0 : 1);

    foreach (var card in danhSach)
        foreach (var ip in card.GetIPProperties().UnicastAddresses)
            if (ip.Address.AddressFamily == AddressFamily.InterNetwork)
                ketQua.Add((ip.Address.ToString(), card.Name));

    // Trong mã thật, toàn bộ phần truy vấn được bọc try/catch NetworkInformationException.
    return ketQua;
}
```

**Vị trí:** [`GiaoDien.cs`](ThucHanh3/Chung/GiaoDien.cs), `DiaChiLan()` và `CacDiaChiLan()`.

**Giải thích:**

- `NetworkInterface.GetAllNetworkInterfaces()` lấy danh sách card mạng máy tính.
- `OperationalStatus.Up` lọc card đang hoạt động; `Loopback` bị bỏ qua vì đây không phải card dùng để nhận kết nối từ máy khác.
- `GetIPProperties().UnicastAddresses` lấy các địa chỉ gán cho card; `AddressFamily.InterNetwork` chỉ chọn IPv4.
- `OrderBy` đưa card được nhận diện là card ảo xuống sau; `ThenByDescending` ưu tiên card có gateway. Mục đích là hiển thị IP hữu ích hơn khi máy có nhiều adapter.
- Sau đó `ThenBy` ưu tiên Ethernet/Wi-Fi. Mã thật bắt `NetworkInformationException` và trả danh sách đã lấy được (có thể rỗng) nếu Windows không trả được thông tin card.
- `CacDiaChiLan()` trả danh sách bộ đôi `(IP, tên card)`. `DiaChiLan()` trả địa chỉ đầu tiên hoặc fallback `127.0.0.1` nếu không tìm thấy.
- `FormChinh.CapNhatThongTinMang()`, `FormServer1.CapNhatGiaoDien()`, `FormServer2.CapNhatGiaoDien()` và `AgentPanel.KhoiDong()` dùng các hàm này để hiển thị địa chỉ.

Lấy IP LAN để hiển thị không tự mở quyền nhận kết nối từ LAN. Địa chỉ bind của listener mới quyết định máy nào có thể kết nối.

### 4.3. Server chọn bind loopback hay mọi card mạng

```csharp
listener = new TcpListener(lan ? IPAddress.Any : IPAddress.Loopback, cong);
listener.ExclusiveAddressUse = true;
listener.Start();
```

**Vị trí:** [`MayChuTcp.cs`](ThucHanh3/Chung/MayChuTcp.cs), constructor.

**Giải thích:**

- `IPAddress.Loopback` tương ứng `127.0.0.1`: chỉ nhận kết nối từ máy hiện tại.
- `IPAddress.Any` tương ứng bind trên các địa chỉ IPv4 cục bộ: Client trong LAN có thể kết nối nếu định tuyến/firewall cho phép.
- `cong` là port TCP. `Start()` bắt đầu trạng thái lắng nghe; sau đó vòng `AcceptTcpClientAsync()` nhận kết nối đến.
- `ExclusiveAddressUse = true` yêu cầu listener chiếm cổng độc quyền, tránh hai listener cùng mở một cổng.
- Checkbox LAN ở cửa sổ Server/Agent quyết định giá trị `lan` truyền vào constructor.

## 5. Lớp TCP dùng chung

### 5.1. Kênh giữ một kết nối và một luồng mạng

```csharp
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
```

**Vị trí:** [`KenhTcp.cs`](ThucHanh3/Chung/KenhTcp.cs), các trường và constructor.

**Giải thích:**

- `TcpClient` bọc một kết nối TCP; `GetStream()` trả `NetworkStream` để đọc/ghi byte trên kết nối đó.
- `gioiHan` mặc định `128 * 1024` byte (128 KiB) giới hạn một bản tin đã mã hóa. Bài 3 truyền giới hạn này tường minh.
- `NoDelay = true` tắt thuật toán Nagle, giảm việc gom các lần ghi nhỏ trước khi gửi.
- `DiaChi` ghi lại endpoint phía bên kia, dùng trong nhật ký để biết Client nào đang kết nối.
- `DaDong` cho phần phục vụ biết kênh đã đóng hay chưa.
- `SemaphoreSlim(1, 1)` là khóa bất đồng bộ. Nhiều callback có thể cùng muốn gửi lên một Client; khóa buộc mỗi lần ghi một khung hoàn chỉnh, không để tiền tố của tin này xen với JSON của tin khác.

### 5.2. Kiểm tra địa chỉ Client nhập

```csharp
public static IPAddress DocIP(string ip)
{
    ip = ip.Trim();
    if (ip.Equals("localhost", StringComparison.OrdinalIgnoreCase))
        return IPAddress.Loopback;

    if (ip.Split('.').Length != 4 || !IPAddress.TryParse(ip, out var diaChi) ||
        diaChi.AddressFamily != AddressFamily.InterNetwork || diaChi.ToString() != ip ||
        diaChi.Equals(IPAddress.Any) || diaChi.GetAddressBytes()[0] >= 224)
        throw new ArgumentException("Nhập IPv4 hợp lệ, ví dụ 127.0.0.1.");

    return diaChi;
}
```

**Vị trí:** `KenhTcp.DocIP()` trong `KenhTcp.cs`.

**Giải thích:**

- Hàm trả `IPAddress`, tức đối tượng địa chỉ IP mà `TcpClient.ConnectAsync` nhận.
- Chấp nhận `localhost` hoặc IPv4 dạng số; kiểm tra loại địa chỉ và loại bỏ địa chỉ không phù hợp cho địa chỉ đích như `0.0.0.0`/multicast.
- Tên miền DNS không được phân giải trong hàm này. Client Bài 1/2 và Controller Agent cần nhập IPv4 hoặc `localhost`.
- Trường máy RDP khác: `ManHinhRdp` đưa chuỗi máy trực tiếp cho Microsoft RDP Client Control, nên cách phân giải tên do control/Windows thực hiện.

### 5.3. Kết nối TCP và kiểm tra mã dịch vụ

```csharp
public static async Task<KenhTcp> KetNoiAsync(
    string ip, int cong, string bai, CancellationToken huy = default,
    int gioiHan = 128 * 1024)
{
    using var han = CancellationTokenSource.CreateLinkedTokenSource(huy);
    han.CancelAfter(TimeSpan.FromSeconds(6));
    var socket = new TcpClient();
    try
    {
        await socket.ConnectAsync(DocIP(ip), cong, han.Token);
        var kenh = new KenhTcp(socket, gioiHan);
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
```

**Vị trí:** `KenhTcp.KetNoiAsync()` trong `KenhTcp.cs`.

**Giải thích:**

- `async Task<KenhTcp>` là thao tác bất đồng bộ có kết quả: khi `await` xong, người gọi nhận đối tượng `KenhTcp`.
- `CreateLinkedTokenSource` liên kết yêu cầu hủy của cửa sổ với thời hạn 6 giây. Nếu kết nối/handshake không hoàn tất thì token bị hủy.
- `TcpClient.ConnectAsync(...)` kết nối tới IP và cổng; đây là bắt tay TCP ở mức hệ điều hành, không phải handshake ứng dụng tự viết.
- Ngay sau khi TCP kết nối, Client đọc một chuỗi dịch vụ do Server gửi: `TH1`, `TH2` hoặc `TH3-RDP-1`. Chuỗi giúp phát hiện chọn nhầm cổng/bài.
- Mã dịch vụ này là nhận diện giao thức, **không phải bí mật xác thực**: ai biết cổng có thể gửi/nhận chuỗi này.
- Nếu kết nối hoặc đọc handshake lỗi, `catch` đóng socket rồi ném lại lỗi để Form hiển thị.
- Các nơi gọi: `FormClient1.KetNoiAsync()`, `FormClient2.KetNoiAsync()`, `ControllerPanel.KetNoiAsync()` và các kết nối độc lập của bài kiểm tra song song Bài 1.

### 5.4. Đóng khung JSON khi gửi

```csharp
public async Task GuiAsync<T>(T tin)
{
    byte[] duLieu = JsonSerializer.SerializeToUtf8Bytes(tin);
    if (duLieu.Length > gioiHan) throw new InvalidDataException("Bản tin quá dài.");

    byte[] doDai = new byte[4];
    BinaryPrimitives.WriteInt32BigEndian(doDai, duLieu.Length);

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
```

**Vị trí:** `KenhTcp.GuiAsync<T>()` trong `KenhTcp.cs`.

**Giải thích:**

- `JsonSerializer.SerializeToUtf8Bytes` biến object C# thành JSON UTF-8 (`byte[]`) để truyền trên mạng.
- Trước khi ghi, hàm kiểm tra kích thước dữ liệu với `gioiHan`.
- `WriteInt32BigEndian` mã hóa độ dài thành đúng 4 byte theo thứ tự byte mạng, giúp hai đầu đọc cùng một giá trị bất kể endian của máy.
- Gói hoàn chỉnh là `doDai` rồi `duLieu`. `WriteAsync` trả `Task`; `await` chờ ghi xong mà không chặn luồng giao diện trong lúc chờ I/O.
- `WaitAsync()` lấy quyền gửi; `Release()` trong `finally` luôn mở khóa dù gửi thành công hay phát sinh lỗi.
- Timeout ghi là 15 giây. Lỗi ghi đóng kênh và được ném cho lớp gọi xử lý.
- Hàm trả `Task`, không trả kết quả mạng. Nó chỉ xác nhận thao tác ghi hoàn tất; kết quả nghiệp vụ phải được đọc riêng bằng `NhanAsync<T>()`.

### 5.5. Đọc đúng một khung JSON

```csharp
public async Task<T> NhanAsync<T>(CancellationToken huy = default) where T : class
{
    byte[] doDai = new byte[4];
    await luong.ReadExactlyAsync(doDai, huy);
    int n = BinaryPrimitives.ReadInt32BigEndian(doDai);
    if (n <= 0 || n > gioiHan)
        throw new InvalidDataException("Độ dài bản tin không hợp lệ.");

    byte[] duLieu = new byte[n];
    await luong.ReadExactlyAsync(duLieu, huy);
    return JsonSerializer.Deserialize<T>(duLieu)
        ?? throw new InvalidDataException("Bản tin rỗng.");
}
```

**Vị trí:** `KenhTcp.NhanAsync<T>()` trong `KenhTcp.cs`.

**Giải thích:**

- Đọc chính xác 4 byte header trước, đổi big-endian về số nguyên `n`, rồi kiểm tra `n` trước khi cấp phát mảng nội dung.
- `ReadExactlyAsync` tiếp tục đọc cho đủ số byte yêu cầu; cách này xử lý trường hợp TCP trả dữ liệu thành nhiều mảnh.
- Sau khi có đủ JSON, `Deserialize<T>` đổi JSON về kiểu bản tin mà caller yêu cầu (`YeuCau`, `KetQua`, `TinChat` hoặc `TinDieuKhien`).
- `Task<T>` trả về object kiểu `T` sau khi đọc xong. Tham số `CancellationToken` cho phép Form đóng/hủy phiên trong lúc chờ nhận.

### 5.6. Đóng kết nối và biến lỗi mạng thành thông báo

```csharp
public void Dispose()
{
    DaDong = true;
    socket.Dispose();
}

public static string BaoLoi(Exception loi) => loi switch
{
    SocketException { SocketErrorCode: SocketError.AddressAlreadyInUse } =>
        "Cổng đang được dùng. Hãy dừng Server cũ hoặc chọn cổng khác.",
    SocketException { SocketErrorCode: SocketError.ConnectionRefused } =>
        "Không kết nối được. Hãy bật Server và kiểm tra IP, cổng.",
    OperationCanceledException or TimeoutException => "Đã hết thời gian chờ phản hồi.",
    EndOfStreamException or ObjectDisposedException => "Đầu bên kia đã ngắt kết nối.",
    JsonException => "Sai định dạng bản tin. Hãy kiểm tra cổng kết nối.",
    IOException { InnerException: SocketException } => "Kết nối TCP bị gián đoạn.",
    _ => loi.Message
};
```

**Vị trí:** `KenhTcp.Dispose()` và `KenhTcp.BaoLoi()`.

**Giải thích:**

- `Dispose()` đóng socket; việc này cũng kết thúc luồng mạng liên quan và đánh dấu `DaDong`.
- `BaoLoi()` nhận `Exception`, trả chuỗi thông báo dễ hiểu. Nó không khôi phục kết nối.
- `using`/`using var` ở các nơi dùng `KenhTcp` tự gọi `Dispose()` khi ra khỏi phạm vi, kể cả khi có exception.
- Các Form và lớp Server gọi `BaoLoi()` trong `catch` để ghi nhật ký hoặc cập nhật trạng thái thay vì hiện nguyên exception .NET cho người dùng.

## 6. `MayChuTcp`: listener và xử lý nhiều kết nối

### 6.1. Listener nhận callback của từng bài

```csharp
private readonly TcpListener listener;
private readonly HashSet<KenhTcp> cacKenh = new();
private readonly string bai;
private readonly Func<KenhTcp, Task> phucVu;
private readonly Action<string> ghi;
private bool daDung;

public MayChuTcp(int cong, bool lan, string bai,
    Func<KenhTcp, Task> phucVu, Action<string> ghi,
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
```

**Vị trí:** [`MayChuTcp.cs`](ThucHanh3/Chung/MayChuTcp.cs), các trường và constructor.

**Giải thích:**

- `TcpListener` là listener TCP ở phía Server. Constructor bind IP/cổng, gọi `Start()`, rồi mở vòng nhận Client.
- `Func<KenhTcp, Task> phucVu` là hàm callback của bài hiện tại. Bài 1 truyền `FormServer1.PhucVuAsync`; Bài 2 dùng `PhongChat.PhucVuAsync`; Bài 3 truyền `AgentPanel.PhucVuAsync`.
- `Action<string> ghi` là callback ghi lỗi vào nhật ký của Form; `Action` không trả kết quả.
- `cacKenh` lưu những kết nối đang phục vụ để khi dừng Server có thể đóng tất cả.
- `_ = ChoKetNoiAsync()` bắt đầu phương thức bất đồng bộ mà không chờ nó trong constructor. Vòng này tự tồn tại cho tới khi Server dừng; exception của nó được xử lý bên trong vòng lặp.

### 6.2. Chấp nhận Client mới và khởi chạy phiên phục vụ

```csharp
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
    catch (EndOfStreamException) { }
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
```

**Vị trí:** `ChoKetNoiAsync()` và `PhucVuMotKhachAsync()` trong `MayChuTcp.cs`.

**Giải thích:**

- `AcceptTcpClientAsync()` chờ Client mới. Trong thời gian chờ I/O, không cần giữ một luồng riêng bị chặn cho lần Accept đó.
- Tối đa 64 kênh được theo dõi cùng lúc; kênh mới vượt giới hạn bị đóng.
- Với mỗi Client, `PhucVuMotKhachAsync` gửi chuỗi nhận diện dịch vụ trước (`bai`), sau đó gọi callback nghiệp vụ của Bài 1/2/3.
- `_ = PhucVuMotKhachAsync(...)` cho phép vòng nhận tiếp tục nhận Client khác trong lúc phiên trước chờ đọc/ghi mạng. Đây là một Task cho mỗi phiên, **không đồng nghĩa với việc tạo một OS thread riêng cho mỗi Client**.
- Khi callback kết thúc hoặc lỗi, `finally` xóa kênh khỏi tập và đóng socket.
- Nếu Accept lỗi trong lúc Server đang dừng, vòng lặp thoát. Nếu lỗi xảy ra khi Server còn chạy, lỗi được ghi lại và `Task.Delay(500)` tránh vòng lặp retry liên tục.

### 6.3. Dừng listener và các phiên

```csharp
public void Dispose()
{
    daDung = true;
    listener.Stop();
    foreach (var kenh in cacKenh.ToArray()) kenh.Dispose();
}
```

**Vị trí:** `MayChuTcp.Dispose()`.

**Giải thích:**

- Đặt `daDung` để vòng chấp nhận và callback nhận biết Server đang kết thúc.
- `listener.Stop()` dừng nhận kết nối; thao tác đang đợi Accept sẽ thoát qua exception, rồi vòng lặp thấy `daDung` và dừng.
- Tạo `ToArray()` để duyệt bản sao tập kết nối, sau đó đóng từng kênh.
- `FormServer1.Dung()`, `FormServer2.Dung()` qua `PhongChat.Dispose()`, và `AgentPanel.Dung()` là các nhánh kết thúc listener này.

## 7. Đa luồng, Task và async/await trong project

### Bối cảnh: luồng giao diện WinForms

```csharp
[STAThread]
static void Main()
{
    ApplicationConfiguration.Initialize();
    Application.Run(new FormChinh());
}
```

**Vị trí:** [`Program.cs`](ThucHanh3/Program.cs).

**Giải thích:**

- `Application.Run` mở vòng lặp sự kiện WinForms; các sự kiện nút bấm và cập nhật control chạy trên luồng giao diện.
- Các đăng ký như `btnKetNoi.Click += async (_, _) => await KetNoiAsync()` là handler bất đồng bộ phù hợp với sự kiện `Click`. Vì delegate sự kiện trả `void`, lambda này là `async void`; code trong handler vẫn có thể `await` thao tác mạng.
- Nếu gọi API mạng đồng bộ/blocking từ handler, luồng giao diện phải chờ và cửa sổ có thể đứng. Project dùng các API `ConnectAsync`, `ReadExactlyAsync`, `WriteAsync`, `AcceptTcpClientAsync` để nhường luồng trong lúc chờ I/O.
- `[STAThread]` cấu hình apartment của luồng khởi động cho WinForms/COM; nó không tạo thêm một luồng.

### 7.1. `async/await` không tự tạo một luồng cho mỗi lần gọi

```csharp
private async Task DocKetQuaAsync(KenhTcp hienTai)
{
    while (hienTai == kenh)
    {
        var kq = await hienTai.NhanAsync<KetQua>();
        rtbKetQua.GhiNhatKy(kq.NoiDung);
    }
}
```

**Vị trí:** mẫu rút gọn từ `FormClient1.DocKetQuaAsync()` trong [`FormClient1.cs`](ThucHanh3/Bai1/FormClient1.cs).

**Giải thích:**

- `async Task` cho phép phương thức chờ nhiều thao tác bất đồng bộ và trả một `Task` cho caller. Nó không cam kết tạo thread mới.
- Khi tới `await NhanAsync`, luồng đang chạy được giải phóng trong lúc socket chờ byte đến. Khi dữ liệu tới, phần sau `await` tiếp tục thực thi.
- Với sự kiện WinForms, continuation thường quay về SynchronizationContext của giao diện đã gọi phương thức. Vì vậy code trong Form có thể cập nhật control sau `await` mà không tự `Invoke` từng lần.
- Cách này giữ UI phản hồi và cho phép nhiều phiên mạng cùng chờ I/O mà không chiếm một luồng chặn cho từng kết nối.

### 7.2. `Task.Run` dành cho phần đồng bộ/CPU-bound

```csharp
var kq = await Task.Run(() => PhepTinh.XuLy(tin));
```

**Vị trí:** `FormServer1.PhucVuAsync()` trong `FormServer1.cs`.

**Giải thích:**

- `PhepTinh.XuLy` là hàm đồng bộ; `Task.Run` đưa lời gọi qua ThreadPool để luồng giao diện không phải tự chạy phần tính toán.
- `await` lấy kết quả `KetQua` khi phép tính xong; continuation của Form trở về luồng UI để ghi log và gửi response.
- Đây là vị trí duy nhất của Bài 1 cần nói đến ThreadPool. Phép tính trong bài nhỏ, nên lợi ích hiệu năng của `Task.Run` không lớn; code dùng nó để giữ đường xử lý không khóa giao diện.
- Trong `AgentPanel`, `Task.Run(() => HoTroHeThong.ThucHienLenh(...))` có ý nghĩa rõ hơn: một số lệnh gọi tiến trình hệ thống và chờ tiến trình.

### 7.3. Chạy đồng thời mười yêu cầu độc lập

```csharp
var viec = Enumerable.Range(1, 10)
    .Select(i => GuiMotLanAsync(ip, cong, i, huy));
bool[] xong = await Task.WhenAll(viec);
```

**Vị trí:** `FormClient1.ThuSongSongAsync()`.

**Giải thích:**

- `Enumerable.Range(1, 10)` sinh 10 số thứ tự.
- Mỗi `GuiMotLanAsync` mở kênh TCP riêng, gửi một phép tính, đọc một `KetQua`, rồi đóng kênh. Đây là 10 phiên TCP, không phải 10 bản tin trên một kênh.
- `Task.WhenAll` chờ tất cả Task hoàn thành rồi trả mảng kết quả `bool[]` theo thứ tự các tác vụ.
- Các thao tác I/O có thể cùng tiến triển; .NET không cần một thread bị chặn cho mỗi thao tác đang chờ mạng.
- Đây là nút kiểm tra song song Bài 1, minh họa tải nhiều yêu cầu lên cùng Server.

### 7.4. Đồng bộ những dữ liệu được gửi đồng thời

```csharp
await khoaGui.WaitAsync();
try
{
    await luong.WriteAsync(doDai, han.Token);
    await luong.WriteAsync(duLieu, han.Token);
}
finally { khoaGui.Release(); }
```

**Vị trí:** phần ghi của `KenhTcp.GuiAsync<T>()`.

**Giải thích:**

- Trong Bài 2, cùng một Client có thể nhận tin chat, danh sách online và các khối tệp. Nhiều nhánh có thể cùng gọi `GuiAsync` trên một kênh.
- `SemaphoreSlim` giữ nguyên thứ tự một khung hoàn chỉnh (header + payload). Nếu chỉ khóa riêng từng `WriteAsync`, các byte của nhiều JSON có thể xen vào nhau và phá giao thức.
- `WaitAsync()` là chờ khóa bất đồng bộ; nó không giữ thread UI ở trạng thái block.

### 7.5. Bảo vệ buffer dùng chung trong bộ ghi phím

```csharp
lock (khoa)
{
    text = choGui.ToString();
    choGui.Clear();
}
```

**Vị trí:** `BoGhiPhim.DayPhim()`; callback hook cũng thêm ký tự vào `choGui` trong `lock (khoa)`.

**Giải thích:**

- Hook bàn phím và timer đẩy dữ liệu có thể truy cập cùng `StringBuilder`.
- `lock` bảo đảm chỉ một đoạn code tại một thời điểm đọc/xóa hoặc thêm vào buffer, tránh mất ký tự và hỏng trạng thái nội bộ của `StringBuilder`.
- Đây là đồng bộ dữ liệu chia sẻ giữa callback; nó khác với `SemaphoreSlim` dùng để tuần tự hóa việc gửi TCP.

### 7.6. So sánh với các mô hình đa luồng trong slide

- **Master/Worker:** vòng `ChoKetNoiAsync` nhận kết nối, còn `PhucVuMotKhachAsync` cùng callback làm việc cho từng Client. Kiến trúc gần với mô hình nhận yêu cầu rồi phân công worker.
- **Một luồng cho mỗi Client:** project có một Task phục vụ cho mỗi kết nối, nhưng I/O là async. Không nên diễn giải Task này thành một OS thread cố định.
- **Thread pool:** `Task.Run` dùng thread pool để chạy công việc đồng bộ; runtime quản lý việc dùng lại thread.
- **Pipelining:** slide nêu chia công việc thành các công đoạn liên tiếp. Project có các bước nhận khung → giải mã JSON → xử lý lệnh → mã hóa/ghi response, nhưng không tạo riêng một thread cho mỗi công đoạn.
- Project không gọi `new Thread`, không dùng `Thread.Start()` và không có `Parallel.For`. Cơ chế chính là async I/O, Task và một số khóa đồng bộ.

## 8. Bài 1 — TCP yêu cầu/đáp ứng

### 8.1. Client mở kết nối và khởi động vòng nhận phản hồi

```csharp
var moi = await KenhTcp.KetNoiAsync(
    txtIp.Text, (int)numCong.Value, "TH1", phien.Token);
kenh = moi;
CapNhatKetNoi(true);
_ = DocKetQuaAsync(moi);
```

**Vị trí:** `FormClient1.KetNoiAsync()` trong [`FormClient1.cs`](ThucHanh3/Bai1/FormClient1.cs).

Đoạn trích tập trung vào kết nối thành công; phần `try/catch` trong file gọi `Ngat(KenhTcp.BaoLoi(loi))` nếu connect hoặc handshake lỗi.

**Giải thích:**

- Caller gửi địa chỉ, port, mã dịch vụ `TH1` và token phiên vào lớp dùng chung `KenhTcp`.
- Khi connect và handshake xong, `kenh` giữ kênh TCP hiện tại để các nút dùng.
- `CapNhatKetNoi(true)` cập nhật trạng thái và bật các nút gửi.
- `_ = DocKetQuaAsync(moi)` bắt đầu vòng nhận lâu dài mà không chờ nó kết thúc. Vòng này đọc `KetQua` bất cứ khi nào Server gửi.
- Token `phien` được hủy trong `Ngat()` khi người dùng ngắt hoặc đóng Form.

```csharp
phien?.Cancel();
phien?.Dispose();
phien = null;
kenh?.Dispose();
kenh = null;
```

**Vị trí:** phần đầu `FormClient1.Ngat()`.

**Giải thích:** `Cancel()` đánh dấu phiên cần dừng để các thao tác nhận đang chờ thoát; `Dispose()` giải phóng bộ quản lý token; đóng `KenhTcp` làm socket mất hiệu lực. Đặt hai trường về `null` giúp nút kết nối và vòng đọc nhận biết trạng thái đã ngắt.

### 8.2. Nút giao diện tạo kiểu yêu cầu rồi gửi qua kênh

```csharp
btnTinh.Click += async (_, _) =>
    await GuiAsync(new YeuCau("TINH", txtA.Text, cboPhep.Text, txtB.Text));

btnPing.Click += async (_, _) => await GuiAsync(new YeuCau("PING"));
```

**Vị trí:** đăng ký sự kiện trong constructor `FormClient1()`.

**Giải thích:**

- Sự kiện `Click` dùng delegate không đồng bộ; C# suy ra tham số sự kiện, chúng không cần thiết nên đặt tên `_`.
- Lambda lấy nội dung control, tạo record `YeuCau`, rồi gọi `GuiAsync`.
- `YeuCau` là dữ liệu ứng dụng; `KenhTcp.GuiAsync` biến record đó thành JSON và framing TCP.
- `GuiAsync` chỉ gửi. Kết quả được đọc độc lập trong `DocKetQuaAsync()`.
- Lệnh `PING` ở Bài 1 là lệnh ứng dụng đi qua TCP; nó không phải ICMP Echo Request của lệnh `ping` trong mạng.

### 8.3. Server tạo listener cho dịch vụ `TH1`

```csharp
server = new MayChuTcp(
    (int)numCong.Value,
    chkLan.Checked,
    "TH1",
    PhucVuAsync,
    loi => rtbNhatKy.GhiNhatKy(loi, Do));
```

**Vị trí:** `FormServer1.Bat()` trong [`FormServer1.cs`](ThucHanh3/Bai1/FormServer1.cs).

**Giải thích:**

- `FormServer1` tạo `MayChuTcp` với port hiện tại, phạm vi bind LAN/loopback, service id và callback xử lý mỗi kết nối.
- `PhucVuAsync` được truyền như một method group phù hợp với `Func<KenhTcp, Task>`; `MayChuTcp` gọi nó sau khi gửi handshake.
- Lambda cuối ghi lỗi vào nhật ký RichTextBox của Server.
- Nếu bind cổng lỗi (ví dụ cổng đã dùng), `catch` ở `Bat()` đổi exception thành thông báo bằng `KenhTcp.BaoLoi()`.
- Việc mở cửa sổ Server và việc bật listener là hai bước riêng: cửa sổ được mở từ tab chính, còn `Bat()` chạy khi bấm nút Bật Server.

### 8.4. Server đọc yêu cầu, tính kết quả và trả lời

```csharp
private async Task PhucVuAsync(KenhTcp kenh)
{
    while (!kenh.DaDong)
    {
        var tin = await kenh.NhanAsync<YeuCau>();
        var kq = await Task.Run(() => PhepTinh.XuLy(tin));
        if (kenh.DaDong) break;
        await kenh.GuiAsync(kq);
    }
}
```

**Vị trí:** `FormServer1.PhucVuAsync()`.

Đoạn trích lược bớt các lệnh ghi nhật ký và `finally` cập nhật bộ đếm Client khi kênh đóng.

**Giải thích:**

- Callback nhận `KenhTcp` của Client vừa kết nối.
- Vòng lặp giữ phiên mở để Client có thể gửi nhiều yêu cầu liên tiếp.
- `NhanAsync<YeuCau>()` nhận một JSON đã được đóng khung và chuyển thành record.
- `PhepTinh.XuLy()` chạy nghiệp vụ. Ở đây được gọi qua `Task.Run`; hàm trả `KetQua` gồm cờ thành công và chuỗi nội dung.
- Sau khi kiểm tra kênh chưa đóng, Server gửi `KetQua` lại cùng kênh.
- Client đang chờ trong `DocKetQuaAsync()` nhận kết quả này rồi hiển thị trên giao diện.

### 8.5. Record và bộ phân loại lệnh

```csharp
internal record YeuCau(string Lenh, string A = "", string Phep = "", string B = "");
internal record KetQua(bool ThanhCong, string NoiDung);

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
```

**Vị trí:** trích từ [`PhepTinh.cs`](ThucHanh3/Bai1/PhepTinh.cs). Phần khai báo `YeuCau`, `KetQua` và nhánh `XuLy` khớp mã nguồn.

**Giải thích:**

- `YeuCau` là hình dạng gói Client gửi; các trường không dùng có giá trị mặc định là chuỗi rỗng.
- `KetQua` là hình dạng Server trả; `ThanhCong` cho biết xử lý thành công hay lỗi nghiệp vụ, `NoiDung` là thông báo.
- `XuLy` nhận `YeuCau` và trả `KetQua` đồng bộ. `TIN` kiểm tra độ dài; `TINH` gọi `Tinh`; `SO` phân tích số nguyên, xác định chẵn/lẻ và nguyên tố qua `LaNguyenTo`; `PING` trả lời tại tầng ứng dụng.
- Nhánh mặc định từ chối mã lệnh không hỗ trợ. Đây là cách giới hạn các thao tác nghiệp vụ của Bài 1.
- Mã chính xác của các nhánh `TIN`, `SO`, `Tinh` và `LaNguyenTo` nằm trong `PhepTinh.cs`; `FormServer1` là nơi gọi `XuLy`.

### 8.6. Mười kết nối độc lập để quan sát xử lý đồng thời

```csharp
private async Task<bool> GuiMotLanAsync(
    string ip, int cong, int i, CancellationToken huy)
{
    using var rieng = await KenhTcp.KetNoiAsync(ip, cong, "TH1", huy);
    await rieng.GuiAsync(new YeuCau("TINH", i.ToString(), "*", i.ToString()));
    using var han = CancellationTokenSource.CreateLinkedTokenSource(huy);
    han.CancelAfter(6000);
    var kq = await rieng.NhanAsync<KetQua>(han.Token);
    return kq.ThanhCong;
}
```

**Vị trí:** `FormClient1.GuiMotLanAsync()`; được gọi 10 lần từ `ThuSongSongAsync()`.

Đoạn trích lược bớt `catch`: khi một kết nối lỗi, method ghi thông báo rồi trả `false` để một lỗi không làm mất kết quả của chín kết nối còn lại.

**Giải thích:**

- Mỗi lần gọi tạo một TCP connection riêng, gửi `i * i` và chờ `KetQua`.
- `using var` đóng kết nối sau khi hoàn tất hoặc khi có lỗi.
- Token liên kết tạo deadline đọc phản hồi 6 giây nhưng vẫn tôn trọng việc người dùng hủy phiên chính.
- `Task.WhenAll` ở caller chờ đủ 10 lần rồi đếm kết quả thành công.
- Đây là minh họa xử lý nhiều Client/kết nối đồng thời; không tạo mười `Thread` bằng tay.

## 9. Bài 2 — chat và truyền tệp qua TCP

### 9.1. Client đăng ký tên sau khi bắt tay dịch vụ

```csharp
var moi = await KenhTcp.KetNoiAsync(
    txtIp.Text, (int)numCong.Value, "TH2", phien.Token);
await moi.GuiAsync(new TinChat("VAO", NoiDung: ten));
var phanHoi = await moi.NhanAsync<TinChat>(phien.Token);
if (phanHoi.Loai != "OK") throw new InvalidDataException(phanHoi.NoiDung);

kenh = moi;
truyenTep = new TruyenTep(moi, ChonNoiLuu, BaoTruyenTep);
_ = DocTinAsync(moi);
```

**Vị trí:** đoạn kết nối trong `FormClient2.KetNoiAsync()` của [`FormClient2.cs`](ThucHanh3/Bai2/FormClient2.cs).

Đoạn trích lược bớt nhánh giải phóng socket và tạo thông báo khi Server không trả `OK`.

**Giải thích:**

- Client trước tiên kiểm tra tên bằng `TinChat.TenHopLe`, rồi kết nối và kiểm tra service id `TH2`.
- `VAO` là yêu cầu đăng nhập vào phòng chat; `NoiDung` mang tên muốn đăng ký.
- Server trả `OK` nếu tên hợp lệ/chưa bị dùng hoặc `LOI` nếu từ chối. Sau `OK`, Client tạo `TruyenTep` gắn với đúng kênh TCP và mở vòng đọc tin.
- `DocTinAsync` xử lý các loại `DANH_SACH`, `CHAT`, `LOI` và chuyển các loại giao thức tệp sang `TruyenTep.NhanAsync()`.

### 9.2. Server đăng ký Client và giữ một vòng nhận riêng

```csharp
private async Task PhucVuAsync(KenhTcp kenh)
{
    using var han = new CancellationTokenSource(TimeSpan.FromSeconds(10));
    var chao = await kenh.NhanAsync<TinChat>(han.Token);
    string ten = chao.NoiDung.Trim().Normalize();
    if (chao.Loai != "VAO" || !TinChat.TenHopLe(ten) || online.ContainsKey(ten))
    {
        await kenh.GuiAsync(new TinChat("LOI", NoiDung: "Tên không hợp lệ hoặc đã có người dùng."));
        return;
    }

    online.Add(ten, kenh);
    await kenh.GuiAsync(new TinChat("OK", NoiDung: ten));
    await PhatDanhSachAsync();
    while (!daDung)
    {
        var tin = await kenh.NhanAsync<TinChat>();
        await XuLyAsync(tin with { Tu = ten }, kenh);
    }
}
```

**Vị trí:** `PhongChat.PhucVuAsync()` trong [`PhongChat.cs`](ThucHanh3/Bai2/PhongChat.cs). Phần `finally` xóa Client khỏi danh sách và thông báo danh sách mới.

Đoạn trích lược bớt nhánh `finally` dọn Client và kiểm tra `daDung` sau mỗi lần nhận.

**Giải thích:**

- `PhongChat` được tạo từ `FormServer2.Bat()`; constructor của nó tạo `MayChuTcp` với service id `TH2` và callback `PhucVuAsync`.
- Server chờ tối đa 10 giây cho bản tin chào đầu tiên, kiểm tra loại yêu cầu và tên, rồi thêm `ten → KenhTcp` vào `online`.
- Mỗi Client được phục vụ bởi một vòng async riêng; tin từ một Client đi vào `XuLyAsync`.
- `tin with { Tu = ten }` thay trường người gửi bằng tên gắn với kết nối đã đăng ký. Server không tin trường `Tu` mà Client tự gửi.
- `PhatDanhSachAsync()` gửi danh sách mới cho từng Client đang online bằng `Task.WhenAll`.
- Khi kết nối bị đóng/lỗi, `finally` dọn trạng thái, hủy lượt truyền tệp có liên quan và phát lại danh sách.

### 9.3. Tin chat cá nhân và phát cho tất cả

```csharp
if (tin.Loai == "CHAT")
{
    if (string.IsNullOrWhiteSpace(tin.NoiDung) || tin.NoiDung.Length > 4000) return;
    if (tin.Den == "Server") nhanTin(tin.Tu, tin.NoiDung);
    else if (online.TryGetValue(tin.Den, out var dich))
        await GuiNeuConAsync(dich, new TinChat("CHAT", tin.Den, tin.NoiDung, tin.Tu));
    else
        await nguon.GuiAsync(new TinChat("LOI", NoiDung: "Người nhận đã rời phòng."));
}
```

**Vị trí:** nhánh `CHAT` trong `PhongChat.XuLyAsync()`.

**Giải thích:**

- `online` ánh xạ tên người nhận tới TCP channel tương ứng.
- Tin đến Server được chuyển qua callback `nhanTin` để hiện trong cửa sổ Server.
- Tin cá nhân được đóng thành `TinChat` mới rồi chuyển tới kênh người nhận.
- `GuiNeuConAsync` bắt lỗi gửi và đóng riêng kênh lỗi; Client khác vẫn tiếp tục được phục vụ.
- Gửi nhóm từ cửa sổ Server đi qua `GuiTatCaTuServerAsync()`, lấy snapshot các kênh rồi dùng `Task.WhenAll` để gửi tới mọi người.
- `SoChat` chỉ quản lý danh sách, lịch sử và tin chưa đọc trên giao diện; nó không tạo kết nối mạng.

### 9.4. Giao thức chuyển tệp theo trạng thái

```text
Người gửi → Server → Người nhận
MOI (tên, kích thước, mã lượt)
                    ← DONG_Y hoặc HUY
KHOI (tối đa 32 KiB) → KHOI
...                  → ...
HET (SHA-256)        → HET
                    ← DA_LUU hoặc HUY
```

**Vị trí:** giao thức được chia giữa [`TruyenTep.cs`](ThucHanh3/Bai2/TruyenTep.cs) và `PhongChat.ChuyenTepAsync()`.

**Giải thích:**

- `MOI` yêu cầu gửi tệp, kèm tên, kích thước và `Guid Ma` nhận diện lượt. Server kiểm tra tên/kích thước, Client gửi và nhận phải đang online, và hai người không bị chiếm trong lượt khác.
- `TinChat.TepHopLe()` yêu cầu kích thước không âm và tên tệp hợp lệ; project không đặt một giới hạn tổng kích thước tệp cố định. Server vẫn kiểm tra từng khối không vượt 32 KiB và không vượt số byte còn lại của lượt.
- Người nhận tự chọn nơi lưu và đồng ý bằng `DONG_Y`; từ chối/hủy dùng `HUY`.
- `KHOI` mang từng khối dữ liệu. Kích thước khối tối đa được khai báo bằng `TinChat.CoKhoi = 32 * 1024` byte.
- `HET` báo đã gửi hết kèm mã băm SHA-256. Người nhận so sánh số byte và mã băm trước khi chuyển tệp tạm sang vị trí đích.
- `DA_LUU` xác nhận người nhận đã ghi và kiểm tra xong. Server chỉ chuyển tiếp các tin đúng trạng thái của lượt, đúng `Guid` và đúng hai Client.
- Truyền tệp dùng TCP framing JSON chung; mảng byte của một khối được tuần tự hóa cùng với trường tin.
- Project kiểm tra toàn vẹn bằng SHA-256, nhưng không mã hóa khối bằng thuật toán bảo mật. SHA-256 ở đây phát hiện dữ liệu khác nhau; không xác thực người gửi.

### 9.5. Đọc tệp theo khối, cập nhật hash và yield

```csharp
byte[] boDem = new byte[TinChat.CoKhoi];
while (ma == id)
{
    int n = await doc.ReadAsync(boDem);
    if (n == 0) break;
    sha.AppendData(boDem, 0, n);
    await kenh.GuiAsync(new TinChat("KHOI", doiTac,
        Ma: id, DuLieu: boDem[..n]));
    TienDo(n);
    await Task.Yield();
}
```

**Vị trí:** `TruyenTep.GuiCacKhoiAsync()`.

**Giải thích:**

- Đọc tệp từng khối thay vì nạp toàn bộ vào RAM; `n` là số byte thực đọc được.
- Mỗi khối được thêm vào hash tăng dần, gửi tới Server để chuyển tiếp, rồi cập nhật tiến độ.
- `Task.Yield()` nhường lượt thực thi để các tác vụ khác trên context có thể chạy giữa các khối; nó không tự tạo thread mới.
- Sau khi gửi xong, bên gửi tính SHA-256 và gửi `HET`. Nếu có yêu cầu hủy, `Guid Ma` bị đặt lại và vòng lặp dừng.

### 9.6. Ghi file tạm, kiểm tra hash rồi đổi tên

```csharp
tep = new FileStream(duongDanTam, FileMode.CreateNew,
    FileAccess.Write, FileShare.None);
bam = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);

await tep.WriteAsync(tin.DuLieu);
bam.AppendData(tin.DuLieu);

if (daTruyen != tong || Convert.ToHexString(bam.GetHashAndReset()) != tin.NoiDung)
    throw new InvalidDataException("Nội dung tệp không khớp.");
File.Move(tam, dich, true);
```

**Vị trí:** `TruyenTep.NhanAsync()`.

**Giải thích:**

- `CreateNew` tạo file tạm mới, tránh ghi thẳng file đích khi chưa xác thực xong.
- Mỗi khối được ghi xuống đĩa bất đồng bộ và cập nhật vào hash nhận.
- Khi nhận `HET`, bên nhận kiểm tra số byte đã nhận và so sánh hash với hash bên gửi.
- Chỉ khi hợp lệ mới `File.Move` từ file tạm tới đường dẫn người nhận chọn. Nếu lỗi/hủy, `Dispose()` đóng stream và cố xóa file `.part`.
- Slide Chương 4 nêu truyền từng chunk và SHA-256 tương tự. Slide có nói khả năng nối lại khi đứt mạng; project hiện tại hủy lượt và dọn file tạm, **chưa có cơ chế resume**.

## 10. Bài 3 — Agent điều khiển qua TCP

### 10.1. Agent mở listener và chỉ nhận một Controller đang hoạt động

```csharp
server = new MayChuTcp(
    soCong, lan, "TH3-RDP-1", PhucVuAsync,
    loi => rtbNhatKy.GhiNhatKy(loi, Do), GioiHanBai3);
```

**Vị trí:** `AgentPanel.KhoiDong()` trong [`AgentPanel.cs`](ThucHanh3/Bai3/AgentPanel.cs). Port mặc định `9003` được đặt trong `AgentPanel.Designer.cs`.

**Giải thích:**

- Agent là phía Server: mở listener để Controller chủ động kết nối vào.
- `lan` thường mặc định bật cho Agent; khi tắt thì chỉ bind loopback.
- `TH3-RDP-1` là service id riêng của giao thức lệnh Agent, tránh Controller Bài 1/2 kết nối nhầm.
- `GioiHanBai3` đặt giới hạn mỗi JSON message 128 KiB.
- Trong `PhucVuAsync`, nếu đã có `controller`, Agent gửi `KET_QUA` báo đang có Controller khác rồi kết thúc kết nối mới. Đây là giới hạn một Controller đồng thời, không phải xác thực danh tính.

### 10.2. Controller kết nối Agent và đọc bản tin

```csharp
var moi = await KenhTcp.KetNoiAsync(
    diaChi, soCong, "TH3-RDP-1", hienTai.Token, GioiHanBai3);
kenh = moi;
_ = DocTinAsync(moi);
```

**Vị trí:** `ControllerPanel.KetNoiAsync()` trong [`ControllerPanel.cs`](ThucHanh3/Bai3/ControllerPanel.cs).

**Giải thích:**

- Controller là Client TCP; nó nhập IPv4 và port Agent, kết nối và kiểm tra service id.
- Khi thành công, `DocTinAsync` chạy vòng nhận `TinDieuKhien` liên tục.
- `THONG_TIN` cập nhật tên máy/kích thước màn hình; `KEYLOG` được nối vào control hiển thị; `KET_QUA` được ghi vào nhật ký.
- Nút Ngắt Agent đóng kênh Agent. Đóng toàn tab Bài 3 gọi `Ngat()` để đóng cả Agent TCP ở phía Controller lẫn phiên RDP trong control màn hình.

### 10.3. Kiểu bản tin điều khiển

```csharp
internal record TinDieuKhien(
    string Loai,
    string Lenh = "",
    string NoiDung = "",
    bool ThanhCong = true,
    int Rong = 0,
    int Cao = 0);
```

**Vị trí:** [`TinDieuKhien.cs`](ThucHanh3/Bai3/TinDieuKhien.cs).

**Giải thích:**

- `Loai` phân loại gói: `LENH`, `KEYLOG_BAT`, `KEYLOG_TAT`, `THONG_TIN`, `KEYLOG`, `KET_QUA`.
- `Lenh` mang mã thao tác cố định; `NoiDung` mang phản hồi; `ThanhCong` mang trạng thái; `Rong`/`Cao` mang kích thước màn hình.
- Đây là DTO/record được JSON serialize bởi `KenhTcp`; nó không tự kết nối mạng.

### 10.4. Agent đọc và điều phối lệnh

```csharp
while (!kenh.DaDong && kenh == controller)
{
    var tin = await kenh.NhanAsync<TinDieuKhien>();
    if (kenh != controller || kenh.DaDong) break;
    await XuLyTinAsync(kenh, tin);
}
```

**Vị trí:** vòng nhận trong `AgentPanel.PhucVuAsync()`.

**Giải thích:**

- Agent gửi trước gói `THONG_TIN`, rồi liên tục chờ lệnh trên đúng TCP channel.
- Kiểm tra `kenh == controller` ngăn phiên cũ tiếp tục xử lý sau khi Agent đã đổi trạng thái.
- `XuLyTinAsync` phân nhánh theo `Loai`; sau xử lý, Agent phản hồi cùng kênh.
- `finally` chỉ dọn state nếu kênh hoàn tất vẫn là Controller hiện tại; cách này tránh phiên cũ tắt nhầm phiên mới.

### 10.5. Chạy lệnh được định nghĩa sẵn

```csharp
case "LENH":
    var (ok, thongBao) = await Task.Run(
        () => HoTroHeThong.ThucHienLenh(tin.Lenh));
    if (kenh != controller || kenh.DaDong) return;
    await kenh.GuiAsync(new TinDieuKhien(
        "KET_QUA", tin.Lenh, thongBao, ok));
    break;
```

**Vị trí:** nhánh `LENH` trong `AgentPanel.XuLyTinAsync()`.

**Giải thích:**

- Controller gửi một mã lệnh qua TCP; Agent đưa mã đó vào `HoTroHeThong.ThucHienLenh()`.
- Hàm hỗ trợ các thao tác cố định như `restart`, `shutdown`, `cancel_shutdown`, `lock`, `mute`, `unmute`, `vol_down`, `vol_up`, `ping`; mã khác trả thất bại.
- `Task.Run` tránh chạy thao tác hệ thống đồng bộ trên luồng UI. Sau `await`, Agent kiểm tra channel còn hợp lệ rồi gửi `KET_QUA`.
- `HoTroHeThong` không nhận chuỗi shell tùy ý từ Controller; `shutdown.exe` chỉ được chạy với tham số cố định trong từng nhánh. Đây là allow-list ở tầng mã lệnh.
- Nút restart/shutdown ở Controller có hộp thoại xác nhận trước khi gửi, còn Agent hẹn giờ 15 giây; đây là bước trong luồng sản phẩm, không phải đặc tính TCP.

### 10.6. `HoTroHeThong` thực hiện lệnh trên máy Agent

```csharp
case "restart":
    ChayLenh("shutdown", "/r /t 15");
    return (true, "Đã hẹn giờ khởi động lại máy sau 15 giây.");
case "shutdown":
    ChayLenh("shutdown", "/s /t 15");
    return (true, "Đã hẹn giờ tắt máy sau 15 giây.");
case "cancel_shutdown":
    int ma = ChayLenh("shutdown", "/a");
    return ma == 0 ? (true, "Đã hủy hẹn giờ.") : (false, "Không có lịch hẹn giờ.");
case "lock":
    bool ok = LockWorkStation();
    return (ok, ok ? "Đã khóa màn hình Agent." : "Không thể khóa màn hình.");
```

**Vị trí:** [`HoTroHeThong.cs`](ThucHanh3/Bai3/HoTroHeThong.cs), `ThucHienLenh()`.

Đoạn trích tập trung vào các nhánh khởi động lại/tắt/khóa; file còn có các nhánh điều khiển âm lượng và nhánh mặc định từ chối mã không hỗ trợ.

**Giải thích:**

- Hàm trả tuple `(bool Ok, string ThongBao)`, được Agent đưa vào `TinDieuKhien("KET_QUA", ...)`.
- `ChayLenh` gọi chương trình hệ thống với tên executable và tham số cố định, không mở shell để ghép chuỗi lệnh tự do.
- `LockWorkStation()` là Windows API được khai báo qua P/Invoke; nó khóa phiên máy Agent.
- Các nhánh âm lượng dùng COM Windows Core Audio để tắt/bật tiếng hoặc thay đổi âm lượng. Đây là phần thao tác cục bộ sau khi mã lệnh đến qua mạng.
- `ping` trong lớp này chỉ tạo thông báo `Pong lúc ...`; nó không gọi ICMP và không đo thời gian mạng.

### 10.7. Keylog đi qua cùng kênh Agent TCP

```csharp
boGhiPhim.Bat(text => _ = GuiKeylogAsync(kenh, text));

private async Task GuiKeylogAsync(KenhTcp kenh, string text)
{
    if (kenh != controller || kenh.DaDong) return;
    try { await kenh.GuiAsync(new TinDieuKhien("KEYLOG", NoiDung: text)); }
    catch (Exception) { }
}
```

**Vị trí:** nhánh `KEYLOG_BAT` và `GuiKeylogAsync()` trong `AgentPanel.cs`; phần hook nằm trong [`BoGhiPhim.cs`](ThucHanh3/Bai3/BoGhiPhim.cs).

**Giải thích:**

- Khi Controller yêu cầu bật, `BoGhiPhim.Bat()` cài Windows low-level keyboard hook `WH_KEYBOARD_LL` bằng P/Invoke.
- Bộ ghi đệm ký tự, timer gom dữ liệu rồi callback về AgentPanel; AgentPanel đóng nó thành `TinDieuKhien("KEYLOG")` và gửi qua cùng `KenhTcp`.
- Khi tắt keylog, đóng Agent hoặc ngắt Controller, `BoGhiPhim.Tat()` gỡ hook và flush phần buffer còn lại.
- Mã này thu thập phím của phiên người dùng trên máy Agent; đây là thao tác nhạy cảm, cần có ủy quyền rõ ràng và được người dùng biết. Slide Chương 4 cũng yêu cầu minh bạch, đồng ý và ghi log khi giám sát.
- Cơ chế keylog độc lập với RDP: nó gửi text qua Agent TCP, không phải RDP truyền màn hình/bàn phím.

Phần callback hook chuyển phím thành buffer:

```csharp
hook = SetWindowsHookEx(WH_KEYBOARD_LL, proc, hMod, 0);

if (nCode >= 0 && (wParam == (IntPtr)WM_KEYDOWN || wParam == (IntPtr)WM_SYSKEYDOWN))
{
    int vk = Marshal.ReadInt32(lParam);
    int scan = Marshal.ReadInt32(lParam, 4);
    string kyTu = DichPhim(vk, scan);
    if (kyTu.Length > 0)
    {
        lock (khoa) choGui.Append(kyTu);
    }
}
return CallNextHookEx(hook, nCode, wParam, lParam);
```

**Giải thích:**

- `SetWindowsHookEx` cài low-level keyboard hook; `WH_KEYBOARD_LL` chọn loại hook bàn phím toàn cục, còn `proc` là callback nhận sự kiện phím.
- `wParam` lọc key-down thông thường và key-down hệ thống. `lParam` chứa virtual-key code (`vk`) và scan code; `DichPhim` đổi thành ký tự theo trạng thái Shift/Caps Lock và layout bàn phím hiện tại.
- `lock` bảo vệ `StringBuilder` dùng chung. `CallNextHookEx` chuyển sự kiện tiếp cho hook kế tiếp trong chuỗi Windows.
- Timer WinForms gọi `DayPhim()` định kỳ để lấy buffer và gọi callback gửi dữ liệu; khi dừng hook, `Tat()` cũng đẩy phần buffer cuối rồi gỡ hook.

## 11. Bài 3 — Remote Desktop qua Microsoft RDP Client Control

### 11.1. Người dùng nhập cấu hình, Control nhận thông tin

```csharp
manHinhRdp.KetNoi(
    mayDich,
    (int)numCongRdp.Value,
    taiKhoan,
    txtMatKhauRdp.Text,
    txtMienRdp.Text.Trim());
```

**Vị trí:** `ControllerPanel.KetNoiRdp()` trong `ControllerPanel.cs`; mặc định port `3389` trong `ControllerPanel.Designer.cs`.

**Giải thích:**

- Nút **Nối RDP** gọi luồng này; nó không gửi tin `TinDieuKhien` qua Agent.
- `mayDich`, port, tài khoản, mật khẩu và domain được chuyển trực tiếp vào `ManHinhRdp`, control dùng COM của Microsoft.
- `finally` xóa ô mật khẩu ngay sau khi chuyển giá trị vào control. Giá trị được dùng trong bộ nhớ của ứng dụng/ActiveX trong lúc thiết lập phiên.
- RDP port mặc định `3389`; port Agent TCP mặc định `9003`. Hai cổng phục vụ hai kênh khác nhau.

### 11.2. Tạo ActiveX và gọi kết nối RDP

```csharp
var moi = new AxMsRdpClient7NotSafeForScripting { Dock = DockStyle.Fill };
client = moi;
((ISupportInitialize)moi).BeginInit();
Controls.Add(moi);
((ISupportInitialize)moi).EndInit();
moi.CreateControl();

moi.Server = mayDich;
moi.UserName = taiKhoan;
moi.Domain = mien;
moi.AdvancedSettings7.RDPPort = cong;
moi.AdvancedSettings7.EnableCredSspSupport = true;
moi.AdvancedSettings7.AuthenticationLevel = 2;
moi.AdvancedSettings7.ClearTextPassword = matKhau;
moi.Connect();
```

**Vị trí:** [`ManHinhRdp.cs`](ThucHanh3/Bai3/ManHinhRdp.cs), `KetNoi()`.

Đoạn trích lược bớt đăng ký event, kích thước desktop, chế độ Smart Sizing và timeout; các thiết lập đó cũng nằm trong `KetNoi()`.

**Giải thích:**

- `AxMsRdpClient7NotSafeForScripting` là ActiveX wrapper cho Microsoft RDP Client Control (`mstscax.dll`). Nó do thư viện RDP quản lý giao thức Remote Desktop và hiển thị desktop từ xa.
- `BeginInit/EndInit` khởi tạo ActiveX trong WinForms; `CreateControl()` tạo handle trước khi cấu hình/kết nối.
- Các thuộc tính gán địa chỉ máy, thông tin đăng nhập, port và một số tùy chọn RDP. `Connect()` yêu cầu Microsoft RDP Client Control bắt đầu phiên.
- `EnableCredSspSupport` bật hỗ trợ CredSSP. Xác thực RDP/đàm phán phiên được Microsoft control và Windows xử lý; đây không phải JSON handshake `TH3-RDP-1` của Agent.
- `ManHinhRdp` đăng ký các event `OnConnecting`, `OnConnected`, `OnLoginComplete`, `OnDisconnected`, `OnFatalError`, `OnLogonError` để cập nhật trạng thái.
- Timer 20 giây báo lỗi nếu kết nối chưa đạt trạng thái Connected. Khi ngắt hoặc gặp lỗi, `DonClient()` tháo event handler, ngắt và dispose ActiveX.
- Chuột, bàn phím và hình ảnh desktop đi qua phiên RDP do control quản lý. Project không tự chụp từng frame để gửi qua `KenhTcp`.

### 11.3. Sự kiện RDP và cập nhật giao diện

```csharp
private void KetThucPhien(string thongBao, bool laLoi)
{
    var cu = client;
    if (cu == null) return;
    BeginInvoke((Action)(() =>
    {
        if (IsDisposed || Disposing || client != cu) return;
        DonClient();
        BaoTrangThai(thongBao, laLoi);
        KetThuc?.Invoke();
    }));
}
```

**Vị trí:** `ManHinhRdp.KetThucPhien()`.

**Giải thích:**

- `OnDisconnected`/`OnFatalError` có thể phát sinh trong callback COM; `BeginInvoke` đặt dọn dẹp vào hàng đợi luồng giao diện WinForms.
- So sánh `client != cu` bỏ callback thuộc phiên ActiveX cũ nếu người dùng đã kết nối lại.
- Sau `DonClient`, event `TrangThaiThayDoi`/`KetThuc` cập nhật `ControllerPanel` để bật/tắt nút kết nối.
- Đây là dispatch UI, không phải socket thread của Agent.

### 11.4. Thư viện interop cần cho RDP

```xml
<Reference Include="MSTSCLib">
  <HintPath>lib/MSTSCLib.dll</HintPath>
</Reference>
<Reference Include="AxMSTSCLib">
  <HintPath>lib/AxMSTSCLib.dll</HintPath>
</Reference>
```

**Vị trí:** [`ThucHanh3.csproj`](ThucHanh3/ThucHanh3.csproj). Script tạo interop là [`Generate-RdpInterop.ps1`](scripts/Generate-RdpInterop.ps1).

**Giải thích:**

- `MSTSCLib.dll` cung cấp định nghĩa COM API RDP; `AxMSTSCLib.dll` cung cấp WinForms ActiveX host/wrapper mà `ManHinhRdp` khởi tạo.
- Script tìm `mstscax.dll` của Windows và `AxImp.exe` trong Windows SDK rồi tạo hai assembly interop trong `ThucHanh3/lib`.
- Vì dựa vào Microsoft RDP Client Control/Windows Remote Desktop, RDP phía máy đích phải được bật và tài khoản cần quyền đăng nhập từ xa; đây là yêu cầu của RDP, không phải cấu hình listener `9003`.

## 12. Đối chiếu phần bảo mật trong slide Chương 4

Slide mô tả kiến trúc Console–Agent với xác thực token/chứng thư, TLS, danh sách trắng lệnh, log và kiểm tra toàn vẹn. Mã trong project có một số phần tương ứng và một số phần chưa triển khai:

| Nội dung slide | Mã hiện có trong project | Ghi chú chính xác |
| --- | --- | --- |
| Console–Agent, lệnh và kết quả | `ControllerPanel`, `AgentPanel`, `TinDieuKhien` | Có giao thức lệnh/response JSON qua TCP. |
| Framing theo độ dài | `KenhTcp.GuiAsync`/`NhanAsync` | Có header 4 byte, giới hạn kích thước bản tin. |
| Danh sách trắng lệnh | `HoTroHeThong.ThucHienLenh` | `switch` chỉ nhận mã lệnh được định nghĩa; lệnh khác bị từ chối. |
| Ghi log hai phía | `ControllerPanel`, `AgentPanel`, `GhiNhatKy` | Ghi hoạt động và kết quả vào giao diện nhật ký. |
| TLS cho kênh TCP tự viết | Không có `SslStream`/`AuthenticateAs...` trong `KenhTcp` | Bài 1, Bài 2 và Agent TCP truyền framing JSON trực tiếp trên TCP, chưa được mã hóa TLS. |
| Token/chứng thư xác thực Agent | Không có token/chứng thư cho giao thức Agent | `TH3-RDP-1` chỉ là mã nhận diện dịch vụ, không chứng minh Controller được phép. Giới hạn một kết nối cũng không phải xác thực. |
| Băm SHA-256 khi truyền tệp | `TruyenTep` Bài 2 | Kiểm tra dữ liệu nhận có khớp hash; không cung cấp mã hóa hay xác thực người gửi. |
| RDP authentication | Microsoft RDP Client Control | Đây là lớp RDP riêng dùng tài khoản Windows; không bảo vệ thay giao thức Agent TCP. |

Đây là đối chiếu giữa slide và hiện trạng mã nguồn, không suy diễn rằng `TcpClient` tự mã hóa dữ liệu. TCP cung cấp truyền byte tin cậy; muốn mã hóa/authentication cho kênh Agent cần một lớp bảo mật như TLS và cơ chế danh tính được kiểm tra ở hai đầu.

Các kênh TCP tự viết của Bài 1 và Bài 2 cũng không dùng TLS/token. Tên Client trong Bài 2 được kiểm tra trùng lặp để quản lý phòng chat; bản tin `VAO` không xác thực danh tính người dùng.

## 13. Các chủ đề giao thức khác trong slide

| Chủ đề slide | Ý nghĩa | Có trong project không? |
| --- | --- | --- |
| ICMP / `ping` | Giao thức tầng mạng hỗ trợ Echo Request/Reply và thông báo lỗi; không chạy trên TCP port. | Không gửi ICMP. Hai tính năng mang tên `PING`/`ping` là lệnh ứng dụng trong giao thức TCP của Bài 1/3. |
| HTTP/HTTPS | HTTP gửi request và nhận response; HTTPS chạy HTTP qua TLS để bảo vệ kênh. Slide nêu cổng thường gặp 80/443. | Không có `HttpClient`, HTTP server hay HTTPS endpoint. Bài 1 dùng request/response riêng trên TCP, không phải HTTP. |
| SMTP | Giao thức ứng dụng gửi thư điện tử; slide nêu các cổng 25/587. | Không có `SmtpClient`/mail feature. |
| FTP | Giao thức truyền tệp; có kênh điều khiển và kênh dữ liệu riêng, với chế độ Active/Passive. | Không có FTP client/server. Bài 2 dùng giao thức truyền tệp riêng được ghép vào chat TCP. |
| WebSocket | Giao thức ứng dụng hai chiều thường bắt đầu bằng HTTP Upgrade. | Không có WebSocket; chat dùng TCP + JSON framing riêng. |
| UDP | Datagram không kết nối, không bảo đảm giao hàng/thứ tự như TCP. | Không có `UdpClient`; các chức năng hiện tại đều dùng TCP hoặc Microsoft RDP Client Control. |
| DNS | Phân giải tên máy/tên miền thành IP. | `KenhTcp.DocIP` chỉ chấp nhận IPv4/`localhost`; không gọi `Dns`. Control RDP nhận tên máy theo API Windows của nó. |

Ghi chú về `ping`: nút Bài 1 gửi `YeuCau("PING")` tới Server, còn lệnh Agent `ping` chỉ trả chuỗi có giờ hiện tại. Không lệnh nào trong hai nhánh đo round-trip time bằng ICMP.

### Cách hiểu nhanh các giao thức slide chưa được cài đặt

- **ICMP:** hoạt động ở tầng mạng để báo lỗi/chẩn đoán. Echo Request/Reply của tiện ích `ping` là ICMP; không cần TCP port. Project không tạo ICMP packet.
- **HTTP/HTTPS:** giao thức tầng ứng dụng theo cặp request/response. HTTP định nghĩa method, header, body và status code; HTTPS thêm TLS để bảo vệ kết nối. Bài 1 có mô hình request/response tương tự về ý tưởng, nhưng JSON `YeuCau`/`KetQua` không phải HTTP.
- **SMTP:** giao thức tầng ứng dụng để gửi thư điện tử, thường dùng TCP. Project không có chức năng gửi mail.
- **FTP:** ngoài nội dung tệp còn có kênh điều khiển và kênh dữ liệu; Active/Passive mô tả bên nào mở kênh dữ liệu. Bài 2 truyền file bằng các loại tin riêng trên cùng TCP channel chat, qua Server relay.
- **DNS:** phân giải tên máy/tên miền thành địa chỉ IP; slide nêu DNS có thể dùng UDP hoặc TCP cổng 53. `KenhTcp.DocIP` không gọi DNS, trong khi RDP control được nhận tên máy trực tiếp.
- **WebSocket:** giao thức ứng dụng hai chiều thường khởi tạo qua HTTP Upgrade. Project không nâng cấp HTTP connection thành WebSocket.

## 14. Bảng lần theo các phương thức mạng

| Phương thức | Nằm ở đâu | Ai gọi / kết quả |
| --- | --- | --- |
| `KenhTcp.KetNoiAsync` | `Chung/KenhTcp.cs` | Client Bài 1/2/3 gọi; trả `Task<KenhTcp>` sau connect và service handshake. |
| `KenhTcp.GuiAsync<T>` | `Chung/KenhTcp.cs` | Tất cả Client/Server gọi; trả `Task` sau khi ghi một khung JSON. |
| `KenhTcp.NhanAsync<T>` | `Chung/KenhTcp.cs` | Tất cả Client/Server gọi; trả `Task<T>` sau khi đọc đủ khung và deserialize. |
| `MayChuTcp` constructor | `Chung/MayChuTcp.cs` | `FormServer1`, `PhongChat`, `AgentPanel` gọi; bind/start listener và bắt đầu nhận Client. |
| `MayChuTcp.ChoKetNoiAsync` | `Chung/MayChuTcp.cs` | Được khởi động khi tạo listener; nhận socket rồi khởi chạy xử lý từng Client. |
| `FormServer1.PhucVuAsync` | `Bai1/FormServer1.cs` | `MayChuTcp` gọi; nhận `YeuCau`, gọi `PhepTinh`, gửi `KetQua`. |
| `PhepTinh.XuLy` | `Bai1/PhepTinh.cs` | `FormServer1` gọi; trả kết quả nghiệp vụ. |
| `PhongChat.PhucVuAsync` | `Bai2/PhongChat.cs` | `MayChuTcp` gọi; đăng ký tên và nhận tin từ một Client. |
| `PhongChat.XuLyAsync` | `Bai2/PhongChat.cs` | `PhucVuAsync` gọi; route chat hoặc giao cho bộ xử lý truyền tệp. |
| `TruyenTep.MoiAsync`/`NhanAsync` | `Bai2/TruyenTep.cs` | `FormClient2` và vòng đọc tin gọi; thực hiện state machine file transfer. |
| `ControllerPanel.KetNoiAsync` | `Bai3/ControllerPanel.cs` | Nút nối Agent gọi; mở TCP channel và bắt đầu nhận `TinDieuKhien`. |
| `AgentPanel.PhucVuAsync` | `Bai3/AgentPanel.cs` | `MayChuTcp` gọi; gửi thông tin Agent rồi đọc lệnh. |
| `AgentPanel.XuLyTinAsync` | `Bai3/AgentPanel.cs` | Agent gọi cho từng lệnh; điều phối xử lý hệ thống/keylog và gửi response. |
| `ManHinhRdp.KetNoi` | `Bai3/ManHinhRdp.cs` | Nút Nối RDP gọi gián tiếp; khởi tạo Microsoft RDP control. |

## 15. Các điểm cần nhớ khi đọc project

1. `async/await` chủ yếu giúp không chặn luồng khi chờ mạng. `Task` biểu diễn công việc; bản thân nó không có nghĩa là một thread mới.
2. `Task.Run` dùng ThreadPool cho một đoạn đồng bộ/CPU hoặc thao tác có thể chặn; project dùng ở xử lý phép tính Bài 1 và lệnh hệ thống Bài 3.
3. `Task.WhenAll` chờ nhiều tác vụ độc lập; nó không tự giới hạn hay tạo một thread cố định cho mỗi tác vụ.
4. TCP là luồng byte, nên project cần framing 4 byte độ dài để tái tạo ranh giới JSON.
5. `SemaphoreSlim` bảo vệ việc ghi nhiều bản tin lên cùng socket; `lock` bảo vệ buffer bàn phím dùng chung.
6. Bài 1, Bài 2 và Agent Bài 3 đều dùng TCP; RDP là kết nối Microsoft riêng, không đi qua `MayChuTcp`.
7. Bài 2 truyền tệp qua Server theo chunk và kiểm tra SHA-256; đây không phải FTP.
8. Mã `TH1`, `TH2`, `TH3-RDP-1` phân biệt dịch vụ, không phải xác thực bảo mật.
9. Các chủ đề ICMP, SMTP, HTTP, FTP và UDP có trong slide dùng để học giao thức; chúng không được cài đặt trong project hiện tại.

