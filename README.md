# ASPNET-DK24TTK8-TRANQUOCDUNG-WebsiteBanSanPhamApple
# Xây dựng website bán sản phẩm công nghệ của Apple

## Tổng quan dự án

Orchard Tech là website bán iPhone, Mac và iPad, được xây dựng cho học phần Chuyên đề ASP.NET. Dự án dùng ASP.NET Core MVC trên .NET 10, Entity Framework Core 9.0.10 và SQL Server. Cửa hàng hỗ trợ **thanh toán khi nhận hàng (COD)**.

| Vai trò | Chức năng |
| --- | --- |
| Khách vãng lai | Tìm kiếm, lọc và xem sản phẩm, thêm hàng vào giỏ, đăng ký và đăng nhập. |
| Khách hàng | Đặt hàng, xem lịch sử và trạng thái từng đơn, cập nhật hồ sơ và đổi mật khẩu. |
| Quản trị viên | Xem thống kê, quản lý danh mục, sản phẩm và đơn hàng, tra cứu người dùng và quản lý hồ sơ. |

Khách có thể thêm hàng trước khi đăng nhập. Khi đặt hàng, hệ thống yêu cầu đăng nhập, lưu riêng thông tin người nhận và gắn đơn với tài khoản người mua. Mỗi tài khoản có email riêng. Số điện thoại đã khai báo cũng phải duy nhất.

## Giải nén và tìm thư mục chạy web

**Lần đầu trên Windows**, giải nén mã nguồn → cài .NET 10 SDK và SQL Server → chạy `OrchardTech.sql` → cấu hình kết nối → khởi động website. Nếu đã cấu hình xong, hãy bảo đảm SQL Server đang chạy rồi làm theo hướng dẫn **Chạy ứng dụng**.

| Bạn nhận được | Cách mở |
| --- | --- |
| Một tệp ZIP chứa toàn bộ bài nộp | Nhấp phải vào tệp, chọn **Extract All**. Nếu bên trong còn `src.zip`, giải nén tiếp tệp này. |
| `README.md`, `OrchardTech.sql` và `src.zip` nằm cạnh nhau | Giải nén `src.zip` và dùng tệp SQL để tạo cơ sở dữ liệu. |
| Thư mục mã nguồn đã giải nén hoặc bản tải từ Git | Mở thư mục đã tải. Nếu vẫn còn mã nguồn dạng ZIP, giải nén trước khi tiếp tục. |

Trong File Explorer, tìm **`OrchardTech.csproj`** trong thư mục vừa giải nén. Nhấp phải vào kết quả, chọn **Open file location**. Thư mục chứa trực tiếp tệp này là **thư mục chạy web**. Kiểm tra bên cạnh có `Program.cs`, `appsettings.json` và `wwwroot`.

Đường dẫn có thể là `src/OrchardTech`, `src/src/OrchardTech` hoặc chỉ `OrchardTech`. Chỉ cần mở terminal trong thư mục chứa `OrchardTech.csproj`, dù mã nguồn nằm ở đâu.

### Cấu trúc thư mục chạy web

```text
OrchardTech/
├── OrchardTech.csproj            Cấu hình dự án và các gói NuGet
├── OrchardTech.sln               Mở dự án trong Visual Studio
├── Program.cs                    Khởi động ứng dụng
├── appsettings.json              Cấu hình kết nối SQL Server
├── appsettings.Development.json  Cấu hình khi phát triển
├── .config/                      Cấu hình công cụ .NET
├── Controllers/                  Xử lý yêu cầu
├── Models/                       Mô hình dữ liệu và biểu mẫu
├── Properties/                   Cấu hình khởi chạy
├── Services/                     Dịch vụ ứng dụng
├── Utils/                        Tiện ích
├── Views/                        Giao diện Razor
└── wwwroot/                      Ảnh, CSS, JavaScript và thư viện
```

Giữ nguyên các thư mục con khi giải nén. .NET tự tạo `bin` và `obj` khi biên dịch. Báo cáo, slide và video có thể đặt riêng.

## Cài đặt và chạy trên Windows

### Chuẩn bị môi trường

- Cài **.NET 10 SDK** để biên dịch dự án. Nếu máy chỉ có Runtime, hãy cài thêm SDK.
- Cài **SQL Server Database Engine** (Express hoặc Developer) và **SQL Server Management Studio (SSMS)**. SSMS là công cụ kết nối và chạy lệnh SQL. Máy chủ cơ sở dữ liệu cần có Database Engine đang hoạt động.
- Dùng CMD, PowerShell hoặc terminal của VS Code. Cần kết nối Internet để tải các gói NuGet trong lần khôi phục đầu tiên nếu máy chưa có sẵn các gói này.

Mở terminal mới và kiểm tra danh sách SDK.

```console
dotnet --list-sdks
```

Danh sách cần có phiên bản `10.0.x`. Nếu vừa cài SDK, hãy đóng và mở lại cả VS Code trước khi kiểm tra.

### Tạo cơ sở dữ liệu và nạp dữ liệu mẫu

