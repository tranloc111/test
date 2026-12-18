# Giải thích mã nguồn Bài 1 – TCP Socket

Tài liệu này giải thích luồng chạy của tab **Bài 1 - Tính toán & kiểm tra số**. Với mỗi đoạn mã, phần giải thích nằm ngay bên dưới đoạn đó. Các tên control (nút, ô nhập, nhãn) được khai báo trong file `Designer.cs`; phần xử lý khi người dùng bấm nút nằm trong file `.cs` tương ứng.

## 1. Các file tham gia và luồng tổng quát

| File | Vai trò trong Bài 1 |
| --- | --- |
| [`Program.cs`](ThucHanh3/Program.cs) | Khởi tạo WinForms và mở cửa sổ chính. |
| [`FormChinh.cs`](ThucHanh3/FormChinh.cs) | Xử lý tab Bài 1, mở cửa sổ Server/Client và truyền cấu hình IP, cổng. |
| [`FormChinh.Designer.cs`](ThucHanh3/FormChinh.Designer.cs) | Khai báo các control trên tab Bài 1; cổng mặc định là `9001`, IP mặc định là `127.0.0.1`. |
| [`Bai1/FormServer1.cs`](ThucHanh3/Bai1/FormServer1.cs) | Bật/tắt Server, nhận yêu cầu từ các Client, gọi lớp xử lý phép tính và ghi nhật ký. |
| [`Bai1/FormClient1.cs`](ThucHanh3/Bai1/FormClient1.cs) | Kết nối tới Server, gửi lệnh, nhận và hiển thị kết quả. |
| [`Bai1/PhepTinh.cs`](ThucHanh3/Bai1/PhepTinh.cs) | Định nghĩa dữ liệu yêu cầu/kết quả và xử lý các lệnh `TIN`, `TINH`, `SO`, `PING`. |
| [`Chung/MayChuTcp.cs`](ThucHanh3/Chung/MayChuTcp.cs) | Lắng nghe kết nối TCP và tạo kênh riêng cho mỗi Client. |
| [`Chung/KenhTcp.cs`](ThucHanh3/Chung/KenhTcp.cs) | Tạo kết nối TCP, đóng khung và gửi/nhận JSON, báo lỗi mạng. |
| [`Chung/GiaoDien.cs`](ThucHanh3/Chung/GiaoDien.cs) | Hàm tiện ích dùng chung như lấy IP LAN và ghi nhật ký. |

Luồng thực tế:

```text
Tab Bài 1 → mở FormServer1 → bấm “Bật Server” → MayChuTcp lắng nghe cổng 9001
Tab Bài 1 → mở FormClient1 → bấm “Kết nối” → KenhTcp kết nối và xác nhận dịch vụ “TH1”
Client tạo YeuCau → KenhTcp gửi JSON → Server nhận → PhepTinh.XuLy → Server gửi KetQua
Client nhận KetQua → ghi nội dung lên RichTextBox
```

**Lưu ý về hai nút mở cửa sổ:** `btnMoServer1` chỉ mở cửa sổ Server. Người dùng còn phải bấm **Bật Server** trong cửa sổ đó thì `TcpListener` mới bắt đầu lắng nghe. Tương tự, mở cửa sổ Client chưa kết nối mạng cho đến khi bấm **Kết nối**.

## 2. Kiểu dữ liệu và thuật ngữ dùng trong phần giải thích

### Lệnh và kết quả

```csharp
internal record YeuCau(string Lenh, string A = "", string Phep = "", string B = "");
internal record KetQua(bool ThanhCong, string NoiDung);
```

**Giải thích ngay dưới:**

- `record YeuCau` tạo một kiểu dữ liệu chứa một yêu cầu. `Lenh` cho Server biết phải làm gì; `A`, `Phep`, `B` chứa dữ liệu đi kèm. Các tham số có giá trị mặc định `""`, vì vậy lệnh như `new YeuCau("PING")` không cần truyền đủ bốn giá trị. Khởi tạo đối tượng không trả về kết quả xử lý; nó tạo ra một đối tượng `YeuCau`.
- `record KetQua` là dữ liệu Server trả về: `ThanhCong` là `true` hoặc `false`, còn `NoiDung` là chuỗi hiển thị cho người dùng.
- Hai kiểu này được khai báo trong [`PhepTinh.cs`](ThucHanh3/Bai1/PhepTinh.cs). Client tạo `YeuCau`; Server nhận yêu cầu đó và tạo `KetQua` bằng `PhepTinh.XuLy`.

Các directive đầu file `PhepTinh.cs`:

```csharp
using System.Globalization;

namespace ThucHanh3.Bai1;
```

**Giải thích ngay dưới:**

- `using System.Globalization;` cho phép dùng `CultureInfo` và `NumberStyles` trong hàm đọc số mà không cần ghi tên đầy đủ của namespace.
- `namespace ThucHanh3.Bai1;` đặt `YeuCau`, `KetQua`, `PhepTinh` trong namespace Bài 1.

### `async`, `await`, `Task` và `void`

- `async Task` là phương thức có thể chờ công việc bất đồng bộ, chẳng hạn chờ kết nối hoặc chờ dữ liệu mạng. Phương thức hoàn tất với một `Task`; nếu là `Task<T>` thì người gọi có thể nhận giá trị kiểu `T` bằng `await`.
- `await` chờ công việc hoàn thành mà không giữ giao diện WinForms đứng im trong lúc chờ mạng.
- `void` nghĩa là phương thức không trả về giá trị. Nó vẫn có thể thay đổi giao diện, ghi nhật ký hoặc gửi dữ liệu.
- Các constructor như `new FormClient1(...)` và `new MayChuTcp(...)` khởi tạo đối tượng; constructor không có kiểu trả về khai báo riêng.

## 3. Chương trình mở tab Bài 1

### 3.1. Điểm bắt đầu của ứng dụng

```csharp
global using ThucHanh3.Chung;

namespace ThucHanh3;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new FormChinh());
    }
}
```

**Giải thích ngay dưới:**

- `global using ThucHanh3.Chung;` dùng các kiểu trong namespace `ThucHanh3.Chung` trong toàn dự án mà không phải viết lại `using` ở mỗi file. Nhờ đó các file gọi được `KenhTcp`, `MayChuTcp` và các tiện ích liên quan.
- `namespace ThucHanh3;` đặt `Program` và `FormChinh` trong cùng namespace.
- `[STAThread]` chạy luồng giao diện theo mô hình STA mà WinForms và một số thành phần Windows yêu cầu.
- `ApplicationConfiguration.Initialize()` áp dụng cấu hình WinForms của dự án trước khi tạo giao diện. Không trả về giá trị.
- `Application.Run(new FormChinh())` tạo cửa sổ chính và bắt đầu vòng lặp sự kiện WinForms. Cửa sổ hiện ra với tab đầu tiên được chọn; trong [`FormChinh.Designer.cs`](ThucHanh3/FormChinh.Designer.cs), `tabBai1` có `TabIndex = 0`.

### 3.2. Nối các sự kiện của tab chính với phần xử lý

Các trường đầu lớp trong [`FormChinh.cs`](ThucHanh3/FormChinh.cs):

```csharp
private Bai1.FormServer1? server1;
private Bai2.FormServer2? server2;
private int soClientChat;
```

**Giải thích ngay dưới:**

- `server1` giữ tham chiếu tới cửa sổ Server Bài 1 để lần bấm tiếp theo có thể hiện lại cửa sổ đang có thay vì mở thêm Server. Dấu `?` cho biết biến có thể là `null`.
- `server2` làm việc tương tự cho Bài 2; tab Bài 1 không sử dụng trực tiếp biến này.
- `soClientChat` đếm/đánh số cửa sổ Client Bài 2; không tham gia xử lý Client Bài 1.

Đoạn dưới trích các dòng liên quan đến Bài 1 trong constructor `FormChinh()` ở [`FormChinh.cs`](ThucHanh3/FormChinh.cs). Các đăng ký sự kiện Bài 2 cùng nằm trong constructor nhưng không tham gia luồng Bài 1.

```csharp
public FormChinh()
{
    InitializeComponent();

    Load += (_, _) =>
    {
        if (DesignMode) return;
        GanBieuTuong(this);
        CapNhatThongTinMang();
    };

    btnMoServer1.Click += (_, _) => MoServer1();
    btnMoClient1.Click += (_, _) =>
        MoCuaSo(new Bai1.FormClient1(txtIp1.Text.Trim(), (int)numCong1.Value));

    chkLan1.CheckedChanged += (_, _) => CapNhatThongTinMang();
    numCong1.ValueChanged += (_, _) => CapNhatThongTinMang();
}
```

**Giải thích ngay dưới:**

