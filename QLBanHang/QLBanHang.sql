-- ========================================================
-- ĐỒ ÁN: QUẢN LÝ BÁN HÀNG
-- Database: QLBanHang
-- ========================================================

CREATE DATABASE QLBanHang;
GO
USE QLBanHang;
GO

-----------------------------------------------------------
-- 1. NHÓM DANH MỤC (MASTER DATA)
-----------------------------------------------------------

CREATE TABLE ChatLieu (
    MaChatLieu INT IDENTITY(1,1) PRIMARY KEY,
    TenChatLieu NVARCHAR(100) NOT NULL
);

CREATE TABLE NhaCungCap (
    MaNCC INT IDENTITY(1,1) PRIMARY KEY,
    TenNCC NVARCHAR(200) NOT NULL,
    DiaChi NVARCHAR(300),
    DienThoai NVARCHAR(50)
);

-- 1.1 MỚI: Hình thức thanh toán
CREATE TABLE HinhThucThanhToan (
    MaHTTT INT IDENTITY(1,1) PRIMARY KEY,
    TenHTTT NVARCHAR(100) NOT NULL -- Ví dụ: Tiền mặt, Chuyển khoản, MoMo
);

CREATE TABLE SanPham (
    MaSanPham INT IDENTITY(1,1) PRIMARY KEY,
    TenSanPham NVARCHAR(200) NOT NULL,
    MaChatLieu INT NULL,
    SoLuongTon INT NOT NULL DEFAULT 0 CHECK (SoLuongTon >= 0),
    GiaNhap DECIMAL(18,2) DEFAULT 0,
    GiaBan DECIMAL(18,2) DEFAULT 0,
    DonViTinh NVARCHAR(50),
    HinhAnh VARBINARY(MAX),
    DangKinhDoanh BIT DEFAULT 1,
    CONSTRAINT FK_SanPham_ChatLieu FOREIGN KEY (MaChatLieu) REFERENCES ChatLieu(MaChatLieu)
);

CREATE TABLE NhanVien (
    MaNhanVien INT IDENTITY(1,1) PRIMARY KEY,
    HoTen NVARCHAR(150) NOT NULL,
    GioiTinh NVARCHAR(10),
    DienThoai NVARCHAR(50),
    ChucVu NVARCHAR(100)
);

CREATE TABLE KhachHang (
    MaKhachHang INT IDENTITY(1,1) PRIMARY KEY,
    HoTen NVARCHAR(200) NOT NULL,
    DienThoai NVARCHAR(50),
    DiemTichLuy INT DEFAULT 0
);

CREATE TABLE KhuyenMai (
    MaKhuyenMai VARCHAR(20) PRIMARY KEY,
    TenChuongTrinh NVARCHAR(100),
    PhanTramGiam INT DEFAULT 0 CHECK (PhanTramGiam BETWEEN 0 AND 100),
    NgayBatDau DATE,
    NgayKetThuc DATE
);

-----------------------------------------------------------
-- 2. NHÓM GIAO DỊCH (TRANSACTIONS)
-----------------------------------------------------------

CREATE TABLE HoaDonBan (
    MaHoaDon INT IDENTITY(1,1) PRIMARY KEY,
    MaNhanVien INT NOT NULL,
    MaKhachHang INT NULL,
    MaKhuyenMai VARCHAR(20) NULL,
    MaHTTT INT NULL, -- Kết nối bảng hình thức thanh toán
    NgayBan DATETIME DEFAULT GETDATE(),
    TongTien DECIMAL(18,2) DEFAULT 0,
    CONSTRAINT FK_HoaDon_NhanVien FOREIGN KEY (MaNhanVien) REFERENCES NhanVien(MaNhanVien),
    CONSTRAINT FK_HoaDon_KhachHang FOREIGN KEY (MaKhachHang) REFERENCES KhachHang(MaKhachHang),
    CONSTRAINT FK_HoaDon_KhuyenMai FOREIGN KEY (MaKhuyenMai) REFERENCES KhuyenMai(MaKhuyenMai),
    CONSTRAINT FK_HoaDon_HTTT FOREIGN KEY (MaHTTT) REFERENCES HinhThucThanhToan(MaHTTT)
);

