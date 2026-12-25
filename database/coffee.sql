-- Database web cà phê. Chạy lại an toàn: bảng đã có thì bỏ qua, đã có dữ liệu thì không thêm.
SET NOCOUNT ON; SET XACT_ABORT ON; SET QUOTED_IDENTIFIER ON; SET ANSI_NULLS ON;
GO
IF OBJECT_ID('dbo.CATEGORIES') IS NULL
CREATE TABLE dbo.CATEGORIES (ID INT IDENTITY PRIMARY KEY, NAME NVARCHAR(100));
IF OBJECT_ID('dbo.PRODUCTS') IS NULL
CREATE TABLE dbo.PRODUCTS (
    ID INT IDENTITY PRIMARY KEY, TENHANG NVARCHAR(100), DVT NVARCHAR(50),
    CATE_ID INT REFERENCES dbo.CATEGORIES(ID), HINHANH NVARCHAR(300), GIA FLOAT);
IF OBJECT_ID('dbo.USERS') IS NULL
CREATE TABLE dbo.USERS (
    ID INT IDENTITY PRIMARY KEY, HOTEN NVARCHAR(100), CHUCVU NVARCHAR(100),
    MANV_QUANLY INT REFERENCES dbo.USERS(ID), NGAYSINH DATE, GIOITINH NVARCHAR(10), CMND NVARCHAR(20),
    EMAIL NVARCHAR(100), ROLE NVARCHAR(50), DIACHI NVARCHAR(200), SODT NVARCHAR(20),
    USERNAME NVARCHAR(50), PASSWORD NVARCHAR(200)); -- mật khẩu đã băm
IF OBJECT_ID('dbo.ORDERS') IS NULL
CREATE TABLE dbo.ORDERS (
    MAHOADON INT IDENTITY PRIMARY KEY, MAKH INT REFERENCES dbo.USERS(ID), NGAYLAP DATETIME, TONGGIA DECIMAL(18,2));
IF OBJECT_ID('dbo.ORDER_DETAILS') IS NULL
CREATE TABLE dbo.ORDER_DETAILS (
    MAHOADON INT REFERENCES dbo.ORDERS(MAHOADON), MASP INT REFERENCES dbo.PRODUCTS(ID),
    SOLUONG INT, GIA DECIMAL(18,2), PRIMARY KEY (MAHOADON, MASP));
GO
CREATE OR ALTER TRIGGER dbo.TRG_UpdateTotalAmount ON dbo.ORDER_DETAILS FOR INSERT, UPDATE, DELETE AS
BEGIN
    SET NOCOUNT ON;
    UPDATE o SET TONGGIA = ISNULL((SELECT SUM(d.SOLUONG * d.GIA) FROM dbo.ORDER_DETAILS d WHERE d.MAHOADON = o.MAHOADON), 0)
    FROM dbo.ORDERS o
    WHERE o.MAHOADON IN (SELECT MAHOADON FROM inserted UNION SELECT MAHOADON FROM deleted);