- `InitializeComponent()` là phương thức sinh trong [`FormChinh.Designer.cs`](ThucHanh3/FormChinh.Designer.cs). Nó tạo tab, ô nhập IP, ô chọn cổng, checkbox LAN và các nút. Phương thức trả về `void`.
- `Load += ...` đăng ký một hàm chạy khi cửa sổ chính được nạp. Hai dấu `_` là tham số sự kiện không dùng đến.
- `if (DesignMode) return;` bỏ qua việc cập nhật khi Form đang được mở trong trình thiết kế Visual Studio. `return` kết thúc hàm xử lý sự kiện hiện tại.
- `GanBieuTuong(this)` gọi hàm tiện ích trong [`GiaoDien.cs`](ThucHanh3/Chung/GiaoDien.cs), gán icon của chương trình cho Form. Trả về `void`.
- `CapNhatThongTinMang()` cập nhật dòng mô tả IP/cổng ở tab Bài 1 và Bài 2. Nó trả về `void`; phần Bài 1 sử dụng `DiaChiLan()` và checkbox `chkLan1`.
- `btnMoServer1.Click += ...` đăng ký xử lý sự kiện bấm nút **Mở Server**. Khi bấm, nó gọi `MoServer1()`; hàm này mở cửa sổ Server nhưng chưa bật socket lắng nghe.
- `btnMoClient1.Click += ...` đăng ký xử lý nút **Mở Client**. `txtIp1.Text.Trim()` đọc IP ở ô nhập và bỏ khoảng trắng đầu/cuối; `(int)numCong1.Value` đổi giá trị cổng kiểu `decimal` sang `int`.
- `new Bai1.FormClient1(ip, cong)` gọi constructor có tham số của Client để đặt trước IP và cổng cho cửa sổ mới. Kết quả của biểu thức `new` là một đối tượng `FormClient1`.
- `MoCuaSo(...)` nhận Form vừa tạo và hiển thị nó. Nó không trả về giá trị.
- `chkLan1.CheckedChanged` và `numCong1.ValueChanged` là sự kiện khi đổi checkbox LAN hoặc cổng. Cả hai gọi `CapNhatThongTinMang()` để cập nhật nội dung hiển thị.
- Các nút và control nói trên được khai báo, đặt tên và gán giá trị ban đầu trong `FormChinh.Designer.cs`; riêng `txtIp1` mặc định là `127.0.0.1`, `numCong1` mặc định là `9001`.

### 3.3. Mở, hiện lại và đóng các cửa sổ

```csharp
private void MoServer1()
{
    if (server1 == null || server1.IsDisposed)
    {
        server1 = new Bai1.FormServer1((int)numCong1.Value, chkLan1.Checked);
        MoCuaSo(server1);
    }
    else HienCuaSo(server1);
}

private void MoCuaSo(Form cuaSo)
{
    cuaSo.Show(this);
}

private static void HienCuaSo(Form cuaSo)
{
    if (cuaSo.WindowState == FormWindowState.Minimized)
        cuaSo.WindowState = FormWindowState.Normal;
    cuaSo.Activate();
}
```

**Giải thích ngay dưới:**

- `server1 == null` kiểm tra chưa có cửa sổ Server. `server1.IsDisposed` kiểm tra cửa sổ cũ đã bị hủy chưa. Nếu một trong hai đúng, cần tạo cửa sổ mới.
- `new Bai1.FormServer1((int)numCong1.Value, chkLan1.Checked)` truyền cổng và trạng thái checkbox LAN vào constructor Server. Constructor lưu hai giá trị vào control tương ứng.
- `MoCuaSo(server1)` gọi `Form.Show(this)`. `this` đặt Form chính làm chủ sở hữu của cửa sổ Server; cửa sổ Server được ghi nhận trong `OwnedForms` của Form chính.
- Nếu cửa sổ Server đã tồn tại, `HienCuaSo(server1)` tránh tạo thêm một cửa sổ Server mới.
- `WindowState` cho biết cửa sổ đang bình thường, phóng to hay thu nhỏ. Nếu đang thu nhỏ (`Minimized`), gán `Normal` để đưa cửa sổ về trạng thái nhìn thấy được.
- `Activate()` yêu cầu Windows đưa cửa sổ lên trước và nhận focus. Trả về `void`.
- `MoCuaSo` chỉ hiển thị Form. Server thực sự bắt đầu lắng nghe khi người dùng bấm nút trong cửa sổ Server, sự kiện đó gọi `Bat()` ở `FormServer1.cs`.

```csharp
private void CapNhatThongTinMang()
{
    string ipLan = DiaChiLan();
    lblThongTinMang1.Text = $"Cổng: {numCong1.Value} • IP máy này: {(chkLan1.Checked ? ipLan : "127.0.0.1")}";
    lblThongTinMang2.Text = $"Cổng: {numCong2.Value} • IP máy này: {(chkLan2.Checked ? ipLan : "127.0.0.1")}";
}

protected override void OnFormClosing(FormClosingEventArgs e)
{
    base.OnFormClosing(e);
    if (e.Cancel) return;

    tabBai3.DonDep();
    foreach (var cuaSo in OwnedForms)
        cuaSo.Close();
}
```

**Giải thích ngay dưới:**

- `DiaChiLan()` lấy một địa chỉ IPv4 LAN phù hợp từ tiện ích trong `GiaoDien.cs`; trả về chuỗi IP. Nếu không tìm được thì trả `127.0.0.1`.
- Biểu thức điều kiện `chkLan1.Checked ? ipLan : "127.0.0.1"` chọn IP LAN khi checkbox được đánh dấu; nếu không, hiển thị địa chỉ loopback để kết nối trên cùng máy.
- Hai dòng gán `.Text` chỉ cập nhật nhãn thông tin mạng. Dòng Bài 1 đọc cổng `numCong1` và checkbox `chkLan1`.
- `OnFormClosing` được WinForms gọi khi người dùng đóng Form chính. `base.OnFormClosing(e)` cho lớp `Form` gốc xử lý sự kiện đóng trước.
- `e.Cancel` cho biết một xử lý khác đã hủy việc đóng hay chưa. Nếu đóng bị hủy, `return` để không dọn các cửa sổ còn đang dùng.
- `tabBai3.DonDep()` dọn tài nguyên riêng của tab Bài 3. Đây là lệnh dọn chung của Form chính; không tham gia xử lý yêu cầu Bài 1.
- `OwnedForms` là danh sách các Form được mở với `Show(this)`. `foreach` lần lượt gọi `Close()` để đóng các cửa sổ Server/Client thuộc Form chính.

## 4. Cửa sổ Server Bài 1

### 4.1. Khởi tạo và nối sự kiện

Các trường đầu lớp trong [`FormServer1.cs`](ThucHanh3/Bai1/FormServer1.cs):

```csharp
private MayChuTcp? server;
private int soThuTu;
private int soKhach;
```

**Giải thích ngay dưới:**

- `server` giữ đối tượng listener `MayChuTcp` đang hoạt động. `null` nghĩa là Server chưa bật; dấu `?` cho phép trạng thái null.
- `soThuTu` đánh số Client từng kết nối để ghi nhật ký dễ phân biệt.
- `soKhach` lưu số Client hiện đang được phục vụ và được tăng/giảm trong `PhucVuAsync`.

```csharp
public FormServer1()
{
    InitializeComponent();
    Load += (_, _) =>
    {
        if (DesignMode) return;
        GanBieuTuong(this);
        CapNhatGiaoDien(false);
    };
    btnXoaNhatKy.Click += (_, _) => rtbNhatKy.Clear();
    btnBatTat.Click += (_, _) => { if (server == null) Bat(); else Dung(); };
    FormClosed += (_, _) => Dung();
}

public FormServer1(int cong, bool lan) : this()
{
    numCong.Value = Math.Clamp(cong, (int)numCong.Minimum, (int)numCong.Maximum);
    chkLan.Checked = lan;
}
```

**Giải thích ngay dưới:**

- `InitializeComponent()` tạo giao diện Server trong [`FormServer1.Designer.cs`](ThucHanh3/Bai1/FormServer1.Designer.cs), gồm ô cổng, checkbox LAN, nút bật/tắt, nhãn trạng thái và nhật ký.
- Sự kiện `Load` đặt icon và gọi `CapNhatGiaoDien(false)` để hiển thị trạng thái ban đầu là Server chưa bật.
- `rtbNhatKy.Clear()` xóa nội dung trong RichTextBox nhật ký; phương thức của control trả về `void`.
- Khi bấm `btnBatTat`, `server == null` nghĩa là chưa có Server TCP nên gọi `Bat()`. Nếu `server` đã có đối tượng thì gọi `Dung()` để dừng.
- `FormClosed` chạy khi cửa sổ Server đóng, gọi `Dung()` để giải phóng listener và các kênh Client.
- `FormServer1(int cong, bool lan) : this()` trước hết gọi constructor không tham số, nhờ đó giao diện và sự kiện được khởi tạo. Sau đó constructor này đặt cổng và checkbox từ tab chính.
- `Math.Clamp(cong, minimum, maximum)` giới hạn cổng trong khoảng mà NumericUpDown cho phép, ở giao diện này từ `1` đến `65535`. Trả về `int` nằm trong khoảng đó.
- `chkLan.Checked = lan` sao chép lựa chọn LAN từ tab chính sang cửa sổ Server.

### 4.2. Bật/tắt Server và cập nhật giao diện

```csharp
public void Bat()
{
    if (server != null) return;
    try
    {
        server = new MayChuTcp((int)numCong.Value, chkLan.Checked, "TH1", PhucVuAsync,
            loi => rtbNhatKy.GhiNhatKy(loi, Do));
        CapNhatGiaoDien(true);
        rtbNhatKy.GhiNhatKy(lblTrangThai.Text, Xanh);
    }
    catch (Exception loi)
    {
        CapNhatGiaoDien(false, KenhTcp.BaoLoi(loi));
    }
}

private void Dung()
{
    if (server != null)
    {
        server.Dispose();
        server = null;
        if (!IsDisposed) rtbNhatKy.GhiNhatKy("Đã dừng Server.");
    }
    if (!IsDisposed) CapNhatGiaoDien(false);
}
```

