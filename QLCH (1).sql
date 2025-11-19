CREATE DATABASE QuanLyCuaHang1
GO
USE QuanLyCuaHang1
GO
CREATE TABLE PhanQuyen
(
	MaQuyen varchar(10) constraint PK_Quyen primary key,
	TenQuyen nvarchar(100) not null
)
ALTER TABLE PhanQuyen
ADD MaCH varchar(10) CONSTRAINT FK_PhanQuyen_CauHoi 
    FOREIGN KEY REFERENCES ThongTinBaoMat(MaCH);

GO

CREATE TABLE NhanVien
(
	MaNhanVien varchar(10) constraint PK_NhanVien primary key,
	HoTen nvarchar(100) not null,
	SoDienThoai varchar(15) not null constraint UQ_NhanVien_SoDienThoai unique,
	DiaChi nvarchar(255),
	TenDangNhap varchar(50) not null constraint UQ_NhanVien_TenDangNhap unique,
	MatKhau varchar(255) not null,
	MaQuyen varchar(10) constraint FK_NhanVien_Quyen foreign key references PhanQuyen(MaQuyen)
)
GO
CREATE TABLE LoaiSanPham
(
	MaLoaiSP varchar(10) constraint PK_MaLoaiSP primary key,
	TenLoaiSP nvarchar(100) not null,
)
GO
CREATE TABLE  SanPham
(
	MaSanPham varchar(10) constraint PK_SanPham primary key,
	TenSanPham nvarchar(200) not null,
	DonGia int not null,
	SoLuongTon int constraint DF_SanPham_SoLuongTon default 0,
	HanSuDung date,
	MaLoaiSP varchar(10) constraint FR_SanPham_LoaiSanPham foreign key references LoaiSanPham(MaLoaiSP)
)
GO
CREATE TABLE KhachHang
(
	MaKhachHang varchar(10) constraint PK_KhachHang primary key,
	HoTen nvarchar(100) not null,
	SoDienThoai varchar(15) not null constraint UQ_KhachHang_SoDienThoai unique,
	DiaChi nvarchar(255),
)
GO
CREATE TABLE HoaDon
(
    MaHoaDon varchar(10) constraint PK_HoaDon primary key ,
    NgayLap datetime constraint DF_HoaDon_NgayLap default getdate(),
    TongThanhToan int not null,
    ThanhToan nvarchar(20) constraint DF_HoaDon_ThanhToan default N'Chưa thanh toán',
    MaKhachHang varchar(10) constraint FK_HoaDon_KhachHang foreign key references KhachHang(MaKhachHang),
	MaNhanVien varchar(10) constraint FK_HoaDon_NhanVien foreign key references NhanVien(MaNhanVien)
)

GO
CREATE TABLE ChiTietHoaDon
(
    MaHoaDon varchar(10) not null constraint FK_ChiTietHoaDon_HoaDon foreign key references HoaDon(MaHoaDon),
    MaSanPham varchar(10) not null constraint FK_ChiTietHoaDon_SanPham foreign key references SanPham(MaSanPham),
    SoLuong int not null,
    DonGiaBan int not null,
    ThanhTien int not null,
    constraint PK_ChiTietHoaDon primary key (MaHoaDon, MaSanPham)
)

