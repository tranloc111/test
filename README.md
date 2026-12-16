# Thực hành 3 – Bài 3 dùng thư viện RDP

Phần điều khiển desktop dùng **Microsoft RDP Client Control v7** từ `mstscax.dll`, đúng loại COM control minh họa ở trang 3–4 của `LTM_Bai TH_1_2_3.pdf`. `ManHinhRdp.cs` nhúng `AxMSTSCLib.AxMsRdpClient7NotSafeForScripting` vào WinForms. RDP đảm nhiệm hình ảnh, chuột và bàn phím.

| Kết nối | Cổng mặc định | Chức năng |
| --- | --- | --- |
| Controller → Windows Remote Desktop trên máy đích | 3389 | Đăng nhập Windows, xem và điều khiển desktop |
| Controller → Agent của bài thực hành | 9003 | Khởi động lại, tắt máy, khóa, âm thanh, Ping, keylog |

Hai kết nối có nút nối/ngắt riêng. Có thể điều khiển desktop bằng RDP khi chưa kết nối Agent. Chương trình không còn truyền JPEG hoặc tự gửi chuột/phím qua TCP.

## Chạy chương trình

Cần Windows và .NET 8 SDK để biên dịch:

```powershell
dotnet build ThucHanh3.sln
dotnet run --project ThucHanh3/ThucHanh3.csproj
```

Chọn tab **Bài 3 – Điều khiển từ xa**.

1. Trên máy bị điều khiển, mở **Settings → System → Remote Desktop** và bật Remote Desktop. Có thể bấm **Mở cài đặt Remote Desktop** trong khung Agent. Máy đích cần phiên bản Windows hỗ trợ làm RDP host như Pro, Enterprise, Education hoặc Server; Windows Home không có RDP host tích hợp.
2. Chuẩn bị tài khoản Windows có mật khẩu và quyền đăng nhập Remote Desktop. Dùng mật khẩu tài khoản, không dùng mã PIN Windows Hello.
3. Trên máy điều khiển, nhập **Máy RDP**, **Cổng RDP** (mặc định `3389`), **Tài khoản**, **Mật khẩu**. Tên miền có thể để trống đối với tài khoản cục bộ. Bấm **Nối RDP**, xử lý yêu cầu xác thực của Windows nếu có, rồi bấm trong desktop để điều khiển.
4. Muốn dùng các nút lệnh và keylog: trên máy đích bấm **Khởi động agent**, cho phép kết nối Agent TCP trong LAN. Trên Controller nhập IPv4 và đúng cổng Agent (mặc định `9003`), bấm **Nối Agent**. Hai máy cần truy cập được các cổng tương ứng qua mạng và Windows Firewall.
5. Bấm **Ngắt RDP** hoặc **Ngắt Agent** để đóng kết nối tương ứng. Đóng ứng dụng sẽ dọn cả hai.

Nên thử RDP bằng hai máy hoặc máy ảo trong cùng LAN; đăng nhập RDP về chính phiên Windows đang chạy có thể bị Windows từ chối. RDP có thể khóa màn hình cục bộ hoặc sử dụng phiên đăng nhập khác. Các lệnh âm thanh, khóa màn hình và bộ keylog hoạt động trong phiên người dùng đang chạy Agent. Nếu cần thao tác trong phiên RDP, chạy Agent trong phiên đó.

Mật khẩu được che khi nhập, chuyển vào bộ nhớ của RDP control và xóa khỏi ô nhập sau khi kết nối; không ghi vào nhật ký hoặc tệp cấu hình.

## Thư viện và mã nguồn

- `ThucHanh3/Bai3/ManHinhRdp.cs`: khởi tạo RDP control khi bấm kết nối; cấu hình máy đích, cổng, tài khoản, CredSSP, co giãn màn hình; xử lý sự kiện kết nối/ngắt/lỗi và giải phóng COM.
- `ThucHanh3/Bai3/ControllerPanel.cs`: cấu hình RDP và giao tiếp Agent TCP riêng.
- `ThucHanh3/Bai3/AgentPanel.cs`: nhận lệnh/keylog qua TCP với handshake `TH3-RDP-1`. Hai máy cần dùng cùng bản chương trình này.
- `ThucHanh3/lib/MSTSCLib.dll`, `AxMSTSCLib.dll`: bộ interop được tạo bằng `AxImp.exe` từ `C:/Windows/System32/mstscax.dll`. Dự án tham chiếu trực tiếp và chép chúng vào thư mục chạy; không cần thêm COM reference thủ công. File COM hệ thống `mstscax.dll` vẫn do Windows cung cấp.

Nếu cần tạo lại bộ interop, chạy `scripts/Generate-RdpInterop.ps1` trên máy có Windows SDK/.NET Framework SDK đi kèm Visual Studio. Không cần quyền quản trị để chạy script này trong dự án.

## Kiểm tra đã thực hiện

- Biên dịch solution trên .NET 8.
- Chạy giao diện Bài 3 và khởi tạo Microsoft RDP ActiveX thật.
- Kiểm tra cổng RDP tùy chọn, CredSSP, xác thực chứng chỉ, co giãn màn hình và ô mật khẩu.
- Kiểm tra hủy RDP đang kết nối, nối lại, dọn khi hết hạn chờ 20 giây và dọn ActiveX chưa khởi tạo.
- Kết nối Agent/Controller qua loopback, gửi Ping, ngắt/nối lại và dọn lặp lại.

Chưa kiểm chứng đăng nhập thành công và thao tác desktop trên máy Windows thứ hai vì môi trường kiểm tra không có máy đích/tài khoản RDP được cung cấp.
# test
