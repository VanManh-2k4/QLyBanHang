
 -- tblNhanVien table
CREATE TABLE [dbo].[tblNhanVien](
    MaNhanVien NVARCHAR(50) PRIMARY KEY,
    TenNhanVien NVARCHAR(50) NULL,
    GioiTinh NVARCHAR(10) NULL,
    DiaChi NVARCHAR(50) NULL,
    DienThoai NVARCHAR(20) NULL,
    NgaySinh DATETIME NULL
);
GO

-- Users table
CREATE TABLE [dbo].[Users](
    UserID INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(50) NULL,
    Password NVARCHAR(50) NULL,
    Email NVARCHAR(100) NULL,
    Ten NVARCHAR(50) NULL,
    SoDienThoai NVARCHAR(50) NULL
);
GO

CREATE TABLE [dbo].[tblHang](
    MaHang NVARCHAR(50) PRIMARY KEY,
    TenHang NVARCHAR(50) NULL,
    SoLuong INT NULL,
    DonGiaNhap FLOAT NULL,
    Anh NVARCHAR(200) NULL,
    ThanhTien MONEY NULL,
    DonGiaBan FLOAT NULL
);
GO
-- tblDatHang table
CREATE TABLE [dbo].[tblDatHang](
    MaDatHang NVARCHAR(50) PRIMARY KEY,
    MaHang NVARCHAR(50) NOT NULL,
    UserID INT NOT NULL, -- Removed IDENTITY for consistency
    TenHang NVARCHAR(50) NULL,
    DonGiaBan FLOAT NULL,
    SoLuong FLOAT NULL,
    NgayDatHang DATETIME NULL,
    TenNguoiNhan NVARCHAR(50) NULL,
    SoDienThoai NVARCHAR(50) NULL,
    DiaChi NVARCHAR(MAX) NULL,
    CONSTRAINT FK_tblDatHang_tblHang FOREIGN KEY (MaHang) REFERENCES tblHang(MaHang),
    CONSTRAINT FK_tblDatHang_Users FOREIGN KEY (UserID) REFERENCES Users(UserID)
);
GO

-- tblGioHang table
CREATE TABLE [dbo].[tblGioHang](
    MaGioHang NVARCHAR(50) PRIMARY KEY,
    MaHang NVARCHAR(50) NOT NULL,
    UserID INT NOT NULL, -- Removed IDENTITY for consistency
    TenHang NVARCHAR(50) NULL,
    DonGiaBan DECIMAL(18, 2) NULL,
    SoLuong INT NULL,
    ImagePath NVARCHAR(255) NULL,
    CONSTRAINT FK_tblGioHang_tblHang FOREIGN KEY (MaHang) REFERENCES tblHang(MaHang),
    CONSTRAINT FK_tblGioHang_Users FOREIGN KEY (UserID) REFERENCES Users(UserID)
);
GO


-- tblNhanHang table
CREATE TABLE [dbo].[tblNhanHang](
    MaNhanHang NVARCHAR(50) PRIMARY KEY,
    MaHang NVARCHAR(50) NOT NULL,
    UserID INT NOT NULL, -- Removed IDENTITY for consistency
    TenHang NVARCHAR(100) NULL,
    DonGiaBan DECIMAL(18, 2) NULL,
    SoLuong INT NULL,
    NgayDatHang DATETIME NULL,
    TenNguoiNhan NVARCHAR(100) NULL,
    SoDienThoai NVARCHAR(15) NULL,
    DiaChi NVARCHAR(200) NULL,
    Anh NVARCHAR(255) NULL,
    ThanhTien DECIMAL(18, 2) NULL,
    CONSTRAINT FK_tblNhanHang_tblHang FOREIGN KEY (MaHang) REFERENCES tblHang(MaHang),
    CONSTRAINT FK_tblNhanHang_Users FOREIGN KEY (UserID) REFERENCES Users(UserID)
);
GO

INSERT INTO [dbo].[tblNhanVien] (MaNhanVien, TenNhanVien, GioiTinh, DiaChi, DienThoai, NgaySinh)
VALUES 
('NV01', N'Nguyễn Văn A', N'Nam', N'Hà Nội', '0901234567', '1985-01-01'),
('NV02', N'Nguyễn Thị B', N'Nữ', N'Hồ Chí Minh', '0912345678', '1990-02-02'),
('NV03', N'Phạm Văn C', N'Nam', N'Đà Nẵng', '0923456789', '1988-03-03'),
('NV04', N'Trần Thị D', N'Nữ', N'Cần Thơ', '0934567890', '1995-04-04');
GO
-- Insert data into tblHang
INSERT INTO [dbo].[tblHang] (MaHang, TenHang, SoLuong, DonGiaNhap, Anh, ThanhTien, DonGiaBan)
VALUES 
('TULANH01', N'Tủ Lạnh', 10, 5000000, 'D:\DownLoad\QLKinhDoanh\Images\\1.jpg', 0, 7000000),
('LAPTOP01', N'Laptop', 15, 12000000, 'D:\DownLoad\QLKinhDoanh\Images\\3.jpg', 0, 18000000),
('DIENTHOAI01', N'Điện Thoại', 20, 3000000, 'D:\DownLoad\QLKinhDoanh\Images\\2.jpg', 0, 4000000),
('BONCAU01', N'Bồn Cầu', 5, 800000, 'D:\DownLoad\QLKinhDoanh\Images\\4.jpg', 0, 1200000);
GO

-- Insert data into Users
INSERT INTO [dbo].[Users] (Username, Password, Email, Ten, SoDienThoai)
VALUES 
('user1', 'password1', 'user1@example.com', N'Nguyễn Văn A', '0901234567'),
('user2', 'password2', 'user2@example.com', N'Nguyễn Thị B', '0912345678'),
('user3', 'password3', 'user3@example.com', N'Phạm Văn C', '0923456789'),
('user4', 'password4', 'user4@example.com', N'Trần Thị D', '0934567890');
GO