CREATE TABLE ChiTietHoaDonBan (
    MaHoaDon INT NOT NULL,
    MaSanPham INT NOT NULL,
    SoLuong INT NOT NULL DEFAULT 1 CHECK (SoLuong > 0),
    DonGiaBan DECIMAL(18,2) NOT NULL,
    ThanhTien AS (SoLuong * DonGiaBan) PERSISTED,
    PRIMARY KEY (MaHoaDon, MaSanPham),
    CONSTRAINT FK_CTHD_HoaDon FOREIGN KEY (MaHoaDon) REFERENCES HoaDonBan(MaHoaDon) ON DELETE CASCADE,
    CONSTRAINT FK_CTHD_SanPham FOREIGN KEY (MaSanPham) REFERENCES SanPham(MaSanPham)
);

-- 2.1 MỚI: Bảng Đổi trả hàng (Xử lý khi khách trả lại hàng)
CREATE TABLE DoiTraHang (
    MaDoiTra INT IDENTITY(1,1) PRIMARY KEY,
    MaHoaDon INT NOT NULL,
    NgayDoiTra DATETIME DEFAULT GETDATE(),
    LyDoDoiTra NVARCHAR(255),
    TongTienHoanTra DECIMAL(18,2) DEFAULT 0,
    CONSTRAINT FK_DoiTra_HoaDon FOREIGN KEY (MaHoaDon) REFERENCES HoaDonBan(MaHoaDon)
);

CREATE TABLE PhieuNhapKho (
    MaPhieuNhap INT IDENTITY(1,1) PRIMARY KEY,
    MaNCC INT NOT NULL,
    MaNhanVien INT NOT NULL,
    NgayNhap DATETIME DEFAULT GETDATE(),
    TongTienNhap DECIMAL(18,2) DEFAULT 0,
    CONSTRAINT FK_PhieuNhap_NCC FOREIGN KEY (MaNCC) REFERENCES NhaCungCap(MaNCC),
    CONSTRAINT FK_PhieuNhap_NhanVien FOREIGN KEY (MaNhanVien) REFERENCES NhanVien(MaNhanVien)
);

CREATE TABLE ChiTietPhieuNhap (
    MaPhieuNhap INT NOT NULL,
    MaSanPham INT NOT NULL,
    SoLuongNhap INT NOT NULL CHECK (SoLuongNhap > 0),
    DonGiaNhap DECIMAL(18,2) NOT NULL,
    PRIMARY KEY (MaPhieuNhap, MaSanPham),
    CONSTRAINT FK_CTPN_PhieuNhap FOREIGN KEY (MaPhieuNhap) REFERENCES PhieuNhapKho(MaPhieuNhap) ON DELETE CASCADE
);

CREATE TABLE TaiKhoan (
    MaTaiKhoan INT IDENTITY(1,1) PRIMARY KEY,
    MaNhanVien INT NULL,
    TenDangNhap NVARCHAR(100) NOT NULL UNIQUE,
    MatKhau NVARCHAR(100) NOT NULL,
    PhanQuyen INT NOT NULL DEFAULT 0, -- Phân quyền (0: Admin, 1: Nhân viên)
	TrangThai BIT NOT NULL DEFAULT 1, -- Trạng thái tài khoản (1: Hoạt động)
    CONSTRAINT FK_TaiKhoan_NhanVien FOREIGN KEY (MaNhanVien) REFERENCES NhanVien(MaNhanVien)
	ON UPDATE CASCADE
        ON DELETE SET NULL -- Đặt MaNhanVien về NULL nếu Nhân viên bị xóa (TK vẫn tồn tại)
);
GO


-----------------------------------------------------------
-- 3. DỮ LIỆU MẪU (DEMO CHUYÊN NGHIỆP)
-----------------------------------------------------------
INSERT INTO ChatLieu (TenChatLieu) VALUES
(N'Cotton'),
(N'Jean'),
(N'Lụa'),
(N'Polyester'),
(N'Da'),
(N'Vải thô'),
(N'Nỉ'),
(N'Kaki'),
(N'Denim'),
(N'Len'),
(N'Voan'),
(N'Canvas'),
(N'Kate'),
(N'Bamboo'),
(N'Spandex');

