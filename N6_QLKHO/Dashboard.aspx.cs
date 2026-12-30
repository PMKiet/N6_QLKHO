using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Web.UI;

namespace N6_QLKHO
{
    public partial class Dashboard : System.Web.UI.Page
    {
        private class MonthFlowItem
        {
            public int Year { get; set; }
            public int Month { get; set; }
            public string MonthLabel { get; set; }
            public int ImportCount { get; set; }
            public decimal ImportAmount { get; set; }
            public int ExportCount { get; set; }
            public decimal ExportAmount { get; set; }
            public int ImportHeightPct { get; set; }
            public int ExportHeightPct { get; set; }
            public string ImportTooltip { get; set; }
            public string ExportTooltip { get; set; }
        }

        private class CategoryShareItem
        {
            public string TenLoai { get; set; }
            public string ShareText { get; set; }
            public string WidthCss { get; set; }
            public string ColorCss { get; set; }
            public string TextClass { get; set; }
            public string SkuText { get; set; }
            public string QtyText { get; set; }
        }

        private static readonly string[] CategoryColorCss =
        {
            "var(--primary-color)",
            "var(--success-color)",
            "var(--warning-color)",
            "#6B7280",
            "#0891B2"
        };

        private static readonly string[] CategoryTextClasses =
        {
            "text-primary",
            "text-success",
            "text-warning",
            "text-secondary",
            "text-info"
        };

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!AuthHelper.RequireLogin(this))
            {
                return;
            }