**Giải thích ngay dưới:**

- `Bat()` trả về `void`; nó thực hiện tác dụng phụ là tạo Server TCP và cập nhật giao diện.
- `if (server != null) return;` ngăn tạo listener lần thứ hai nếu Server đã bật.
- `new MayChuTcp(...)` gọi constructor ở [`MayChuTcp.cs`](ThucHanh3/Chung/MayChuTcp.cs). Các đối số lần lượt là cổng, có lắng nghe trên mạng LAN hay chỉ máy hiện tại, mã dịch vụ `"TH1"`, hàm phục vụ mỗi Client và hàm ghi lỗi.
- `PhucVuAsync` được truyền dưới dạng method group. `MayChuTcp` sẽ gọi nó sau khi một Client kết nối và nhận mã dịch vụ.
- `loi => rtbNhatKy.GhiNhatKy(loi, Do)` là hàm nhận chuỗi lỗi từ `MayChuTcp`, rồi ghi chuỗi đó màu đỏ vào nhật ký. `Do` là màu dùng chung được khai báo trong `GiaoDien.cs`.
- Nếu tạo listener thành công, `CapNhatGiaoDien(true)` chuyển giao diện sang trạng thái đang chạy; nhật ký ghi thêm địa chỉ/cổng đang lắng nghe.
- `catch (Exception loi)` bắt lỗi lúc bật Server, ví dụ cổng đã được chương trình khác sử dụng. `KenhTcp.BaoLoi(loi)` đổi exception thành câu dễ đọc; nó trả về `string`, được chuyển cho `CapNhatGiaoDien` để hiện lên nhãn trạng thái.
- `server.Dispose()` gọi phương thức dọn của `MayChuTcp`: dừng listener và đóng các kênh Client đang hoạt động. `Dispose()` không trả về giá trị.
- `server = null` đánh dấu Server đã tắt để nút có thể bật lại.
- `IsDisposed` kiểm tra cửa sổ đã bị hủy chưa. Nếu còn dùng được thì mới ghi nhật ký và cập nhật control.

```csharp
private void CapNhatGiaoDien(bool bat, string? loi = null)
{
    numCong.Enabled = !bat;
    chkLan.Enabled = !bat;
    btnBatTat.Text = bat ? "Dừng Server" : "Bật Server";
    btnBatTat.BackColor = bat ? Do : Xanh;
    lblTrangThai.ForeColor = loi != null ? Do : bat ? Xanh : Phu;
    string diaChi = chkLan.Checked ? DiaChiLan() : "127.0.0.1";
    lblTrangThai.Text = loi ?? (bat ? $"Đang lắng nghe tại {diaChi}:{numCong.Value}" : "Server chưa bật");
}
```

**Giải thích ngay dưới:**

- Tham số `bat` cho biết Server đang bật hay tắt; `loi` có thể là chuỗi lỗi hoặc `null`. Phương thức trả về `void` và chỉ cập nhật giao diện.
- Khi Server bật, `numCong.Enabled` và `chkLan.Enabled` thành `false`, tránh đổi cấu hình trong khi listener đang dùng cổng/IP đó.
- Toán tử `!bat` đảo giá trị `bool`: Server bật thì control bị khóa; Server tắt thì được sửa.
- Toán tử điều kiện `bat ? ... : ...` chọn chữ và màu cho nút theo trạng thái Server.
- Dòng chọn màu trạng thái ưu tiên màu đỏ nếu có lỗi; nếu không thì xanh khi đang bật hoặc màu phụ khi đang tắt.
- `chkLan.Checked ? DiaChiLan() : "127.0.0.1"` lấy IP LAN khi cho phép kết nối LAN; nếu không, Server chỉ nghe trên máy cục bộ.
- `loi ?? (...)` dùng nội dung lỗi nếu `loi` khác `null`; nếu không có lỗi thì hiển thị trạng thái đang lắng nghe hoặc chưa bật.

### 4.3. Nhận yêu cầu và gửi kết quả cho một Client

```csharp
private async Task PhucVuAsync(KenhTcp kenh)
{
    int ma = ++soThuTu;
    lblDemClient.Text = $"{++soKhach} Client đang kết nối";
    rtbNhatKy.GhiNhatKy($"Khách #{ma} đã vào từ {kenh.DiaChi}", Xanh);
    try
    {
        while (!kenh.DaDong)
        {
            var tin = await kenh.NhanAsync<YeuCau>();
            var kq = await Task.Run(() => PhepTinh.XuLy(tin));
            if (kenh.DaDong) break;
            rtbNhatKy.GhiNhatKy($"#{ma}   {tin.Lenh}   →   {kq.NoiDung}", kq.ThanhCong ? Muc : Do);
            await kenh.GuiAsync(kq);
        }
    }
    finally
    {
        soKhach--;
        if (!IsDisposed)
        {
            lblDemClient.Text = $"{soKhach} Client đang kết nối";
            rtbNhatKy.GhiNhatKy($"Khách #{ma} đã rời.", Phu);
        }
    }
}
```

**Giải thích ngay dưới:**

- `Task` cho biết đây là hàm bất đồng bộ không trả về dữ liệu cho bên gọi. Nó chỉ hoàn tất sau khi Client ngắt hoặc quá trình phục vụ kết thúc.
- `KenhTcp kenh` là kết nối TCP riêng đã được `MayChuTcp` tạo cho Client này. `kenh.DiaChi` trả về địa chỉ endpoint của Client; `kenh.DaDong` cho biết kênh đã đóng chưa.
- `++soThuTu` tăng số thứ tự khách rồi lấy giá trị mới để phân biệt các Client trong nhật ký.
- `++soKhach` tăng bộ đếm Client đang nối; sau đó cập nhật nhãn `lblDemClient`.
- `GhiNhatKy(...)` là extension method trong [`GiaoDien.cs`](ThucHanh3/Chung/GiaoDien.cs). Nó thêm thời gian và nội dung vào RichTextBox, cuộn xuống cuối; không trả về giá trị.
- `while (!kenh.DaDong)` tiếp tục xử lý khi kênh còn mở.
- `await kenh.NhanAsync<YeuCau>()` gọi hàm nhận của `KenhTcp`, đọc một bản tin JSON và chuyển thành đối tượng `YeuCau`. Kết quả kiểu `YeuCau` được gán vào `tin`.
- `Task.Run(() => PhepTinh.XuLy(tin))` đưa phần tính toán/kiểm tra số sang ThreadPool để tránh chiếm luồng giao diện. Lambda gọi `PhepTinh.XuLy` và trả về `KetQua`; `await` nhận đối tượng đó vào `kq`.
- `if (kenh.DaDong) break;` dừng vòng lặp nếu Client đã ngắt trong lúc Server tính toán. `break` thoát khỏi vòng `while`.
- Nhật ký ghi số khách, tên lệnh và nội dung kết quả. `kq.ThanhCong ? Muc : Do` chọn màu thường cho kết quả thành công, màu đỏ nếu yêu cầu thất bại.
- `await kenh.GuiAsync(kq)` tuần tự hóa `KetQua` thành JSON rồi gửi lại cho đúng Client trên cùng kênh TCP. Phương thức trả về `Task`, không có giá trị kết quả.
- `finally` luôn chạy khi vòng phục vụ kết thúc, kể cả khi có exception. Nó giảm bộ đếm Client.
- `if (!IsDisposed)` ngăn cập nhật control của cửa sổ đã bị đóng. Nếu cửa sổ còn tồn tại, nhãn số Client và nhật ký được cập nhật.

## 5. Cửa sổ Client Bài 1

### 5.1. Khởi tạo và nối sự kiện cho các nút

Hai trường đầu lớp trong [`FormClient1.cs`](ThucHanh3/Bai1/FormClient1.cs):

```csharp
private KenhTcp? kenh;
private CancellationTokenSource? phien;
```

**Giải thích ngay dưới:**

- `kenh` là kết nối TCP của Client hiện tại; `null` nghĩa là chưa có kênh đang dùng.
- `phien` quản lý thời gian sống/hủy phiên kết nối hiện tại. Hai trường được đặt lại thành `null` trong `Ngat()` sau khi tài nguyên được giải phóng.

```csharp
public FormClient1()
{
    InitializeComponent();
    cboPhep.SelectedIndex = 0;

    Load += (_, _) =>
    {
        if (DesignMode) return;
        GanBieuTuong(this);
        CapNhatKetNoi(false);
    };

    btnBatTat.Click += async (_, _) =>
    {
        if (kenh == null) await KetNoiAsync();
        else Ngat();
    };
    btnGuiTin.Click += async (_, _) => await GuiAsync(new YeuCau("TIN", txtTin.Text));
    btnTinh.Click += async (_, _) => await GuiAsync(new YeuCau("TINH", txtA.Text, cboPhep.Text, txtB.Text));
    btnKiemTra.Click += async (_, _) => await GuiAsync(new YeuCau("SO", txtSo.Text));
    btnPing.Click += async (_, _) => await GuiAsync(new YeuCau("PING"));
    btnSongSong.Click += async (_, _) => await ThuSongSongAsync();
    btnXoa.Click += (_, _) => rtbKetQua.Clear();

    txtTin.KeyDown += (_, e) => KhiEnter(e, btnGuiTin);
    txtA.KeyDown += (_, e) => KhiEnter(e, btnTinh);
    txtB.KeyDown += (_, e) => KhiEnter(e, btnTinh);
    txtSo.KeyDown += (_, e) => KhiEnter(e, btnKiemTra);
    FormClosed += (_, _) => Ngat();
}

public FormClient1(string ip, int cong) : this()
{
    txtIp.Text = ip;
    numCong.Value = Math.Clamp(cong, (int)numCong.Minimum, (int)numCong.Maximum);
}
```