GO
CREATE TABLE NhaCungCap
(
	MaNhaCungCap varchar(10) not null constraint FK_MaNhaCungCap primary key,
	TenNhaCungCap nvarchar(255) not null,
	SoDienThoai varchar(20),
	DiaChi nvarchar(500),
	Email varchar(100),
)
GO
CREATE TABLE PhieuNhapHang
(
    MaPhieuNhap varchar(10) constraint PK_PhieuNhapHang primary key,
    NgayNhap datetime ,
    TongTienNhap int not null,
    MaNhanVien varchar(10) not null constraint FK_PhieuNhapHang_NhanVien foreign key references NhanVien(MaNhanVien),
    MaNhaCungCap varchar(10) not null constraint FK_PhieuNhapHang_NhaCungCap foreign key references NhaCungCap(MaNhaCungCap)
)
GO
CREATE TABLE ChiTietThuNhap
(
	MaPhieuNhap varchar(10)not null constraint FK_ChiTietPhieuNhap_PhieuNhapHang foreign key references PhieuNhapHang(MaPhieuNhap),
    MaSanPham varchar(10) not null constraint FK_ChiTietPhieuNhap_SanPham foreign key references SanPham(MaSanPham),
    SoLuongNhap int not null,
    DonGiaNhap int not null,
    ThanhTien int not null,
    constraint PK_ChiTietPhieuNhap primary key (MaPhieuNhap, MaSanPham)
)
GO
CREATE TABLE KhuyenMai
(
    MaKM varchar(10) constraint PK_KhuyenMai primary key,
    TenKM nvarchar(255) not null,
    TyLeGiam int not null,
    NgayBD date,
    NgayKT date ,
	constraint CK_KhuyenMai_NgayHopLe CHECK (NgayKT > NgayBD)
)
GO 
CREATE TABLE  ThongTinBaoMat
(
	MaCH varchar(10) constraint PK_MaCH primary key,
	CauHoi nvarchar(255) not null,
	DapAn nvarchar(255) not null
)
ALTER TABLE NhanVien
ADD GioiTinh nvarchar(5)
GO
ALTER TABLE NhanVien
ADD NgaySinh date
GO
-- them vao du lieu
-- PhanQuyen
INSERT INTO ThongTinBaoMat (MaCH,CauHoi,DapAn) values
('CH001',N'Ai là người đẹp trai nhất thế giới','Tấn Sang chứ ai'),
('CH002',N'Thầy nào dễ thương nhất', 'Thầy Khiết chứ ai'),
('CH003',N'Mục tiêu của bạn trong môn học này', 'Cố đạt điểm cao')
INSERT INTO PhanQuyen(MaQuyen,TenQuyen) Values 
('Admin',N'Chủ sở hữu'),
('NV', N'Nhân viên bán hàng')
--them data nhan vien
INSERT INTO NhanVien(MaNhanVien, HoTen, GioiTinh, NgaySinh, SoDienThoai, DiaChi,TenDangNhap, MatKhau, MaQuyen) Values
('AD00', N'Lữ Chiến Tấn Sang', 'Nam', '2025-05-25', '0964584850', 'Q5, TPHCM', 'admin','SangDepTrai','Admin'),
('NV01', N'Văn Thị Huyền Trân',N'Nữ', '2025-01-06', '0912345678', 'Q5, TPHCM', 'Tran@gmail.com','1234','NV')
INSERT INTO LoaiSanPham (MaLoaiSP, TenLoaiSP) Values
('TP',N'Thực phẩm'),
('NU',N'Nước Uống')
--Them san pham
INSERT INTO SanPham (MaSanPham, TenSanPham, DonGia, SoLuongTon, HanSuDung, MaLoaiSP) VALUES
('SP001', N'Bánh mì Sandwich', 50000, 100, '2025-12-30', 'TP'),
('SP002', N'Sữa tươi Vinamilk 1L', 35000, 200, '2025-11-20', 'TP'),
('SP003', N'Coca Cola Lon', 10000, 500, '2025-12-25', 'NU'),
('SP004', N'Nước suối Aquafina', 5000, 1000, '2026-04-26', 'NU')
--Them khach hang
INSERT INTO KhachHang(MaKhachHang, HoTen, SoDienThoai, DiaChi) Values
('KH001', N'Nguyễn Văn A', '0909123456', N'123 Lê Lợi, Q1, TPHCM'),
('KH002', N'Trần Thị B', '0908765432', N'456 Nguyễn Trãi, Q5, TPHCM')
--Them nha cung cap
INSERT INTO NhaCungCap (MaNhaCungCap, TenNhaCungCap, SoDienThoai, DiaChi, Email)VALUES
('NCC001', N'Công ty TNHH Acecook Việt Nam', '02838154064', N'Lô II-3, KCN Tân Bình, Q. Tân Phú, TP.HCM', 'Acecook@gmail.com'),
('NCC002', N'Công ty Nước giải khát Suntory PepsiCo', '02838219437', N'Tầng 5, Sheraton, 88 Đồng Khởi, Q.1, TP.HCM', 'pepsi@gmail.com');
--Them khuyen mai
INSERT INTO KhuyenMai (MaKM, TenKM, TyLeGiam, NgayBD, NgayKT) VALUES
('KM001', N'Mua sắm vui vẻ', 10, '2025-09-01', '2025-09-10'),
('KM002', N'Black Friday', 50, '2025-11-28', '2025-11-30')
--them hoa don
INSERT INTO HoaDon (MaHoaDon, NgayLap, TongThanhToan, MaKhachHang, MaNhanVien, ThanhToan) VALUES
('HD002', '2025-10-15', 70000, 'KH001', 'NV01', N'Đã thanh toán'), 
('HD003', '2025-11-05', 95000, 'KH002', 'NV01', N'Đã thanh toán'),
('HD004', '2025-11-10', 100000, 'KH001', 'NV01', N'Chưa thanh toán')
--
INSERT INTO HoaDon (MaHoaDon, NgayLap, TongThanhToan, MaKhachHang, MaNhanVien, ThanhToan) VALUES
('HD241', '2024-05-10', 100000, 'KH001', 'NV01', N'Đã thanh toán'),
('HD242', '2024-09-20', 200000, 'KH002', 'NV01', N'Đã thanh toán'),
('HD001', '2025-02-15', 175000, 'KH001', 'NV01', N'Đã thanh toán'),
('HD005', '2025-06-30', 600000, 'KH002', 'NV01', N'Đã thanh toán');
--them chi tiet hoa don
INSERT INTO ChiTietHoaDon (MaHoaDon, MaSanPham, SoLuong, DonGiaBan, ThanhTien) VALUES
('HD002', 'SP002', 2, 35000, 70000), -- 2 Sữa tươi
('HD002', 'SP004', 5, 5000, 25000),  -- 5 Nước suối
('HD003', 'SP001', 2, 50000, 100000); -- 2 Bánh mì
--
INSERT INTO ChiTietHoaDon (MaHoaDon, MaSanPham, SoLuong, DonGiaBan, ThanhTien) VALUES
('HD241', 'SP001', 2, 50000, 100000),
('HD242', 'SP003', 10, 10000, 100000), -- 10 Coca
('HD242', 'SP004', 20, 5000, 100000),  -- 20 Nước suối
('HD001', 'SP002', 5, 35000, 175000), -- 5 Sữa tươi
('HD005', 'SP001', 10, 50000, 500000), -- 10 Bánh mì
('HD005', 'SP003', 10, 10000, 100000);  -- 10 Coca

GO
INSERT INTO PhieuNhapHang (MaPhieuNhap, NgayNhap, TongTienNhap, MaNhanVien, MaNhaCungCap) VALUES
('PN001', '2025-01-10', 2100000, 'NV01', 'NCC001'),
('PN002', '2025-01-15', 1100000, 'NV01', 'NCC002'),
('PN003', '2025-01-20', 1950000, 'NV01', 'NCC001');
INSERT INTO ChiTietThuNhap (MaPhieuNhap, MaSanPham, SoLuongNhap, DonGiaNhap, ThanhTien) VALUES
('PN001', 'SP001', 50, 30000, 50 * 30000),
('PN001', 'SP002', 30, 20000, 30 * 20000),
('PN002', 'SP003', 100, 5000, 100 * 5000),
('PN002', 'SP004', 200, 3000, 200 * 3000),
('PN003', 'SP001', 40, 30000, 40 * 30000),
('PN003', 'SP003', 150, 5000, 150 * 5000);

SELECT * FROM ThongTinBaoMat
update PhanQuyen
Set MaCH ='CH002'
where MaQuyen = 'NV'

select * from NhanVien