            if (!IsPostBack)
            {
                LoadDashboardData();
            }
        }

        private void LoadDashboardData()
        {
            try
            {
                SystemConfigData cfg = SystemConfigHelper.Load();
                int expiryDays = cfg.CanhBaoHanDung > 0 ? cfg.CanhBaoHanDung : 30;
                int lowStockThreshold = cfg.NguongTonToiThieu > 0 ? cfg.NguongTonToiThieu : 10;

                LoadKpiAndSummaryMetrics(expiryDays, lowStockThreshold);
                LoadSixMonthFlowChart(DateTime.Today);
                LoadCategoryStructure();
                LoadRecentActivities();
            }
            catch (Exception ex)
            {
                ShowAlert(DatabaseHelper.LayThongBaoLoi(ex), "danger");
            }
        }

        private void LoadKpiAndSummaryMetrics(int expiryDays, int lowStockThreshold)
        {
            const string sqlSummary = @"
                SELECT
                    (SELECT COUNT(*) FROM HangHoa) AS TongMatHang,
                    (SELECT COUNT(*) FROM LoaiHangHoa) AS TongLoaiHang,
                    ISNULL((SELECT SUM(SoLuongTon) FROM TonKho WHERE SoLuongTon > 0 AND HanSuDung >= CAST(GETDATE() AS date)), 0) AS TongTonKhaDung,
                    ISNULL((SELECT SUM(CAST(t.SoLuongTon AS decimal(18,2)) * h.DonGia)
                            FROM TonKho t
                            INNER JOIN HangHoa h ON RTRIM(LTRIM(t.MaHangHoa)) = RTRIM(LTRIM(h.MaHangHoa))
                            WHERE t.SoLuongTon > 0 AND t.HanSuDung >= CAST(GETDATE() AS date)), 0) AS GiaTriTonKho,
                    (SELECT COUNT(*) FROM PhieuNhap WHERE MONTH(NgayNhap) = MONTH(GETDATE()) AND YEAR(NgayNhap) = YEAR(GETDATE())) AS NhapThangCount,
                    ISNULL((SELECT SUM(TongTien) FROM PhieuNhap WHERE MONTH(NgayNhap) = MONTH(GETDATE()) AND YEAR(NgayNhap) = YEAR(GETDATE())), 0) AS NhapThangTien,
                    (SELECT COUNT(*) FROM PhieuNhap) AS NhapTongCount,
                    ISNULL((SELECT SUM(TongTien) FROM PhieuNhap), 0) AS NhapTongTien,
                    (SELECT COUNT(*) FROM PhieuXuat WHERE MONTH(NgayXuat) = MONTH(GETDATE()) AND YEAR(NgayXuat) = YEAR(GETDATE())) AS XuatThangCount,
                    ISNULL((SELECT SUM(TongTien) FROM PhieuXuat WHERE MONTH(NgayXuat) = MONTH(GETDATE()) AND YEAR(NgayXuat) = YEAR(GETDATE())), 0) AS XuatThangTien,
                    (SELECT COUNT(*) FROM PhieuXuat) AS XuatTongCount,
                    ISNULL((SELECT SUM(TongTien) FROM PhieuXuat), 0) AS XuatTongTien,
                    (SELECT COUNT(*) FROM TonKho WHERE SoLuongTon > 0 AND DATEDIFF(day, CAST(GETDATE() AS date), HanSuDung) <= @CanhBaoHan) AS LotsCanhBao,
                    (SELECT COUNT(*) FROM TonKho WHERE SoLuongTon > 0 AND HanSuDung < CAST(GETDATE() AS date)) AS LotsHetHan,
                    (SELECT COUNT(*) FROM (
                        SELECT h.MaHangHoa
                        FROM HangHoa h
                        LEFT JOIN TonKho t ON RTRIM(LTRIM(h.MaHangHoa)) = RTRIM(LTRIM(t.MaHangHoa))
                            AND t.SoLuongTon > 0
                            AND t.HanSuDung >= CAST(GETDATE() AS date)
                        GROUP BY h.MaHangHoa
                        HAVING ISNULL(SUM(t.SoLuongTon), 0) < @NguongTonThap
                    ) AS LowStock) AS HangTonThap,
                    (SELECT COUNT(*) FROM DonDatHang) AS TongDonHang,
                    (SELECT COUNT(*) FROM DonDatHang WHERE RTRIM(LTRIM(TrangThai)) IN (N'Đã xuất kho', N'Hoàn thành', N'Đã hoàn thành')) AS DonHoanThanh";

            DataTable dt = DatabaseHelper.ExecuteQuery(sqlSummary, new SqlParameter[]
            {
                new SqlParameter("@CanhBaoHan", expiryDays),
                new SqlParameter("@NguongTonThap", lowStockThreshold)
            });

            if (dt.Rows.Count == 0)
            {
                return;
            }

            DataRow r = dt.Rows[0];
            int tongMatHang = Convert.ToInt32(r["TongMatHang"]);
            int tongLoaiHang = Convert.ToInt32(r["TongLoaiHang"]);
            long tongTonKhaDung = Convert.ToInt64(r["TongTonKhaDung"]);
            decimal giaTriTonKho = Convert.ToDecimal(r["GiaTriTonKho"]);

            int nhapThangCount = Convert.ToInt32(r["NhapThangCount"]);
            decimal nhapThangTien = Convert.ToDecimal(r["NhapThangTien"]);
            int nhapTongCount = Convert.ToInt32(r["NhapTongCount"]);
            decimal nhapTongTien = Convert.ToDecimal(r["NhapTongTien"]);

            int xuatThangCount = Convert.ToInt32(r["XuatThangCount"]);
            decimal xuatThangTien = Convert.ToDecimal(r["XuatThangTien"]);
            int xuatTongCount = Convert.ToInt32(r["XuatTongCount"]);
            decimal xuatTongTien = Convert.ToDecimal(r["XuatTongTien"]);

            int lotsCanhBao = Convert.ToInt32(r["LotsCanhBao"]);
            int lotsHetHan = Convert.ToInt32(r["LotsHetHan"]);
            int hangTonThap = Convert.ToInt32(r["HangTonThap"]);
            int tongCanhBao = lotsCanhBao + hangTonThap;

            int tongDonHang = Convert.ToInt32(r["TongDonHang"]);
            int donHoanThanh = Convert.ToInt32(r["DonHoanThanh"]);

            litTongMatHang.Text = Server.HtmlEncode(tongMatHang.ToString("N0"));
            litSubMatHang.Text = Server.HtmlEncode(
                string.Format("{0:N0} loại hàng • {1:N0} tồn khả dụng", tongLoaiHang, tongTonKhaDung));

            litPhieuNhapThang.Text = Server.HtmlEncode(nhapThangCount.ToString("N0"));
            litSubPhieuNhap.Text = Server.HtmlEncode(nhapThangCount > 0
                ? string.Format("{0:N0} VND • Lũy kế: {1:N0} phiếu", nhapThangTien, nhapTongCount)
                : string.Format("Chưa phát sinh • Lũy kế: {0:N0} phiếu ({1:N0} VND)", nhapTongCount, nhapTongTien));

            litPhieuXuatThang.Text = Server.HtmlEncode(xuatThangCount.ToString("N0"));
            litSubPhieuXuat.Text = Server.HtmlEncode(xuatThangCount > 0
                ? string.Format("{0:N0} VND • Lũy kế: {1:N0} phiếu", xuatThangTien, xuatTongCount)
                : string.Format("Chưa phát sinh • Lũy kế: {0:N0} phiếu ({1:N0} VND)", xuatTongCount, xuatTongTien));

            litCanhBaoTong.Text = Server.HtmlEncode(tongCanhBao.ToString("N0"));
            litSubCanhBao.Text = Server.HtmlEncode(
                string.Format("{0:N0} lô ≤{1} ngày • {2:N0} hàng tồn <{3}", lotsCanhBao, expiryDays, hangTonThap, lowStockThreshold));

            litCanhBaoBoxSub.Text = Server.HtmlEncode(tongCanhBao > 0
                ? string.Format("{0:N0} lô hạn dùng (đã hết hạn: {1:N0}) và {2:N0} mặt hàng tồn thấp cần kiểm tra",
                    lotsCanhBao, lotsHetHan, hangTonThap)
                : "Không có cảnh báo theo ngưỡng hiện tại");

            litGiaTriTonKho.Text = Server.HtmlEncode(giaTriTonKho.ToString("N0") + " VND");
            litSubGiaTriTon.Text = Server.HtmlEncode(
                string.Format("{0:N0} đơn vị hàng khả dụng", tongTonKhaDung));

            litTongGiaTriNhap.Text = Server.HtmlEncode(nhapTongTien.ToString("N0") + " VND");
            litSubGiaTriNhap.Text = Server.HtmlEncode(
                string.Format("Trên tổng {0:N0} phiếu nhập kho", nhapTongCount));

            litTongGiaTriXuat.Text = Server.HtmlEncode(xuatTongTien.ToString("N0") + " VND");
            if (tongDonHang > 0)
            {
                double pctOrder = donHoanThanh * 100.0 / tongDonHang;
                litSubGiaTriXuat.Text = Server.HtmlEncode(
                    string.Format("{0:N0} phiếu • Đơn hoàn tất: {1:0.#}% ({2:N0}/{3:N0})",
                        xuatTongCount, pctOrder, donHoanThanh, tongDonHang));
            }
            else
            {
                litSubGiaTriXuat.Text = Server.HtmlEncode(
                    string.Format("{0:N0} phiếu xuất • Chưa có đơn hàng", xuatTongCount));
            }
        }

        protected System.Web.UI.WebControls.Literal EmptyChart;

        private void LoadSixMonthFlowChart(DateTime asOf)
        {
            DateTime currentMonth = new DateTime(asOf.Year, asOf.Month, 1);
            DateTime startDate = currentMonth.AddMonths(-5);
            DateTime endDate = currentMonth.AddMonths(1);

            var months = new List<MonthFlowItem>(6);
            var lookup = new Dictionary<string, MonthFlowItem>(6);
            for (int i = 0; i < 6; i++)
            {
                DateTime m = startDate.AddMonths(i);
                string key = m.Year + "-" + m.Month;
                var item = new MonthFlowItem
                {
                    Year = m.Year,
                    Month = m.Month,
                    MonthLabel = string.Format("T{0:00}/{1:00}", m.Month, m.Year % 100)
                };
                months.Add(item);
                lookup[key] = item;
            }

            DataTable dtImport = DatabaseHelper.ExecuteQuery(@"
                SELECT YEAR(NgayNhap) AS Nam, MONTH(NgayNhap) AS Thang,
                       COUNT(*) AS SoPhieu, ISNULL(SUM(TongTien), 0) AS TongTien
                FROM PhieuNhap
                WHERE NgayNhap >= @StartDate AND NgayNhap < @EndDate
                GROUP BY YEAR(NgayNhap), MONTH(NgayNhap)",
                new SqlParameter[]
                {
                    new SqlParameter("@StartDate", startDate),
                    new SqlParameter("@EndDate", endDate)
                });

            foreach (DataRow row in dtImport.Rows)
            {
                string key = Convert.ToInt32(row["Nam"]) + "-" + Convert.ToInt32(row["Thang"]);
                MonthFlowItem item;
                if (lookup.TryGetValue(key, out item))
                {
                    item.ImportCount = Convert.ToInt32(row["SoPhieu"]);
                    item.ImportAmount = Convert.ToDecimal(row["TongTien"]);
                }
            }

            DataTable dtExport = DatabaseHelper.ExecuteQuery(@"
                SELECT YEAR(NgayXuat) AS Nam, MONTH(NgayXuat) AS Thang,
                       COUNT(*) AS SoPhieu, ISNULL(SUM(TongTien), 0) AS TongTien
                FROM PhieuXuat
                WHERE NgayXuat >= @StartDate AND NgayXuat < @EndDate
                GROUP BY YEAR(NgayXuat), MONTH(NgayXuat)",
                new SqlParameter[]
                {
                    new SqlParameter("@StartDate", startDate),
                    new SqlParameter("@EndDate", endDate)
                });

            foreach (DataRow row in dtExport.Rows)
            {
                string key = Convert.ToInt32(row["Nam"]) + "-" + Convert.ToInt32(row["Thang"]);
                MonthFlowItem item;
                if (lookup.TryGetValue(key, out item))
                {
                    item.ExportCount = Convert.ToInt32(row["SoPhieu"]);
                    item.ExportAmount = Convert.ToDecimal(row["TongTien"]);
                }
            }

            int maxCount = 0;
            foreach (MonthFlowItem item in months)
            {
                if (item.ImportCount > maxCount) maxCount = item.ImportCount;
                if (item.ExportCount > maxCount) maxCount = item.ExportCount;
            }

            foreach (MonthFlowItem item in months)
            {
                item.ImportHeightPct = ComputeBarHeightPct(item.ImportCount, maxCount);
                item.ExportHeightPct = ComputeBarHeightPct(item.ExportCount, maxCount);
                item.ImportTooltip = string.Format("Nhập kho {0:00}/{1}: {2:N0} phiếu ({3:N0} VND)",
                    item.Month, item.Year, item.ImportCount, item.ImportAmount);
                item.ExportTooltip = string.Format("Xuất kho {0:00}/{1}: {2:N0} phiếu ({3:N0} VND)",
                    item.Month, item.Year, item.ExportCount, item.ExportAmount);
            }

            if (maxCount == 0)
                EmptyChart.Visible = true;
            rptBieuDo6Thang.DataSource = months;
            rptBieuDo6Thang.DataBind();
        }

        private static int ComputeBarHeightPct(int count, int maxCount)
        {
            if (count <= 0 || maxCount <= 0) return 0;
            int pct = (int)Math.Round(count * 100.0 / maxCount);
            return Math.Max(8, Math.Min(100, pct));
        }

        private void LoadCategoryStructure()
        {
            DataTable dt = DatabaseHelper.ExecuteQuery(@"
                SELECT
                    l.MaLoai,
                    l.TenLoai,
                    COUNT(DISTINCT h.MaHangHoa) AS SoMatHang,
                    ISNULL(SUM(CASE WHEN t.SoLuongTon > 0 AND t.HanSuDung >= CAST(GETDATE() AS date) THEN t.SoLuongTon ELSE 0 END), 0) AS TongTon
                FROM LoaiHangHoa l
                LEFT JOIN HangHoa h ON RTRIM(LTRIM(l.MaLoai)) = RTRIM(LTRIM(h.MaLoai))
                LEFT JOIN TonKho t ON RTRIM(LTRIM(h.MaHangHoa)) = RTRIM(LTRIM(t.MaHangHoa))
                GROUP BY l.MaLoai, l.TenLoai
                ORDER BY TongTon DESC, SoMatHang DESC, l.TenLoai ASC");

            if (dt.Rows.Count == 0)
            {
                litCoCauBadge.Text = Server.HtmlEncode("Theo tỷ trọng");
                rptCoCauNhomHang.DataSource = null;
                rptCoCauNhomHang.DataBind();
                pnlEmptyNhomHang.Visible = true;
                return;
            }

            pnlEmptyNhomHang.Visible = false;

            long totalQty = 0;
            int totalSkus = 0;
            foreach (DataRow row in dt.Rows)
            {
                totalQty += Convert.ToInt64(row["TongTon"]);
                totalSkus += Convert.ToInt32(row["SoMatHang"]);
            }

            bool byQuantity = totalQty > 0;
            litCoCauBadge.Text = Server.HtmlEncode(byQuantity ? "Theo tồn khả dụng" : "Theo số mặt hàng");

            var items = new List<CategoryShareItem>(dt.Rows.Count);
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                DataRow row = dt.Rows[i];
                string tenLoai = Convert.ToString(row["TenLoai"]).Trim();
                int soMatHang = Convert.ToInt32(row["SoMatHang"]);
                long tongTon = Convert.ToInt64(row["TongTon"]);

                double pct = 0.0;
                if (byQuantity && totalQty > 0)
                {
                    pct = tongTon * 100.0 / totalQty;
                }
                else if (!byQuantity && totalSkus > 0)
                {
                    pct = soMatHang * 100.0 / totalSkus;
                }

                double clampedWidth = Math.Max(0.0, Math.Min(100.0, pct));
                if ((byQuantity && tongTon > 0 || !byQuantity && soMatHang > 0) && clampedWidth < 2.0)
                {
                    clampedWidth = 2.0;
                }

                int colorIdx = i % CategoryColorCss.Length;
                items.Add(new CategoryShareItem
                {
                    TenLoai = tenLoai,
                    ShareText = pct.ToString("0.#") + "%",
                    WidthCss = clampedWidth.ToString("0.#", CultureInfo.InvariantCulture),
                    ColorCss = CategoryColorCss[colorIdx],
                    TextClass = CategoryTextClasses[colorIdx],
                    SkuText = string.Format("{0:N0} mặt hàng", soMatHang),
                    QtyText = string.Format("{0:N0} tồn khả dụng", tongTon)
                });
            }

            rptCoCauNhomHang.DataSource = items;
            rptCoCauNhomHang.DataBind();
        }

        private void LoadRecentActivities()
        {
            DataTable dt = DatabaseHelper.ExecuteQuery(@"
                SELECT TOP 8 * FROM (
                    SELECT
                        N'Nhập kho' AS LoaiGiaoDich,
                        'IMPORT' AS LoaiCode,
                        RTRIM(LTRIM(pn.MaPhieuNhap)) AS MaPhieu,
                        pn.NgayNhap AS NgayGiaoDich,
                        ISNULL(ncc.TenNCC, N'Nhà cung cấp') AS DoiTac,
                        ISNULL(nd.HoTen, N'--') AS NhanVien,
                        ISNULL(pn.TongTien, 0) AS TongTien,
                        ISNULL(pn.TrangThaiThanhToan, N'') AS TrangThaiThanhToan
                    FROM PhieuNhap pn
                    LEFT JOIN NhaCungCap ncc ON RTRIM(LTRIM(pn.MaNCC)) = RTRIM(LTRIM(ncc.MaNCC))
                    LEFT JOIN NguoiDung nd ON RTRIM(LTRIM(pn.MaNhanVien)) = RTRIM(LTRIM(nd.MaNhanVien))
                    UNION ALL
                    SELECT
                        N'Xuất kho' AS LoaiGiaoDich,
                        'EXPORT' AS LoaiCode,
                        RTRIM(LTRIM(px.MaPhieuXuat)) AS MaPhieu,
                        px.NgayXuat AS NgayGiaoDich,
                        ISNULL(ddh.TenKhachHang, N'Khách lẻ / Xuất trực tiếp') AS DoiTac,
                        ISNULL(nd.HoTen, N'--') AS NhanVien,
                        ISNULL(px.TongTien, 0) AS TongTien,
                        ISNULL(px.TrangThaiThanhToan, N'') AS TrangThaiThanhToan
                    FROM PhieuXuat px
                    LEFT JOIN DonDatHang ddh ON RTRIM(LTRIM(px.MaDonHang)) = RTRIM(LTRIM(ddh.MaDonHang))
                    LEFT JOIN NguoiDung nd ON RTRIM(LTRIM(px.MaNhanVien)) = RTRIM(LTRIM(nd.MaNhanVien))
                ) AS RecentActivities
                ORDER BY NgayGiaoDich DESC, MaPhieu DESC");

            gvHoatDongGanDay.DataSource = dt;
            gvHoatDongGanDay.DataBind();
        }

        protected string FormatNgayGio(object val)
        {
            if (val == null || val == DBNull.Value) return "--";
            DateTime dt;
            if (DateTime.TryParse(Convert.ToString(val), out dt))
            {
                return dt.ToString("dd/MM/yyyy HH:mm");
            }
            return "--";
        }

        protected string FormatTien(object val)
        {
            if (val == null || val == DBNull.Value) return "0 VND";
            decimal amount;
            if (decimal.TryParse(Convert.ToString(val), out amount))
            {
                return amount.ToString("N0") + " VND";
            }
            return "0 VND";
        }

        private void ShowAlert(string message, string type)
        {
            string icon = type == "success" ? "fa-circle-check" : "fa-circle-exclamation";
            lblThongBao.Text =
                "<div class='alert alert-" + type + " alert-dismissible fade show d-flex align-items-start shadow-sm mb-4' role='alert'>" +
                "<i class='fa-solid " + icon + " me-2 mt-1'></i><div>" + Server.HtmlEncode(message) + "</div>" +
                "<button type='button' class='btn-close' data-bs-dismiss='alert' aria-label='Close'></button>" +
                "</div>";
        }
    }
}