INSERT INTO NhaCungCap (TenNCC, DiaChi, DienThoai) VALUES
(N'Công ty May Việt Tiến',        N'TP.HCM',     '0903124578'),
(N'Công ty May Nhà Bè',           N'TP.HCM',     '0912456789'),
(N'Công ty Dệt Phong Phú',        N'Bình Dương', '0987654321'),
(N'Công ty Thời Trang 360',       N'Hà Nội',     '0973124568'),
(N'Công ty Vinatex',              N'Hà Nội',     '0945678123'),
(N'Công ty May Sài Gòn',          N'TP.HCM',     '0934567891'),
(N'Công ty Dệt Đông Xuân',        N'Hải Phòng',  '0963457812'),
(N'Công ty Thời Trang Trẻ',       N'Đà Nẵng',    '0704567893'),
(N'Công ty Thời Trang Xanh',      N'Cần Thơ',    '0835678912'),
(N'Công ty Vải Việt',             N'Long An',    '0823456789'),
(N'Công ty Vải Á Đông',           N'Bình Dương', '0394567810'),
(N'Công ty May Hòa Thọ',          N'Đà Nẵng',    '0356789123'),
(N'Công ty Dệt Kim Đông',         N'Hà Nội',     '0923456781'),
(N'Công ty Thời Trang ABC',       N'TP.HCM',     '0812345679'),
(N'Công ty Thời Trang XYZ',       N'Hà Nội',     '0887654321');


INSERT INTO HinhThucThanhToan (TenHTTT) VALUES
(N'Tiền mặt'),
(N'Chuyển khoản'),
(N'Ví MoMo'),
(N'Ví ZaloPay'),
(N'Thẻ tín dụng'),
(N'Thẻ ghi nợ'),
(N'VNPay'),
(N'ShopeePay'),
(N'PayPal'),
(N'Apple Pay'),
(N'Google Pay'),
(N'Thanh toán QR'),
(N'Internet Banking'),
(N'Tiền mặt + Chuyển khoản'),
(N'Khác');

INSERT INTO NhanVien (HoTen, GioiTinh, DienThoai, ChucVu) VALUES
(N'Nguyễn Văn An',   N'Nam', '0912345680', N'Quản lý'),
(N'Trần Thị Bình',   N'Nữ',  '0987654310', N'Nhân viên'),
(N'Lê Văn Cường',    N'Nam', '0374567801', N'Nhân viên'),
(N'Phạm Thị Dung',   N'Nữ',  '0903123499', N'Nhân viên'),
(N'Hoàng Văn Em',    N'Nam', '0812345699', N'Thu ngân'),
(N'Vũ Thị Hoa',      N'Nữ',  '0703456712', N'Bán hàng'),
(N'Ngô Văn Khánh',   N'Nam', '0934567808', N'Kho'),
(N'Bùi Thị Lan',     N'Nữ',  '0832345691', N'Bán hàng'),
(N'Đặng Văn Minh',   N'Nam', '0961234588', N'Kho'),
(N'Phan Thị Nga',    N'Nữ',  '0398765402', N'Bán hàng'),
(N'Tống Văn Phúc',   N'Nam', '0945678134', N'Nhân viên'),
(N'Đỗ Thị Quỳnh',    N'Nữ',  '0823456790', N'Thu ngân'),
(N'Hà Văn Sơn',      N'Nam', '0976543208', N'Bán hàng'),
(N'Tạ Thị Trang',    N'Nữ',  '0356789133', N'Nhân viên'),
(N'Lý Văn Tuấn',     N'Nam', '0923456709', N'Nhân viên');


INSERT INTO KhachHang (HoTen, DienThoai, DiemTichLuy) VALUES
(N'Nguyễn Thị Thu Hằng', '0912345678', 10),
(N'Trần Văn Minh',        '0987654321', 20),
(N'Lê Thị Thanh Tuyền',   '0374567890', 30),
(N'Phạm Văn Hoàng',       '0903123456', 15),
(N'Hoàng Thị Ngọc Mai',   '0812345679', 40),
(N'Vũ Văn Tuấn',          '0703456789', 5),
(N'Bùi Thị Kim Ngân',     '0934567890', 25),
(N'Đặng Văn Long',        '0832345678', 18),
(N'Phan Thị Mỹ Linh',     '0961234567', 50),
(N'Tống Văn Huy',         '0398765432', 60),
(N'Đỗ Thị Thanh Trúc',    '0945678123', 35),
(N'Hà Văn Phúc',          '0823456789', 12),
(N'Tạ Thị Bích Ngọc',     '0976543210', 45),
(N'Lý Văn Thành',         '0356789123', 8),
(N'Nguyễn Văn Khải',      '0923456781', 22);


