using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace N6_QLKHO
{
    public partial class TonKho : System.Web.UI.Page
    {
        private int _warningDaysCache;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!AuthHelper.RequireLogin(this))
            {
                return;
            }

            SyncFilterThresholdLabels(GetWarningDaysThreshold());

            if (!IsPostBack)
            {
                LoadKpi();
                BindGrid();
            }
        }

        private int GetWarningDaysThreshold()
        {
            if (_warningDaysCache <= 0)
            {
                SystemConfigData cfg = SystemConfigHelper.Load();
                int raw = cfg != null ? cfg.CanhBaoHanDung : 30;
                _warningDaysCache = raw > 0 ? raw : 30;
            }
            return _warningDaysCache;
        }

        private void SyncFilterThresholdLabels(int warnDays)
        {
            ListItem safeItem = ddlTrangThaiLo.Items.FindByValue("safe");
            if (safeItem != null)
            {
                ddlTrangThaiLo.Items.FindByValue("watch").Text = "Theo dõi (" + (warnDays + 1) + " - " + SystemConfigHelper.WatchDays(warnDays) + " ngày)";
                safeItem.Text = "Còn hạn an toàn (> " + SystemConfigHelper.WatchDays(warnDays) + " ngày)";
            }

            ListItem warningItem = ddlTrangThaiLo.Items.FindByValue("warning");
            if (warningItem != null)
            {
                warningItem.Text = "Sắp hết hạn (0 - " + warnDays + " ngày)";
            }
        }

        private void LoadKpi()
        {
            try
            {
                int warnDays = GetWarningDaysThreshold();
                litNguongHanDung.Text = warnDays.ToString("N0");

                const string query = @"
                    SELECT
                        COUNT(CASE WHEN t.SoLuongTon > 0 THEN 1 END) AS TongLoDangCo,
                        COUNT(DISTINCT CASE WHEN t.SoLuongTon > 0 THEN RTRIM(LTRIM(t.MaHangHoa)) END) AS SoMatHangDangTon,
                        ISNULL(SUM(CASE WHEN t.SoLuongTon > 0 AND t.HanSuDung >= CAST(GETDATE() AS date) THEN t.SoLuongTon ELSE 0 END), 0) AS TongTonKhaDung,
                        ISNULL(SUM(CASE WHEN t.SoLuongTon > 0 AND t.HanSuDung >= CAST(GETDATE() AS date) THEN CAST(t.SoLuongTon AS decimal(18, 2)) * ISNULL(h.DonGia, 0) ELSE 0 END), 0) AS TongGiaTriKhaDung,
                        COUNT(CASE WHEN t.SoLuongTon > 0 AND DATEDIFF(day, CAST(GETDATE() AS date), t.HanSuDung) BETWEEN 0 AND @WarnDays THEN 1 END) AS SoLoSapHetHan,
                        COUNT(CASE WHEN t.SoLuongTon > 0 AND t.HanSuDung < CAST(GETDATE() AS date) THEN 1 END) AS SoLoDaHetHan,
                        ISNULL(SUM(CASE WHEN t.SoLuongTon > 0 AND t.HanSuDung < CAST(GETDATE() AS date) THEN t.SoLuongTon ELSE 0 END), 0) AS SoLuongHetHan
                    FROM TonKho t
                    LEFT JOIN HangHoa h ON RTRIM(LTRIM(t.MaHangHoa)) = RTRIM(LTRIM(h.MaHangHoa))";

                DataTable dt = DatabaseHelper.ExecuteQuery(query, new SqlParameter[]
                {
                    new SqlParameter("@WarnDays", warnDays)
                });
                if (dt.Rows.Count > 0)
                {
                    DataRow r = dt.Rows[0];
                    litTongLoTon.Text = Convert.ToInt32(r["TongLoDangCo"]).ToString("N0");
                    litSoMatHang.Text = Convert.ToInt32(r["SoMatHangDangTon"]).ToString("N0");
                    litTongTonKhaDung.Text = Convert.ToInt64(r["TongTonKhaDung"]).ToString("N0");
                    litGiaTriKhaDung.Text = Convert.ToDecimal(r["TongGiaTriKhaDung"]).ToString("N0");
                    litLoSapHetHan.Text = Convert.ToInt32(r["SoLoSapHetHan"]).ToString("N0");
                    litLoDaHetHan.Text = Convert.ToInt32(r["SoLoDaHetHan"]).ToString("N0");
                    litSoLuongHetHan.Text = Convert.ToInt64(r["SoLuongHetHan"]).ToString("N0");
                }
            }
            catch (Exception ex)
            {
                HienThiThongBao("Không thể tải số liệu tổng quan tồn kho: " + DatabaseHelper.LayThongBaoLoi(ex), "danger");
            }
        }

        private DataTable QueryTonKho(string keyword, string trangThai)
        {
            int warnDays = GetWarningDaysThreshold();

            StringBuilder sql = new StringBuilder();
            sql.Append(@"
                SELECT
                    ROW_NUMBER() OVER (
                        ORDER BY CASE WHEN ISNULL(t.SoLuongTon, 0) > 0 THEN 0 ELSE 1 END ASC, t.HanSuDung ASC, RTRIM(LTRIM(t.MaHangHoa)) ASC
                    ) AS STT,
                    RTRIM(LTRIM(t.MaHangHoa)) AS MaHangHoa,
                    ISNULL(h.TenHangHoa, N'') AS TenHangHoa,
                    ISNULL(l.TenLoai, N'Chưa phân loại') AS TenLoai,
                    ISNULL(h.DonViTinh, N'') AS DonViTinh,
                    ISNULL(h.DonGia, 0) AS DonGia,
                    t.HanSuDung,
                    DATEDIFF(day, CAST(GETDATE() AS date), t.HanSuDung) AS SoNgayConLai,
                    ISNULL(t.SoLuongTon, 0) AS SoLuongTon,
                    CAST(ISNULL(t.SoLuongTon, 0) AS decimal(18, 2)) * ISNULL(h.DonGia, 0) AS GiaTriTon
                FROM TonKho t
                INNER JOIN HangHoa h ON RTRIM(LTRIM(t.MaHangHoa)) = RTRIM(LTRIM(h.MaHangHoa))
                LEFT JOIN LoaiHangHoa l ON RTRIM(LTRIM(h.MaLoai)) = RTRIM(LTRIM(l.MaLoai))
                WHERE 1 = 1");

            List<SqlParameter> parameters = new List<SqlParameter>();

            string cleanKeyword = (keyword ?? string.Empty).Trim();
            if (cleanKeyword.Length > 0)
            {
                sql.Append(" AND (RTRIM(LTRIM(t.MaHangHoa)) LIKE @Keyword OR h.TenHangHoa LIKE @Keyword OR ISNULL(l.TenLoai, N'') LIKE @Keyword)");
                parameters.Add(new SqlParameter("@Keyword", "%" + cleanKeyword + "%"));
            }

            string cleanStatus = (trangThai ?? string.Empty).Trim().ToLowerInvariant();
            switch (cleanStatus)
            {
                case "safe":
                    sql.Append(" AND t.SoLuongTon > 0 AND DATEDIFF(day, CAST(GETDATE() AS date), t.HanSuDung) > @WatchDays");
                    parameters.Add(new SqlParameter("@WatchDays", SystemConfigHelper.WatchDays(warnDays)));
                    break;
                case "watch":
                    sql.Append(" AND t.SoLuongTon > 0 AND DATEDIFF(day, CAST(GETDATE() AS date), t.HanSuDung) BETWEEN @MinDays AND @MaxDays");
                    parameters.Add(new SqlParameter("@MinDays", warnDays + 1));
                    parameters.Add(new SqlParameter("@MaxDays", SystemConfigHelper.WatchDays(warnDays)));
                    break;
                case "warning":
                    sql.Append(" AND t.SoLuongTon > 0 AND DATEDIFF(day, CAST(GETDATE() AS date), t.HanSuDung) BETWEEN 0 AND @WarnDays");
                    parameters.Add(new SqlParameter("@WarnDays", warnDays));
                    break;
                case "expired":
                    sql.Append(" AND t.SoLuongTon > 0 AND t.HanSuDung < CAST(GETDATE() AS date)");
                    break;
                case "outofstock":
                    sql.Append(" AND t.SoLuongTon <= 0");
                    break;
            }

            sql.Append(" ORDER BY CASE WHEN t.SoLuongTon > 0 THEN 0 ELSE 1 END ASC, t.HanSuDung ASC, RTRIM(LTRIM(t.MaHangHoa)) ASC");
            return DatabaseHelper.ExecuteQuery(sql.ToString(), parameters.ToArray());
        }

        private void BindGrid()
        {
            try
            {
                DataTable dt = QueryTonKho(txtFilterTonKho.Text, ddlTrangThaiLo.SelectedValue);
                litTongKetQua.Text = dt.Rows.Count.ToString("N0");

                if (dt.Rows.Count > 0 && gvTonKho.PageIndex * gvTonKho.PageSize >= dt.Rows.Count)
                {
                    gvTonKho.PageIndex = 0;
                }

                gvTonKho.DataSource = dt;
                gvTonKho.DataBind();
            }
            catch (Exception ex)
            {
                HienThiThongBao("Lỗi khi tải danh sách tồn kho: " + DatabaseHelper.LayThongBaoLoi(ex), "danger");
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            gvTonKho.PageIndex = 0;
            LoadKpi();
            BindGrid();
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            txtFilterTonKho.Text = string.Empty;
            if (ddlTrangThaiLo.Items.Count > 0)
            {
                ddlTrangThaiLo.SelectedIndex = 0;
            }
            gvTonKho.PageIndex = 0;
            LoadKpi();
            BindGrid();
        }

        protected void gvTonKho_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvTonKho.PageIndex = Math.Max(0, e.NewPageIndex);
            LoadKpi();
            BindGrid();
        }

        protected void btnXuatExcel_Click(object sender, EventArgs e)
        {
            if (!AuthHelper.RequireLogin(this))
            {
                return;
            }

            try
            {
                int warnDays = GetWarningDaysThreshold();
                string keyword = txtFilterTonKho.Text.Trim();
                string trangThai = ddlTrangThaiLo.SelectedValue;
                DataTable dt = QueryTonKho(keyword, trangThai);

                const int COLS = 10;
                StringBuilder sb = new StringBuilder();
                sb.Append(XuatFileHelper.BatDau());
                sb.Append("<table>");
                sb.Append("<tr>" + XuatFileHelper.O("title", "BÁO CÁO TỒN KHO THEO LÔ (FEFO)", COLS) + "</tr>");

                List<string> filterParts = new List<string>();
                if (!string.IsNullOrEmpty(keyword))
                {
                    filterParts.Add("Từ khóa: " + keyword);
                }
                if (!string.IsNullOrEmpty(trangThai))
                {
                    filterParts.Add("Trạng thái: " + GetFilterDisplayName(trangThai, warnDays));
                }

                string subTitle = "Ngày xuất báo cáo: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm");
                if (filterParts.Count > 0)
                {
                    subTitle += " | " + string.Join(" - ", filterParts);
                }

                sb.Append("<tr>" + XuatFileHelper.O("sub", XuatFileHelper.Mh(subTitle), COLS) + "</tr>");
                sb.Append(XuatFileHelper.DongTrong(COLS));

                sb.Append("<tr>");
                sb.Append(XuatFileHelper.O("th", "STT", 1, "width:45px"));
                sb.Append(XuatFileHelper.O("th", "Mã Hàng", 1, "width:90px"));
                sb.Append(XuatFileHelper.O("th", "Tên Hàng Hóa", 1, "width:220px"));
                sb.Append(XuatFileHelper.O("th", "Loại Hàng", 1, "width:140px"));
                sb.Append(XuatFileHelper.O("th", "ĐVT", 1, "width:65px"));
                sb.Append(XuatFileHelper.O("th", "Hạn Sử Dụng Lô", 1, "width:110px"));
                sb.Append(XuatFileHelper.O("th", "Số Ngày Còn Lại", 1, "width:120px"));
                sb.Append(XuatFileHelper.O("th", "Số Lượng Tồn", 1, "width:95px"));
                sb.Append(XuatFileHelper.O("th", "Giá Trị Tồn (VND)", 1, "width:135px"));
                sb.Append(XuatFileHelper.O("th", "Trạng Thái Lô", 1, "width:125px"));
                sb.Append("</tr>");

                int stt = 0;
                long tongSoLuong = 0;
                decimal tongGiaTri = 0m;

                foreach (DataRow r in dt.Rows)
                {
                    stt++;
                    int sl = Convert.ToInt32(r["SoLuongTon"]);
                    decimal giaTri = Convert.ToDecimal(r["GiaTriTon"]);
                    int soNgay = Convert.ToInt32(r["SoNgayConLai"]);
                    DateTime hsd = Convert.ToDateTime(r["HanSuDung"]);
                    tongSoLuong += sl;
                    tongGiaTri += giaTri;

                    sb.Append("<tr>");
                    sb.Append(XuatFileHelper.O("b c", stt.ToString()));
                    sb.Append(XuatFileHelper.O("b c txt", XuatFileHelper.Mh(Convert.ToString(r["MaHangHoa"]))));
                    sb.Append(XuatFileHelper.O("b", XuatFileHelper.Mh(Convert.ToString(r["TenHangHoa"]))));
                    sb.Append(XuatFileHelper.O("b", XuatFileHelper.Mh(Convert.ToString(r["TenLoai"]))));
                    sb.Append(XuatFileHelper.O("b c", XuatFileHelper.Mh(Convert.ToString(r["DonViTinh"]))));
                    sb.Append(XuatFileHelper.O("b c txt", hsd.ToString("dd/MM/yyyy")));
                    sb.Append(XuatFileHelper.O("b c", XuatFileHelper.Mh(FormatSoNgayText(soNgay))));
                    sb.Append(XuatFileHelper.O("b r num", XuatFileHelper.So(true, sl)));
                    sb.Append(XuatFileHelper.O("b r num", XuatFileHelper.So(true, giaTri)));
                    sb.Append(XuatFileHelper.O("b c", XuatFileHelper.Mh(GetTrangThaiText(sl, soNgay, warnDays))));
                    sb.Append("</tr>");
                }

                if (dt.Rows.Count == 0)
                {
                    sb.Append("<tr>" + XuatFileHelper.O("b c", "<i>(Không có dữ liệu lô tồn kho phù hợp)</i>", COLS) + "</tr>");
                }
                else
                {
                    sb.Append("<tr>");
                    sb.Append(XuatFileHelper.O("tot r", "TỔNG CỘNG (" + dt.Rows.Count.ToString("N0") + " lô)", 7));
                    sb.Append(XuatFileHelper.O("tot r num", XuatFileHelper.So(true, tongSoLuong)));
                    sb.Append(XuatFileHelper.O("tot r num", XuatFileHelper.So(true, tongGiaTri)));
                    sb.Append(XuatFileHelper.O("tot", "&nbsp;"));
                    sb.Append("</tr>");
                }

                sb.Append("</table>");
                sb.Append(XuatFileHelper.KetThuc);

                string tenFile = "BaoCaoTonKho_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".xls";
                XuatFileHelper.GuiFile(Response, sb.ToString(), "application/vnd.ms-excel", tenFile);
            }
            catch (Exception ex)
            {
                HienThiThongBao("Lỗi khi xuất Excel tồn kho: " + DatabaseHelper.LayThongBaoLoi(ex), "danger");
            }
        }

        protected string FormatSoNgayConLai(object soNgayObj, object soLuongObj)
        {
            if (soNgayObj == null || soNgayObj == DBNull.Value)
            {
                return "<span class='text-muted'>-</span>";
            }

            int soNgay = Convert.ToInt32(soNgayObj);
            int soLuong = (soLuongObj == null || soLuongObj == DBNull.Value) ? 0 : Convert.ToInt32(soLuongObj);
            string text = Server.HtmlEncode(FormatSoNgayText(soNgay));

            if (soLuong <= 0)
            {
                return "<span class='text-muted small'>" + text + "</span>";
            }

            if (soNgay < 0)
            {
                return "<span class='text-danger fw-semibold'>" + text + "</span>";
            }
            if (soNgay == 0)
            {
                return "<span class='text-warning fw-bold'>" + text + "</span>";
            }
            if (soNgay <= GetWarningDaysThreshold())
            {
                return "<span class='text-warning fw-semibold'>" + text + "</span>";
            }
            return "<span class='text-success fw-medium'>" + text + "</span>";
        }

        protected string RenderTrangThaiBadge(object soLuongObj, object soNgayObj)
        {
            int soLuong = (soLuongObj == null || soLuongObj == DBNull.Value) ? 0 : Convert.ToInt32(soLuongObj);
            int soNgay = (soNgayObj == null || soNgayObj == DBNull.Value) ? 0 : Convert.ToInt32(soNgayObj);

            if (soLuong <= 0)
            {
                return "<span class='badge badge-soft-secondary'><i class='fa-solid fa-box-open me-1'></i>Hết tồn kho</span>";
            }
            if (soNgay < 0)
            {
                return "<span class='badge badge-soft-danger'><i class='fa-solid fa-circle-xmark me-1'></i>Đã hết hạn</span>";
            }
            if (soNgay <= GetWarningDaysThreshold())
            {
                return "<span class='badge badge-soft-warning'><i class='fa-solid fa-clock me-1'></i>Sắp hết hạn</span>";
            }
            if (soNgay <= SystemConfigHelper.WatchDays(GetWarningDaysThreshold()))
                return "<span class='badge badge-soft-info'>Cần theo dõi</span>";
            return "<span class='badge badge-soft-success'><i class='fa-solid fa-circle-check me-1'></i>Còn hạn an toàn</span>";
        }

        protected string RenderThaoTacNhanh(object maHangObj, object soLuongObj, object soNgayObj)
        {
            string maHang = Convert.ToString(maHangObj ?? string.Empty).Trim();
            int soLuong = (soLuongObj == null || soLuongObj == DBNull.Value) ? 0 : Convert.ToInt32(soLuongObj);
            int soNgay = (soNgayObj == null || soNgayObj == DBNull.Value) ? 0 : Convert.ToInt32(soNgayObj);

            string urlNhap = HttpUtility.HtmlAttributeEncode("PhieuNhap.aspx?ma=" + HttpUtility.UrlEncode(maHang));
            string btnNhap = "<a href='" + urlNhap + "' class='btn-action-icon success' title='Nhập thêm lô hàng này'>" +
                             "<i class='fa-solid fa-file-arrow-down'></i></a>";

            string btnXuat;
            if (soLuong > 0 && soNgay >= 0)
            {
                string urlXuat = HttpUtility.HtmlAttributeEncode("PhieuXuat.aspx?ma=" + HttpUtility.UrlEncode(maHang));
                btnXuat = "<a href='" + urlXuat + "' class='btn-action-icon info' title='Lập phiếu xuất kho (FEFO)'>" +
                          "<i class='fa-solid fa-file-arrow-up'></i></a>";
            }
            else
            {
                btnXuat = "<span class='btn-action-icon border text-muted opacity-50' title='Lô đã hết hạn hoặc hết tồn — không thể xuất kho'>" +
                          "<i class='fa-solid fa-ban'></i></span>";
            }

            return btnNhap + btnXuat;
        }

        private static string FormatSoNgayText(int soNgay)
        {
            if (soNgay < 0)
            {
                return "Quá hạn " + Math.Abs(soNgay).ToString("N0") + " ngày";
            }
            if (soNgay == 0)
            {
                return "Hết hạn hôm nay";
            }
            return "Còn " + soNgay.ToString("N0") + " ngày";
        }

        private static string GetTrangThaiText(int soLuong, int soNgay, int warnDays)
        {
            if (soLuong <= 0) return "Hết tồn kho";
            if (soNgay < 0) return "Đã hết hạn";
            if (soNgay <= warnDays) return "Sắp hết hạn";
            if (soNgay <= SystemConfigHelper.WatchDays(warnDays)) return "Cần theo dõi";
            return "Còn hạn an toàn";
        }

        private static string GetFilterDisplayName(string value, int warnDays)
        {
            switch ((value ?? string.Empty).Trim().ToLowerInvariant())
            {
                case "watch": return "Theo dõi (" + (warnDays + 1) + " - " + SystemConfigHelper.WatchDays(warnDays) + " ngày)";
                case "safe": return "Còn hạn an toàn (> " + SystemConfigHelper.WatchDays(warnDays) + " ngày)";
                case "warning": return "Sắp hết hạn (0 - " + warnDays + " ngày)";
                case "expired": return "Đã hết hạn sử dụng";
                case "outofstock": return "Hết tồn kho (Số lượng = 0)";
                default: return "Tất cả";
            }
        }

        private void HienThiThongBao(string message, string type)
        {
            string icon = "fa-circle-exclamation";
            if (type == "success")
            {
                icon = "fa-circle-check";
            }
            else if (type == "warning")
            {
                icon = "fa-triangle-exclamation";
            }

            lblThongBao.Text = "<div class='alert alert-" + HttpUtility.HtmlAttributeEncode(type) + " alert-dismissible fade show d-flex align-items-start shadow-sm' role='alert'>" +
                               "<i class='fa-solid " + icon + " me-2 mt-1'></i><div>" + Server.HtmlEncode(message) + "</div>" +
                               "<button type='button' class='btn-close' data-bs-dismiss='alert' aria-label='Close'></button>" +
                               "</div>";
        }
    }
}