END
GO
IF NOT EXISTS (SELECT 1 FROM dbo.PRODUCTS)
BEGIN
BEGIN TRAN;
SET IDENTITY_INSERT dbo.CATEGORIES ON;
INSERT dbo.CATEGORIES (ID, NAME) VALUES
(1, N'Cà phê'),
(2, N'Trà sữa'),
(3, N'Sinh tố'),
(4, N'Nước ép'),
(5, N'Trà Trái Cây'),
(6, N'Đá Xay'),
(7, N'Starter'),
(8, N'Main Dish'),
(9, N'Desserts'),
(10, N'Drinks'),
(11, N'Coffee');
SET IDENTITY_INSERT dbo.CATEGORIES OFF;
SET IDENTITY_INSERT dbo.PRODUCTS ON;
INSERT dbo.PRODUCTS (ID, TENHANG, DVT, CATE_ID, HINHANH, GIA) VALUES
(1, N'Cà phê đen', N'Cốc', 1, N'/images/bg_2.jpg', 25000),
(2, N'Cà phê sữa', N'Cốc', 1, N'/images/cafesuatuoi.jpg', 25000),
(3, N'Trà sữa truyền thống', N'Cốc', 2, N'/images/tra-sua-tran-chau-duong-den.jpg', 25000),
(4, N'Sinh tố dưa hấu', N'Cốc', 3, N'/images/FREEZE-TRA-XANH-5.1.png', 25000),
(5, N'Nước ép cam', N'Cốc', 4, N'/images/FREEZE-TRA-XANH-5.1.png', 25000),
(9, N'Bò Bít Tết', N'Phần', 7, N'/images/bobittet.jpg', 20000),
(10, N'Sườn Nướng Tảng', N'Phần', 7, N'/images/suonnuongtang.jpg', 29000),
(11, N'Bò Rau Củ', N'Phần', 7, N'/images/boraucu.jpg', 20000),
(12, N'Gà Nướng Mật Ong', N'Phần', 7, N'/images/ganuongmatong.jpg', 20000),
(13, N'Tôm Luộc', N'Phần', 8, N'/images/tomluoc.jpg', 49910),
(14, N'Cá Nướng', N'Phần', 8, N'/images/canuong.jpg', 20000),
(15, N'Gỏi Tôm Chua Cay', N'Phần', 8, N'/images/goitom.jpg', 20000),
(16, N'Cá Phi Lê Sốt Chanh Dây', N'Phần', 8, N'/images/caphilesotchanhday.jpg', 20000),
(17, N'Bánh Hoa Hồng', N'Phần', 9, N'/images/banhhoahong.jpg', 20000),
(18, N'Bánh Caramel Dâu', N'Phần', 9, N'/images/banhcarameldau.jpg', 29000),
(19, N'Bánh Flan Trái Cây', N'Phần', 9, N'/images/banhflantraicay.jpg', 20000),
(20, N'Bánh Kem Dâu Tằm', N'Phần', 9, N'/images/banhkemdautam.jpg', 20000),
(21, N'Bánh Socola', N'Phần', 9, N'/images/banhsocola.jpg', 20000),
(22, N'Bánh Trái Cây Caramel', N'Phần', 9, N'/images/banhtraicaycaramel.jpg', 20000),
(23, N'Old Fashion', N'Phần', 10, N'/images/old fashion.jpg', 49910),
(24, N'Trà Dâu', N'Phần', 10, N'/images/tra dau.jpg', 20000),
(25, N'Volka Chanh', N'Phần', 10, N'/images/volka chanh.jpg', 20000),
(26, N'Kiss Of Death', N'Phần', 10, N'/images/kiss of death.jpg', 20000),
(27, N'Capuchino Đậm', N'Phần', 11, N'/images/capuchinodam.jpg', 25000),
(28, N'Capuchino Sữa', N'Phần', 11, N'/images/capuchinosua.jpg', 25000),
(29, N'Cà Phê Sữa Tươi', N'Phần', 11, N'/images/cafesuatuoi.jpg', 25000),
(30, N'Cà Phê Kem Cháy', N'Phần', 11, N'/images/cafekemchay.jpg', 25000);
SET IDENTITY_INSERT dbo.PRODUCTS OFF;
-- Khách mẫu, không có mật khẩu nên không đăng nhập được
INSERT dbo.USERS (HOTEN, ROLE, DIACHI) VALUES (N'Khách mẫu 1', 'USER', N'TP.HCM'), (N'Khách mẫu 2', 'USER', N'Hà Nội');
INSERT dbo.ORDERS (MAKH, NGAYLAP, TONGGIA) VALUES (1, '20241110', 0), (2, '20241110', 0);
INSERT dbo.ORDER_DETAILS (MAHOADON, MASP, SOLUONG, GIA) VALUES (1, 1, 2, 25000), (1, 3, 1, 25000), (2, 18, 1, 29000);
COMMIT;
END
GO
