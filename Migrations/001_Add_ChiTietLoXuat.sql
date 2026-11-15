-- ============================================================================
-- Migration: 001_Add_ChiTietLoXuat.sql
-- Database : N6_QLKHOVATTU (Microsoft SQL Server)
-- Purpose  : Lưu chi tiết phân bổ lô & hạn sử dụng khi xuất kho theo FEFO,
--            phục vụ truy vết lô xuất và hoàn trả tồn kho chính xác khi hủy
--            phiếu xuất (XoaPhieuXuat).
-- ============================================================================

SET XACT_ABORT ON;
GO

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
GO