**Giải thích ngay dưới:**

- `InitializeComponent()` tạo các control Client trong [`FormClient1.Designer.cs`](ThucHanh3/Bai1/FormClient1.Designer.cs): ô IP/cổng, ô tin nhắn, hai số và phép tính, ô số nguyên, các nút, vùng kết quả.
- `cboPhep.SelectedIndex = 0` chọn phần tử đầu tiên trong danh sách phép tính. Designer khai báo danh sách `+`, `-`, `*`, `/`, nên phần tử đầu tiên là `+`.
- Khi Form nạp, mã đặt icon và gọi `CapNhatKetNoi(false)` để hiện trạng thái chưa kết nối, đồng thời khóa các nút gửi lệnh.
- Nút `btnBatTat` kiểm tra `kenh`: chưa có kênh thì gọi `KetNoiAsync()`; đang có kênh thì gọi `Ngat()`.
- Mỗi lambda `async` ở sự kiện nút cho phép dùng `await` bên trong. `btnGuiTin` tạo lệnh `TIN` với nội dung lấy từ `txtTin.Text`.
- Nút tính tạo `YeuCau("TINH", A, Phep, B)`: hai chuỗi số lấy từ `txtA`, `txtB`; toán tử lấy từ `cboPhep.Text`.
- Nút kiểm tra tạo lệnh `SO` với số nguyên dạng chuỗi. Nút Ping tạo `PING`, không cần tham số khác.
- Nút gửi song song gọi `ThuSongSongAsync()`. Nút xóa gọi `RichTextBox.Clear()` để xóa nội dung đang hiện.
- Các sự kiện `KeyDown` chuyển phím Enter thành thao tác bấm nút tương ứng qua `KhiEnter`; các control và nút này được khai báo trong Designer.
- `FormClosed` gọi `Ngat()` để đóng kết nối và hủy token khi Client đóng.
- Constructor `FormClient1(string ip, int cong) : this()` chạy constructor mặc định trước để dựng giao diện và đăng ký sự kiện, rồi điền IP/cổng từ Form chính.
- `Math.Clamp` giới hạn cổng theo `Minimum`/`Maximum` của NumericUpDown. `numCong.Value` là `decimal`, vì vậy mã dùng `(int)` khi truyền/nhận cổng dạng số nguyên.

### 5.2. Nhấn Enter, cập nhật trạng thái và bật/tắt các nút chức năng

```csharp
private static void KhiEnter(KeyEventArgs e, Button nut)
{
    if (e.KeyCode != Keys.Enter) return;
    e.SuppressKeyPress = true;
    nut.PerformClick();
}

private void CapNhatKetNoi(bool bat, string? loi = null)
{
    txtIp.Enabled = !bat;
    numCong.Enabled = !bat;
    btnBatTat.Enabled = true;
    btnBatTat.Text = bat ? "Ngắt kết nối" : "Kết nối";
    btnBatTat.BackColor = bat ? Do : Xanh;
    lblTrangThai.ForeColor = loi != null ? Do : bat ? Xanh : Phu;
    lblTrangThai.Text = loi ?? (bat ? $"Đã kết nối tới {txtIp.Text}:{numCong.Value}" : "Chưa kết nối");
    ChoGui(bat);
}

private void ChoGui(bool bat)
{
    btnGuiTin.Enabled = btnTinh.Enabled = btnKiemTra.Enabled = btnPing.Enabled = btnSongSong.Enabled = bat;
}
```

**Giải thích ngay dưới:**

- `KhiEnter` trả về `void`. Nếu phím vừa nhấn không phải Enter, `return` bỏ qua phần còn lại.
- `e.SuppressKeyPress = true` ngăn Enter tiếp tục tạo tiếng “bíp” hoặc ký tự xuống dòng trong ô nhập.
- `nut.PerformClick()` giả lập bấm nút do tham số `nut` chỉ định. Nó kích hoạt cùng sự kiện `Click` như người dùng bấm chuột.
- `CapNhatKetNoi` nhận trạng thái kết nối `bat` và thông báo lỗi tùy chọn `loi`; nó cập nhật IP, cổng, nút kết nối, nhãn trạng thái rồi gọi `ChoGui`.
- Khi kết nối đã bật, IP và cổng bị khóa để không sửa cấu hình giữa phiên. Nút kết nối luôn được bật; chữ và màu đổi theo trạng thái.
- `loi != null ? Do : bat ? Xanh : Phu` chọn màu đỏ nếu có lỗi, xanh nếu kết nối thành công và màu phụ nếu đang ngắt.
- `loi ?? (...)` hiển thị chuỗi lỗi nếu có. Nếu không, nó hiển thị IP/cổng đang kết nối hoặc `Chưa kết nối`.
- `ChoGui(bat)` bật hoặc khóa các nút gửi tin, tính, kiểm tra số, Ping và gửi song song.
- Chuỗi gán `btnGuiTin.Enabled = ... = bat` gán cùng một giá trị cho tất cả các thuộc tính `Enabled`.

### 5.3. Kết nối đến Server, nhận phản hồi và ngắt kết nối

```csharp
public async Task KetNoiAsync()
{
    if (phien != null) return;
    txtIp.Enabled = numCong.Enabled = btnBatTat.Enabled = false;
    lblTrangThai.ForeColor = Phu;
    lblTrangThai.Text = "Đang kết nối…";
    phien = new CancellationTokenSource();
    try
    {
        var moi = await KenhTcp.KetNoiAsync(txtIp.Text, (int)numCong.Value, "TH1", phien.Token);
        if (IsDisposed) { moi.Dispose(); return; }
        kenh = moi;
        CapNhatKetNoi(true);
        _ = DocKetQuaAsync(moi);
    }
    catch (Exception loi)
    {
        Ngat(KenhTcp.BaoLoi(loi));
    }
}

private void Ngat(string? lyDo = null)
{
    phien?.Cancel();
    phien?.Dispose();
    phien = null;
    kenh?.Dispose();
    kenh = null;
    if (IsDisposed) return;
    CapNhatKetNoi(false, lyDo);
}
```

**Giải thích ngay dưới:**

- `KetNoiAsync()` trả về `Task`, nên nút có thể `await` quá trình kết nối mà giao diện vẫn phản hồi.
- `phien != null` nghĩa là đang có một lần kết nối/phiên chưa được dọn; `return` tránh bắt đầu phiên thứ hai.
- Trước khi kết nối, mã khóa IP/cổng/nút, rồi hiển thị `Đang kết nối…`.
- `new CancellationTokenSource()` tạo đối tượng quản lý việc hủy phiên. `phien.Token` là tín hiệu được truyền xuống các thao tác kết nối để có thể hủy khi đóng/ngắt.
- `KenhTcp.KetNoiAsync(ip, cong, "TH1", token)` gọi phương thức dùng chung trong [`KenhTcp.cs`](ThucHanh3/Chung/KenhTcp.cs). Nó mở TCP tới IP/cổng, chờ tối đa 6 giây và xác nhận Server đang cung cấp dịch vụ `TH1`. `await` lấy đối tượng `KenhTcp` khi thành công.
- Nếu Form đã bị đóng trong lúc chờ kết nối, `moi.Dispose()` đóng kênh mới tạo rồi `return` để không cập nhật control đã hủy.
- `kenh = moi` lưu kênh đang hoạt động; `CapNhatKetNoi(true)` cập nhật giao diện sang trạng thái đã nối.
- `_ = DocKetQuaAsync(moi)` khởi chạy vòng đọc kết quả liên tục. Dấu `_ =` cho biết không chờ vòng đọc hoàn tất ngay tại đây; vòng đọc tự kết thúc khi kênh đổi/đóng hoặc xảy ra lỗi.
- `catch` chuyển exception mạng thành thông báo qua `KenhTcp.BaoLoi`, rồi gọi `Ngat(...)` để hủy tài nguyên và cập nhật trạng thái.
- Trong `Ngat`, toán tử `?.` chỉ gọi `Cancel()`/`Dispose()` khi đối tượng khác `null`. `Cancel()` báo hủy; `Dispose()` giải phóng đối tượng quản lý hủy.
- `kenh?.Dispose()` đóng socket TCP; sau đó cả `phien` lẫn `kenh` được gán `null` để báo không còn phiên.
- Nếu Form đã bị hủy thì không cập nhật giao diện. Nếu còn tồn tại, `CapNhatKetNoi(false, lyDo)` hiện trạng thái ngắt hoặc lý do lỗi.

