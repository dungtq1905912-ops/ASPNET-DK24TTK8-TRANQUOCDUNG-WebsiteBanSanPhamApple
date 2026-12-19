USE [master];
SET NOCOUNT ON;
SET XACT_ABORT ON;
SET ANSI_NULLS ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET ARITHABORT ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET QUOTED_IDENTIFIER ON;
SET NUMERIC_ROUNDABORT OFF;
SET IMPLICIT_TRANSACTIONS OFF;
IF @@TRANCOUNT <> 0 THROW 51000,N'Hãy mở cửa sổ truy vấn mới.',1;
IF DB_ID(N'OrchardTechDb') IS NOT NULL THROW 51000,N'OrchardTechDb đã tồn tại. Dừng để bảo vệ dữ liệu.',1;
EXEC(N'CREATE DATABASE [OrchardTechDb] COLLATE SQL_Latin1_General_CP1_CI_AS');
BEGIN TRY
BEGIN TRANSACTION;
EXEC(N'USE [OrchardTechDb];
CREATE TABLE dbo.[DanhMuc] (
    [DanhMucId] int IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [Ten] nvarchar(150) NOT NULL,
    [DanhMucChaId] int NULL
);
');

EXEC(N'USE [OrchardTechDb];
SET IDENTITY_INSERT dbo.[DanhMuc] ON;
INSERT INTO dbo.[DanhMuc] ([DanhMucId], [Ten], [DanhMucChaId]) VALUES (1, N''iPhone'', NULL);
INSERT INTO dbo.[DanhMuc] ([DanhMucId], [Ten], [DanhMucChaId]) VALUES (2, N''iPad'', NULL);
INSERT INTO dbo.[DanhMuc] ([DanhMucId], [Ten], [DanhMucChaId]) VALUES (3, N''Macbook'', NULL);
INSERT INTO dbo.[DanhMuc] ([DanhMucId], [Ten], [DanhMucChaId]) VALUES (4, N''Phụ Kiện'', NULL);
INSERT INTO dbo.[DanhMuc] ([DanhMucId], [Ten], [DanhMucChaId]) VALUES (9, N''Watch'', NULL);
SET IDENTITY_INSERT dbo.[DanhMuc] OFF;
DBCC CHECKIDENT (''dbo.DanhMuc'', RESEED, 9) WITH NO_INFOMSGS;
');

EXEC(N'USE [OrchardTechDb];
CREATE TABLE dbo.[SanPham] (
    [SanPhamId] int IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [Ten] nvarchar(200) NOT NULL,
    [MoTa] nvarchar(max) NULL,
    [GiaBan] decimal(18,2) NOT NULL,
    [HinhAnh] nvarchar(255) NULL,
    [DanhMucId] int NOT NULL,
    [NoiBat] bit NULL DEFAULT ((0)),
    [NgayTao] datetime NULL DEFAULT (getdate())
);
');

EXEC(N'USE [OrchardTechDb];
SET IDENTITY_INSERT dbo.[SanPham] ON;
INSERT INTO dbo.[SanPham] ([SanPhamId], [Ten], [MoTa], [GiaBan], [HinhAnh], [DanhMucId], [NoiBat], [NgayTao]) VALUES (1, N''iPhone 17'', N''iPhone 17 là thế hệ iPhone đột phá với chip A18 Bionic mạnh mẽ, mang lại hiệu năng vượt trội và tiết kiệm năng lượng hơn bao giờ hết. 
Máy sở hữu màn hình OLED Super Retina XDR 6.1 inch sắc nét, hỗ trợ tần số quét 120Hz mượt mà cùng khả năng hiển thị HDR sống động. 
Cụm camera kép 48MP giúp bạn ghi lại từng khoảnh khắc với chi tiết và màu sắc trung thực. 
Pin dung lượng lớn cho thời gian sử dụng cả ngày, hỗ trợ sạc nhanh 30W, sạc không dây MagSafe tiện lợi. 
iPhone 17 chạy trên nền iOS 18 tối ưu, với nhiều tính năng thông minh giúp bạn làm việc, giải trí và sáng tạo dễ dàng hơn bao giờ hết.'', 24990000.00, N''/imgs/iphone/iphone17.png'', 1, 1, ''2025-11-04T11:51:04.997'');
INSERT INTO dbo.[SanPham] ([SanPhamId], [Ten], [MoTa], [GiaBan], [HinhAnh], [DanhMucId], [NoiBat], [NgayTao]) VALUES (2, N''iPhone 17 Pro'', N''iPhone 17 Pro mang đến trải nghiệm đỉnh cao với chip A18 Pro – con chip mạnh nhất từ trước đến nay của Apple. 
Khung viền titanium siêu bền, mặt lưng kính mờ sang trọng và thiết kế phẳng tinh tế. 
Màn hình ProMotion OLED 6.1 inch hỗ trợ HDR10, Dolby Vision và độ sáng tối đa 2000 nits. 
Camera ba ống kính với cảm biến chính 48MP, tele 3x và góc siêu rộng, mang đến khả năng chụp ảnh chuyên nghiệp, quay video 4K Dolby Vision cực kỳ sống động. 
Tích hợp Dynamic Island, Face ID thế hệ mới, khả năng kháng nước/bụi chuẩn IP68, cùng viên pin tối ưu cho cả ngày dài.'', 35990000.00, N''/imgs/iphone/iphone17pro.png'', 1, 1, ''2025-11-04T11:51:04.997'');
INSERT INTO dbo.[SanPham] ([SanPhamId], [Ten], [MoTa], [GiaBan], [HinhAnh], [DanhMucId], [NoiBat], [NgayTao]) VALUES (3, N''iPhone 17 Pro Max'', N''iPhone 17 Pro Max – siêu phẩm dẫn đầu thế hệ smartphone của Apple. 
Trang bị màn hình Super Retina XDR 6.7 inch cực lớn, chip A18 Pro tốc độ vượt trội và GPU 6 nhân tối ưu cho game đồ họa cao. 
Camera tele mới 5x zoom quang học, cảm biến LiDAR hỗ trợ quay video 3D và chụp đêm xuất sắc. 
Pin 4.400mAh, sạc nhanh 35W cùng sạc không dây MagSafe. 
Thiết kế viền titanium nhẹ và bền, mang lại vẻ sang trọng và cảm giác cầm nắm chắc chắn. 
iPhone 17 Pro Max là lựa chọn hoàn hảo cho người dùng chuyên nghiệp yêu cầu hiệu năng và chất lượng hiển thị cao nhất.'', 45990000.00, N''/imgs/iphone/iphone17promax.png'', 1, 0, ''2025-11-04T11:51:04.997'');
INSERT INTO dbo.[SanPham] ([SanPhamId], [Ten], [MoTa], [GiaBan], [HinhAnh], [DanhMucId], [NoiBat], [NgayTao]) VALUES (4, N''iPhone 17 Air'', N''Chip A17, pin tốt, giá dễ tiếp cận'', 18990000.00, N''/imgs/iphone/iphone16.png'', 1, 0, ''2025-11-04T11:51:04.997'');
INSERT INTO dbo.[SanPham] ([SanPhamId], [Ten], [MoTa], [GiaBan], [HinhAnh], [DanhMucId], [NoiBat], [NgayTao]) VALUES (5, N''iPad Air M2 11'', N''M2, màn 11\", mỏng nhẹ'', 16990000.00, N''/imgs/ipad/ipadair-m2-11.png'', 2, 1, ''2025-11-04T11:51:04.997'');
INSERT INTO dbo.[SanPham] ([SanPhamId], [Ten], [MoTa], [GiaBan], [HinhAnh], [DanhMucId], [NoiBat], [NgayTao]) VALUES (6, N''iPad Pro M4 11'', N''M4, ProMotion 120Hz, Pro-level'', 29990000.00, N''/imgs/ipad/ipadpro-m4-11.png'', 2, 1, ''2025-11-04T11:51:04.997'');
INSERT INTO dbo.[SanPham] ([SanPhamId], [Ten], [MoTa], [GiaBan], [HinhAnh], [DanhMucId], [NoiBat], [NgayTao]) VALUES (8, N''MacBook Air M4 13'', N''Chip M4, nhẹ 1.24kg, pin trâu'', 28990000.00, N''/imgs/mac/macbookair-m4-13.png'', 3, 1, ''2025-11-04T11:51:05.000'');
INSERT INTO dbo.[SanPham] ([SanPhamId], [Ten], [MoTa], [GiaBan], [HinhAnh], [DanhMucId], [NoiBat], [NgayTao]) VALUES (9, N''MacBook Pro M4 14'', N''M4, Liquid Retina XDR, hiệu năng cao'', 44990000.00, N''/imgs/mac/macbookpro-m4-14.png'', 3, 1, ''2025-11-04T11:51:05.000'');
INSERT INTO dbo.[SanPham] ([SanPhamId], [Ten], [MoTa], [GiaBan], [HinhAnh], [DanhMucId], [NoiBat], [NgayTao]) VALUES (10, N''MacBook Pro M5 16'', N''M5, GPU mạnh, phù hợp đồ hoạ/nặng'', 54990000.00, N''/imgs/mac/macbookpro-m5-16.png'', 3, 0, ''2025-11-04T11:51:05.000'');
INSERT INTO dbo.[SanPham] ([SanPhamId], [Ten], [MoTa], [GiaBan], [HinhAnh], [DanhMucId], [NoiBat], [NgayTao]) VALUES (11, N''iPad Air M4 2025'', N''M2, màn hình 13 inch, pin 18 tiếng'', 23990000.00, N''/imgs/ipad/ipad_air_m4_2025.png'', 2, 1, ''2025-11-04T13:38:23.420'');
INSERT INTO dbo.[SanPham] ([SanPhamId], [Ten], [MoTa], [GiaBan], [HinhAnh], [DanhMucId], [NoiBat], [NgayTao]) VALUES (12, N''MacBook Air M5 2025'', N''Chip M5, Liquid Retina 15 inch  Chip M5, Liquid Retina 15 inch  Chip M5, Liquid Retina 15 inch  Chip M5, Liquid Retina 15 inch 
Chip M5, Liquid Retina 15 inch  Chip M5, Liquid Retina 15 inch  Chip M5, Liquid Retina 15 inch  Chip M5, Liquid Retina 15 inch '', 52990000.00, N''/imgs/mac/macbook_air_m5_2025.png'', 3, 1, ''2025-11-04T13:38:23.420'');
INSERT INTO dbo.[SanPham] ([SanPhamId], [Ten], [MoTa], [GiaBan], [HinhAnh], [DanhMucId], [NoiBat], [NgayTao]) VALUES (46, N''iPhone 14 Plus 256 GB'', N''
Phiếu mua hàng AirPods, Apple Watch, Macbook trị giá 500,000đ
Phiếu mua hàng AirPods, Apple Watch, Macbook trị giá 500,000đ
Phiếu mua hàng AirPods, Apple Watch, Macbook trị giá 500,000đ
Phiếu mua hàng AirPods, Apple Watch, Macbook trị giá 500,000đ'', 20500000.00, N''/imgs/iPhone/iphone-14-plus.png'', 1, 0, ''2025-11-07T14:21:55.453'');
INSERT INTO dbo.[SanPham] ([SanPhamId], [Ten], [MoTa], [GiaBan], [HinhAnh], [DanhMucId], [NoiBat], [NgayTao]) VALUES (47, N''iPad 10.9 (Gen 10)'', N''Sản phẩm được đón chờ nhất năm nay chính là chiếc iPad 10.9 inch, thế hệ iPad 10.9 mới sở hữu vô số điểm mạnh nổi bật. Bạn có thể chơi game, xem phim, sử dụng bút Apple Pencil để thao tác vẽ viết nhanh chóng tiện lợi. Cùng xem chiếc iPad gen 10 2022 này có đáng sở hữu không, giá thế nào và các điểm đáng chú ý khác trong bài viết nhé!'', 10990000.00, N''/imgs/ipad/ipad10gen.png'', 2, 0, ''2025-11-10T20:46:22.610'');
INSERT INTO dbo.[SanPham] ([SanPhamId], [Ten], [MoTa], [GiaBan], [HinhAnh], [DanhMucId], [NoiBat], [NgayTao]) VALUES (48, N''iPhone 16 Pro Max 256GB'', N''Apple vừa ra mắt iPhone 16 Pro Max (512GB) mới và mang đến cho các tín đồ iPhone một mẫu điện thoại được cải tiến nhiều nhất trong bốn mẫu mà thương hiệu này đã giới thiệu tại sự kiện Glowtime. iPhone 16 Pro Max có thay đổi một chút về kích thước với màn hình 6.9 inch lớn hơn, viền mỏng hơn và lớp hoàn thiện bằng titan. Sự bổ sung các nâng cấp vượt trội về camera cũng là điểm nhấn với Apple Intelligence (AI) bao gồm nút Điều khiển Camera - Camera Control. Hiệu suất và tốc độ nhanh hơn đến 20% với chipset Apple A18 Pro mới của nhà sản xuất hàng đầu thế giới - TSMC.

Đặc điểm nổi bật:

Màn hình 6.9 inch lớn hơn với viền cực mỏng mang lại trải nghiệm xem đắm chìm, kết hợp với lớp hoàn thiện titan mới tạo nên vẻ ngoài cao cấp và bền.

Tự hào có hiệu suất tốt hơn và tốc độ nhanh hơn với chipset A18 Pro mới mang lại những cải thiện đáng kể trong các tác vụ AI.

Hệ thống camera được nâng cấp đáng kể với camera chính 48MP, cảm biến góc siêu rộng 48MP, ống kính tele tùy chọn được nâng cấp zoom đến 5X.

Phím Camera Control nhanh chóng mở camera, chụp ảnh, quay video cũng như điều hướng và điều chỉnh bằng thao tác chạm nhẹ hoặc vuốt.'', 30590000.00, N''/imgs/iPhone/iphone-16-pro.png'', 1, 0, ''2025-11-15T21:13:14.213'');
INSERT INTO dbo.[SanPham] ([SanPhamId], [Ten], [MoTa], [GiaBan], [HinhAnh], [DanhMucId], [NoiBat], [NgayTao]) VALUES (49, N''iPhone 17 Pro Max 1TB'', N''iPhone 17 Pro Max 1TB là một thiết bị di động cao cấp, được thiết kế để đáp ứng mọi nhu cầu từ công việc đến giải trí. Với những cải tiến vượt trội từ ngoại hình đến sức mạnh bên trong, cùng bộ nhớ 1TB khổng lồ, bạn có thể thoải mái lưu trữ mọi dữ liệu quan trọng mà không cần lo lắng về không gian.
Thiết kế đột phá, bền bỉ theo thời gian
Về mặt ngoại hình, iPhone 17 Pro Max mang đến cảm giác cầm nắm cao cấp và chắc chắn nhờ khung máy được chế tác từ nhôm nguyên khối. Vật liệu này không chỉ gia tăng độ bền bỉ mà còn giúp thiết bị trở nên nhẹ nhàng hơn đáng kể. Màn hình phía trước được bảo vệ bởi lớp kính Ceramic Shield 2 cực kỳ cứng cáp, mang lại khả năng chống trầy xước và va đập vượt trội trong quá trình sử dụng hàng ngày.

Thiết bị có ba tùy chọn màu sắc tinh tế: Bạc (Silver), Xanh đậm (Deep Blue) và Cam vũ trụ (Cosmic Orange). Ở mặt lưng, cụm camera đã được thiết kế lại hoàn toàn, với kích thước lớn hơn và nổi bật hơn, tạo nên một điểm nhấn độc đáo, phá vỡ mọi quy chuẩn thiết kế của các thế hệ trước.
'', 50990000.00, N''/imgs/iPhone/iphone-17-pro-max-1t.png'', 1, 0, ''2025-11-15T21:19:15.177'');
INSERT INTO dbo.[SanPham] ([SanPhamId], [Ten], [MoTa], [GiaBan], [HinhAnh], [DanhMucId], [NoiBat], [NgayTao]) VALUES (50, N''iPhone 17 512GB'', N''iPhone 17 512GB sử dụng chip A19 cùng iOS 26, tích hợp Apple Intelligence để hỗ trợ người dùng tốt hơn. Máy hoạt động nhanh, đáp ứng nhu cầu từ công việc đến giải trí và trò chuyện mỗi ngày. Hơn nữa, nhờ sự đồng bộ giữa phần cứng và phần mềm, thiết bị mang lại cảm giác sử dụng trơn tru, ổn định và thuận tiện trong nhiều tình huống khác nhau.
Thiết kế gọn gàng, bền bỉ và an toàn khi dùng
iPhone 17 có thiết kế chú trọng đến sự thoải mái khi cầm nhờ các đường bo cong ở khung viền. Phần khung được làm bằng kim loại nhám, hạn chế trơn trượt và giảm cảm giác cấn tay. Mặt trước trang bị viền mỏng kết hợp với Dynamic Island, mang lại không gian hiển thị rộng hơn, đồng thời tạo vẻ ngoài hiện đại so với phiên bản trước.'', 31490000.00, N''/imgs/iPhone/iphone-17-xanh-la.png'', 1, 0, ''2025-11-15T21:31:48.193'');
SET IDENTITY_INSERT dbo.[SanPham] OFF;
DBCC CHECKIDENT (''dbo.SanPham'', RESEED, 50) WITH NO_INFOMSGS;
');

EXEC(N'USE [OrchardTechDb];
CREATE TABLE dbo.[NguoiDung] (
    [MaNguoiDung] int IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [TenDangNhap] nvarchar(100) NOT NULL,
    [HoTen] nvarchar(150) NULL,
    [MatKhauHash] varbinary(256) NOT NULL,
    [MatKhauSalt] varbinary(128) NOT NULL,
    [VaiTro] nvarchar(50) NOT NULL DEFAULT (N''KhachHang''),
    [TrangThai] bit NOT NULL DEFAULT ((1)),
    [NgayTao] datetime2 NOT NULL DEFAULT (sysdatetime()),
    [Email] nvarchar(254) NOT NULL,
    [ResetTokenHash] varchar(64) NULL,
    [ResetTokenExpiresAt] datetime2 NULL,
    [Sdt] nvarchar(20) NULL,
    [DiaChi] nvarchar(250) NULL
);
');

EXEC(N'USE [OrchardTechDb];
SET IDENTITY_INSERT dbo.[NguoiDung] ON;
INSERT INTO dbo.[NguoiDung] ([MaNguoiDung], [TenDangNhap], [HoTen], [MatKhauHash], [MatKhauSalt], [VaiTro], [TrangThai], [NgayTao], [Email], [ResetTokenHash], [ResetTokenExpiresAt], [Sdt], [DiaChi]) VALUES (1, N''admin'', N''Admin Store'', 0x83C1F4B8B7FCC9207C11F00A28AE48963B6EFE8B6422596F63FF2F05A5A60B8F, 0x94AEA2743521760E1B3A908FCABAE998, N''QuanTriVien'', 1, ''2025-11-07T03:41:54.2478384'', N''adminorchardtech@gmail.com'', NULL, NULL, NULL, NULL);
INSERT INTO dbo.[NguoiDung] ([MaNguoiDung], [TenDangNhap], [HoTen], [MatKhauHash], [MatKhauSalt], [VaiTro], [TrangThai], [NgayTao], [Email], [ResetTokenHash], [ResetTokenExpiresAt], [Sdt], [DiaChi]) VALUES (4, N''Quốc Dũng'', N''Quốc Dũng'', 0x0ACD74266C62CE0C68AC2F23C5EFE460EEBA9D72CA209FE7F14E7DCF227E53D9, 0xF0CE32F70618DB4E9A6918EF7E68926D, N''KhachHang'', 1, ''2026-12-12T08:24:51.6708215'', N''dungtq1905912@tvu-onschool.edu.vn'', NULL, NULL, NULL, NULL);
INSERT INTO dbo.[NguoiDung] ([MaNguoiDung], [TenDangNhap], [HoTen], [MatKhauHash], [MatKhauSalt], [VaiTro], [TrangThai], [NgayTao], [Email], [ResetTokenHash], [ResetTokenExpiresAt], [Sdt], [DiaChi]) VALUES (5, N''sample2026_1'', N''Nguyễn Minh Anh'', 0x7C6E4A957BF65757EF0EB79AE3C7A07038881811D49E1CB46A97EC3E54595DF5, 0x76C4F2411177FF04FC026CAE65AD6A86, N''KhachHang'', 1, ''2026-11-06T10:30:12.8766667'', N''nguyen.minhanh@example.com'', NULL, NULL, NULL, N''128 Trần Quang Khải, P.Tân Định, TP.HCM. Điện thoại: '');
INSERT INTO dbo.[NguoiDung] ([MaNguoiDung], [TenDangNhap], [HoTen], [MatKhauHash], [MatKhauSalt], [VaiTro], [TrangThai], [NgayTao], [Email], [ResetTokenHash], [ResetTokenExpiresAt], [Sdt], [DiaChi]) VALUES (6, N''sample2026_2'', N''Lê Hoàng Nam'', 0xE6EAAB407DFEDB67260628733588CE78B0566B26A376072D453FC166FC3A9C4F, 0x6257E4575C53713857769C1A1C4F2A0A, N''KhachHang'', 1, ''2026-11-08T12:07:30.9700000'', N''le.hoangnam@example.com'', NULL, NULL, NULL, N''128 Trần Quang Khải, P.Tân Định'');
INSERT INTO dbo.[NguoiDung] ([MaNguoiDung], [TenDangNhap], [HoTen], [MatKhauHash], [MatKhauSalt], [VaiTro], [TrangThai], [NgayTao], [Email], [ResetTokenHash], [ResetTokenExpiresAt], [Sdt], [DiaChi]) VALUES (7, N''sample2026_3'', N''Trần Ngọc Mai'', 0x70E3BF948A317A2EFF488A930D6C3C7E7E445DD80B1043341EE4FD884697ED4F, 0xD06654BEB1D7C09556D0B4687784A170, N''KhachHang'', 1, ''2026-11-07T10:42:40.5700000'', N''tran.ngocmai@example.com'', NULL, NULL, N''0313547231'', N''Tầng 8, Tòa nhà Việt Úc, 402 Nguyễn Thị Minh Khai, P. Bàn Cờ, TP. HCM.'');
INSERT INTO dbo.[NguoiDung] ([MaNguoiDung], [TenDangNhap], [HoTen], [MatKhauHash], [MatKhauSalt], [VaiTro], [TrangThai], [NgayTao], [Email], [ResetTokenHash], [ResetTokenExpiresAt], [Sdt], [DiaChi]) VALUES (8, N''sample2026_4'', N''Phạm Thu Hà'', 0x5AD4A231FA68D64A0602AF811E914A3191BCBC64E43427AD5386722130508E9E, 0x8B18C174339D906F1AD73A5862EC34C1, N''KhachHang'', 1, ''2026-11-06T13:39:06.5833333'', N''pham.thuha@example.com'', NULL, NULL, N''0902236878'', N''Địa chỉ: 128 Trần Quang Khải, P.Tân Định, TP.HCM. Điện thoại: 028 38125960'');
INSERT INTO dbo.[NguoiDung] ([MaNguoiDung], [TenDangNhap], [HoTen], [MatKhauHash], [MatKhauSalt], [VaiTro], [TrangThai], [NgayTao], [Email], [ResetTokenHash], [ResetTokenExpiresAt], [Sdt], [DiaChi]) VALUES (9, N''sample2026_5'', N''Võ Gia Huy'', 0x23ACC6ED7417F72C2BEEA51102E343D308D8C900557290E52C4F4BFBEDC990B7, 0x75EA1608A4D2BC450C40638F0E7D632B, N''KhachHang'', 1, ''2026-11-01T22:00:23.5266667'', N''vo.giahuy@example.com'', NULL, NULL, N''0972667461'', N''128 Trần Quang Khải, P.Tân Định'');
INSERT INTO dbo.[NguoiDung] ([MaNguoiDung], [TenDangNhap], [HoTen], [MatKhauHash], [MatKhauSalt], [VaiTro], [TrangThai], [NgayTao], [Email], [ResetTokenHash], [ResetTokenExpiresAt], [Sdt], [DiaChi]) VALUES (10, N''sample2026_6'', N''Đặng Phương Thảo'', 0xA3DE28C9E344D20EF8417DD3B9EB7DA59D9358D39ACF3FE08C3101CDD887C3D0, 0x02E929895FEF60A1ABBF6D38C8218918, N''KhachHang'', 1, ''2026-10-31T14:43:33.5733333'', N''dang.phuongthao@example.com'', NULL, NULL, NULL, N''Trần Quang Khải, P.Tâ'');
INSERT INTO dbo.[NguoiDung] ([MaNguoiDung], [TenDangNhap], [HoTen], [MatKhauHash], [MatKhauSalt], [VaiTro], [TrangThai], [NgayTao], [Email], [ResetTokenHash], [ResetTokenExpiresAt], [Sdt], [DiaChi]) VALUES (11, N''sample2026_7'', N''Bùi Thanh Tùng'', 0xA3EF0BF9B15B59031809FE1180EAE3850239E34228390DBA095C1342CC4E351D, 0x7E226FDBD11C383F3F8E26FFF8121A7B, N''KhachHang'', 1, ''2026-10-30T12:08:10.2033333'', N''bui.thanhtung@example.com'', NULL, NULL, NULL, N''128 Trần Quang Khải, P.Tân Địn'');
INSERT INTO dbo.[NguoiDung] ([MaNguoiDung], [TenDangNhap], [HoTen], [MatKhauHash], [MatKhauSalt], [VaiTro], [TrangThai], [NgayTao], [Email], [ResetTokenHash], [ResetTokenExpiresAt], [Sdt], [DiaChi]) VALUES (12, N''sample2026_8'', N''Quốc Dũng'', 0xD9962438027C961C173BE3B69D059941AEF5241996C006B6832F11258CC1F685, 0x7E7C2E770A1EEFC307A79BF10CCA6303, N''KhachHang'', 1, ''2026-11-02T15:38:47.5666667'', N''quoc.dung@example.com'', NULL, NULL, NULL, N''Địa chỉ: 128 Trần Quang Khải, P.Tân Định, TP.HCM'');
SET IDENTITY_INSERT dbo.[NguoiDung] OFF;
DBCC CHECKIDENT (''dbo.NguoiDung'', RESEED, 12) WITH NO_INFOMSGS;
');

EXEC(N'USE [OrchardTechDb];
CREATE TABLE dbo.[DonHangs] (
    [DonHangId] int IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [MaDon] nvarchar(50) NULL,
    [TongTien] decimal(18,2) NULL,
    [TrangThai] int NULL,
    [NgayTao] datetime NULL DEFAULT (getdate()),
    [HoTen] nvarchar(150) NULL,
    [DienThoai] nvarchar(20) NULL,
    [DiaChi] nvarchar(300) NULL,
    [GhiChu] nvarchar(500) NULL,
    [PhuongThucThanhToan] nvarchar(20) NULL,
    [MaNguoiDung] int NULL
);
');

EXEC(N'USE [OrchardTechDb];
SET IDENTITY_INSERT dbo.[DonHangs] ON;
INSERT INTO dbo.[DonHangs] ([DonHangId], [MaDon], [TongTien], [TrangThai], [NgayTao], [HoTen], [DienThoai], [DiaChi], [GhiChu], [PhuongThucThanhToan], [MaNguoiDung]) VALUES (2, N''DH20261106120810203'', 49980000.00, 4, ''2026-11-06T12:08:10.203'', N''Bùi Thanh Tùng'', N''1900 9698 42 '', N''Địa chỉ: 128 Trần Quang Khải, P.Tân Định, TP.HCM'', N''Giao giờ hành chính'', N''COD'', 11);
INSERT INTO dbo.[DonHangs] ([DonHangId], [MaDon], [TongTien], [TrangThai], [NgayTao], [HoTen], [DienThoai], [DiaChi], [GhiChu], [PhuongThucThanhToan], [MaNguoiDung]) VALUES (4, N''DH20261106134557304'', 24990000.00, 1, ''2026-11-06T13:45:57.303'', N''Bùi Thanh Tùng'', N''1900 9698 42'', N''128 Trần Quang Khải, P.Tân Định, TP.HCM'', N''Giao buổi tối'', N''COD'', 11);
INSERT INTO dbo.[DonHangs] ([DonHangId], [MaDon], [TongTien], [TrangThai], [NgayTao], [HoTen], [DienThoai], [DiaChi], [GhiChu], [PhuongThucThanhToan], [MaNguoiDung]) VALUES (5, N''DH20261106135553605'', 60980000.00, 1, ''2026-11-06T13:55:53.607'', N''Bùi Thanh Tùng'', N''1900 9698 42'', N''128 Trần Quang Khải, P.Tân Địn'', N''giao gấp'', N''COD'', 11);
INSERT INTO dbo.[DonHangs] ([DonHangId], [MaDon], [TongTien], [TrangThai], [NgayTao], [HoTen], [DienThoai], [DiaChi], [GhiChu], [PhuongThucThanhToan], [MaNguoiDung]) VALUES (6, N''DH20261106144333572'', 118970000.00, 1, ''2026-11-06T14:43:33.573'', N''Đặng Phương Thảo'', N''1900 9698 41'', N''402 Nguyễn Thị Minh Khai, Quận 3 HCM'', N''Giao GẤP '', N''COD'', 10);
INSERT INTO dbo.[DonHangs] ([DonHangId], [MaDon], [TongTien], [TrangThai], [NgayTao], [HoTen], [DienThoai], [DiaChi], [GhiChu], [PhuongThucThanhToan], [MaNguoiDung]) VALUES (7, N''DH20261106155354638'', 183960000.00, 1, ''2026-11-06T15:53:54.637'', N''Đặng Phương Thảo'', N''1900 9698 41 '', N''Block G Ehomes Nam Sài Gòn'', N''Giao Gấp'', N''COD'', 10);
INSERT INTO dbo.[DonHangs] ([DonHangId], [MaDon], [TongTien], [TrangThai], [NgayTao], [HoTen], [DienThoai], [DiaChi], [GhiChu], [PhuongThucThanhToan], [MaNguoiDung]) VALUES (8, N''DH20261106220023528'', 179950000.00, 1, ''2026-11-06T22:00:23.527'', N''Võ Gia Huy'', N''0972667461'', N''bình chánh'', N''Giao hôm nay'', N''COD'', 9);
INSERT INTO dbo.[DonHangs] ([DonHangId], [MaDon], [TongTien], [TrangThai], [NgayTao], [HoTen], [DienThoai], [DiaChi], [GhiChu], [PhuongThucThanhToan], [MaNguoiDung]) VALUES (9, N''DH20261107103012876'', 71980000.00, 1, ''2026-11-07T10:30:12.877'', N''Nguyễn Minh Anh'', N''028 38125960'', N''28 Trần Quang Khải'', N''Giao liền'', N''COD'', 5);
INSERT INTO dbo.[DonHangs] ([DonHangId], [MaDon], [TongTien], [TrangThai], [NgayTao], [HoTen], [DienThoai], [DiaChi], [GhiChu], [PhuongThucThanhToan], [MaNguoiDung]) VALUES (10, N''DH20261110094228363'', 20490000.00, 1, ''2026-11-10T09:42:28.363'', N''Võ Gia Huy'', N''0972667461'', N''Địa chỉ: 128 Trần Quang Khải'', N''Gấp'', N''COD'', 9);
INSERT INTO dbo.[DonHangs] ([DonHangId], [MaDon], [TongTien], [TrangThai], [NgayTao], [HoTen], [DienThoai], [DiaChi], [GhiChu], [PhuongThucThanhToan], [MaNguoiDung]) VALUES (11, N''DH20261110095009506'', 40980000.00, 1, ''2026-11-10T09:50:09.507'', N''Võ Gia Huy'', N''0972667461'', N''128 Trần Quang Khải'', N''128 Trần Quang Khải'', N''COD'', 9);
INSERT INTO dbo.[DonHangs] ([DonHangId], [MaDon], [TongTien], [TrangThai], [NgayTao], [HoTen], [DienThoai], [DiaChi], [GhiChu], [PhuongThucThanhToan], [MaNguoiDung]) VALUES (12, N''DH20261110095530697'', 49980000.00, 1, ''2026-11-10T09:55:30.697'', N''Võ Gia Huy'', N''0972667461'', N''test'', N''test'', N''COD'', 9);
INSERT INTO dbo.[DonHangs] ([DonHangId], [MaDon], [TongTien], [TrangThai], [NgayTao], [HoTen], [DienThoai], [DiaChi], [GhiChu], [PhuongThucThanhToan], [MaNguoiDung]) VALUES (13, N''DH20261110100105657'', 20500000.00, 2, ''2026-11-10T10:01:05.657'', N''Đặng Phương Thảo'', N''1900 9698 41 '', N''28 Trần Quang Khải, P.Tân Định'', N''28 Trần Quang Khải, P.Tân Định'', N''COD'', 10);
INSERT INTO dbo.[DonHangs] ([DonHangId], [MaDon], [TongTien], [TrangThai], [NgayTao], [HoTen], [DienThoai], [DiaChi], [GhiChu], [PhuongThucThanhToan], [MaNguoiDung]) VALUES (14, N''DH20261110101431387'', 20500000.00, 2, ''2026-11-10T10:14:31.387'', N''Đặng Phương Thảo'', N''1900 9698 41'', N''Trần Quang Khải, P.Tâ'', N''Gấp'', N''COD'', 10);
INSERT INTO dbo.[DonHangs] ([DonHangId], [MaDon], [TongTien], [TrangThai], [NgayTao], [HoTen], [DienThoai], [DiaChi], [GhiChu], [PhuongThucThanhToan], [MaNguoiDung]) VALUES (15, N''DH20261110101800782'', 205000000.00, 3, ''2026-11-10T10:18:00.783'', N''Võ Gia Huy'', N''0972667461'', N''128 Trần Quang Khải, P.Tân Định'', N''128 Trần Quang Khải, P.Tân Định'', N''COD'', 9);
INSERT INTO dbo.[DonHangs] ([DonHangId], [MaDon], [TongTien], [TrangThai], [NgayTao], [HoTen], [DienThoai], [DiaChi], [GhiChu], [PhuongThucThanhToan], [MaNguoiDung]) VALUES (16, N''DH20261110102229094'', 359900000.00, 3, ''2026-11-10T10:22:29.093'', N''Nguyễn Minh Anh'', N''028 38125960'', N''128 Trần Quang Khải, P.Tân Định'', N''128 Trần Quang Khải, P.Tân Định'', N''COD'', 5);
INSERT INTO dbo.[DonHangs] ([DonHangId], [MaDon], [TongTien], [TrangThai], [NgayTao], [HoTen], [DienThoai], [DiaChi], [GhiChu], [PhuongThucThanhToan], [MaNguoiDung]) VALUES (17, N''DH20261110104240569'', 82000000.00, 4, ''2026-11-10T10:42:40.570'', N''Trần Ngọc Mai'', N''0313547231'', N''Tầng 8, Tòa nhà Việt Úc, 402 Nguyễn Thị Minh Khai, P. Bàn Cờ, TP. HCM.'', N''Gấp nhA'', N''COD'', 7);
INSERT INTO dbo.[DonHangs] ([DonHangId], [MaDon], [TongTien], [TrangThai], [NgayTao], [HoTen], [DienThoai], [DiaChi], [GhiChu], [PhuongThucThanhToan], [MaNguoiDung]) VALUES (18, N''DH20261110120730969'', 449900000.00, 1, ''2026-11-10T12:07:30.970'', N''Lê Hoàng Nam'', N''02838125960'', N''128 Trần Quang Khải, P.Tân Định'', N''128 Trần Quang Khải, P.Tân Định'', N''COD'', 6);
INSERT INTO dbo.[DonHangs] ([DonHangId], [MaDon], [TongTien], [TrangThai], [NgayTao], [HoTen], [DienThoai], [DiaChi], [GhiChu], [PhuongThucThanhToan], [MaNguoiDung]) VALUES (19, N''DH20261110130958139'', 919800000.00, 4, ''2026-11-10T13:09:58.140'', N''Nguyễn Minh Anh'', N''028 38125960'', N''128 Trần Quang Khải, P.Tân Định, TP.HCM. Điện thoại: '', N''test'', N''COD'', 5);
INSERT INTO dbo.[DonHangs] ([DonHangId], [MaDon], [TongTien], [TrangThai], [NgayTao], [HoTen], [DienThoai], [DiaChi], [GhiChu], [PhuongThucThanhToan], [MaNguoiDung]) VALUES (20, N''DH20261110133906583'', 2050000000.00, 4, ''2026-11-10T13:39:06.583'', N''Phạm Thu Hà'', N''0902236878'', N''Địa chỉ: 128 Trần Quang Khải, P.Tân Định, TP.HCM. Điện thoại: 028 38125960'', N''Địa chỉ: 128 Trần Quang Khải, P.Tân Định, TP.HCM. Điện thoại: 028 38125960'', N''COD'', 8);
INSERT INTO dbo.[DonHangs] ([DonHangId], [MaDon], [TongTien], [TrangThai], [NgayTao], [HoTen], [DienThoai], [DiaChi], [GhiChu], [PhuongThucThanhToan], [MaNguoiDung]) VALUES (21, N''DH20261110153847567'', 5998000000.00, 3, ''2026-11-10T15:38:47.567'', N''Quốc Dũng'', N''19009698'', N''Địa chỉ: 128 Trần Quang Khải, P.Tân Định, TP.HCM'', N''Địa chỉ: 128 Trần Quang Khải, P.Tân Định, TP.HCM'', N''COD'', 12);
SET IDENTITY_INSERT dbo.[DonHangs] OFF;
DBCC CHECKIDENT (''dbo.DonHangs'', RESEED, 21) WITH NO_INFOMSGS;
');

EXEC(N'USE [OrchardTechDb];
CREATE TABLE dbo.[ChiTietDonHangs] (
    [ChiTietDonHangId] int IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [DonHangId] int NULL,
    [SoLuong] int NULL,
    [DonGia] decimal(18,2) NULL,
    [ThanhTien] decimal(18,2) NULL,
    [SanPhamId] int NULL
);
');

EXEC(N'USE [OrchardTechDb];
SET IDENTITY_INSERT dbo.[ChiTietDonHangs] ON;
INSERT INTO dbo.[ChiTietDonHangs] ([ChiTietDonHangId], [DonHangId], [SoLuong], [DonGia], [ThanhTien], [SanPhamId]) VALUES (1, 2, 2, 24990000.00, NULL, 1);
INSERT INTO dbo.[ChiTietDonHangs] ([ChiTietDonHangId], [DonHangId], [SoLuong], [DonGia], [ThanhTien], [SanPhamId]) VALUES (2, 4, 1, 24990000.00, NULL, 1);
INSERT INTO dbo.[ChiTietDonHangs] ([ChiTietDonHangId], [DonHangId], [SoLuong], [DonGia], [ThanhTien], [SanPhamId]) VALUES (3, 5, 1, 24990000.00, NULL, 1);
INSERT INTO dbo.[ChiTietDonHangs] ([ChiTietDonHangId], [DonHangId], [SoLuong], [DonGia], [ThanhTien], [SanPhamId]) VALUES (4, 5, 1, 35990000.00, NULL, 2);
INSERT INTO dbo.[ChiTietDonHangs] ([ChiTietDonHangId], [DonHangId], [SoLuong], [DonGia], [ThanhTien], [SanPhamId]) VALUES (5, 6, 2, 44990000.00, NULL, 9);
INSERT INTO dbo.[ChiTietDonHangs] ([ChiTietDonHangId], [DonHangId], [SoLuong], [DonGia], [ThanhTien], [SanPhamId]) VALUES (6, 6, 1, 28990000.00, NULL, 8);
INSERT INTO dbo.[ChiTietDonHangs] ([ChiTietDonHangId], [DonHangId], [SoLuong], [DonGia], [ThanhTien], [SanPhamId]) VALUES (7, 7, 4, 45990000.00, NULL, 3);
INSERT INTO dbo.[ChiTietDonHangs] ([ChiTietDonHangId], [DonHangId], [SoLuong], [DonGia], [ThanhTien], [SanPhamId]) VALUES (8, 8, 5, 35990000.00, NULL, 2);
INSERT INTO dbo.[ChiTietDonHangs] ([ChiTietDonHangId], [DonHangId], [SoLuong], [DonGia], [ThanhTien], [SanPhamId]) VALUES (9, 9, 2, 35990000.00, NULL, 2);
INSERT INTO dbo.[ChiTietDonHangs] ([ChiTietDonHangId], [DonHangId], [SoLuong], [DonGia], [ThanhTien], [SanPhamId]) VALUES (10, 10, 1, 20490000.00, NULL, 46);
INSERT INTO dbo.[ChiTietDonHangs] ([ChiTietDonHangId], [DonHangId], [SoLuong], [DonGia], [ThanhTien], [SanPhamId]) VALUES (11, 11, 2, 20490000.00, NULL, 46);
INSERT INTO dbo.[ChiTietDonHangs] ([ChiTietDonHangId], [DonHangId], [SoLuong], [DonGia], [ThanhTien], [SanPhamId]) VALUES (12, 12, 2, 24990000.00, NULL, 1);
INSERT INTO dbo.[ChiTietDonHangs] ([ChiTietDonHangId], [DonHangId], [SoLuong], [DonGia], [ThanhTien], [SanPhamId]) VALUES (13, 13, 1, 20500000.00, NULL, 46);
INSERT INTO dbo.[ChiTietDonHangs] ([ChiTietDonHangId], [DonHangId], [SoLuong], [DonGia], [ThanhTien], [SanPhamId]) VALUES (14, 14, 1, 20500000.00, NULL, 46);
INSERT INTO dbo.[ChiTietDonHangs] ([ChiTietDonHangId], [DonHangId], [SoLuong], [DonGia], [ThanhTien], [SanPhamId]) VALUES (15, 15, 10, 20500000.00, NULL, 46);
INSERT INTO dbo.[ChiTietDonHangs] ([ChiTietDonHangId], [DonHangId], [SoLuong], [DonGia], [ThanhTien], [SanPhamId]) VALUES (16, 16, 10, 35990000.00, NULL, 2);
INSERT INTO dbo.[ChiTietDonHangs] ([ChiTietDonHangId], [DonHangId], [SoLuong], [DonGia], [ThanhTien], [SanPhamId]) VALUES (17, 17, 4, 20500000.00, NULL, 46);
INSERT INTO dbo.[ChiTietDonHangs] ([ChiTietDonHangId], [DonHangId], [SoLuong], [DonGia], [ThanhTien], [SanPhamId]) VALUES (18, 18, 10, 44990000.00, NULL, 9);
INSERT INTO dbo.[ChiTietDonHangs] ([ChiTietDonHangId], [DonHangId], [SoLuong], [DonGia], [ThanhTien], [SanPhamId]) VALUES (19, 19, 20, 45990000.00, NULL, 3);
INSERT INTO dbo.[ChiTietDonHangs] ([ChiTietDonHangId], [DonHangId], [SoLuong], [DonGia], [ThanhTien], [SanPhamId]) VALUES (20, 20, 100, 20500000.00, NULL, 46);
INSERT INTO dbo.[ChiTietDonHangs] ([ChiTietDonHangId], [DonHangId], [SoLuong], [DonGia], [ThanhTien], [SanPhamId]) VALUES (21, 21, 200, 29990000.00, NULL, 6);
SET IDENTITY_INSERT dbo.[ChiTietDonHangs] OFF;
DBCC CHECKIDENT (''dbo.ChiTietDonHangs'', RESEED, 21) WITH NO_INFOMSGS;
');

EXEC(N'USE [OrchardTechDb];
ALTER TABLE dbo.DanhMuc ADD FOREIGN KEY (DanhMucChaId) REFERENCES dbo.DanhMuc(DanhMucId);
ALTER TABLE dbo.SanPham ADD FOREIGN KEY (DanhMucId) REFERENCES dbo.DanhMuc(DanhMucId);
ALTER TABLE dbo.DonHangs ADD CONSTRAINT FK_DonHangs_NguoiDung FOREIGN KEY (MaNguoiDung) REFERENCES dbo.NguoiDung(MaNguoiDung);
ALTER TABLE dbo.ChiTietDonHangs ADD CONSTRAINT FK_ChiTietDonHangs_DonHangs FOREIGN KEY (DonHangId) REFERENCES dbo.DonHangs(DonHangId);
ALTER TABLE dbo.ChiTietDonHangs ADD CONSTRAINT FK_ChiTietDonHangs_SanPham FOREIGN KEY (SanPhamId) REFERENCES dbo.SanPham(SanPhamId);
ALTER TABLE dbo.NguoiDung ADD UNIQUE(TenDangNhap);
ALTER TABLE dbo.DonHangs ADD UNIQUE(MaDon);
CREATE UNIQUE INDEX IX_NguoiDung_Email ON dbo.NguoiDung(Email);
CREATE UNIQUE INDEX IX_NguoiDung_Sdt ON dbo.NguoiDung(Sdt) WHERE Sdt IS NOT NULL;
ALTER TABLE dbo.NguoiDung ADD CONSTRAINT [CK_NguoiDung_Sdt] CHECK ([Sdt] IS NULL OR len([Sdt])=(10) AND [Sdt] like ''0[35789]%'' AND NOT [Sdt] like ''%[^0-9]%'');
ALTER TABLE dbo.NguoiDung ADD CONSTRAINT [CK_NguoiDung_VaiTro] CHECK ([VaiTro]=N''QuanTriVien'' OR [VaiTro]=N''KhachHang'');
');
DECLARE @KiemTra TABLE (TenBang sysname, DuKien int, ThucTe int);
INSERT INTO @KiemTra (TenBang, DuKien, ThucTe)
EXEC(N'USE [OrchardTechDb];
    SELECT N''DanhMuc'', 5, COUNT(*) FROM dbo.DanhMuc
    UNION ALL SELECT N''SanPham'', 16, COUNT(*) FROM dbo.SanPham
    UNION ALL SELECT N''NguoiDung'', 10, COUNT(*) FROM dbo.NguoiDung
    UNION ALL SELECT N''DonHangs'', 19, COUNT(*) FROM dbo.DonHangs
    UNION ALL SELECT N''ChiTietDonHangs'', 21, COUNT(*) FROM dbo.ChiTietDonHangs;
');
IF EXISTS (SELECT 1 FROM @KiemTra WHERE DuKien <> ThucTe)
    THROW 51002, N'Số bản ghi không khớp với dữ liệu mẫu.', 1;
COMMIT;
SELECT TenBang AS [Bảng], ThucTe AS [Số bản ghi] FROM @KiemTra
UNION ALL SELECT N'Tổng cộng', SUM(ThucTe) FROM @KiemTra;
PRINT N'OrchardTechDb was created and sample data was loaded successfully.';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    THROW;
END CATCH;