1. Tìm `OrchardTech.sql` trong bộ bài nộp. Tệp thường nằm cạnh `README.md` hoặc trong `src`. Nếu chỉ nhận được mã nguồn và thiếu tệp SQL, hãy lấy thêm tệp này từ người gửi để cài dữ liệu mẫu.
2. Mở SSMS, chọn **Windows Authentication** và kết nối bằng tài khoản có quyền tạo cơ sở dữ liệu. Nếu chưa biết tên máy chủ, mở **SQL Server Configuration Manager → SQL Server Services** trên máy cài SQL Server. Với `SQL Server (MSSQLSERVER)` đang chạy trên máy này, dùng `localhost`. Với `SQL Server (SQLEXPRESS)`, dùng `.\SQLEXPRESS`. Nếu tên trong ngoặc khác, thay phần sau dấu `\` bằng tên đó. Với máy chủ từ xa, dùng tên kết nối do quản trị viên cung cấp.
3. Ghi lại **Server name** đã kết nối thành công. Mở **Databases**. Nếu đã có `OrchardTechDb`, kiểm tra các bảng hiện có trước khi tiếp tục. Nếu đúng cơ sở dữ liệu của dự án, bỏ qua bước tạo mới và cấu hình kết nối trong `appsettings.json`.
4. Để cài mới, nhấn **Ctrl + O** trong SSMS, mở `OrchardTech.sql`, bỏ mọi vùng chọn văn bản rồi nhấn **F5** hoặc **Execute** một lần. Script tự tạo `OrchardTechDb`, các bảng, khóa, chỉ mục và dữ liệu mẫu. Không tạo database rỗng trước và không cần chạy migration.
5. Kiểm tra tab **Messages** có dòng `OrchardTechDb was created and sample data was loaded successfully.`. Nhấp phải **Databases → Refresh**, sau đó mở **OrchardTechDb → Tables**.

| Bảng | Nội dung |
| --- | --- |
| `DanhMuc` | Danh mục sản phẩm |
| `SanPham` | Sản phẩm |
| `NguoiDung` | Tài khoản quản trị viên và khách hàng |
| `DonHangs` | Đơn hàng COD |
| `ChiTietDonHangs` | Các mặt hàng trong đơn |

Nếu `OrchardTechDb` đã tồn tại, tệp sẽ dừng để bảo vệ dữ liệu. Kiểm tra đúng máy chủ, bảng và tài khoản trước khi sử dụng lại. Lệnh `dotnet run` chỉ chạy website. Việc chạy lại website sẽ không nạp dữ liệu mẫu.

### Kết nối website với SQL Server

Trong thư mục chứa `OrchardTech.csproj`, mở tệp `appsettings.json` bằng trình soạn thảo. Trong phần `ConnectionStrings`, tìm khóa `OrchardTechDb`. Thay phần sau `Server=` bằng tên máy chủ vừa kết nối trong SSMS. Giữ nguyên các phần còn lại của tệp, bao gồm `Logging` và `AllowedHosts`.

| Ví dụ tên máy chủ trong SSMS | Giá trị tương ứng trong tệp JSON |
| --- | --- |
| `localhost` | `Server=localhost;` |
| `.\SQLEXPRESS` | `Server=.\\SQLEXPRESS;` |
| `.\SQLEXPRESS01` | `Server=.\\SQLEXPRESS01;` |
| `(localdb)\MSSQLLocalDB` | `Server=(localdb)\\MSSQLLocalDB;` |

Trong JSON, mỗi dấu `\` của tên máy chủ được viết thành `\\`. Các tên trong bảng chỉ là ví dụ. Nếu SSMS kết nối bằng tên khác, hãy dùng đúng tên đó.

Ví dụ sau minh họa phần kết nối khi SSMS dùng `.\SQLEXPRESS` trên máy phát triển. Chỉ sửa giá trị của khóa `OrchardTechDb` trong tệp hiện có rồi lưu lại.

```json
{
  "ConnectionStrings": {
    "OrchardTechDb": "Server=.\\SQLEXPRESS;Database=OrchardTechDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
  }
}
```

Với `Trusted_Connection=True`, website dùng tài khoản Windows chạy ứng dụng. Tài khoản này cần quyền đọc và ghi trong `OrchardTechDb`. Nếu SSMS chạy bằng tài khoản khác, hãy kiểm tra quyền của tài khoản mở terminal. Với LocalDB, dùng cùng tài khoản Windows để tạo database và chạy web.

Nếu máy có biến môi trường `ConnectionStrings__OrchardTechDb` hoặc cấu hình riêng trong `appsettings.Development.json`, hãy kiểm tra chúng vì chúng có thể ghi đè kết nối trong `appsettings.json`. Sau khi đổi kết nối, dừng và chạy lại website.

### Chạy ứng dụng

**Cách 1 — Dùng dòng lệnh**

1. Trong File Explorer, mở thư mục chứa `OrchardTech.csproj`. Nhấp vào thanh địa chỉ, gõ `cmd` và nhấn Enter. Cách này dùng được cả khi đường dẫn có dấu cách. Nếu dùng VS Code, chọn **File → Open Folder** tại chính thư mục này rồi mở **Terminal → New Terminal**.
2. Kiểm tra vị trí bằng lệnh sau trong CMD hoặc PowerShell.

```console
dir OrchardTech.csproj
```

Nếu hiện tên tệp, chạy lệnh sau cho cả lần đầu và những lần sau.

```console
dotnet run --project OrchardTech.csproj --launch-profile http
```

Lệnh trên tự khôi phục các gói cần thiết, biên dịch và khởi động ứng dụng. Đợi dòng `Now listening on`, sao chép địa chỉ ở dòng đó vào trình duyệt trên cùng máy. Giữ cửa sổ terminal mở khi sử dụng web. Nhấn **Ctrl + C** để dừng.

**Cách 2 — Dùng Visual Studio**

Mở `OrchardTech.sln` trong thư mục chạy web bằng Visual Studio hỗ trợ .NET 10 và đã cài thành phần **ASP.NET and web development**. Chọn dự án web làm **Startup Project**, chọn cấu hình `http` rồi nhấn **Ctrl + F5**.

### Đăng nhập và kiểm tra

Chọn **Đăng nhập** trên website. Dùng tài khoản quản trị mẫu sau khi cài mới bằng `OrchardTech.sql`.

| Email quản trị | Mật khẩu mẫu |
| --- | --- |
| `adminorchardtech@gmail.com` | `Admin@123` |

Sau khi đăng nhập, website chuyển đến trang tổng quan quản trị. Nếu dùng lại database cũ, mật khẩu có thể đã thay đổi. Hãy đổi mật khẩu mẫu trước khi cho phép người khác truy cập hệ thống.

1. Mở trang chủ và kiểm tra tên, giá và ảnh sản phẩm.
2. Đăng ký tài khoản khách hàng bằng email chưa sử dụng. Thêm sản phẩm vào giỏ, nhập thông tin nhận hàng và đặt đơn COD.
3. Mở **Đơn hàng của tôi** để xem chi tiết đơn vừa tạo. Đăng xuất và đăng nhập bằng tài khoản quản trị để cập nhật trạng thái.
4. Kiểm tra doanh thu trên trang tổng quan. Hệ thống cộng tiền các đơn có trạng thái **Hoàn thành** theo ngày tạo đơn trong kỳ đã chọn.

### Khắc phục lỗi thường gặp

| Hiện tượng | Cách xử lý |
| --- | --- |
| Máy không nhận lệnh `dotnet` | Kiểm tra .NET 10 SDK và mở lại terminal sau khi cài đặt. |
| `MSB1003` hoặc `Couldn't find a project to run` | Tìm `OrchardTech.csproj` trong thư mục đã giải nén. Mở terminal trong thư mục chứa tệp đó và chạy `dir OrchardTech.csproj` để xác nhận. |
| Cảnh báo NuGet `NU1901` hoặc `NU1903` | Các gói phụ thuộc có cảnh báo bảo mật. Nếu xuất hiện `Now listening on`, web đã khởi động. Cần rà soát và cập nhật các gói bị cảnh báo trước khi triển khai thực tế. |
| Không tải được gói NuGet | Kiểm tra Internet và nguồn gói NuGet, sau đó chạy `dotnet restore OrchardTech.csproj` trong thư mục chạy web. |
| Script báo database đã tồn tại nhưng không đủ bảng | Kiểm tra đúng máy chủ và lỗi đầu tiên trong **Messages**. Giữ nguyên dữ liệu đang có, liên hệ người quản lý database trước khi cài lại. |
| SSMS báo lỗi 2, 40 hoặc 1225 | Kiểm tra tên máy chủ. Với SQL Server cài dạng dịch vụ, mở SQL Server Configuration Manager và kiểm tra đúng dịch vụ **SQL Server (tên instance)** đang ở trạng thái **Running**. |
| SQL Server báo lỗi 1069 khi khởi động | Kiểm tra nhật ký **System** trong Event Viewer và tài khoản chạy dịch vụ. Nếu máy thuộc tổ chức quản lý, liên hệ quản trị viên để kiểm tra quyền đăng nhập dịch vụ. |
| `CREATE DATABASE permission denied` | Nhờ người có quyền tạo database chạy tệp SQL và cấp quyền đọc, ghi cho tài khoản chạy website. |
| `Cannot open database` hoặc `Login failed` | Đối chiếu **Server name** trong SSMS với giá trị `Server` trong `appsettings.json`. Kiểm tra database đã tồn tại và tài khoản Windows chạy web có quyền truy cập. |
| Mở được trang đăng nhập nhưng trang chủ báo lỗi | Xem lỗi trong terminal, kiểm tra lại kết nối và xác nhận có đủ 5 bảng trong đúng database. |
| Cổng đang được sử dụng | Dừng phiên chạy cũ hoặc đổi cổng của cấu hình `http` trong `Properties/launchSettings.json` rồi chạy lại. |

## Thông tin sinh viên thực hiện

| Họ và tên | Lớp | Mã số sinh viên |
| --- | --- | --- |
| Trần Quốc Dũng | DK24TTK8 | 170124940 |