INSERT INTO KhuyenMai VALUES
('KM01', N'Giảm giá khai trương', 10, '2025-01-01', '2025-01-31'),
('KM02', N'Khách hàng thân thiết', 15, '2025-02-01', '2025-02-28'),
('KM03', N'Tết nguyên đán', 20, '2025-01-20', '2025-02-10'),
('KM04', N'Black Friday', 30, '2025-11-20', '2025-11-30'),
('KM05', N'Giảm cuối năm', 25, '2025-12-01', '2025-12-31'),
('KM06', N'Sinh nhật khách hàng', 10, '2025-01-01', '2025-12-31'),
('KM07', N'Flash Sale', 40, '2025-03-01', '2025-03-05'),
('KM08', N'Khuyến mãi hè', 15, '2025-06-01', '2025-06-30'),
('KM09', N'Back to School', 20, '2025-08-01', '2025-08-31'),
('KM10', N'Noel Sale', 30, '2025-12-20', '2025-12-25'),
('KM11', N'Sale Online', 10, '2025-04-01', '2025-04-30'),
('KM12', N'Giảm giá combo', 12, '2025-05-01', '2025-05-15'),
('KM13', N'Ưu đãi thành viên VIP', 35, '2025-01-01', '2025-12-31'),
('KM14', N'Sale giữa tháng', 8, '2025-06-15', '2025-06-20'),
('KM15', N'Khuyến mãi cuối tuần', 5, '2025-01-01', '2025-12-31');

INSERT INTO SanPham (TenSanPham, MaChatLieu, SoLuongTon, GiaNhap, GiaBan, DonViTinh)
VALUES
(N'Áo thun nam basic', 1, 100, 80000, 150000, N'Cái'),
(N'Áo sơ mi nữ', 3, 80, 120000, 220000, N'Cái'),
(N'Quần jean nam', 2, 60, 200000, 380000, N'Cái'),
(N'Váy công sở', 4, 40, 250000, 450000, N'Cái'),
(N'Áo khoác nỉ', 7, 30, 300000, 550000, N'Cái'),
(N'Quần kaki', 8, 70, 180000, 350000, N'Cái'),
(N'Áo hoodie', 7, 50, 280000, 520000, N'Cái'),
(N'Áo len nữ', 10, 45, 260000, 480000, N'Cái'),
(N'Áo thun nữ', 1, 90, 90000, 170000, N'Cái'),
(N'Quần short', 5, 65, 150000, 290000, N'Cái'),
(N'Áo polo', 14, 75, 130000, 260000, N'Cái'),
(N'Áo khoác jean', 9, 25, 350000, 650000, N'Cái'),
(N'Đầm dự tiệc', 11, 20, 400000, 780000, N'Cái'),
(N'Áo vest nam', 6, 15, 600000, 1200000, N'Cái'),
(N'Quần tây nữ', 8, 55, 220000, 420000, N'Cái');

INSERT INTO TaiKhoan (MaNhanVien, TenDangNhap, MatKhau, PhanQuyen) VALUES
(1, 'admin', 'admin123', 0),
(2, 'nhavien', 'nv123', 1);

-- SELECT
SELECT * FROM ChatLieu;
SELECT * FROM NhaCungCap;
SELECT * FROM HinhThucThanhToan;
SELECT * FROM SanPham;
SELECT * FROM NhanVien;
SELECT * FROM KhachHang;
SELECT * FROM KhuyenMai;
SELECT * FROM HoaDonBan;
SELECT * FROM ChiTietHoaDonBan;
SELECT * FROM DoiTraHang;
SELECT * FROM PhieuNhapKho;
SELECT * FROM ChiTietPhieuNhap;
SELECT * FROM TaiKhoan;



