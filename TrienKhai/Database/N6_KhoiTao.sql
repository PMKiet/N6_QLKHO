-- N6 | Khởi tạo trên CSDL trống N6_QLKHO_Demo. Không dùng cho dữ liệu vận hành.
-- Gọi từ N6.ps1 với hai tham số @QuanLyHash và @NhanVienHash do ứng dụng tạo.
SET NOCOUNT ON;
SET XACT_ABORT ON;
IF DB_NAME() <> N'N6_QLKHO_Demo'
    THROW 51001, N'Chọn đúng cơ sở dữ liệu N6_QLKHO_Demo mới tạo.', 1;
IF EXISTS (SELECT 1 FROM sys.objects WHERE is_ms_shipped = 0)
    THROW 51002, N'CSDL không trống. Không có thay đổi nào được thực hiện.', 1;

BEGIN TRY
BEGIN TRANSACTION;
CREATE TABLE [dbo].[ChiTietDonDatHang](
	[MaDonHang] [varchar](10) NOT NULL,
	[MaHangHoa] [varchar](10) NOT NULL,
	[SoLuongDat] [int] NOT NULL,
	[DonGia] [decimal](18, 2) NOT NULL,
PRIMARY KEY CLUSTERED
(
	[MaDonHang] ASC,
	[MaHangHoa] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

CREATE TABLE [dbo].[ChiTietPhieuNhap](
	[MaPhieuNhap] [varchar](10) NOT NULL,
	[MaHangHoa] [varchar](10) NOT NULL,
	[SoLuongNhap] [int] NOT NULL,
	[DonGiaNhap] [decimal](18, 2) NOT NULL,
	[HanSuDungLo] [date] NOT NULL,
PRIMARY KEY CLUSTERED
(
	[MaPhieuNhap] ASC,
	[MaHangHoa] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

CREATE TABLE [dbo].[ChiTietPhieuXuat](
	[MaPhieuXuat] [varchar](10) NOT NULL,
	[MaHangHoa] [varchar](10) NOT NULL,
	[SoLuongXuat] [int] NOT NULL,
	[DonGiaXuat] [decimal](18, 2) NOT NULL,
PRIMARY KEY CLUSTERED
(
	[MaPhieuXuat] ASC,
	[MaHangHoa] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

CREATE TABLE [dbo].[DonDatHang](
	[MaDonHang] [varchar](10) NOT NULL,
	[NgayDatHang] [datetime] NOT NULL,
	[TenKhachHang] [nvarchar](100) NOT NULL,
	[SoDienThoai] [varchar](15) NOT NULL,
	[TrangThai] [nvarchar](50) NOT NULL,
PRIMARY KEY CLUSTERED
(
	[MaDonHang] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

CREATE TABLE [dbo].[HangHoa](
	[MaHangHoa] [varchar](10) NOT NULL,
	[TenHangHoa] [nvarchar](150) NOT NULL,
	[DonViTinh] [nvarchar](20) NOT NULL,
	[DonGia] [decimal](18, 2) NOT NULL,
	[HanSuDung] [date] NOT NULL,
	[MaLoai] [varchar](10) NOT NULL,
PRIMARY KEY CLUSTERED
(
	[MaHangHoa] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

CREATE TABLE [dbo].[LoaiHangHoa](
	[MaLoai] [varchar](10) NOT NULL,
	[TenLoai] [nvarchar](100) NOT NULL,
	[MoTa] [nvarchar](max) NOT NULL,
PRIMARY KEY CLUSTERED
(
	[MaLoai] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]

CREATE TABLE [dbo].[NguoiDung](
	[MaNhanVien] [varchar](10) NOT NULL,
	[TenDangNhap] [varchar](50) NOT NULL,
	[MatKhau] [varchar](255) NOT NULL,
	[HoTen] [nvarchar](100) NOT NULL,
	[SoDienThoai] [varchar](15) NOT NULL,
	[DiaChi] [nvarchar](255) NOT NULL,
	[ChucVu] [nvarchar](50) NOT NULL,
PRIMARY KEY CLUSTERED
(
	[MaNhanVien] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

CREATE TABLE [dbo].[NhaCungCap](
	[MaNCC] [varchar](10) NOT NULL,
	[TenNCC] [nvarchar](150) NOT NULL,
	[DiaChi] [nvarchar](255) NOT NULL,
	[SoDienThoai] [varchar](15) NOT NULL,
	[Email] [varchar](100) NOT NULL,
PRIMARY KEY CLUSTERED
(
	[MaNCC] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

CREATE TABLE [dbo].[PhieuNhap](
	[MaPhieuNhap] [varchar](10) NOT NULL,
	[NgayNhap] [datetime] NOT NULL,
	[TongTien] [decimal](18, 2) NOT NULL,
	[TrangThaiThanhToan] [nvarchar](50) NOT NULL,
	[MaNCC] [varchar](10) NOT NULL,
	[MaNhanVien] [varchar](10) NOT NULL,
PRIMARY KEY CLUSTERED
(
	[MaPhieuNhap] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

CREATE TABLE [dbo].[PhieuXuat](
	[MaPhieuXuat] [varchar](10) NOT NULL,
	[NgayXuat] [datetime] NOT NULL,
	[TongTien] [decimal](18, 2) NOT NULL,
	[TrangThaiThanhToan] [nvarchar](50) NOT NULL,
	[MaDonHang] [varchar](10) NULL,
	[MaNhanVien] [varchar](10) NOT NULL,
PRIMARY KEY CLUSTERED
(
	[MaPhieuXuat] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

CREATE TABLE [dbo].[TonKho](
	[MaHangHoa] [varchar](10) NOT NULL,
	[SoLuongTon] [int] NOT NULL,
	[HanSuDung] [date] NOT NULL,
PRIMARY KEY CLUSTERED
(
	[MaHangHoa] ASC,
	[HanSuDung] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

ALTER TABLE [dbo].[PhieuNhap] ADD  DEFAULT ((0.00)) FOR [TongTien]

ALTER TABLE [dbo].[PhieuXuat] ADD  DEFAULT ((0.00)) FOR [TongTien]

ALTER TABLE [dbo].[TonKho] ADD  CONSTRAINT [DF_TonKho_SoLuongTon]  DEFAULT ((0)) FOR [SoLuongTon]

ALTER TABLE [dbo].[ChiTietDonDatHang]  WITH CHECK ADD  CONSTRAINT [FK_ChiTietDonDatHang_DonDatHang] FOREIGN KEY([MaDonHang])
REFERENCES [dbo].[DonDatHang] ([MaDonHang])
ON DELETE CASCADE

ALTER TABLE [dbo].[ChiTietDonDatHang] CHECK CONSTRAINT [FK_ChiTietDonDatHang_DonDatHang]

ALTER TABLE [dbo].[ChiTietDonDatHang]  WITH CHECK ADD  CONSTRAINT [FK_ChiTietDonDatHang_HangHoa] FOREIGN KEY([MaHangHoa])
REFERENCES [dbo].[HangHoa] ([MaHangHoa])

ALTER TABLE [dbo].[ChiTietDonDatHang] CHECK CONSTRAINT [FK_ChiTietDonDatHang_HangHoa]


ALTER TABLE [dbo].[ChiTietPhieuNhap]  WITH CHECK ADD  CONSTRAINT [FK_ChiTietPhieuNhap_HangHoa] FOREIGN KEY([MaHangHoa])
REFERENCES [dbo].[HangHoa] ([MaHangHoa])

ALTER TABLE [dbo].[ChiTietPhieuNhap] CHECK CONSTRAINT [FK_ChiTietPhieuNhap_HangHoa]

ALTER TABLE [dbo].[ChiTietPhieuNhap]  WITH CHECK ADD  CONSTRAINT [FK_ChiTietPhieuNhap_PhieuNhap] FOREIGN KEY([MaPhieuNhap])
REFERENCES [dbo].[PhieuNhap] ([MaPhieuNhap])
ON DELETE CASCADE

ALTER TABLE [dbo].[ChiTietPhieuNhap] CHECK CONSTRAINT [FK_ChiTietPhieuNhap_PhieuNhap]

ALTER TABLE [dbo].[ChiTietPhieuXuat]  WITH CHECK ADD  CONSTRAINT [FK_ChiTietPhieuXuat_HangHoa] FOREIGN KEY([MaHangHoa])
REFERENCES [dbo].[HangHoa] ([MaHangHoa])

ALTER TABLE [dbo].[ChiTietPhieuXuat] CHECK CONSTRAINT [FK_ChiTietPhieuXuat_HangHoa]

ALTER TABLE [dbo].[ChiTietPhieuXuat]  WITH CHECK ADD  CONSTRAINT [FK_ChiTietPhieuXuat_PhieuXuat] FOREIGN KEY([MaPhieuXuat])
REFERENCES [dbo].[PhieuXuat] ([MaPhieuXuat])
ON DELETE CASCADE

ALTER TABLE [dbo].[ChiTietPhieuXuat] CHECK CONSTRAINT [FK_ChiTietPhieuXuat_PhieuXuat]

ALTER TABLE [dbo].[HangHoa]  WITH CHECK ADD  CONSTRAINT [FK_HangHoa_LoaiHangHoa] FOREIGN KEY([MaLoai])
REFERENCES [dbo].[LoaiHangHoa] ([MaLoai])

ALTER TABLE [dbo].[HangHoa] CHECK CONSTRAINT [FK_HangHoa_LoaiHangHoa]

ALTER TABLE [dbo].[PhieuNhap]  WITH CHECK ADD  CONSTRAINT [FK_PhieuNhap_NguoiDung] FOREIGN KEY([MaNhanVien])
REFERENCES [dbo].[NguoiDung] ([MaNhanVien])

ALTER TABLE [dbo].[PhieuNhap] CHECK CONSTRAINT [FK_PhieuNhap_NguoiDung]

ALTER TABLE [dbo].[PhieuNhap]  WITH CHECK ADD  CONSTRAINT [FK_PhieuNhap_NhaCungCap] FOREIGN KEY([MaNCC])
REFERENCES [dbo].[NhaCungCap] ([MaNCC])

ALTER TABLE [dbo].[PhieuNhap] CHECK CONSTRAINT [FK_PhieuNhap_NhaCungCap]

ALTER TABLE [dbo].[PhieuXuat]  WITH CHECK ADD  CONSTRAINT [FK_PhieuXuat_DonDatHang] FOREIGN KEY([MaDonHang])
REFERENCES [dbo].[DonDatHang] ([MaDonHang])
ON DELETE SET NULL

ALTER TABLE [dbo].[PhieuXuat] CHECK CONSTRAINT [FK_PhieuXuat_DonDatHang]

ALTER TABLE [dbo].[PhieuXuat]  WITH CHECK ADD  CONSTRAINT [FK_PhieuXuat_NguoiDung] FOREIGN KEY([MaNhanVien])
REFERENCES [dbo].[NguoiDung] ([MaNhanVien])

ALTER TABLE [dbo].[PhieuXuat] CHECK CONSTRAINT [FK_PhieuXuat_NguoiDung]

ALTER TABLE [dbo].[TonKho]  WITH CHECK ADD  CONSTRAINT [FK_TonKho_HangHoa] FOREIGN KEY([MaHangHoa])
REFERENCES [dbo].[HangHoa] ([MaHangHoa])
ON DELETE CASCADE

ALTER TABLE [dbo].[TonKho] CHECK CONSTRAINT [FK_TonKho_HangHoa]



-- ============================================================================
-- Migration: 001_Add_ChiTietLoXuat.sql
-- Database : N6_QLKHOVATTU (Microsoft SQL Server)
-- Purpose  : Lưu chi tiết phân bổ lô & hạn sử dụng khi xuất kho theo FEFO,
--            phục vụ truy vết lô xuất và hoàn trả tồn kho chính xác khi hủy
--            phiếu xuất (XoaPhieuXuat).
-- ============================================================================

SET XACT_ABORT ON;


IF OBJECT_ID(N'dbo.ChiTietLoXuat', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ChiTietLoXuat (
        MaPhieuXuat VARCHAR(10) NOT NULL,
        MaHangHoa   VARCHAR(10) NOT NULL,
        HanSuDungLo DATE        NOT NULL,
        SoLuongTru  INT         NOT NULL,
        CONSTRAINT PK_ChiTietLoXuat PRIMARY KEY (MaPhieuXuat, MaHangHoa, HanSuDungLo),
        CONSTRAINT CK_ChiTietLoXuat_SoLuongTru CHECK (SoLuongTru > 0),
        CONSTRAINT FK_ChiTietLoXuat_ChiTietPhieuXuat
            FOREIGN KEY (MaPhieuXuat, MaHangHoa)
            REFERENCES dbo.ChiTietPhieuXuat (MaPhieuXuat, MaHangHoa)
            ON DELETE CASCADE
    );

    CREATE INDEX IX_ChiTietLoXuat_HangHoa_HanSuDung
        ON dbo.ChiTietLoXuat (MaHangHoa, HanSuDungLo);
END


-- Mọi mốc thời gian bám theo ngày cài. Chỉ sử dụng dữ liệu minh họa.
DECLARE @t date=CONVERT(date,GETDATE());
DECLARE @d1 date=DATEADD(day,10,@t), @d2 date=DATEADD(day,60,@t), @d3 date=DATEADD(day,100,@t),
        @d4 date=DATEADD(day,45,@t), @d5 date=DATEADD(day,180,@t), @d6 date=DATEADD(day,25,@t);

INSERT dbo.NguoiDung (MaNhanVien,TenDangNhap,MatKhau,HoTen,SoDienThoai,DiaChi,ChucVu) VALUES
('NV01','quanly.demo',@QuanLyHash,N'Quản lý thực hành','0000000001',N'Kho mẫu N6',N'Quản lý'),
('NV02','nhanvien.demo',@NhanVienHash,N'Nhân viên thực hành','0000000002',N'Kho mẫu N6',N'Nhân viên');

INSERT dbo.LoaiHangHoa VALUES ('L01',N'Vật tư y tế',N'Vật tư dùng một lần'),
('L02',N'Văn phòng phẩm',N'Giấy và bút'),('L03',N'Vật tư đóng gói',N'Phụ liệu đóng gói');
INSERT dbo.NhaCungCap VALUES ('NCC01',N'Nhà cung cấp mẫu A',N'Khu thực hành A','0000000003','a@example.invalid'),
('NCC02',N'Nhà cung cấp mẫu B',N'Khu thực hành B','0000000004','b@example.invalid');
INSERT dbo.HangHoa VALUES
('HH01',N'Găng tay y tế',N'Hộp',25000,@d2,'L01'),
('HH02',N'Giấy in A4',N'Ram',75000,@d3,'L02'),
('HH03',N'Khẩu trang y tế',N'Hộp',35000,@d4,'L01'),
('HH04',N'Băng keo trong',N'Cuộn',15000,@d5,'L03'),
('HH05',N'Bút bi xanh',N'Hộp',30000,@d6,'L02');

INSERT dbo.DonDatHang VALUES
('DH01',DATEADD(day,-4,@t),N'Phòng thực hành A','0000000005',N'Đã xuất kho'),
('DH02',@t,N'Phòng thực hành B','0000000006',N'Đang xử lý');
INSERT dbo.ChiTietDonDatHang VALUES ('DH01','HH02',2,75000),('DH01','HH04',4,15000),
('DH02','HH01',3,25000),('DH02','HH03',1,35000);
INSERT dbo.PhieuNhap VALUES
('PN01',DATEADD(month,-2,@t),1050000,N'Đã thanh toán','NCC01','NV01'),
('PN02',DATEADD(month,-1,@t),1140000,N'Đã thanh toán','NCC02','NV02'),
('PN03',@t,180000,N'Chưa thanh toán','NCC02','NV02');
INSERT dbo.ChiTietPhieuNhap VALUES
('PN01','HH01',8,25000,@d1),('PN01','HH02',9,75000,@d3),('PN01','HH03',5,35000,@d4),
('PN02','HH01',12,25000,@d2),('PN02','HH04',56,15000,@d5),
('PN03','HH05',6,30000,@d6);
INSERT dbo.PhieuXuat VALUES ('PX01',@t,210000,N'Đã thanh toán','DH01','NV02');
INSERT dbo.ChiTietPhieuXuat VALUES ('PX01','HH02',2,75000),('PX01','HH04',4,15000);
INSERT dbo.ChiTietLoXuat VALUES ('PX01','HH02',@d3,2),('PX01','HH04',@d5,4);
INSERT dbo.TonKho VALUES ('HH01',8,@d1),('HH01',12,@d2),('HH02',7,@d3),
('HH03',5,@d4),('HH04',52,@d5),('HH05',6,@d6);

IF (SELECT COUNT(*) FROM sys.tables WHERE is_ms_shipped=0)<>12 OR (SELECT COUNT(*) FROM sys.foreign_keys)<>13
    THROW 51003,N'Sai số bảng hoặc khóa ngoại.',1;
EXEC sys.sp_addextendedproperty @name=N'N6_Demo', @value=N'3';
COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE()<>0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
