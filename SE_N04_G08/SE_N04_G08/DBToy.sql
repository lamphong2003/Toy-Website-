CREATE DATABASE DBToy;
USE DBToy;

CREATE TABLE DANHMUC
(
  MaDanhMuc varchar(10) NOT NULL,
  TenDanhMuc nvarchar(30) NOT NULL,
  PRIMARY KEY (MaDanhMuc)
);

CREATE TABLE VANCHUYEN
(
  TrangThai nvarchar(30) NOT NULL,
  MaVanChuyen varchar(10) NOT NULL,
  TenDonVi nvarchar(30) NOT NULL,
  PhiVanChuyen money NOT NULL,
  ThoiGianGiao nvarchar(30) NOT NULL,
  PRIMARY KEY (MaVanChuyen)
);

CREATE TABLE KHACHHANG
(
  idKhachHang varchar(10) NOT NULL,
  Ten nvarchar(30) NOT NULL,
  email nvarchar(50) NOT NULL,
  SDT nvarchar(11) NOT NULL,
  DiaChi nvarchar(255) NOT NULL,
  Password nvarchar(30) NOT NULL,
  PRIMARY KEY (idKhachHang)
);

CREATE TABLE NHANVIEN
(
  idNV varchar(10) NOT NULL,
  TenNV nvarchar(30) NOT NULL,
  Luong money NOT NULL,
  SDT nvarchar(11) NOT NULL,
  email nvarchar(50) NOT NULL,
  Password nvarchar(30) NOT NULL,
  PRIMARY KEY (idNV)
);

CREATE TABLE KHUYENMAI
(
  MaKM varchar(10) NOT NULL,
  TenKM nvarchar(30) NOT NULL,
  PhanTramGiam float NOT NULL,
  NgayBatDau date NOT NULL,
  NgayKetThuc date NOT NULL,
  PRIMARY KEY (MaKM)
);


CREATE TABLE TOY
(
  MaToy varchar(10) NOT NULL,
  TenToy nvarchar(255) NOT NULL,
  SoLuong INT NOT NULL,
  HinhAnh nvarchar(30) NOT NULL,
  GiaGoc money NOT NULL,
  MoTa nvarchar(255) NOT NULL,
  NgayTao date NOT NULL,
  VAT float NOT NULL,
  GiaKM money NOT NULL,
  MaDanhMuc varchar(10) NOT NULL,
  MaKM varchar(10) NULL,
  PRIMARY KEY (MaToy),
  FOREIGN KEY (MaDanhMuc) REFERENCES DANHMUC(MaDanhMuc),
  FOREIGN KEY (MaKM) REFERENCES KHUYENMAI(MaKM)
);

CREATE TABLE DONHANG
(
  IdDonHang varchar(10) NOT NULL,
  TrangThai nvarchar(30) NOT NULL,
  NgayDat date NOT NULL,
  tongSL INT NOT NULL,
  TongTien money,
  MaVanChuyen varchar(10) NULL,
  idKhachHang varchar(10) NOT NULL,
  idNV varchar(10) NULL,
  LyDoHuy nvarchar(255) NULL,
  PRIMARY KEY (IdDonHang),
  FOREIGN KEY (MaVanChuyen) REFERENCES VANCHUYEN(MaVanChuyen),
  FOREIGN KEY (idKhachHang) REFERENCES KHACHHANG(idKhachHang),
  FOREIGN KEY (idNV) REFERENCES NHANVIEN(idNV)
);

CREATE TABLE THANHTOAN
(
  PhuongThucTT nvarchar(30) NOT NULL,
  TrangThai nvarchar(30) NOT NULL,
  idTT varchar(10) NOT NULL,
  IdDonHang varchar(10) NOT NULL,
  PRIMARY KEY (idTT),
  FOREIGN KEY (IdDonHang) REFERENCES DONHANG(IdDonHang)
);

CREATE TABLE GIOHANG
(
  IdGioHang varchar(10) NOT NULL,
  SoLuong INT NOT NULL,
  idKhachHang varchar(10) NOT NULL,
  PRIMARY KEY (IdGioHang),
  FOREIGN KEY (idKhachHang) REFERENCES KHACHHANG(idKhachHang)
);


CREATE TABLE Trong
(
  MaToy varchar(10) NOT NULL,
  IdGioHang varchar(10) NOT NULL,
  PRIMARY KEY (MaToy, IdGioHang),
  FOREIGN KEY (MaToy) REFERENCES TOY(MaToy),
  FOREIGN KEY (IdGioHang) REFERENCES GIOHANG(IdGioHang)
);


CREATE TABLE CHITIETDONHANG
(
  SoLuong INT NOT NULL,
  ThanhTien money NOT NULL,
  TenToy nvarchar(255) NOT NULL,
  DonGia money NOT NULL,
  IdDonHang varchar(10) NOT NULL,
  MaToy varchar(10) NOT NULL,
  PRIMARY KEY (IdDonHang, MaToy),
  FOREIGN KEY (IdDonHang) REFERENCES DONHANG(IdDonHang),
  FOREIGN KEY (MaToy) REFERENCES TOY(MaToy)
);