```csharp
private async Task DocKetQuaAsync(KenhTcp hienTai)
{
    try
    {
        while (hienTai == kenh)
        {
            var kq = await hienTai.NhanAsync<KetQua>();
            if (hienTai != kenh) return;
            rtbKetQua.GhiNhatKy(kq.NoiDung, kq.ThanhCong ? Xanh : Do);
        }
    }
    catch (Exception loi)
    {
        if (hienTai == kenh) Ngat(KenhTcp.BaoLoi(loi));
    }
}

private async Task GuiAsync(YeuCau yc)
{
    var hienTai = kenh;
    if (hienTai == null) return;
    try { await hienTai.GuiAsync(yc); }
    catch (Exception loi) { if (hienTai == kenh) Ngat(KenhTcp.BaoLoi(loi)); }
}
```

**Giải thích ngay dưới:**

- `DocKetQuaAsync` trả về `Task` và giữ một vòng đọc phản hồi từ Server.
- `while (hienTai == kenh)` chỉ đọc khi kênh đang đọc vẫn là kênh hiện tại của Form. Nếu người dùng ngắt hoặc kết nối lại, vòng đọc cũ sẽ không tiếp tục dùng phiên mới.
- `NhanAsync<KetQua>()` nhận bản tin, đọc JSON và chuyển thành đối tượng `KetQua`.
- Kiểm tra `hienTai != kenh` lần nữa sau `await` vì trong lúc chờ mạng người dùng có thể đã ngắt/kết nối lại.
- `rtbKetQua.GhiNhatKy(...)` thêm nội dung phản hồi vào vùng kết quả; kết quả thành công dùng màu xanh, lỗi dùng màu đỏ.
- Khi nhận bị lỗi, Client chỉ gọi `Ngat(...)` nếu kênh gây lỗi vẫn là kênh hiện tại. Điều này tránh lỗi của phiên cũ làm ngắt phiên mới.
- `GuiAsync(YeuCau yc)` nhận một yêu cầu và gửi qua kênh đang hoạt động. `hienTai` lưu lại tham chiếu kênh hiện thời trước khi `await`.
- Nếu chưa có kênh thì `return`, không gửi gì. Nếu gửi thất bại, mã đổi lỗi thành thông báo và ngắt phiên nếu kênh gây lỗi vẫn là phiên hiện tại.
- `GuiAsync` trả về `Task`, không trả về `KetQua`; kết quả Server được nhận riêng trong `DocKetQuaAsync`.

### 5.4. Gửi 10 yêu cầu đồng thời trên 10 kết nối

```csharp
private async Task ThuSongSongAsync()
{
    if (phien == null) return;
    var huy = phien.Token;
    string ip = txtIp.Text;
    int cong = (int)numCong.Value;
    btnSongSong.Enabled = false;
    rtbKetQua.GhiNhatKy("Đang mở 10 kết nối TCP độc lập…");
    var viec = Enumerable.Range(1, 10).Select(i => GuiMotLanAsync(ip, cong, i, huy));
    bool[] xong = await Task.WhenAll(viec);
    if (huy.IsCancellationRequested) return;
    rtbKetQua.GhiNhatKy($"Hoàn tất {xong.Count(ok => ok)}/10 yêu cầu.", Xanh);
    btnSongSong.Enabled = true;
}

private async Task<bool> GuiMotLanAsync(string ip, int cong, int i, CancellationToken huy)
{
    try
    {
        using var rieng = await KenhTcp.KetNoiAsync(ip, cong, "TH1", huy);
        await rieng.GuiAsync(new YeuCau("TINH", i.ToString(), "*", i.ToString()));
        using var han = CancellationTokenSource.CreateLinkedTokenSource(huy);
        han.CancelAfter(6000);
        var kq = await rieng.NhanAsync<KetQua>(han.Token);
        if (!huy.IsCancellationRequested) rtbKetQua.GhiNhatKy($"#{i}   {kq.NoiDung}");
        return kq.ThanhCong;
    }
    catch (Exception loi)
    {
        if (!huy.IsCancellationRequested) rtbKetQua.GhiNhatKy($"#{i}   {KenhTcp.BaoLoi(loi)}", Do);
        return false;
    }
}
```

**Giải thích ngay dưới:**

- `ThuSongSongAsync()` chỉ chạy khi có `phien`; nếu không có phiên thì thoát. Token `huy` cho phép dừng các thao tác nếu người dùng ngắt Client chính.
- `ip` và `cong` được chụp lại trước khi bắt đầu 10 tác vụ để tất cả dùng cùng cấu hình.
- Nút gửi song song bị khóa trong lúc đang chạy để tránh khởi động nhiều đợt thử chồng lên nhau.
- `Enumerable.Range(1, 10)` tạo dãy số từ 1 đến 10. `Select(...)` tạo một `Task<bool>` cho mỗi số bằng cách gọi `GuiMotLanAsync`; mỗi tác vụ mở kênh TCP độc lập.
- `Task.WhenAll(viec)` chờ tất cả tác vụ hoàn thành cùng lúc, rồi trả về mảng `bool[]` theo thứ tự tác vụ ban đầu. Mỗi giá trị cho biết yêu cầu tương ứng thành công hay thất bại.
- `huy.IsCancellationRequested` kiểm tra đã có yêu cầu hủy chưa. Nếu đã hủy, phương thức dừng cập nhật kết quả cuối.
- `xong.Count(ok => ok)` đếm số phần tử thành công (`true`) rồi ghi tổng số yêu cầu thành công trên 10.
- `GuiMotLanAsync` trả về `Task<bool>`: `true` khi Server xử lý yêu cầu thành công, `false` nếu có lỗi hoặc kết quả báo thất bại.
- `using var rieng = await KenhTcp.KetNoiAsync(...)` mở một kết nối mới và tự gọi `Dispose()` khi ra khỏi phạm vi hàm. Kết nối thử này tách biệt với kênh Client chính.
- `i.ToString()` đổi số thứ tự thành chuỗi để điền vào `YeuCau`. Yêu cầu `TINH` với `A = i`, phép `*`, `B = i` nhờ vậy thử các phép nhân `1*1` đến `10*10`.
- `CreateLinkedTokenSource(huy)` tạo token liên kết với phiên chính. `CancelAfter(6000)` đặt hạn 6 giây cho việc nhận kết quả; hết hạn sẽ hủy thao tác chờ.
- `NhanAsync<KetQua>(han.Token)` chờ Server phản hồi tối đa theo token đã đặt hạn và trả về `KetQua`.
- Nếu chưa hủy, Client ghi phản hồi có số thứ tự `#i`, rồi trả về cờ `kq.ThanhCong`.
- `catch` ghi thông báo lỗi theo số thứ tự và trả về `false`. Nếu toàn bộ phiên đã bị hủy thì bỏ qua ghi giao diện để tránh cập nhật kết quả sau khi dừng.

## 6. Server xử lý các lệnh

### 6.1. Chọn cách xử lý theo mã lệnh

Đoạn dưới ở [`PhepTinh.cs`](ThucHanh3/Bai1/PhepTinh.cs):

