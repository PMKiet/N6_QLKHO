using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace N6_QLKHO
{
    public partial class CanhBao : System.Web.UI.Page
    {
        private int _warnDays = 30;
        private int _watchDays = 60;
        private int _nguongTonToiThieu = 10;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!AuthHelper.RequireLogin(this))
            {
                return;
            }

            LoadThresholds();

            if (!IsPostBack)
            {
                try
                {
                    LoadNhomHang();
                    ApDungThamSoTuQueryString();
                    LoadThongKeKPI();
                    BindGrid();
                    BindGridTonThap();
                }
                catch (Exception ex)
                {
                    HienThiLoi(ex);
                }
            }
            else if (ddlNhomHang.Items.Count == 0)
            {
                try
                {
                    LoadNhomHang();
                }
                catch (Exception ex)
                {
                    HienThiLoi(ex);
                }
            }
        }

        private void LoadThresholds()
        {
            SystemConfigData cfg = SystemConfigHelper.Load();
            _warnDays = (cfg != null && cfg.CanhBaoHanDung > 0) ? cfg.CanhBaoHanDung : 30;
            _watchDays = SystemConfigHelper.WatchDays(_warnDays);
            _nguongTonToiThieu = (cfg != null && cfg.NguongTonToiThieu > 0) ? Math.Max(1, cfg.NguongTonToiThieu) : 10;

            litLabelSapHetHan.Text = "Sắp Hết Hạn (&le; " + _warnDays + " Ngày)";
            SetListItemText(ddlMucDoCanhBao, "alerts", "Cần cảnh báo (≤ " + _watchDays + " ngày)");
            SetListItemText(ddlMucDoCanhBao, "expiring30", "Sắp hết hạn (≤ " + _warnDays + " ngày)");
            SetListItemText(ddlMucDoCanhBao, "expiring60", "Cần theo dõi (" + (_warnDays + 1) + " - " + _watchDays + " ngày)");
            SetListItemText(ddlMucDoCanhBao, "safe", "Còn hạn an toàn (> " + _watchDays + " ngày)");

            litThongTinNguongHanDung.Text = "Ngưỡng khẩn cấp: <strong>&le; " + _warnDays + " ngày</strong> &middot; Theo dõi: <strong>" + (_warnDays + 1) + " - " + _watchDays + " ngày</strong>";
            litThongTinNguongTonThap.Text = "Lọc các mặt hàng có tồn khả dụng (chưa hết hạn) nhỏ hơn <strong>" + _nguongTonToiThieu.ToString("N0") + "</strong> sản phẩm";
        }

        private static void SetListItemText(DropDownList ddl, string value, string text)
        {
            if (ddl == null) return;
            ListItem item = ddl.Items.FindByValue(value);
            if (item != null)
            {
                item.Text = text;
            }
        }

        private void ApDungThamSoTuQueryString()
        {
            string level = (Request.QueryString["level"] ?? Request.QueryString["mucdo"] ?? "").Trim();
            if (!string.IsNullOrEmpty(level))
            {
                ListItem match = ddlMucDoCanhBao.Items.FindByValue(level);
                if (match != null)
                {
                    ddlMucDoCanhBao.ClearSelection();
                    match.Selected = true;
                }
            }

            string tab = (Request.QueryString["tab"] ?? "").Trim();
            if (string.Equals(tab, "tonthap", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(tab, "lowstock", StringComparison.OrdinalIgnoreCase))
            {
                hfTab.Value = "tonthap";
            }
        }

        private void LoadNhomHang()
        {
            string selected = ddlNhomHang.SelectedValue;
            DataTable dt = DatabaseHelper.ExecuteQuery(
                "SELECT RTRIM(LTRIM(MaLoai)) AS MaLoai, TenLoai FROM LoaiHangHoa ORDER BY MaLoai");

            ddlNhomHang.DataSource = dt;
            ddlNhomHang.DataTextField = "TenLoai";
            ddlNhomHang.DataValueField = "MaLoai";
            ddlNhomHang.DataBind();
            ddlNhomHang.Items.Insert(0, new ListItem("-- Tất cả nhóm hàng --", ""));

            if (!string.IsNullOrEmpty(selected))
            {
                ListItem item = ddlNhomHang.Items.FindByValue(selected);
                if (item != null)
                {
                    ddlNhomHang.ClearSelection();
                    item.Selected = true;
                }
            }
        }

        private void LoadThongKeKPI()
        {
            const string sql = @"
                SELECT
                    COUNT(1) AS TongLo,
                    ISNULL(SUM(CASE WHEN t.HanSuDung < CAST(GETDATE() AS date) THEN 1 ELSE 0 END), 0) AS LoHetHan,
                    ISNULL(SUM(CASE WHEN t.HanSuDung < CAST(GETDATE() AS date) THEN t.SoLuongTon ELSE 0 END), 0) AS SLHetHan,
                    ISNULL(SUM(CASE WHEN DATEDIFF(day, CAST(GETDATE() AS date), t.HanSuDung) BETWEEN 0 AND @WarnDays THEN 1 ELSE 0 END), 0) AS LoSapHetHan,
                    ISNULL(SUM(CASE WHEN DATEDIFF(day, CAST(GETDATE() AS date), t.HanSuDung) BETWEEN 0 AND @WarnDays THEN t.SoLuongTon ELSE 0 END), 0) AS SLSapHetHan,
                    ISNULL(SUM(CASE WHEN DATEDIFF(day, CAST(GETDATE() AS date), t.HanSuDung) BETWEEN (@WarnDays + 1) AND @WatchDays THEN 1 ELSE 0 END), 0) AS LoTheoDoi,
                    ISNULL(SUM(CASE WHEN DATEDIFF(day, CAST(GETDATE() AS date), t.HanSuDung) > @WatchDays THEN 1 ELSE 0 END), 0) AS LoAnToan
                FROM TonKho t
                INNER JOIN HangHoa h ON RTRIM(LTRIM(t.MaHangHoa)) = RTRIM(LTRIM(h.MaHangHoa))
                WHERE t.SoLuongTon > 0";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@WarnDays", SqlDbType.Int) { Value = _warnDays },
                new SqlParameter("@WatchDays", SqlDbType.Int) { Value = _watchDays }
            };

            DataTable dt = DatabaseHelper.ExecuteQuery(sql, parameters);
            int tongLo = 0;
            int loHetHan = 0;
            int slHetHan = 0;
            int loSapHetHan = 0;
            int slSapHetHan = 0;
            int loTheoDoi = 0;
            int loAnToan = 0;

            if (dt.Rows.Count > 0)
            {
                DataRow r = dt.Rows[0];
                tongLo = Convert.ToInt32(r["TongLo"]);
                loHetHan = Convert.ToInt32(r["LoHetHan"]);
                slHetHan = Convert.ToInt32(r["SLHetHan"]);
                loSapHetHan = Convert.ToInt32(r["LoSapHetHan"]);
                slSapHetHan = Convert.ToInt32(r["SLSapHetHan"]);
                loTheoDoi = Convert.ToInt32(r["LoTheoDoi"]);
                loAnToan = Convert.ToInt32(r["LoAnToan"]);
            }

            litSoLoHetHan.Text = loHetHan.ToString("N0");
            litSubHetHan.Text = loHetHan > 0
                ? HttpUtility.HtmlEncode(slHetHan.ToString("N0") + " sản phẩm cần khoanh vùng & xử lý")
                : "Cần khoanh vùng &amp; xử lý hủy";

            litSoLoSapHetHan.Text = loSapHetHan.ToString("N0");
            litSubSapHetHan.Text = loSapHetHan > 0
                ? HttpUtility.HtmlEncode(slSapHetHan.ToString("N0") + " sản phẩm ưu tiên xuất trước")
                : "Cần ưu tiên xuất kho trước";

            if (tongLo == 0)
            {
                litTyLeAnToan.Text = "—";
                litSubAnToan.Text = "Chưa có lô hàng tồn kho";
            }
            else
            {
                double tyLe = Math.Round((double)loAnToan * 100.0 / tongLo, 1);
                litTyLeAnToan.Text = tyLe.ToString("0.#", CultureInfo.GetCultureInfo("vi-VN")) + "%";
                litSubAnToan.Text = HttpUtility.HtmlEncode(loAnToan.ToString("N0") + "/" + tongLo.ToString("N0") + " lô còn hạn > " + _watchDays + " ngày");
            }

            const string sqlLowStock = @"
                SELECT
                    COUNT(1) AS SoMatHangTonThap,
                    ISNULL(SUM(CASE WHEN TonKhaDung <= 0 THEN 1 ELSE 0 END), 0) AS SoMatHangHetHang
                FROM (
                    SELECT
                        h.MaHangHoa,
                        ISNULL(SUM(CASE WHEN t.HanSuDung >= CAST(GETDATE() AS date) THEN t.SoLuongTon ELSE 0 END), 0) AS TonKhaDung
                    FROM HangHoa h
                    LEFT JOIN TonKho t ON RTRIM(LTRIM(h.MaHangHoa)) = RTRIM(LTRIM(t.MaHangHoa))
                    GROUP BY h.MaHangHoa
                    HAVING ISNULL(SUM(CASE WHEN t.HanSuDung >= CAST(GETDATE() AS date) THEN t.SoLuongTon ELSE 0 END), 0) < @Nguong
                ) AS LowStockSummary";

            DataTable dtLow = DatabaseHelper.ExecuteQuery(sqlLowStock, new SqlParameter[]
            {
                new SqlParameter("@Nguong", SqlDbType.Int) { Value = _nguongTonToiThieu }
            });

            int soMatHangTonThap = 0;
            int soMatHangHetHang = 0;
            if (dtLow.Rows.Count > 0)
            {
                soMatHangTonThap = Convert.ToInt32(dtLow.Rows[0]["SoMatHangTonThap"]);
                soMatHangHetHang = Convert.ToInt32(dtLow.Rows[0]["SoMatHangHetHang"]);
            }

            CapNhatHeaderBadges(loHetHan, loSapHetHan, loTheoDoi, soMatHangTonThap, soMatHangHetHang);
        }

        private void CapNhatHeaderBadges(int loHetHan, int loSapHetHan, int loTheoDoi, int soMatHangTonThap, int soMatHangHetHang)
        {
            if (loHetHan > 0 && loSapHetHan > 0)
            {
                badgeTrangThaiTong.Attributes["class"] = "badge badge-soft-danger px-3 py-2 rounded-pill";
                litBadgeTrangThaiTong.Text = "<i class=\"fa-solid fa-circle-exclamation me-1\"></i>" +
                    loHetHan.ToString("N0") + " lô hết hạn &middot; " +
                    loSapHetHan.ToString("N0") + " lô sắp hết hạn";
            }
            else if (loHetHan > 0)
            {
                badgeTrangThaiTong.Attributes["class"] = "badge badge-soft-danger px-3 py-2 rounded-pill";
                litBadgeTrangThaiTong.Text = "<i class=\"fa-solid fa-circle-xmark me-1\"></i>" +
                    loHetHan.ToString("N0") + " lô đã hết hạn";
            }
            else if (loSapHetHan > 0)
            {
                badgeTrangThaiTong.Attributes["class"] = "badge badge-soft-warning px-3 py-2 rounded-pill";
                litBadgeTrangThaiTong.Text = "<i class=\"fa-solid fa-triangle-exclamation me-1\"></i>" +
                    loSapHetHan.ToString("N0") + " lô sắp hết hạn (&le; " + _warnDays + " ngày)";
            }
            else if (loTheoDoi > 0)
            {
                badgeTrangThaiTong.Attributes["class"] = "badge badge-soft-info px-3 py-2 rounded-pill";
                litBadgeTrangThaiTong.Text = "<i class=\"fa-solid fa-eye me-1\"></i>" +
                    loTheoDoi.ToString("N0") + " lô cần theo dõi (" + (_warnDays + 1) + " - " + _watchDays + " ngày)";
            }
            else
            {
                badgeTrangThaiTong.Attributes["class"] = "badge badge-soft-success px-3 py-2 rounded-pill";
                litBadgeTrangThaiTong.Text = "<i class=\"fa-solid fa-circle-check me-1\"></i>Không phát sinh lô quá hạn";
            }

            if (soMatHangHetHang > 0)
            {
                badgeTonThapTong.Attributes["class"] = "badge badge-soft-danger px-3 py-2 rounded-pill";
                litBadgeTonThapTong.Text = "<i class=\"fa-solid fa-boxes-stacked me-1\"></i>" +
                    soMatHangTonThap.ToString("N0") + " mặt hàng dưới ngưỡng (" + soMatHangHetHang.ToString("N0") + " hết hàng)";
            }
            else if (soMatHangTonThap > 0)
            {
                badgeTonThapTong.Attributes["class"] = "badge badge-soft-warning px-3 py-2 rounded-pill";
                litBadgeTonThapTong.Text = "<i class=\"fa-solid fa-boxes-stacked me-1\"></i>" +
                    soMatHangTonThap.ToString("N0") + " mặt hàng dưới ngưỡng (&lt; " + _nguongTonToiThieu.ToString("N0") + ")";
            }
            else
            {
                badgeTonThapTong.Attributes["class"] = "badge badge-soft-success px-3 py-2 rounded-pill";
                litBadgeTonThapTong.Text = "<i class=\"fa-solid fa-check-double me-1\"></i>Tồn kho đạt ngưỡng (&ge; " + _nguongTonToiThieu.ToString("N0") + ")";
            }

            int urgentExpiryCount = loHetHan + loSapHetHan;
            if (urgentExpiryCount > 0)
            {
                string cls = loHetHan > 0 ? "badge-soft-danger" : "badge-soft-warning";
                litTabHanDungBadge.Text = "<span class=\"badge " + cls + " ms-2\">" + urgentExpiryCount.ToString("N0") + "</span>";
            }
            else if (loTheoDoi > 0)
            {
                litTabHanDungBadge.Text = "<span class=\"badge badge-soft-info ms-2\">" + loTheoDoi.ToString("N0") + "</span>";
            }
            else
            {
                litTabHanDungBadge.Text = "<span class=\"badge badge-soft-success ms-2\">0</span>";
            }

            if (soMatHangTonThap > 0)
            {
                string cls = soMatHangHetHang > 0 ? "badge-soft-danger" : "badge-soft-warning";
                litTabTonThapBadge.Text = "<span class=\"badge " + cls + " ms-2\">" + soMatHangTonThap.ToString("N0") + "</span>";
            }
            else
            {
                litTabTonThapBadge.Text = "<span class=\"badge badge-soft-success ms-2\">0</span>";
            }
        }

        private DataTable QueryCanhBaoHanDung()
        {
            string keyword = txtTimLo.Text.Trim();
            string mucDo = (ddlMucDoCanhBao.SelectedValue ?? "").Trim();
            string maLoai = (ddlNhomHang.SelectedValue ?? "").Trim();

            var sql = new StringBuilder();
            sql.Append(@"
                SELECT
                    RTRIM(LTRIM(t.MaHangHoa)) AS MaHangHoa,
                    h.TenHangHoa,
                    h.DonViTinh,
                    ISNULL(l.TenLoai, N'Chưa phân loại') AS TenLoai,
                    RTRIM(LTRIM(h.MaLoai)) AS MaLoai,
                    t.SoLuongTon,
                    t.HanSuDung,
                    DATEDIFF(day, CAST(GETDATE() AS date), t.HanSuDung) AS SoNgayConLai,
                    RTRIM(LTRIM(imp.MaPhieuNhap)) AS MaPhieuNhap,
                    imp.NgayNhap
                FROM TonKho t
                INNER JOIN HangHoa h ON RTRIM(LTRIM(t.MaHangHoa)) = RTRIM(LTRIM(h.MaHangHoa))
                LEFT JOIN LoaiHangHoa l ON RTRIM(LTRIM(h.MaLoai)) = RTRIM(LTRIM(l.MaLoai))
                OUTER APPLY (
                    SELECT TOP 1 pn.MaPhieuNhap, pn.NgayNhap
                    FROM ChiTietPhieuNhap ctpn
                    INNER JOIN PhieuNhap pn ON ctpn.MaPhieuNhap = pn.MaPhieuNhap
                    WHERE RTRIM(LTRIM(ctpn.MaHangHoa)) = RTRIM(LTRIM(t.MaHangHoa))
                      AND ctpn.HanSuDungLo = t.HanSuDung
                    ORDER BY pn.NgayNhap DESC, pn.MaPhieuNhap DESC
                ) AS imp
                WHERE t.SoLuongTon > 0");

            var parameters = new List<SqlParameter>();

            if (!string.IsNullOrEmpty(keyword))
            {
                sql.Append(@"
                    AND (
                        RTRIM(LTRIM(t.MaHangHoa)) LIKE @Keyword
                        OR h.TenHangHoa LIKE @Keyword
                        OR ISNULL(RTRIM(LTRIM(imp.MaPhieuNhap)), '') LIKE @Keyword
                    )");
                parameters.Add(new SqlParameter("@Keyword", SqlDbType.NVarChar, 200)
                {
                    Value = "%" + keyword + "%"
                });
            }

            if (!string.IsNullOrEmpty(maLoai))
            {
                sql.Append(" AND RTRIM(LTRIM(h.MaLoai)) = @MaLoai");
                parameters.Add(new SqlParameter("@MaLoai", SqlDbType.VarChar, 10)
                {
                    Value = maLoai
                });
            }

            switch (mucDo)
            {
                case "alerts":
                    sql.Append(" AND DATEDIFF(day, CAST(GETDATE() AS date), t.HanSuDung) <= @WatchDays");
                    parameters.Add(new SqlParameter("@WatchDays", SqlDbType.Int) { Value = _watchDays });
                    break;
                case "expired":
                    sql.Append(" AND t.HanSuDung < CAST(GETDATE() AS date)");
                    break;
                case "expiring30":
                    sql.Append(" AND DATEDIFF(day, CAST(GETDATE() AS date), t.HanSuDung) BETWEEN 0 AND @WarnDays");
                    parameters.Add(new SqlParameter("@WarnDays", SqlDbType.Int) { Value = _warnDays });
                    break;
                case "expiring60":
                    sql.Append(" AND DATEDIFF(day, CAST(GETDATE() AS date), t.HanSuDung) BETWEEN (@WarnDays + 1) AND @WatchDays");
                    parameters.Add(new SqlParameter("@WarnDays", SqlDbType.Int) { Value = _warnDays });
                    parameters.Add(new SqlParameter("@WatchDays", SqlDbType.Int) { Value = _watchDays });
                    break;
                case "safe":
                    sql.Append(" AND DATEDIFF(day, CAST(GETDATE() AS date), t.HanSuDung) > @WatchDays");
                    parameters.Add(new SqlParameter("@WatchDays", SqlDbType.Int) { Value = _watchDays });
                    break;
            }

            sql.Append(" ORDER BY t.HanSuDung ASC, RTRIM(LTRIM(t.MaHangHoa)) ASC");

            return DatabaseHelper.ExecuteQuery(sql.ToString(), parameters.ToArray());
        }

        private void BindGrid()
        {
            DataTable dt = QueryCanhBaoHanDung();

            if (dt.Rows.Count > 0)
            {
                int pageCount = (int)Math.Ceiling((double)dt.Rows.Count / gvCanhBao.PageSize);
                if (gvCanhBao.PageIndex >= pageCount)
                {
                    gvCanhBao.PageIndex = Math.Max(0, pageCount - 1);
                }

                divFooterSummary.Visible = true;
                litFooterSummary.Text = "Tìm thấy <strong>" + dt.Rows.Count.ToString("N0") + "</strong> lô hàng đang còn tồn";
            }
            else
            {
                gvCanhBao.PageIndex = 0;
                divFooterSummary.Visible = false;
                litFooterSummary.Text = string.Empty;
            }

            gvCanhBao.DataSource = dt;
            gvCanhBao.DataBind();
        }

        private DataTable QueryTonThap()
        {
            string keyword = txtTimLo.Text.Trim();
            string maLoai = (ddlNhomHang.SelectedValue ?? "").Trim();

            var sql = new StringBuilder();
            sql.Append(@"
                SELECT
                    RTRIM(LTRIM(h.MaHangHoa)) AS MaHangHoa,
                    h.TenHangHoa,
                    ISNULL(l.TenLoai, N'Chưa phân loại') AS TenLoai,
                    h.DonViTinh,
                    h.DonGia,
                    ISNULL(SUM(CASE WHEN t.HanSuDung >= CAST(GETDATE() AS date) THEN t.SoLuongTon ELSE 0 END), 0) AS TonKhaDung,
                    ISNULL(SUM(t.SoLuongTon), 0) AS TongTonVatLy
                FROM HangHoa h
                LEFT JOIN LoaiHangHoa l ON RTRIM(LTRIM(h.MaLoai)) = RTRIM(LTRIM(l.MaLoai))
                LEFT JOIN TonKho t ON RTRIM(LTRIM(h.MaHangHoa)) = RTRIM(LTRIM(t.MaHangHoa))
                WHERE 1 = 1");

            var parameters = new List<SqlParameter>
            {
                new SqlParameter("@Nguong", SqlDbType.Int) { Value = _nguongTonToiThieu }
            };

            if (!string.IsNullOrEmpty(keyword))
            {
                sql.Append(" AND (RTRIM(LTRIM(h.MaHangHoa)) LIKE @Keyword OR h.TenHangHoa LIKE @Keyword)");
                parameters.Add(new SqlParameter("@Keyword", SqlDbType.NVarChar, 200)
                {
                    Value = "%" + keyword + "%"
                });
            }

            if (!string.IsNullOrEmpty(maLoai))
            {
                sql.Append(" AND RTRIM(LTRIM(h.MaLoai)) = @MaLoai");
                parameters.Add(new SqlParameter("@MaLoai", SqlDbType.VarChar, 10)
                {
                    Value = maLoai
                });
            }

            sql.Append(@"
                GROUP BY RTRIM(LTRIM(h.MaHangHoa)), h.TenHangHoa, l.TenLoai, h.DonViTinh, h.DonGia
                HAVING ISNULL(SUM(CASE WHEN t.HanSuDung >= CAST(GETDATE() AS date) THEN t.SoLuongTon ELSE 0 END), 0) < @Nguong
                ORDER BY TonKhaDung ASC, MaHangHoa ASC");

            return DatabaseHelper.ExecuteQuery(sql.ToString(), parameters.ToArray());
        }

        private void BindGridTonThap()
        {
            DataTable dt = QueryTonThap();

            if (dt.Rows.Count > 0)
            {
                int pageCount = (int)Math.Ceiling((double)dt.Rows.Count / gvTonThap.PageSize);
                if (gvTonThap.PageIndex >= pageCount)
                {
                    gvTonThap.PageIndex = Math.Max(0, pageCount - 1);
                }

                divFooterTonThap.Visible = true;
                litFooterTonThap.Text = "Tìm thấy <strong>" + dt.Rows.Count.ToString("N0") + "</strong> mặt hàng có tồn khả dụng dưới ngưỡng " + _nguongTonToiThieu.ToString("N0");
            }
            else
            {
                gvTonThap.PageIndex = 0;
                divFooterTonThap.Visible = false;
                litFooterTonThap.Text = string.Empty;
            }

            gvTonThap.DataSource = dt;
            gvTonThap.DataBind();
        }

        protected void btnTimKiem_Click(object sender, EventArgs e)
        {
            if (!AuthHelper.RequireLogin(this)) return;

            gvCanhBao.PageIndex = 0;
            gvTonThap.PageIndex = 0;
            try
            {
                LoadThongKeKPI();
                BindGrid();
                BindGridTonThap();
            }
            catch (Exception ex)
            {
                HienThiLoi(ex);
            }
        }

        protected void btnLamMoi_Click(object sender, EventArgs e)
        {
            if (!AuthHelper.RequireLogin(this)) return;

            txtTimLo.Text = string.Empty;
            ddlMucDoCanhBao.SelectedIndex = 0;
            if (ddlNhomHang.Items.Count > 0)
            {
                ddlNhomHang.SelectedIndex = 0;
            }

            gvCanhBao.PageIndex = 0;
            gvTonThap.PageIndex = 0;
            try
            {
                LoadNhomHang();
                LoadThongKeKPI();
                BindGrid();
                BindGridTonThap();
            }
            catch (Exception ex)
            {
                HienThiLoi(ex);
            }
        }

        protected void ddlFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!AuthHelper.RequireLogin(this)) return;

            gvCanhBao.PageIndex = 0;
            gvTonThap.PageIndex = 0;
            try
            {
                LoadThongKeKPI();
                BindGrid();
                BindGridTonThap();
            }
            catch (Exception ex)
            {
                HienThiLoi(ex);
            }
        }

        protected void gvCanhBao_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            if (!AuthHelper.RequireLogin(this)) return;

            hfTab.Value = "handung";
            gvCanhBao.PageIndex = Math.Max(0, e.NewPageIndex);
            try
            {
                LoadThongKeKPI();
                BindGrid();
                BindGridTonThap();
            }
            catch (Exception ex)
            {
                HienThiLoi(ex);
            }
        }

        protected void gvTonThap_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            if (!AuthHelper.RequireLogin(this)) return;

            hfTab.Value = "tonthap";
            gvTonThap.PageIndex = Math.Max(0, e.NewPageIndex);
            try
            {
                LoadThongKeKPI();
                BindGrid();
                BindGridTonThap();
            }
            catch (Exception ex)
            {
                HienThiLoi(ex);
            }
        }

        protected void btnXuatExcelHanDung_Click(object sender, EventArgs e)
        {
            if (!AuthHelper.RequireLogin(this)) return;

            hfTab.Value = "handung";
            try
            {
                SystemConfigData cfg = SystemConfigHelper.Load();
                DataTable dt = QueryCanhBaoHanDung();

                const int COLS = 11;
                StringBuilder sb = new StringBuilder();
                sb.Append(XuatFileHelper.BatDau());
                sb.Append("<table>");
                sb.Append("<tr>" + XuatFileHelper.O("lbl", XuatFileHelper.Mh(cfg.TenDonVi) + " - " + XuatFileHelper.Mh(cfg.BoPhan), COLS) + "</tr>");
                sb.Append("<tr>" + XuatFileHelper.O("title", "BÁO CÁO CẢNH BÁO HẠN SỬ DỤNG LÔ HÀNG (FEFO)", COLS) + "</tr>");

                List<string> filterParts = new List<string>
                {
                    "Ngày xuất: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm"),
                    "Ngưỡng khẩn cấp <= " + _warnDays + " ngày",
                    "Theo dõi " + (_warnDays + 1) + "-" + _watchDays + " ngày"
                };

                string keyword = txtTimLo.Text.Trim();
                if (!string.IsNullOrEmpty(keyword))
                {
                    filterParts.Add("Từ khóa: " + keyword);
                }
                if (ddlMucDoCanhBao.SelectedItem != null && !string.IsNullOrEmpty(ddlMucDoCanhBao.SelectedValue))
                {
                    filterParts.Add("Mức cảnh báo: " + ddlMucDoCanhBao.SelectedItem.Text);
                }
                if (ddlNhomHang.SelectedItem != null && !string.IsNullOrEmpty(ddlNhomHang.SelectedValue))
                {
                    filterParts.Add("Nhóm hàng: " + ddlNhomHang.SelectedItem.Text);
                }

                sb.Append("<tr>" + XuatFileHelper.O("sub", XuatFileHelper.Mh(string.Join(" | ", filterParts)), COLS) + "</tr>");
                sb.Append(XuatFileHelper.DongTrong(COLS));

                sb.Append("<tr>");
                sb.Append(XuatFileHelper.O("th", "STT", 1, "width:45px"));
                sb.Append(XuatFileHelper.O("th", "Mã Phiếu Nhập", 1, "width:105px"));
                sb.Append(XuatFileHelper.O("th", "Mã Hàng", 1, "width:90px"));
                sb.Append(XuatFileHelper.O("th", "Tên Hàng Hóa", 1, "width:220px"));
                sb.Append(XuatFileHelper.O("th", "Nhóm Hàng", 1, "width:140px"));
                sb.Append(XuatFileHelper.O("th", "ĐVT", 1, "width:65px"));
                sb.Append(XuatFileHelper.O("th", "Số Lượng Lô", 1, "width:95px"));
                sb.Append(XuatFileHelper.O("th", "Ngày Nhập", 1, "width:95px"));
                sb.Append(XuatFileHelper.O("th", "Hạn Sử Dụng Lô", 1, "width:110px"));
                sb.Append(XuatFileHelper.O("th", "Số Ngày Còn Lại", 1, "width:120px"));
                sb.Append(XuatFileHelper.O("th", "Mức Cảnh Báo", 1, "width:140px"));
                sb.Append("</tr>");

                int stt = 0;
                long tongSoLuong = 0;
                foreach (DataRow r in dt.Rows)
                {
                    stt++;
                    int sl = Convert.ToInt32(r["SoLuongTon"]);
                    int soNgay = Convert.ToInt32(r["SoNgayConLai"]);
                    DateTime hsd = Convert.ToDateTime(r["HanSuDung"]);
                    string maPhieu = Convert.ToString(r["MaPhieuNhap"] ?? string.Empty).Trim();
                    string ngayNhapText = (r["NgayNhap"] == null || r["NgayNhap"] == DBNull.Value)
                        ? "-"
                        : Convert.ToDateTime(r["NgayNhap"]).ToString("dd/MM/yyyy");

                    tongSoLuong += sl;

                    sb.Append("<tr>");
                    sb.Append(XuatFileHelper.O("b c", stt.ToString()));
                    sb.Append(XuatFileHelper.O("b c txt", XuatFileHelper.Mh(string.IsNullOrEmpty(maPhieu) ? "Tồn đầu kỳ" : maPhieu)));
                    sb.Append(XuatFileHelper.O("b c txt", XuatFileHelper.Mh(Convert.ToString(r["MaHangHoa"]))));
                    sb.Append(XuatFileHelper.O("b", XuatFileHelper.Mh(Convert.ToString(r["TenHangHoa"]))));
                    sb.Append(XuatFileHelper.O("b", XuatFileHelper.Mh(Convert.ToString(r["TenLoai"]))));
                    sb.Append(XuatFileHelper.O("b c", XuatFileHelper.Mh(Convert.ToString(r["DonViTinh"]))));
                    sb.Append(XuatFileHelper.O("b r num", XuatFileHelper.So(true, sl)));
                    sb.Append(XuatFileHelper.O("b c txt", XuatFileHelper.Mh(ngayNhapText)));
                    sb.Append(XuatFileHelper.O("b c txt", hsd.ToString("dd/MM/yyyy")));
                    sb.Append(XuatFileHelper.O("b c", XuatFileHelper.Mh(GetSoNgayConLaiText(soNgay))));
                    sb.Append(XuatFileHelper.O("b c", XuatFileHelper.Mh(GetMucCanhBaoText(soNgay))));
                    sb.Append("</tr>");
                }

                if (dt.Rows.Count == 0)
                {
                    sb.Append("<tr>" + XuatFileHelper.O("b c", "<i>(Không có dữ liệu lô cảnh báo phù hợp bộ lọc)</i>", COLS) + "</tr>");
                }
                else
                {
                    sb.Append("<tr>");
                    sb.Append(XuatFileHelper.O("tot r", "TỔNG CỘNG (" + dt.Rows.Count.ToString("N0") + " lô)", 6));
                    sb.Append(XuatFileHelper.O("tot r num", XuatFileHelper.So(true, tongSoLuong)));
                    sb.Append(XuatFileHelper.O("tot", "&nbsp;", 4));
                    sb.Append("</tr>");
                }

                sb.Append("</table>");
                sb.Append(XuatFileHelper.KetThuc);

                string tenFile = "CanhBaoHanSuDung_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".xls";
                XuatFileHelper.GuiFile(Response, sb.ToString(), "application/vnd.ms-excel", tenFile);
            }
            catch (Exception ex)
            {
                HienThiLoi(ex);
            }
        }

        protected void btnXuatExcelTonThap_Click(object sender, EventArgs e)
        {
            if (!AuthHelper.RequireLogin(this)) return;

            hfTab.Value = "tonthap";
            try
            {
                SystemConfigData cfg = SystemConfigHelper.Load();
                DataTable dt = QueryTonThap();

                const int COLS = 9;
                StringBuilder sb = new StringBuilder();
                sb.Append(XuatFileHelper.BatDau());
                sb.Append("<table>");
                sb.Append("<tr>" + XuatFileHelper.O("lbl", XuatFileHelper.Mh(cfg.TenDonVi) + " - " + XuatFileHelper.Mh(cfg.BoPhan), COLS) + "</tr>");
                sb.Append("<tr>" + XuatFileHelper.O("title", "BÁO CÁO HÀNG HÓA DƯỚI NGƯỠNG TỒN TỐI THIỂU", COLS) + "</tr>");

                List<string> filterParts = new List<string>
                {
                    "Ngày xuất: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm"),
                    "Ngưỡng tồn tối thiểu < " + _nguongTonToiThieu.ToString("N0")
                };

                string keyword = txtTimLo.Text.Trim();
                if (!string.IsNullOrEmpty(keyword))
                {
                    filterParts.Add("Từ khóa: " + keyword);
                }
                if (ddlNhomHang.SelectedItem != null && !string.IsNullOrEmpty(ddlNhomHang.SelectedValue))
                {
                    filterParts.Add("Nhóm hàng: " + ddlNhomHang.SelectedItem.Text);
                }

                sb.Append("<tr>" + XuatFileHelper.O("sub", XuatFileHelper.Mh(string.Join(" | ", filterParts)), COLS) + "</tr>");
                sb.Append(XuatFileHelper.DongTrong(COLS));

                sb.Append("<tr>");
                sb.Append(XuatFileHelper.O("th", "STT", 1, "width:45px"));
                sb.Append(XuatFileHelper.O("th", "Mã Hàng", 1, "width:90px"));
                sb.Append(XuatFileHelper.O("th", "Tên Hàng Hóa", 1, "width:230px"));
                sb.Append(XuatFileHelper.O("th", "Nhóm Hàng", 1, "width:150px"));
                sb.Append(XuatFileHelper.O("th", "ĐVT", 1, "width:70px"));
                sb.Append(XuatFileHelper.O("th", "Tồn Khả Dụng", 1, "width:105px"));
                sb.Append(XuatFileHelper.O("th", "Tổng Tồn Vật Lý", 1, "width:115px"));
                sb.Append(XuatFileHelper.O("th", "Ngưỡng Tối Thiểu", 1, "width:115px"));
                sb.Append(XuatFileHelper.O("th", "Trạng Thái", 1, "width:140px"));
                sb.Append("</tr>");

                int stt = 0;
                long tongKhaDung = 0;
                long tongVatLy = 0;
                foreach (DataRow r in dt.Rows)
                {
                    stt++;
                    int tonKhaDung = Convert.ToInt32(r["TonKhaDung"]);
                    int tonVatLy = Convert.ToInt32(r["TongTonVatLy"]);
                    tongKhaDung += tonKhaDung;
                    tongVatLy += tonVatLy;

                    string trangThai = tonKhaDung <= 0
                        ? "Hết hàng khả dụng"
                        : "Dưới ngưỡng (< " + _nguongTonToiThieu + ")";

                    sb.Append("<tr>");
                    sb.Append(XuatFileHelper.O("b c", stt.ToString()));
                    sb.Append(XuatFileHelper.O("b c txt", XuatFileHelper.Mh(Convert.ToString(r["MaHangHoa"]))));
                    sb.Append(XuatFileHelper.O("b", XuatFileHelper.Mh(Convert.ToString(r["TenHangHoa"]))));
                    sb.Append(XuatFileHelper.O("b", XuatFileHelper.Mh(Convert.ToString(r["TenLoai"]))));
                    sb.Append(XuatFileHelper.O("b c", XuatFileHelper.Mh(Convert.ToString(r["DonViTinh"]))));
                    sb.Append(XuatFileHelper.O("b r num", XuatFileHelper.So(true, tonKhaDung)));
                    sb.Append(XuatFileHelper.O("b r num", XuatFileHelper.So(true, tonVatLy)));
                    sb.Append(XuatFileHelper.O("b r num", XuatFileHelper.So(true, _nguongTonToiThieu)));
                    sb.Append(XuatFileHelper.O("b c", XuatFileHelper.Mh(trangThai)));
                    sb.Append("</tr>");
                }

                if (dt.Rows.Count == 0)
                {
                    sb.Append("<tr>" + XuatFileHelper.O("b c", "<i>(Không có mặt hàng nào dưới ngưỡng tồn tối thiểu)</i>", COLS) + "</tr>");
                }
                else
                {
                    sb.Append("<tr>");
                    sb.Append(XuatFileHelper.O("tot r", "TỔNG CỘNG (" + dt.Rows.Count.ToString("N0") + " mặt hàng)", 5));
                    sb.Append(XuatFileHelper.O("tot r num", XuatFileHelper.So(true, tongKhaDung)));
                    sb.Append(XuatFileHelper.O("tot r num", XuatFileHelper.So(true, tongVatLy)));
                    sb.Append(XuatFileHelper.O("tot", "&nbsp;", 2));
                    sb.Append("</tr>");
                }

                sb.Append("</table>");
                sb.Append(XuatFileHelper.KetThuc);

                string tenFile = "CanhBaoTonThap_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".xls";
                XuatFileHelper.GuiFile(Response, sb.ToString(), "application/vnd.ms-excel", tenFile);
            }
            catch (Exception ex)
            {
                HienThiLoi(ex);
            }
        }

        private void HienThiLoi(Exception ex)
        {
            lblThongBao.Text = Server.HtmlEncode(DatabaseHelper.LayThongBaoLoi(ex));
            lblThongBao.CssClass = "d-block mb-3 alert alert-danger";
            lblThongBao.Visible = true;
        }

        private static string GetSoNgayConLaiText(int days)
        {
            if (days < 0)
            {
                return "Quá hạn " + Math.Abs(days) + " ngày";
            }
            if (days == 0)
            {
                return "Hết hạn hôm nay";
            }
            return "Còn " + days + " ngày";
        }

        private string GetMucCanhBaoText(int days)
        {
            if (days < 0)
            {
                return "Đã hết hạn";
            }
            if (days <= _warnDays)
            {
                return "Khẩn cấp (<= " + _warnDays + " ngày)";
            }
            if (days <= _watchDays)
            {
                return "Theo dõi (" + (_warnDays + 1) + "-" + _watchDays + " ngày)";
            }
            return "An toàn";
        }

        protected string RenderMaPhieuNhap(object maPhieuObj)
        {
            string ma = Convert.ToString(maPhieuObj ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(ma))
            {
                return "<span class=\"badge badge-soft-secondary\">Tồn đầu kỳ</span>";
            }
            return "<span class=\"sku-badge\">" + HttpUtility.HtmlEncode(ma) + "</span>";
        }

        protected string RenderNgayNhap(object ngayObj)
        {
            if (ngayObj == null || ngayObj == DBNull.Value)
            {
                return "<span class=\"text-muted\">&mdash;</span>";
            }
            return HttpUtility.HtmlEncode(Convert.ToDateTime(ngayObj).ToString("dd/MM/yyyy"));
        }

        protected string RenderSoNgayConLai(object daysObj)
        {
            if (daysObj == null || daysObj == DBNull.Value)
            {
                return string.Empty;
            }

            int days = Convert.ToInt32(daysObj);
            if (days < 0)
            {
                return "<div class=\"small fw-semibold text-danger\">Quá hạn " + Math.Abs(days) + " ngày</div>";
            }
            if (days == 0)
            {
                return "<div class=\"small fw-semibold text-danger\">Hết hạn hôm nay</div>";
            }
            if (days <= _warnDays)
            {
                return "<div class=\"small fw-semibold text-warning\">Còn " + days + " ngày</div>";
            }
            if (days <= _watchDays)
            {
                return "<div class=\"small fw-semibold text-primary\">Còn " + days + " ngày</div>";
            }
            return "<div class=\"small text-muted\">Còn " + days + " ngày</div>";
        }

        protected string RenderMucCanhBaoBadge(object daysObj)
        {
            if (daysObj == null || daysObj == DBNull.Value)
            {
                return string.Empty;
            }

            int days = Convert.ToInt32(daysObj);
            if (days < 0)
            {
                return "<span class=\"badge badge-soft-danger px-3 py-2 rounded-pill\"><i class=\"fa-solid fa-circle-xmark me-1\"></i>Đã hết hạn</span>";
            }
            if (days <= _warnDays)
            {
                return "<span class=\"badge badge-soft-warning px-3 py-2 rounded-pill\"><i class=\"fa-solid fa-hourglass-half me-1\"></i>Khẩn cấp (&le; " + _warnDays + " ngày)</span>";
            }
            if (days <= _watchDays)
            {
                return "<span class=\"badge badge-soft-info px-3 py-2 rounded-pill\"><i class=\"fa-solid fa-eye me-1\"></i>Theo dõi (" + (_warnDays + 1) + "-" + _watchDays + " ngày)</span>";
            }
            return "<span class=\"badge badge-soft-success px-3 py-2 rounded-pill\"><i class=\"fa-solid fa-shield-halved me-1\"></i>An toàn</span>";
        }

        protected string RenderTonKhaDung(object tonObj)
        {
            int ton = (tonObj == null || tonObj == DBNull.Value) ? 0 : Convert.ToInt32(tonObj);
            string css = ton <= 0 ? "fw-bold text-danger" : "fw-bold text-warning";
            return "<span class=\"" + css + "\">" + HttpUtility.HtmlEncode(ton.ToString("N0")) + "</span>";
        }

        protected string RenderNguongToiThieu()
        {
            return HttpUtility.HtmlEncode(_nguongTonToiThieu.ToString("N0"));
        }

        protected string RenderTrangThaiTonThap(object tonObj)
        {
            int ton = (tonObj == null || tonObj == DBNull.Value) ? 0 : Convert.ToInt32(tonObj);
            if (ton <= 0)
            {
                return "<span class=\"badge badge-soft-danger px-3 py-2 rounded-pill\"><i class=\"fa-solid fa-circle-xmark me-1\"></i>Hết hàng khả dụng</span>";
            }
            return "<span class=\"badge badge-soft-warning px-3 py-2 rounded-pill\"><i class=\"fa-solid fa-triangle-exclamation me-1\"></i>Dưới ngưỡng (&lt; " + _nguongTonToiThieu + ")</span>";
        }

        protected string RenderLinkNhapBu(object maHangObj)
        {
            string ma = Convert.ToString(maHangObj ?? string.Empty).Trim();
            string url = "PhieuNhap.aspx?mahh=" + HttpUtility.UrlEncode(ma);
            return "<a href=\"" + HttpUtility.HtmlAttributeEncode(url) + "\" class=\"btn btn-sm btn-outline-primary fw-semibold px-3\" title=\"Lập phiếu nhập bổ sung\">" +
                   "<i class=\"fa-solid fa-file-arrow-down me-1\"></i>Nhập bổ sung</a>";
        }
    }
}