```csharp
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

**Giải thích ngay dưới:**

- `XuLy` nhận một `YeuCau` và luôn trả về một `KetQua`. Nó được gọi từ Server, không được gọi trực tiếp để tính toán trong Client.
- `switch (tin.Lenh)` so sánh mã lệnh với từng nhánh `case`.
- `string.IsNullOrWhiteSpace(tin.A)` trả về `true` nếu nội dung rỗng hoặc chỉ có khoảng trắng. `tin.A.Length > 2000` kiểm tra vượt giới hạn 2.000 đơn vị `char` của chuỗi C#.
- `return new(false, ...)` tạo kết quả thất bại và kết thúc `XuLy` ngay tại đó.
- Lệnh `TIN` hợp lệ trả kết quả có số ký tự và nội dung tin. `new(true, ...)` nghĩa là xử lý thành công.
- Lệnh `TINH` chuyển dữ liệu sang `Tinh(...)`; phương thức này trả về `KetQua`, được trả thẳng cho nơi gọi.
- `int.TryParse(tin.A, out int n)` thử chuyển chuỗi thành `int`. Nó trả `bool`; nếu thành công, giá trị số được ghi vào biến `n`. Nếu thất bại, Server trả thông báo nhập số nguyên.
- `n % 2 == 0` dùng phép chia lấy dư `%`: dư 0 là chẵn, còn lại là lẻ.
- `LaNguyenTo(n)` trả `bool`; toán tử điều kiện chuyển giá trị đó thành nội dung “là số nguyên tố” hoặc “không phải số nguyên tố”.
- `PING` trả `KetQua` thành công có nội dung `PONG`; đây là kiểm tra đơn giản xem Server có nhận và phản hồi được yêu cầu không.
- `default` xử lý mọi chuỗi `Lenh` không được hỗ trợ và trả về kết quả thất bại.

### 6.2. Đọc số thập phân và thực hiện phép tính

```csharp
private static bool DocSo(string s, out decimal so)
{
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
```

**Giải thích ngay dưới:**

- `DocSo` trả về `bool` cho biết chuỗi có chuyển được thành `decimal` không. Kết quả số được ghi qua tham số `out decimal so`.
- `Trim()` bỏ khoảng trắng hai đầu chuỗi; `Replace(',', '.')` cho phép người dùng nhập dấu phẩy hoặc dấu chấm thập phân.
- `NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign` cho phép dấu thập phân và dấu âm/dương ở đầu, không cho phép dấu phân cách hàng nghìn.
- `CultureInfo.InvariantCulture` thống nhất cách hiểu dấu chấm thập phân, không phụ thuộc thiết lập vùng của Windows.
- `Tinh` gọi `DocSo` cho cả số đầu và số cuối. Toán tử `||` là OR ngắn mạch: nếu một trong hai chuỗi không hợp lệ thì trả ngay kết quả thất bại.
- Điều kiện `phep == "/" && b == 0` chặn chia cho 0 trước khi thực hiện phép chia.
- `try` bao phần toán học vì phép toán `decimal` có thể phát sinh `OverflowException` khi kết quả vượt giới hạn kiểu.
- `switch (phep)` thực hiện phép cộng, trừ, nhân hoặc chia, lưu kết quả vào `kq`. `break` kết thúc nhánh `case` hiện tại.
- Nếu toán tử không thuộc bốn loại hỗ trợ, `default` trả thông báo lỗi.
- `G29` là định dạng số `decimal` với tối đa 29 chữ số có nghĩa, tránh thêm số 0 thập phân không cần thiết trong chuỗi kết quả.
- `catch (OverflowException)` đổi lỗi tràn số thành `KetQua` thất bại để Server có thể gửi thông báo bình thường cho Client.

### 6.3. Kiểm tra số nguyên tố

```csharp
private static bool LaNguyenTo(int n)
{
    if (n < 2) return false;
    for (int i = 2; (long)i * i <= n; i++)
        if (n % i == 0) return false;
    return true;
}
```

**Giải thích ngay dưới:**

- `LaNguyenTo` trả về `bool`: `true` là số nguyên tố, `false` là không phải.
- Số nhỏ hơn `2` không phải số nguyên tố nên trả `false` ngay.
- Vòng `for` thử các ước `i` từ `2` đến căn bậc hai của `n`. Nếu có ước lớn hơn căn bậc hai thì sẽ có một ước tương ứng nhỏ hơn căn bậc hai, vì vậy không cần thử đến `n - 1`.
- `(long)i * i` ép `i` sang `long` trước khi nhân để phép nhân không tràn `int`.
- `n % i == 0` có nghĩa là `n` chia hết cho `i`; khi đó trả `false` ngay.
- Nếu vòng lặp không tìm thấy ước nào, `return true` kết luận `n` là số nguyên tố.

## 7. Lớp TCP dùng chung cho Client và Server

### 7.1. Trường dữ liệu và khởi tạo một kênh TCP

```csharp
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
```

**Giải thích ngay dưới:**

- `readonly` nghĩa là các trường chỉ được gán khi khai báo hoặc trong constructor; `socket` và `gioiHan` không bị thay bằng giá trị khác trong vòng đời kênh.
- `gioiHan` là kích thước JSON tối đa của một bản tin; mặc định `128 * 1024` byte, tức 131.072 byte.
- `socket` là kết nối TCP cấp thấp do `TcpClient` quản lý; `luong` là luồng dữ liệu dùng để gửi/nhận trên kết nối đó.
- `new SemaphoreSlim(1, 1)` tạo khóa bất đồng bộ có tối đa một lượt vào; `GuiAsync` dùng `WaitAsync()`/`Release()` để ngăn hai lần ghi đan xen.
- `DiaChi` là thuộc tính chỉ đọc công khai, lưu địa chỉ endpoint phía bên kia. `DaDong` công khai để đọc nhưng chỉ lớp này được gán giá trị (`private set`).
- Constructor lưu socket và giới hạn bản tin vào trường của đối tượng.
- `socket.NoDelay = true` tắt thuật toán Nagle để các lần ghi nhỏ được gửi ngay, phù hợp với các yêu cầu ngắn của ứng dụng.
- `socket.Client.RemoteEndPoint` lấy endpoint từ socket; `ToString()` đổi endpoint thành chuỗi. Dấu `!` báo cho trình biên dịch rằng endpoint được kỳ vọng khác `null`.
- `socket.GetStream()` trả về `NetworkStream` gắn với socket; constructor lưu nó vào `luong` để các phương thức gửi/nhận dùng lại.

### 7.2. Server tạo listener và nhận Client

Các trường của `MayChuTcp` giữ trạng thái Server:

```csharp
private readonly TcpListener listener;
private readonly HashSet<KenhTcp> cacKenh = new();
private readonly string bai;
private readonly Func<KenhTcp, Task> phucVu;
private readonly Action<string> ghi;
private readonly int gioiHan;
private bool daDung;
```

**Giải thích ngay dưới:**

- `listener` là đối tượng .NET chờ kết nối TCP đến.
- `cacKenh` là tập các kênh Client đang được phục vụ. `new()` tạo tập rỗng khi khởi tạo Server.
- `bai` lưu mã dịch vụ handshake, ví dụ `TH1`.
- `Func<KenhTcp, Task> phucVu` là callback nhận một `KenhTcp` và trả `Task`; trong Bài 1 callback đó là `FormServer1.PhucVuAsync`.
- `Action<string> ghi` là callback nhận một chuỗi lỗi để Form Server ghi nhật ký; `Action` không trả giá trị.
- `gioiHan` là giới hạn kích thước mỗi bản tin được truyền vào các `KenhTcp`.
- `daDung` đánh dấu listener đã được dừng; các vòng lặp kiểm tra biến này để thoát.

```csharp
public MayChuTcp(int cong, bool lan, string bai, Func<KenhTcp, Task> phucVu,
    Action<string> ghi, int gioiHan = 128 * 1024)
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
```

**Giải thích ngay dưới:**

- Constructor `MayChuTcp` nhận cấu hình listener, mã dịch vụ, hàm phục vụ Client và hàm ghi lỗi. `gioiHan` mặc định là 128 KiB cho mỗi bản tin.
- Các phép gán `this.bai = bai`... lưu tham số vào trường của đối tượng để dùng ở các phương thức khác.
- `lan ? IPAddress.Any : IPAddress.Loopback` chọn địa chỉ bind: `Any` nghe trên các giao diện mạng của máy để Client trong LAN kết nối được; `Loopback` chỉ nhận kết nối từ chính máy đó.
- `new TcpListener(ip, cong)` tạo listener TCP. `ExclusiveAddressUse = true` yêu cầu cổng không bị listener khác dùng chung. `Start()` bắt đầu lắng nghe; hai lệnh này có thể phát sinh exception nếu cấu hình/cổng không dùng được.
- `_ = ChoKetNoiAsync()` khởi chạy vòng nhận kết nối mà không chặn constructor. `ChoKetNoiAsync` chạy cho tới khi Server dừng.
- `AcceptTcpClientAsync()` chờ một kết nối TCP mới và trả về `TcpClient` khi Client kết nối.
- Nếu Server vừa dừng hoặc đã đủ 64 kênh, `socket.Dispose()` đóng socket mới đến. Nếu chưa, `new KenhTcp(...)` bọc socket thành kênh ứng dụng và `PhucVuMotKhachAsync(...)` bắt đầu phục vụ Client đó.
- Mỗi Client có một `KenhTcp` riêng; hàm xử lý được chạy bất đồng bộ nên listener quay lại chờ Client tiếp theo.
- Khi accept gặp exception, nếu Server đang dừng thì `break` thoát vòng lặp. Nếu chưa dừng, lỗi được chuyển thành chuỗi bằng `KenhTcp.BaoLoi`, gửi qua callback `ghi`, rồi chờ 500 ms trước lần thử tiếp theo.

### 7.3. Gửi mã dịch vụ, phục vụ và dọn một kết nối

```csharp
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

**Giải thích ngay dưới:**

- `cacKenh.Add(kenh)` thêm kênh vào danh sách kênh đang phục vụ.
- `await kenh.GuiAsync(bai)` gửi chuỗi mã bài, ở Bài 1 là `"TH1"`. Đây là handshake: Client kiểm tra cổng vừa kết nối có đúng dịch vụ mong muốn không.
- `await phucVu(kenh)` gọi callback `PhucVuAsync` do `FormServer1` truyền vào. Callback nhận yêu cầu và gửi kết quả.
- `EndOfStreamException` thường có nghĩa đầu bên kia đã đóng kết nối khi Server đang chờ đọc; trường hợp Client đóng bình thường được bỏ qua.
- Exception khác được chuyển thành thông báo và ghi nếu Server chưa dừng.
- `finally` luôn chạy: xóa kênh khỏi danh sách và gọi `Dispose()` để đóng kênh, dù quá trình phục vụ thành công hay lỗi.

```csharp
public void Dispose()
{
    daDung = true;
    listener.Stop();
    foreach (var kenh in cacKenh.ToArray()) kenh.Dispose();
}
```

**Giải thích ngay dưới:**

- `Dispose()` đánh dấu Server đã dừng để vòng `ChoKetNoiAsync` thoát.
- `listener.Stop()` dừng nhận kết nối mới và giải phóng listener/cổng.
- `cacKenh.ToArray()` tạo bản sao danh sách trước khi duyệt; mỗi kênh được đóng bằng `Dispose()`.
- `Dispose()` không trả giá trị. Đây là phương thức được gọi từ `FormServer1.Dung()`.

### 7.4. Tạo kết nối Client và xác nhận đúng dịch vụ

```csharp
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

**Giải thích ngay dưới:**

- `KetNoiAsync` trả `Task<KenhTcp>`. Khi `await` hoàn tất, người gọi nhận được kênh TCP đã kết nối và xác nhận dịch vụ.
- `CreateLinkedTokenSource(huy)` tạo token vừa có thể bị hủy từ bên gọi, vừa có hạn nội bộ. `CancelAfter(6 giây)` giới hạn thời gian chờ kết nối/handshake.
- `new TcpClient()` tạo socket phía Client.
- `DocIP(ip)` kiểm tra/chuẩn hóa IP rồi trả `IPAddress`; `ConnectAsync(...)` mở TCP đến IP/cổng và nhận token để hỗ trợ timeout/hủy.
- `new KenhTcp(socket, gioiHan)` gói socket thành kênh có phương thức gửi/nhận bản tin.
- `NhanAsync<string>(han.Token)` đọc chuỗi handshake từ Server. Nếu chuỗi không bằng `bai` (ở Bài 1 phải là `TH1`), ném `InvalidDataException` để báo chọn sai cổng/dịch vụ.
- `return kenh` trả kênh cho Client để gửi yêu cầu tiếp theo.
- `catch` đóng socket nếu bất cứ bước nào thất bại, rồi `throw` ném lại exception cho `FormClient1.KetNoiAsync` hoặc `GuiMotLanAsync` xử lý.
- `using var han` tự giải phóng đối tượng timeout khi phương thức kết thúc.

### 7.5. Kiểm tra IP và giao thức đóng khung bản tin

```csharp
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
```

**Giải thích ngay dưới:**

- `DocIP` trả về một `IPAddress` nếu đầu vào là IPv4 hợp lệ; nếu không hợp lệ, nó ném `ArgumentException`.
- `Trim()` loại khoảng trắng đầu/cuối.
- `Equals(..., OrdinalIgnoreCase)` so sánh chữ `localhost` không phân biệt hoa/thường. Nếu khớp, trả `IPAddress.Loopback` (`127.0.0.1`).
- `Split('.').Length != 4` kiểm tra đầu vào có bốn phần phân cách bằng dấu chấm.
- `IPAddress.TryParse(...)` thử phân tích chuỗi IP; trả `bool` và ghi địa chỉ vào `diaChi` nếu thành công.
- `AddressFamily.InterNetwork` yêu cầu địa chỉ IPv4. `diaChi.ToString() != ip` từ chối dạng nhập không chuẩn. `IPAddress.Any` và địa chỉ có byte đầu từ 224 trở lên cũng bị từ chối vì không phải địa chỉ đích Client phù hợp cho trường hợp này.
- Toán tử `||` nối các điều kiện OR: chỉ cần một điều kiện sai định dạng đúng là ném lỗi.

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
```

**Giải thích ngay dưới:**

- Mỗi bản tin có hai phần: 4 byte độ dài ở dạng số nguyên big-endian, rồi đúng số byte JSON UTF-8. Độ dài giúp bên nhận biết điểm kết thúc bản tin vì TCP chỉ cung cấp luồng byte.
- `SerializeToUtf8Bytes(tin)` chuyển đối tượng C# thành mảng byte JSON UTF-8.
- `duLieu.Length > gioiHan` chặn bản tin lớn hơn giới hạn cấu hình.
- `new byte[4]` tạo vùng chứa header độ dài. `WriteInt32BigEndian` ghi số byte JSON vào bốn byte theo thứ tự byte mạng (big-endian).
- `khoaGui.WaitAsync()` dùng `SemaphoreSlim` để chỉ cho một lần gửi ghi vào `NetworkStream` tại một thời điểm. Nhờ vậy header và nội dung của hai bản tin không xen vào nhau.
- `new CancellationTokenSource(15 giây)` đặt thời hạn cho việc gửi. Hai lệnh `WriteAsync` lần lượt ghi header rồi phần JSON; mỗi lệnh trả `Task` và được `await`.
- Nếu gửi lỗi, `Dispose()` đóng kênh vì trạng thái luồng có thể không còn dùng an toàn; `throw` chuyển lỗi về bên gọi.
- `finally` luôn gọi `khoaGui.Release()` để mở khóa lượt gửi kế tiếp.
- `NhanAsync<T>` đọc một kiểu đối tượng `T` và chỉ cho phép kiểu tham chiếu (`where T : class`).
- `ReadExactlyAsync(doDai, huy)` chờ đủ đúng 4 byte header. Cách này xử lý trường hợp TCP chia dữ liệu thành nhiều lần đọc.
- `ReadInt32BigEndian` chuyển header thành số nguyên `n`. Nếu độ dài không dương hoặc vượt giới hạn, phương thức ném `InvalidDataException`.
- Tạo `byte[n]`, rồi `ReadExactlyAsync(duLieu, huy)` đọc đủ nội dung JSON.
- `Deserialize<T>` chuyển JSON thành đối tượng kiểu được yêu cầu, ví dụ `YeuCau`, `KetQua` hoặc `string`. Giá trị đó được trả về cho bên gọi.
- Nếu JSON giải mã thành `null`, toán tử `?? throw` ném lỗi bản tin rỗng.

### 7.6. Đóng kênh và chuyển exception thành thông báo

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

**Giải thích ngay dưới:**

- `Dispose()` đặt `DaDong = true` để vòng xử lý biết kênh đã đóng, rồi giải phóng socket TCP. Không trả về giá trị.
- `BaoLoi` nhận `Exception` và trả về `string` cho giao diện hiển thị.
- `switch` expression kiểm tra loại exception và dữ liệu lỗi bên trong (property pattern), rồi chọn thông báo tương ứng.
- `AddressAlreadyInUse` thường xảy ra khi cổng Server đang được listener khác sử dụng.
- `ConnectionRefused` thường có nghĩa chưa bật Server hoặc IP/cổng không đúng.
- `OperationCanceledException`/`TimeoutException` được trình bày là hết thời gian chờ.
- `EndOfStreamException`/`ObjectDisposedException` được trình bày là đầu bên kia đã ngắt.
- `JsonException` thường xuất hiện khi kết nối nhầm dịch vụ hoặc dữ liệu JSON sai định dạng.
- `IOException` có `InnerException` là `SocketException` được hiển thị là TCP bị gián đoạn.
- `_ => loi.Message` là nhánh mặc định: nếu không khớp các trường hợp đã biết, trả thông báo gốc của exception.

## 8. Tiện ích giao diện liên quan trực tiếp đến Bài 1

### 8.1. Vì sao gọi được `GhiNhatKy`, `DiaChiLan`, `Do`, `Xanh` mà không ghi tên lớp?

Đầu file [`GiaoDien.cs`](ThucHanh3/Chung/GiaoDien.cs) có:

```csharp
global using static ThucHanh3.Chung.GiaoDien;
```

**Giải thích ngay dưới:**

- `global using static` đưa các thành viên static của lớp `GiaoDien` vào phạm vi dùng chung của dự án.
- Vì vậy code có thể viết `GhiNhatKy(...)`, `DiaChiLan()`, `GanBieuTuong(...)`, `Do`, `Xanh` thay vì phải viết đầy đủ `GiaoDien.GhiNhatKy(...)`, v.v.
- `KenhTcp` và `MayChuTcp` được thấy qua `global using ThucHanh3.Chung;` trong `Program.cs`.

### 8.2. Ghi nhật ký có thời gian và màu

```csharp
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
```

**Giải thích ngay dưới:**

- Đây là extension method: tham số `this RichTextBox rtb` cho phép gọi theo dạng `rtbNhatKy.GhiNhatKy(...)` hoặc `rtbKetQua.GhiNhatKy(...)`.
- Hàm trả về `void`, chỉ thêm nội dung vào control.
- `IsDisposed`/`Disposing` kiểm tra RichTextBox đã bị hủy hoặc đang dọn hay chưa; nếu rồi thì thoát, tránh truy cập control không còn dùng được.
- Nếu văn bản vượt 80.000 ký tự, `Select(0, 20000)` chọn 20.000 ký tự đầu và `SelectedText = ""` xóa chúng để nhật ký không tăng vô hạn.
- `Select(TextLength, 0)` đặt con trỏ ở cuối văn bản, không chọn ký tự nào.
- `SelectionColor` đặt màu cho phần văn bản sắp thêm. Thời gian dùng màu `Phu`; nội dung dùng `mau` truyền vào hoặc `Muc` nếu `mau` là `null`.
- `AppendText(...)` nối chuỗi thời gian và nội dung vào cuối RichTextBox. `DateTime.Now:HH:mm:ss` định dạng giờ hiện tại theo giờ:phút:giây.
- `ScrollToCaret()` cuộn để người xem thấy dòng vừa ghi.

### 8.3. Gán icon cho cửa sổ

```csharp
public static void GanBieuTuong(Form f)
{
    try
    {
        var icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        if (icon != null) f.Icon = icon;
    }
    catch (Exception) { }
}
```

**Giải thích ngay dưới:**

- `GanBieuTuong` nhận một WinForms `Form` và trả về `void`; nó chỉ thay icon hiển thị của cửa sổ.
- `Application.ExecutablePath` trả đường dẫn file chạy hiện tại. `Icon.ExtractAssociatedIcon(...)` thử lấy icon gắn với file đó và trả `Icon` hoặc `null`.
- Nếu lấy được icon, `f.Icon = icon` gán icon cho Form.
- `catch (Exception) { }` bỏ qua lỗi icon để lỗi tài nguyên trang trí không làm ứng dụng dừng.

### 8.4. Lấy địa chỉ IPv4 mạng LAN

```csharp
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
```

**Giải thích ngay dưới:**

- `CacDiaChiLan()` trả về danh sách các cặp `(IP, tên card mạng)`; `DiaChiLan()` chọn IP đầu tiên hoặc fallback `127.0.0.1`.
- `NetworkInterface.GetAllNetworkInterfaces()` lấy danh sách card mạng trên máy.
- `Where(...)` lọc card đang hoạt động (`Up`) và bỏ card loopback.
- `OrderBy(...)` đưa card không ảo lên trước; `LaCardAo` kiểm tra tên/mô tả card có chứa từ khóa như `virtual`, `vmware`, `vbox` hay không.
- `ThenByDescending(...)` ưu tiên card có gateway. `ThenBy(...)` ưu tiên Ethernet/Wi-Fi trước loại card khác.
- Hai vòng `foreach` duyệt card và các địa chỉ unicast của card. `AddressFamily.InterNetwork` lọc địa chỉ IPv4.
- `ip.Address.ToString()` đổi IP sang chuỗi; `card.Name` lưu tên card; tuple được thêm vào danh sách.
- Nếu Windows không cung cấp thông tin mạng và ném `NetworkInformationException`, hàm bỏ qua lỗi rồi trả danh sách hiện có (có thể rỗng).

```csharp
private static readonly string[] TuKhoaAo =
[
    "virtual", "vmware", "virtualbox", "vbox", "hyper-v",
    "vethernet", "wsl", "docker", "loopback", "tunnel", "tap", "teredo"
];

private static bool LaCardAo(NetworkInterface card)
{
    string moTa = $"{card.Name} {card.Description}".ToLowerInvariant();
    return TuKhoaAo.Any(k => moTa.Contains(k));
}
```

**Giải thích ngay dưới:**

- `TuKhoaAo` là danh sách từ khóa thường gặp trong tên/mô tả card mạng ảo. `readonly` ngăn thay cả mảng bằng mảng khác sau khi khởi tạo.
- `LaCardAo` nhận một card mạng và trả `bool`: `true` nếu tên hoặc mô tả chứa một từ khóa trong danh sách.
- `ToLowerInvariant()` đổi chuỗi thành chữ thường theo quy tắc không phụ thuộc ngôn ngữ hệ điều hành, giúp so sánh từ khóa không phân biệt hoa/thường.
- `Any(...)` trả `true` khi có ít nhất một từ khóa `k` mà `moTa.Contains(k)` đúng. Kết quả này được dùng trong `OrderBy` để đưa card bị nhận diện là ảo xuống sau card thường.

## 9. Control trên tab Bài 1 và ý nghĩa cấu hình

Các control được tạo trong [`FormChinh.Designer.cs`](ThucHanh3/FormChinh.Designer.cs). Designer chủ yếu đặt vị trí, màu, cỡ chữ và giá trị khởi tạo; phần xử lý sự kiện được đăng ký trong `FormChinh.cs`.

| Control | Giá trị/ý nghĩa | Được đọc hoặc xử lý tại |
| --- | --- | --- |
| `tabBai1` | Tab “Bài 1 - Tính toán & kiểm tra số” | `tabChinh.Controls.Add(tabBai1)` đặt tab vào TabControl. |
| `txtIp1` | IP mặc định `127.0.0.1` | Đọc khi tạo `FormClient1`; loopback dùng khi Server cùng máy. |
| `numCong1` | Cổng mặc định `9001`, giới hạn 1–65535 | Truyền vào Server/Client; đổi giá trị sẽ cập nhật nhãn mạng. |
| `chkLan1` | Cho phép Server nghe từ máy khác trong LAN | Truyền sang `FormServer1`; quyết định listener bind `IPAddress.Any` hay `Loopback`. |
| `btnMoServer1` | Mở cửa sổ Server | Sự kiện trong `FormChinh()` gọi `MoServer1()`. |
| `btnMoClient1` | Mở cửa sổ Client | Sự kiện tạo `FormClient1(IP, cổng)` và gọi `MoCuaSo`. |
| `lblThongTinMang1` | Hiện cổng và IP máy này | Được cập nhật trong `CapNhatThongTinMang()`. |
| `txtHuongDan1` | Hướng dẫn thực hành hiển thị ở panel phải | Chuỗi được lưu trong `FormChinh.resx`; không tham gia mạng. |

Trong cửa sổ Client, `FormClient1.Designer.cs` đặt cổng mặc định `9001`, danh sách phép tính `+`, `-`, `*`, `/`, các ô nhập mẫu `hello`, `27`, `3`, `13`; các nút gửi chức năng bị khóa mặc định cho đến khi Client kết nối. Cửa sổ Server có cổng mặc định `9001`, checkbox LAN và RichTextBox nhật ký.

## 10. Luồng gọi đầy đủ theo thao tác người dùng

### Bật Server

1. Người dùng bấm **Mở Server** trên tab Bài 1.
2. Sự kiện `btnMoServer1.Click` gọi `MoServer1()` trong `FormChinh.cs`.
3. `MoServer1()` tạo `FormServer1(cổng, LAN)` nếu cửa sổ chưa tồn tại rồi gọi `MoCuaSo()` để hiển thị.
4. Người dùng bấm **Bật Server** trong cửa sổ đó; sự kiện gọi `FormServer1.Bat()`.
5. `Bat()` tạo `MayChuTcp`; constructor tạo `TcpListener`, gọi `Start()` và khởi chạy `ChoKetNoiAsync()`.
6. `AcceptTcpClientAsync()` đợi Client kết nối. Mỗi kết nối được bọc trong một `KenhTcp` riêng.

### Gửi yêu cầu từ Client

1. Người dùng mở Client và bấm **Kết nối**.
2. `FormClient1.KetNoiAsync()` gọi `KenhTcp.KetNoiAsync(IP, cổng, "TH1", token)`.
3. Client mở kết nối TCP (hệ điều hành thực hiện bắt tay TCP); sau đó Server gửi chuỗi nhận diện dịch vụ `TH1`, Client kiểm tra chuỗi này rồi lưu `KenhTcp`.
4. Khi bấm một nút chức năng, Client tạo `YeuCau` tương ứng và gọi `GuiAsync(yc)`.
5. `KenhTcp.GuiAsync` tuần tự hóa yêu cầu thành JSON UTF-8, gửi header 4 byte độ dài rồi gửi JSON.
6. Server đọc `YeuCau` trong `FormServer1.PhucVuAsync`, gọi `PhepTinh.XuLy(tin)` trên ThreadPool.
7. `PhepTinh.XuLy` trả về `KetQua`; Server ghi nhật ký và gọi `KenhTcp.GuiAsync(kq)`.
8. Client đang chạy `DocKetQuaAsync` nhận `KetQua` qua `NhanAsync<KetQua>()` rồi ghi nội dung vào vùng kết quả.

### Ngắt kết nối/đóng cửa sổ

- Nút kết nối của Client chuyển sang **Ngắt kết nối**; bấm nút gọi `Ngat()`, hủy token và đóng `KenhTcp`.
- Đóng Form Client cũng gọi `Ngat()` qua sự kiện `FormClosed`.
- Nút Server gọi `Dung()`, còn đóng Form Server cũng gọi `Dung()`. `Dung()` gọi `MayChuTcp.Dispose()` để dừng listener và đóng các kênh.
- Đóng Form chính gọi `Close()` cho các Form sở hữu, vì cửa sổ Server/Client đã được mở bằng `Show(this)`.

## 11. Bảng tra cứu nhanh: phương thức trả về gì?

| Phương thức | Kiểu trả về | Kết quả/tác dụng |
| --- | --- | --- |
| `FormClient1.KetNoiAsync()` | `Task` | Hoàn tất khi kết nối thành công hoặc lỗi được xử lý; lưu kênh vào `kenh`. |
| `KenhTcp.KetNoiAsync(...)` | `Task<KenhTcp>` | Trả kênh TCP đã kết nối và xác nhận mã dịch vụ. |
| `KenhTcp.GuiAsync<T>(...)` | `Task` | Gửi một bản tin JSON; không trả nội dung phản hồi. |
| `KenhTcp.NhanAsync<T>(...)` | `Task<T>` | Trả về đối tượng đã đọc và giải mã từ TCP. |
| `PhepTinh.XuLy(YeuCau)` | `KetQua` | Trả trạng thái thành công/thất bại và nội dung phản hồi. |
| `PhepTinh.Tinh(...)` | `KetQua` | Trả kết quả số học hoặc thông báo lỗi. |
| `PhepTinh.DocSo(...)` | `bool` | Cho biết chuyển chuỗi sang `decimal` thành công không; số nằm trong tham số `out`. |
| `PhepTinh.LaNguyenTo(...)` | `bool` | Cho biết số nguyên có phải số nguyên tố không. |
| `FormClient1.GuiMotLanAsync(...)` | `Task<bool>` | Trả `true` nếu yêu cầu thử thành công, `false` nếu thất bại. |
| `GiaoDien.DiaChiLan()` | `string` | Trả một IP LAN được chọn hoặc `127.0.0.1`. |
| `GiaoDien.CacDiaChiLan()` | `List<(string Ip, string TenCard)>` | Trả danh sách IP IPv4 cùng tên card mạng. |
| `GiaoDien.GhiNhatKy(...)` | `void` | Thêm một dòng có thời gian/màu vào RichTextBox. |
| `FormServer1.Bat()`, `Dung()`, `CapNhatGiaoDien(...)` | `void` | Thay đổi trạng thái Server/giao diện; không trả giá trị. |

