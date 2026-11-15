using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace N6_QLKHO
{
    public partial class LichSuKho : System.Web.UI.Page
    {
        // Mã phiếu hợp lệ (chống dữ liệu lạ gửi lên từ ô tick / nút lệnh)
        private static readonly Regex MaHopLe = new Regex("^[A-Za-z0-9_-]{1,10}$");

        // Dữ liệu một phiếu (đầu phiếu + chi tiết) dùng cho xem / in / xuất file
        private class PhieuData
        {
            public bool Nhap;
            public string Ma;
            public DateTime Ngay;
            public string DoiTac;
            public string NhanVien;
            public string TrangThai;
            public decimal TongTien;
            public DataTable ChiTiet;
            public DataTable ChiTietLoXuat;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!AuthHelper.RequireLogin(this))
            {
                return;
            }

            LoadThongTinDonViIn();

            if (!IsPostBack)
            {
                LoadDuLieu();
            }
        }

        private void LoadThongTinDonViIn()
        {
            SystemConfigData cfg = SystemConfigHelper.Load();
            if (litPrintTenDonVi != null)
            {
                litPrintTenDonVi.Text = Server.HtmlEncode(cfg.TenDonVi);
            }
            if (litPrintBoPhan != null)
            {
                litPrintBoPhan.Text = Server.HtmlEncode(cfg.BoPhan);
            }
        }

        protected void btnTimKiem_Click(object sender, EventArgs e)
        {
            if (!AuthHelper.RequireLogin(this))
            {
                return;
            }

            lblThongBao.Text = "";
            gvPhieuNhap.PageIndex = 0;
            gvPhieuXuat.PageIndex = 0;
            LoadDuLieu();
        }

        // ================= TRUY VẤN DANH SÁCH =================

        private bool ParseNgay(string s, out DateTime d)
        {
            d = DateTime.MinValue;
            s = (s ?? "").Trim();
            if (s == "") return false;
            if (!DateTime.TryParseExact(s, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out d) || d.Year < 1900)
                throw new NghiepVuException("Ngày lọc không hợp lệ.");
            return true;
        }

        // Một hàm dùng chung cho lưới dữ liệu và xuất file.
        // chon != null: chỉ lấy các mã phiếu được tick.
        private DataTable TruyVan(bool nhap, string[] chon)
        {
            string tuKhoa = txtTuKhoa.Text.Trim();
            DateTime tuNgay, denNgay;
            bool coTu = ParseNgay(txtTuNgay.Text, out tuNgay);
            bool coDen = ParseNgay(txtDenNgay.Text, out denNgay);
            if (coTu && coDen && tuNgay > denNgay)
                throw new NghiepVuException("\"Từ ngày\" không được sau \"Đến ngày\".");

            string cotMa = nhap ? "pn.MaPhieuNhap" : "px.MaPhieuXuat";
            string cotNgay = nhap ? "pn.NgayNhap" : "px.NgayXuat";
            string cotDoiTac = nhap ? "ncc.TenNCC" : "ddh.TenKhachHang";

            StringBuilder q = new StringBuilder();
            if (nhap)
            {
                q.Append("SELECT pn.MaPhieuNhap AS MaPhieu, pn.NgayNhap AS Ngay, ncc.TenNCC AS DoiTac, nd.HoTen AS NhanVien, pn.TrangThaiThanhToan, " +
                         "ISNULL((SELECT SUM(ct.SoLuongNhap * ct.DonGiaNhap) FROM ChiTietPhieuNhap ct WHERE ct.MaPhieuNhap = pn.MaPhieuNhap), pn.TongTien) AS TongTien ");
                q.Append("FROM PhieuNhap pn JOIN NhaCungCap ncc ON pn.MaNCC = ncc.MaNCC JOIN NguoiDung nd ON pn.MaNhanVien = nd.MaNhanVien ");
            }
            else
            {
                q.Append("SELECT px.MaPhieuXuat AS MaPhieu, px.NgayXuat AS Ngay, ISNULL(ddh.TenKhachHang, N'Khách lẻ / Trực tiếp') AS DoiTac, nd.HoTen AS NhanVien, px.TrangThaiThanhToan, " +
                         "ISNULL((SELECT SUM(ct.SoLuongXuat * ct.DonGiaXuat) FROM ChiTietPhieuXuat ct WHERE ct.MaPhieuXuat = px.MaPhieuXuat), px.TongTien) AS TongTien, " +
                         "CAST(CASE WHEN EXISTS (SELECT 1 FROM ChiTietLoXuat lx WHERE lx.MaPhieuXuat = px.MaPhieuXuat) OR NOT EXISTS (SELECT 1 FROM ChiTietPhieuXuat ct WHERE ct.MaPhieuXuat = px.MaPhieuXuat) THEN 1 ELSE 0 END AS BIT) AS CoTheHuy ");
                q.Append("FROM PhieuXuat px LEFT JOIN DonDatHang ddh ON px.MaDonHang = ddh.MaDonHang JOIN NguoiDung nd ON px.MaNhanVien = nd.MaNhanVien ");
            }
            q.Append("WHERE 1 = 1");

            List<SqlParameter> ps = new List<SqlParameter>();

            if (tuKhoa != "")
            {
                q.Append(" AND (" + cotMa + " LIKE @TuKhoa OR " + cotDoiTac + " LIKE @TuKhoa OR nd.HoTen LIKE @TuKhoa)");
                ps.Add(new SqlParameter("@TuKhoa", "%" + tuKhoa + "%"));
            }
            if (coTu)
            {
                q.Append(" AND " + cotNgay + " >= @TuNgay");
                ps.Add(new SqlParameter("@TuNgay", tuNgay));
            }
            if (coDen)
            {
                q.Append(" AND " + cotNgay + " < @DenNgay");
                ps.Add(new SqlParameter("@DenNgay", denNgay.AddDays(1)));
            }
            if (chon != null && chon.Length > 0)
            {
                List<string> tenThamSo = new List<string>();
                for (int i = 0; i < chon.Length; i++)
                {
                    string ten = "@Chon" + i;
                    tenThamSo.Add(ten);
                    ps.Add(new SqlParameter(ten, chon[i]));
                }
                q.Append(" AND " + cotMa + " IN (" + string.Join(", ", tenThamSo.ToArray()) + ")");
            }

            q.Append(" ORDER BY " + cotNgay + " DESC");
            return DatabaseHelper.ExecuteQuery(q.ToString(), ps.ToArray());
        }

        private static void BindPagedGrid(GridView gv, DataTable dt)
        {
            if (gv.AllowPaging && gv.PageSize > 0)
            {
                int maxPageIndex = dt.Rows.Count > 0 ? (dt.Rows.Count - 1) / gv.PageSize : 0;
                if (gv.PageIndex < 0)
                {
                    gv.PageIndex = 0;
                }
                else if (gv.PageIndex > maxPageIndex)
                {
                    gv.PageIndex = maxPageIndex;
                }
            }

            gv.DataSource = dt;
            gv.DataBind();
        }

        private void LoadDuLieu()
        {
            try
            {
                BindPagedGrid(gvPhieuNhap, TruyVan(true, null));
                BindPagedGrid(gvPhieuXuat, TruyVan(false, null));
            }
            catch (Exception ex)
            {
                HienThiThongBao(DatabaseHelper.LayThongBaoLoi(ex), ex is NghiepVuException ? "warning" : "danger");
            }
        }

        protected void gvPhieuNhap_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            if (!AuthHelper.RequireLogin(this))
            {
                return;
            }

            hfTab.Value = "nhap";
            gvPhieuNhap.PageIndex = Math.Max(0, e.NewPageIndex);
            LoadDuLieu();
        }

        protected void gvPhieuXuat_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            if (!AuthHelper.RequireLogin(this))
            {
                return;
            }

            hfTab.Value = "xuat";
            gvPhieuXuat.PageIndex = Math.Max(0, e.NewPageIndex);
            LoadDuLieu();
        }

        // Đọc các ô tick từ form (name = chkNhap / chkXuat). Trả về null nếu không tick phiếu nào.
        private string[] LayChon(string tenO)
        {
            string[] raw = Request.Form.GetValues(tenO);
            if (raw == null) return null;

            List<string> ds = new List<string>();
            foreach (string s in raw)
            {
                string ma = (s ?? "").Trim();
                if (MaHopLe.IsMatch(ma) && !ds.Contains(ma)) ds.Add(ma);
                if (ds.Count >= 200) break;
            }
            return ds.Count == 0 ? null : ds.ToArray();
        }

        // ================= THAO TÁC TRÊN DÒNG =================

        protected string GetXoaPhieuXuatOnClick(object coTheHuy)
        {
            if (coTheHuy != null && coTheHuy != DBNull.Value && Convert.ToBoolean(coTheHuy))
            {
                return "return confirm('Bạn có chắc chắn muốn hủy phiếu xuất này và hoàn trả tồn kho theo lô FEFO?');";
            }
            return "return false;";
        }

        private bool KiemTraQuyenAdminThaoTac()
        {
            if (!AuthHelper.IsAdmin())
            {
                LoadDuLieu();
                HienThiThongBao("Chỉ Quản lý (Admin) mới có quyền thực hiện thao tác này.", "warning");
                return false;
            }
            return true;
        }

        private void CapNhatTrangThaiThanhToan(bool nhap, string maPhieu)
        {
            string bang = nhap ? "PhieuNhap" : "PhieuXuat";
            string cotMa = nhap ? "MaPhieuNhap" : "MaPhieuXuat";
            string loaiPhieu = nhap ? "phiếu nhập" : "phiếu xuất";

            object currentStatus = DatabaseHelper.ExecuteScalar(
                "SELECT TrangThaiThanhToan FROM " + bang + " WHERE " + cotMa + " = @Ma",
                new SqlParameter[] { new SqlParameter("@Ma", maPhieu) });

            if (currentStatus == null || currentStatus == DBNull.Value)
            {
                throw new NghiepVuException("Không tìm thấy " + loaiPhieu + " " + maPhieu + ".");
            }

            string newStatus = string.Equals(Convert.ToString(currentStatus).Trim(), "Đã thanh toán", StringComparison.Ordinal)
                ? "Chưa thanh toán"
                : "Đã thanh toán";

            DatabaseHelper.ExecuteNonQuery(
                "UPDATE " + bang + " SET TrangThaiThanhToan = @TrangThai WHERE " + cotMa + " = @Ma",
                new SqlParameter[]
                {
                    new SqlParameter("@TrangThai", newStatus),
                    new SqlParameter("@Ma", maPhieu)
                });

            LoadDuLieu();
            HienThiThongBao("Đã cập nhật trạng thái thanh toán cho " + loaiPhieu + " " + maPhieu + " thành \"" + newStatus + "\".", "success");
        }

        protected void gvPhieuNhap_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (!AuthHelper.RequireLogin(this))
            {
                return;
            }

            hfTab.Value = "nhap";
            if (e.CommandName == "Page")
            {
                return;
            }

            string maPhieuNhap = Convert.ToString(e.CommandArgument).Trim();
            if (!MaHopLe.IsMatch(maPhieuNhap))
            {
                return;
            }

            if (e.CommandName == "InPhieuNhap")
            {
                MoChiTiet(true, maPhieuNhap);
            }
            else if (e.CommandName == "XoaPhieuNhap")
            {
                if (!KiemTraQuyenAdminThaoTac())
                {
                    return;
                }

                try
                {
                    int soLoHoan = 0;
                    int tongSoLuongHoan = 0;

                    DatabaseHelper.ExecuteTransaction((conn, tran) =>
                    {
                        // 1) Khóa dòng PhieuNhap để tránh thao tác đồng thời
                        using (SqlCommand cmdLockPN = DatabaseHelper.TaoLenh(conn, tran,
                            "SELECT COUNT(*) FROM PhieuNhap WITH (UPDLOCK, HOLDLOCK) WHERE MaPhieuNhap = @Ma",
                            new SqlParameter("@Ma", maPhieuNhap)))
                        {
                            int exists = Convert.ToInt32(cmdLockPN.ExecuteScalar());
                            if (exists <= 0)
                            {
                                throw new NghiepVuException("Không tìm thấy phiếu nhập " + maPhieuNhap + " (có thể đã bị hủy trước đó).");
                            }
                        }

                        // 2) Đọc toàn bộ ChiTietPhieuNhap của phiếu
                        DataTable dtChiTiet = new DataTable();
                        using (SqlCommand cmdCT = DatabaseHelper.TaoLenh(conn, tran,
                            "SELECT ct.MaHangHoa, h.TenHangHoa, ct.HanSuDungLo, ct.SoLuongNhap " +
                            "FROM ChiTietPhieuNhap ct INNER JOIN HangHoa h ON ct.MaHangHoa = h.MaHangHoa " +
                            "WHERE ct.MaPhieuNhap = @Ma",
                            new SqlParameter("@Ma", maPhieuNhap)))
                        using (SqlDataAdapter da = new SqlDataAdapter(cmdCT))
                        {
                            da.Fill(dtChiTiet);
                        }

                        // 3) & 4) Khóa từng lô TonKho, kiểm tra đủ tồn hoàn trả, trừ tồn và xóa lô nếu <= 0
                        foreach (DataRow r in dtChiTiet.Rows)
                        {
                            string maHH = Convert.ToString(r["MaHangHoa"]);
                            string maHHHienThi = maHH.Trim();
                            string tenHH = Convert.ToString(r["TenHangHoa"]);
                            if (r["HanSuDungLo"] == DBNull.Value)
                            {
                                throw new NghiepVuException(
                                    "Không thể hủy phiếu nhập " + maPhieuNhap + ": Mặt hàng " + maHHHienThi +
                                    " (" + tenHH + ") thiếu thông tin hạn dùng lô nên không thể hoàn trừ tồn kho.");
                            }

                            DateTime hsd = Convert.ToDateTime(r["HanSuDungLo"]).Date;
                            int slNhap = Convert.ToInt32(r["SoLuongNhap"]);
                            if (slNhap <= 0)
                            {
                                continue;
                            }

                            object tonObj;
                            using (SqlCommand cmdLockTon = DatabaseHelper.TaoLenh(conn, tran,
                                "SELECT SoLuongTon FROM TonKho WITH (UPDLOCK, ROWLOCK) WHERE MaHangHoa = @MaHH AND HanSuDung = @HSD",
                                new SqlParameter("@MaHH", maHH),
                                new SqlParameter("@HSD", hsd)))
                            {
                                tonObj = cmdLockTon.ExecuteScalar();
                            }

                            if (tonObj == null || tonObj == DBNull.Value)
                            {
                                throw new NghiepVuException(
                                    "Không thể hủy phiếu nhập " + maPhieuNhap + ": Lô hàng " + maHHHienThi +
                                    " (" + tenHH + "), HSD " + hsd.ToString("dd/MM/yyyy") +
                                    " không còn tồn trong kho (tồn hiện tại: 0, cần hoàn trả: " + slNhap.ToString("N0") + ").");
                            }

                            int tonHienTai = Convert.ToInt32(tonObj);
                            if (tonHienTai < slNhap)
                            {
                                throw new NghiepVuException(
                                    "Không thể hủy phiếu nhập " + maPhieuNhap + ": Lô hàng " + maHHHienThi +
                                    " (" + tenHH + "), HSD " + hsd.ToString("dd/MM/yyyy") +
                                    " chỉ còn tồn " + tonHienTai.ToString("N0") +
                                    ", không đủ để hoàn trả " + slNhap.ToString("N0") + " (không cho phép tồn kho âm).");
                            }

                            using (SqlCommand cmdTruTon = DatabaseHelper.TaoLenh(conn, tran,
                                "UPDATE TonKho SET SoLuongTon = SoLuongTon - @SL WHERE MaHangHoa = @MaHH AND HanSuDung = @HSD",
                                new SqlParameter("@SL", slNhap),
                                new SqlParameter("@MaHH", maHH),
                                new SqlParameter("@HSD", hsd)))
                            {
                                cmdTruTon.ExecuteNonQuery();
                            }

                            using (SqlCommand cmdXoaLoRong = DatabaseHelper.TaoLenh(conn, tran,
                                "DELETE FROM TonKho WHERE MaHangHoa = @MaHH AND HanSuDung = @HSD AND SoLuongTon <= 0",
                                new SqlParameter("@MaHH", maHH),
                                new SqlParameter("@HSD", hsd)))
                            {
                                cmdXoaLoRong.ExecuteNonQuery();
                            }

                            soLoHoan++;
                            tongSoLuongHoan += slNhap;
                        }

                        // 5) Xóa phiếu nhập (ChiTietPhieuNhap cascade)
                        using (SqlCommand cmdDelPN = DatabaseHelper.TaoLenh(conn, tran,
                            "DELETE FROM PhieuNhap WHERE MaPhieuNhap = @Ma",
                            new SqlParameter("@Ma", maPhieuNhap)))
                        {
                            cmdDelPN.ExecuteNonQuery();
                        }
                    });

                    LoadDuLieu();
                    string msg = soLoHoan > 0
                        ? "Đã hủy phiếu nhập " + maPhieuNhap + " và hoàn trừ tồn kho cho " + soLoHoan + " lô hàng (tổng " + tongSoLuongHoan.ToString("N0") + " sản phẩm)."
                        : "Đã hủy phiếu nhập " + maPhieuNhap + " thành công.";
                    HienThiThongBao(msg, "success");
                }
                catch (Exception ex)
                {
                    HienThiThongBao(DatabaseHelper.LayThongBaoLoi(ex), ex is NghiepVuException ? "warning" : "danger");
                }
            }
            else if (e.CommandName == "DoiTrangThaiNhap")
            {
                if (!KiemTraQuyenAdminThaoTac())
                {
                    return;
                }

                try
                {
                    CapNhatTrangThaiThanhToan(true, maPhieuNhap);
                }
                catch (Exception ex)
                {
                    HienThiThongBao(DatabaseHelper.LayThongBaoLoi(ex), ex is NghiepVuException ? "warning" : "danger");
                }
            }
        }

        protected void gvPhieuXuat_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (!AuthHelper.RequireLogin(this))
            {
                return;
            }

            hfTab.Value = "xuat";
            if (e.CommandName == "Page")
            {
                return;
            }

            string maPhieuXuat = Convert.ToString(e.CommandArgument).Trim();
            if (!MaHopLe.IsMatch(maPhieuXuat))
            {
                return;
            }

            if (e.CommandName == "InPhieuXuat")
            {
                MoChiTiet(false, maPhieuXuat);
            }
            else if (e.CommandName == "XoaPhieuXuat")
            {
                if (!KiemTraQuyenAdminThaoTac())
                {
                    return;
                }

                try
                {
                    int soLoHoan = 0;
                    int tongSoLuongHoan = 0;
                    string maDonHangKhoiPhuc = null;

                    DatabaseHelper.ExecuteTransaction((conn, tran) =>
                    {
                        // 1) Khóa dòng PhieuXuat và đọc MaDonHang
                        string maDonHang = null;
                        using (SqlCommand cmdLockPX = DatabaseHelper.TaoLenh(conn, tran,
                            "SELECT MaDonHang FROM PhieuXuat WITH (UPDLOCK, HOLDLOCK) WHERE MaPhieuXuat = @Ma",
                            new SqlParameter("@Ma", maPhieuXuat)))
                        {
                            DataTable dtPX = new DataTable();
                            using (SqlDataAdapter da = new SqlDataAdapter(cmdLockPX))
                            {
                                da.Fill(dtPX);
                            }

                            if (dtPX.Rows.Count == 0)
                            {
                                throw new NghiepVuException("Không tìm thấy phiếu xuất " + maPhieuXuat + " (có thể đã bị hủy trước đó).");
                            }

                            if (dtPX.Rows[0]["MaDonHang"] != DBNull.Value)
                            {
                                string rawDH = Convert.ToString(dtPX.Rows[0]["MaDonHang"]).Trim();
                                if (!string.IsNullOrEmpty(rawDH))
                                {
                                    maDonHang = rawDH;
                                }
                            }
                        }

                        // 2) Tổng số lượng trên ChiTietPhieuXuat
                        int tongChiTiet = 0;
                        using (SqlCommand cmdTongCT = DatabaseHelper.TaoLenh(conn, tran,
                            "SELECT ISNULL(SUM(SoLuongXuat), 0) FROM ChiTietPhieuXuat WHERE MaPhieuXuat = @Ma",
                            new SqlParameter("@Ma", maPhieuXuat)))
                        {
                            tongChiTiet = Convert.ToInt32(cmdTongCT.ExecuteScalar());
                        }

                        // 3) Đọc toàn bộ nhật ký lô xuất ChiTietLoXuat
                        DataTable dtLo = new DataTable();
                        using (SqlCommand cmdLo = DatabaseHelper.TaoLenh(conn, tran,
                            "SELECT RTRIM(LTRIM(MaHangHoa)) AS MaHangHoa, HanSuDungLo, SoLuongTru " +
                            "FROM ChiTietLoXuat WHERE MaPhieuXuat = @Ma ORDER BY MaHangHoa, HanSuDungLo",
                            new SqlParameter("@Ma", maPhieuXuat)))
                        using (SqlDataAdapter da = new SqlDataAdapter(cmdLo))
                        {
                            da.Fill(dtLo);
                        }

                        // 4) Chặn chứng từ cũ chưa có ChiTietLoXuat
                        if (tongChiTiet > 0 && dtLo.Rows.Count == 0)
                        {
                            throw new NghiepVuException(
                                "Không thể hủy phiếu xuất " + maPhieuXuat +
                                ": Đây là chứng từ cũ được lập trước khi hệ thống lưu nhật ký lô ChiTietLoXuat nên không thể tự động hoàn tồn kho theo lô FEFO.");
                        }

                        // 5) Đối chiếu tổng số lượng lô trừ với tổng chi tiết xuất
                        int tongLoTru = 0;
                        foreach (DataRow r in dtLo.Rows)
                        {
                            if (r["HanSuDungLo"] == DBNull.Value || r["SoLuongTru"] == DBNull.Value)
                            {
                                throw new NghiepVuException("Dữ liệu nhật ký lô của phiếu xuất " + maPhieuXuat + " không hợp lệ, không thể hoàn tồn kho.");
                            }
                            int sl = Convert.ToInt32(r["SoLuongTru"]);
                            if (sl < 0)
                            {
                                throw new NghiepVuException("Dữ liệu số lượng lô hoàn trả của phiếu xuất " + maPhieuXuat + " không hợp lệ.");
                            }
                            tongLoTru += sl;
                        }

                        if (tongLoTru != tongChiTiet)
                        {
                            throw new NghiepVuException(
                                "Không thể hủy phiếu xuất " + maPhieuXuat +
                                ": Tổng số lượng trên nhật ký lô xuất (" + tongLoTru.ToString("N0") +
                                ") không khớp với tổng chi tiết phiếu xuất (" + tongChiTiet.ToString("N0") +
                                "). Thao tác bị chặn để bảo toàn tồn kho.");
                        }

                        // 6) Hoàn trả tồn kho từng lô
                        foreach (DataRow r in dtLo.Rows)
                        {
                            string maHH = Convert.ToString(r["MaHangHoa"]).Trim();
                            DateTime hsd = Convert.ToDateTime(r["HanSuDungLo"]).Date;
                            int slTru = Convert.ToInt32(r["SoLuongTru"]);
                            if (slTru <= 0)
                            {
                                continue;
                            }

                            object tonObj;
                            using (SqlCommand cmdLockTon = DatabaseHelper.TaoLenh(conn, tran,
                                "SELECT SoLuongTon FROM TonKho WITH (UPDLOCK, HOLDLOCK) WHERE RTRIM(LTRIM(MaHangHoa)) = @MaHH AND HanSuDung = @HSD",
                                new SqlParameter("@MaHH", maHH),
                                new SqlParameter("@HSD", hsd)))
                            {
                                tonObj = cmdLockTon.ExecuteScalar();
                            }

                            if (tonObj != null && tonObj != DBNull.Value)
                            {
                                using (SqlCommand cmdHoanTon = DatabaseHelper.TaoLenh(conn, tran,
                                    "UPDATE TonKho SET SoLuongTon = SoLuongTon + @SL WHERE RTRIM(LTRIM(MaHangHoa)) = @MaHH AND HanSuDung = @HSD",
                                    new SqlParameter("@SL", slTru),
                                    new SqlParameter("@MaHH", maHH),
                                    new SqlParameter("@HSD", hsd)))
                                {
                                    cmdHoanTon.ExecuteNonQuery();
                                }
                            }
                            else
                            {
                                using (SqlCommand cmdThemLo = DatabaseHelper.TaoLenh(conn, tran,
                                    "INSERT INTO TonKho (MaHangHoa, HanSuDung, SoLuongTon) VALUES (@MaHH, @HSD, @SL)",
                                    new SqlParameter("@MaHH", maHH),
                                    new SqlParameter("@HSD", hsd),
                                    new SqlParameter("@SL", slTru)))
                                {
                                    cmdThemLo.ExecuteNonQuery();
                                }
                            }

                            soLoHoan++;
                            tongSoLuongHoan += slTru;
                        }

                        // 7) Xóa phiếu xuất (ChiTietPhieuXuat và ChiTietLoXuat tự cascade)
                        using (SqlCommand cmdDelPX = DatabaseHelper.TaoLenh(conn, tran,
                            "DELETE FROM PhieuXuat WHERE MaPhieuXuat = @Ma",
                            new SqlParameter("@Ma", maPhieuXuat)))
                        {
                            cmdDelPX.ExecuteNonQuery();
                        }

                        // 8) Khôi phục trạng thái DonDatHang nếu không còn phiếu xuất nào gắn với đơn (nguyên tử)
                        if (!string.IsNullOrEmpty(maDonHang))
                        {
                            using (SqlCommand cmdUpdDH = DatabaseHelper.TaoLenh(conn, tran,
                                "UPDATE DonDatHang SET TrangThai = N'Đang xử lý' " +
                                "WHERE MaDonHang = @MaDH AND TrangThai = N'Đã xuất kho' " +
                                "AND NOT EXISTS (SELECT 1 FROM PhieuXuat WHERE MaDonHang = @MaDH)",
                                new SqlParameter("@MaDH", maDonHang)))
                            {
                                if (cmdUpdDH.ExecuteNonQuery() > 0)
                                {
                                    maDonHangKhoiPhuc = maDonHang;
                                }
                            }
                        }
                    });

                    LoadDuLieu();
                    string msg = soLoHoan > 0
                        ? "Đã hủy phiếu xuất " + maPhieuXuat + " và hoàn trả tồn kho cho " + soLoHoan + " lô hàng (tổng " + tongSoLuongHoan.ToString("N0") + " sản phẩm)."
                        : "Đã hủy phiếu xuất " + maPhieuXuat + " thành công.";
                    if (!string.IsNullOrEmpty(maDonHangKhoiPhuc))
                    {
                        msg += " Đơn đặt hàng " + maDonHangKhoiPhuc + " đã được khôi phục về trạng thái \"Đang xử lý\".";
                    }
                    HienThiThongBao(msg, "success");
                }
                catch (Exception ex)
                {
                    HienThiThongBao(DatabaseHelper.LayThongBaoLoi(ex), ex is NghiepVuException ? "warning" : "danger");
                }
            }
            else if (e.CommandName == "DoiTrangThaiXuat")
            {
                if (!KiemTraQuyenAdminThaoTac())
                {
                    return;
                }

                try
                {
                    CapNhatTrangThaiThanhToan(false, maPhieuXuat);
                }
                catch (Exception ex)
                {
                    HienThiThongBao(DatabaseHelper.LayThongBaoLoi(ex), ex is NghiepVuException ? "warning" : "danger");
                }
            }
        }

        // ================= XEM CHI TIẾT / IN MỘT PHIẾU =================

        private PhieuData LayPhieu(bool nhap, string ma)
        {
            SqlParameter[] p = new SqlParameter[] { new SqlParameter("@Ma", ma) };
            DataTable dauPhieu;
            DataTable chiTiet;
            DataTable chiTietLoXuat = null;

            if (nhap)
            {
                dauPhieu = DatabaseHelper.ExecuteQuery(
                    "SELECT pn.MaPhieuNhap AS MaPhieu, pn.NgayNhap AS Ngay, ncc.TenNCC AS DoiTac, nd.HoTen AS NhanVien, pn.TrangThaiThanhToan, pn.TongTien " +
                    "FROM PhieuNhap pn JOIN NhaCungCap ncc ON pn.MaNCC = ncc.MaNCC JOIN NguoiDung nd ON pn.MaNhanVien = nd.MaNhanVien " +
                    "WHERE pn.MaPhieuNhap = @Ma", p);
                chiTiet = DatabaseHelper.ExecuteQuery(
                    "SELECT ct.MaHangHoa, hh.TenHangHoa, hh.DonViTinh, ct.SoLuongNhap AS SoLuong, ct.DonGiaNhap AS DonGia, ct.HanSuDungLo, ct.SoLuongNhap * ct.DonGiaNhap AS ThanhTien " +
                    "FROM ChiTietPhieuNhap ct JOIN HangHoa hh ON ct.MaHangHoa = hh.MaHangHoa " +
                    "WHERE ct.MaPhieuNhap = @Ma ORDER BY ct.MaHangHoa",
                    new SqlParameter[] { new SqlParameter("@Ma", ma) });
            }
            else
            {
                dauPhieu = DatabaseHelper.ExecuteQuery(
                    "SELECT px.MaPhieuXuat AS MaPhieu, px.NgayXuat AS Ngay, ISNULL(ddh.TenKhachHang, N'Khách lẻ / Trực tiếp') AS DoiTac, nd.HoTen AS NhanVien, px.TrangThaiThanhToan, px.TongTien " +
                    "FROM PhieuXuat px LEFT JOIN DonDatHang ddh ON px.MaDonHang = ddh.MaDonHang JOIN NguoiDung nd ON px.MaNhanVien = nd.MaNhanVien " +
                    "WHERE px.MaPhieuXuat = @Ma", p);
                chiTiet = DatabaseHelper.ExecuteQuery(
                    "SELECT ct.MaHangHoa, hh.TenHangHoa, hh.DonViTinh, ct.SoLuongXuat AS SoLuong, ct.DonGiaXuat AS DonGia, ct.SoLuongXuat * ct.DonGiaXuat AS ThanhTien " +
                    "FROM ChiTietPhieuXuat ct JOIN HangHoa hh ON ct.MaHangHoa = hh.MaHangHoa " +
                    "WHERE ct.MaPhieuXuat = @Ma ORDER BY ct.MaHangHoa",
                    new SqlParameter[] { new SqlParameter("@Ma", ma) });
                chiTietLoXuat = DatabaseHelper.ExecuteQuery(
                    "SELECT RTRIM(LTRIM(MaHangHoa)) AS MaHangHoa, HanSuDungLo, SoLuongTru " +
                    "FROM ChiTietLoXuat WHERE MaPhieuXuat = @Ma ORDER BY MaHangHoa, HanSuDungLo",
                    new SqlParameter[] { new SqlParameter("@Ma", ma) });
            }

            if (dauPhieu.Rows.Count == 0)
                throw new NghiepVuException("Không tìm thấy phiếu " + ma + " (có thể đã bị xóa).");

            DataRow h = dauPhieu.Rows[0];
            decimal tongChiTiet = 0m;
            foreach (DataRow r in chiTiet.Rows)
            {
                tongChiTiet += Convert.ToDecimal(r["ThanhTien"]);
            }
            decimal tongTienHienThi = chiTiet.Rows.Count > 0 ? tongChiTiet : Convert.ToDecimal(h["TongTien"]);

            return new PhieuData
            {
                Nhap = nhap,
                Ma = Convert.ToString(h["MaPhieu"]),
                Ngay = Convert.ToDateTime(h["Ngay"]),
                DoiTac = Convert.ToString(h["DoiTac"]),
                NhanVien = Convert.ToString(h["NhanVien"]),
                TrangThai = Convert.ToString(h["TrangThaiThanhToan"]),
                TongTien = tongTienHienThi,
                ChiTiet = chiTiet,
                ChiTietLoXuat = chiTietLoXuat
            };
        }

        private void MoChiTiet(bool nhap, string ma)
        {
            try
            {
                PhieuData d = LayPhieu(nhap, ma);
                litPhieu.Text = TaoHtmlManHinh(d);
                ViewState["PhieuDangXem"] = (nhap ? "N:" : "X:") + ma;
                lblThongBao.Text = "";
                ChuyenCheDo(true);
            }
            catch (Exception ex)
            {
                HienThiThongBao(DatabaseHelper.LayThongBaoLoi(ex), ex is NghiepVuException ? "warning" : "danger");
            }
        }

        protected void btnQuayLai_Click(object sender, EventArgs e)
        {
            if (!AuthHelper.RequireLogin(this))
            {
                return;
            }

            ChuyenCheDo(false);
        }

        private static string LayBoPhanHienThi(SystemConfigData cfg, bool? nhap)
        {
            if (!string.IsNullOrWhiteSpace(cfg.BoPhan))
            {
                return cfg.BoPhan;
            }
            if (!nhap.HasValue)
            {
                return string.Empty;
            }
            return nhap.Value ? "Bộ phận Kho vận & Cung ứng vật tư" : "Bộ phận Kho vận & Xuất hàng";
        }

        // Hiển thị phiếu để xem / in: cùng khung với màn hình xem trước ở PhieuNhap / PhieuXuat
        private string TaoHtmlManHinh(PhieuData d)
        {
            SystemConfigData cfg = SystemConfigHelper.Load();
            string tenDonVi = Server.HtmlEncode(cfg.TenDonVi);
            string boPhan = Server.HtmlEncode(LayBoPhanHienThi(cfg, d.Nhap));
            string tieuDe = d.Nhap ? "PHIẾU NHẬP KHO" : "PHIẾU XUẤT KHO";
            string nhanDoiTac = d.Nhap ? "Nhà cung cấp" : "Khách hàng / Đơn hàng";
            string mauSo = d.Nhap ? "01 - VT" : "02 - VT";
            string badge = "<span class='badge " + (d.TrangThai == "Đã thanh toán" ? "bg-success" : "bg-warning text-dark") + "'>" +
                           Server.HtmlEncode(d.TrangThai) + "</span>";

            int tongSL = 0;
            foreach (DataRow r in d.ChiTiet.Rows) tongSL += Convert.ToInt32(r["SoLuong"]);

            StringBuilder sb = new StringBuilder();
            sb.Append("<div class='phieu-in wms-card bg-white'><div class='card-body p-4 p-md-5'>");

            // Đầu phiếu
            sb.Append("<div class='row border-bottom pb-3 mb-4 align-items-center'>" +
                      "<div class='col-7'><div class='fw-bold text-uppercase text-primary fs-6'>" + tenDonVi + "</div>" +
                      "<div class='text-muted small'>" + boPhan + "</div></div>" +
                      "<div class='col-5 text-end'><div class='fw-bold small'>Mẫu số: " + mauSo + "</div>" +
                      "<div class='text-muted small'>Ngày in: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm") + "</div></div></div>");

            sb.Append("<div class='text-center mb-4'><h4 class='fw-bold text-uppercase text-dark mb-1'>" + tieuDe + "</h4>" +
                      "<div class='text-muted small'>Số phiếu: <strong>" + Server.HtmlEncode(d.Ma) + "</strong></div></div>");

            // Khối thông tin
            sb.Append("<div class='bg-light rounded-3 p-3 mb-4 border'><div class='row g-3'>");
            sb.Append(OThongTin(d.Nhap ? "Mã phiếu nhập" : "Mã phiếu xuất", Server.HtmlEncode(d.Ma)));
            sb.Append(OThongTin(d.Nhap ? "Ngày nhập" : "Ngày xuất", d.Ngay.ToString("dd/MM/yyyy")));
            sb.Append(OThongTin("Người lập phiếu", Server.HtmlEncode(d.NhanVien)));
            sb.Append(OThongTin(nhanDoiTac, Server.HtmlEncode(d.DoiTac)));
            sb.Append(OThongTin("Số mặt hàng / Tổng số lượng", d.ChiTiet.Rows.Count + " mặt hàng / " + tongSL.ToString("N0") + " sản phẩm"));
            sb.Append(OThongTin("Trạng thái thanh toán", badge));
            sb.Append("</div></div>");

            // Bảng hàng hóa
            sb.Append("<div class='table-responsive'><table class='table table-bordered table-custom mb-0 align-middle'>");
            sb.Append("<thead><tr><th class='text-center col-nowrap'>STT</th><th class='col-nowrap'>Mã Hàng</th><th>Tên Hàng Hóa</th><th class='col-nowrap'>ĐVT</th>" +
                      "<th class='text-end col-nowrap'>Số Lượng</th><th class='text-end col-nowrap'>Đơn Giá (VND)</th>" +
                      (d.Nhap ? "<th class='text-center col-nowrap'>Hạn Dùng Lô</th>" : "") +
                      "<th class='text-end col-nowrap'>Thành Tiền (VND)</th></tr></thead><tbody>");

            Dictionary<string, List<string>> loXuatTheoHang = null;
            if (!d.Nhap && d.ChiTietLoXuat != null && d.ChiTietLoXuat.Rows.Count > 0)
            {
                loXuatTheoHang = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
                foreach (DataRow rl in d.ChiTietLoXuat.Rows)
                {
                    string maHHLo = Convert.ToString(rl["MaHangHoa"]).Trim();
                    if (string.IsNullOrEmpty(maHHLo) || rl["HanSuDungLo"] == DBNull.Value || rl["SoLuongTru"] == DBNull.Value)
                    {
                        continue;
                    }

                    string hsdText = Convert.ToDateTime(rl["HanSuDungLo"]).ToString("dd/MM/yyyy");
                    int slTru = Convert.ToInt32(rl["SoLuongTru"]);
                    string nhanLo = "HSD " + hsdText + ": " + slTru.ToString("N0");

                    List<string> dsLo;
                    if (!loXuatTheoHang.TryGetValue(maHHLo, out dsLo))
                    {
                        dsLo = new List<string>();
                        loXuatTheoHang[maHHLo] = dsLo;
                    }
                    dsLo.Add(nhanLo);
                }
            }

            int stt = 0;
            foreach (DataRow r in d.ChiTiet.Rows)
            {
                stt++;
                string maHHDong = Convert.ToString(r["MaHangHoa"]).Trim();
                string tenHangHtml = Server.HtmlEncode(Convert.ToString(r["TenHangHoa"]));
                List<string> dsLoHang;
                if (loXuatTheoHang != null && loXuatTheoHang.TryGetValue(maHHDong, out dsLoHang) && dsLoHang.Count > 0)
                {
                    tenHangHtml += "<div class='small text-muted mt-1'><i class='fa-solid fa-layer-group me-1'></i>Lô FEFO: " +
                                   Server.HtmlEncode(string.Join(" | ", dsLoHang)) + "</div>";
                }

                sb.Append("<tr>");
                sb.Append("<td class='text-center col-nowrap tabular-nums'>" + stt + "</td>");
                sb.Append("<td class='col-nowrap fw-semibold'>" + Server.HtmlEncode(Convert.ToString(r["MaHangHoa"])) + "</td>");
                sb.Append("<td>" + tenHangHtml + "</td>");
                sb.Append("<td class='col-nowrap'>" + Server.HtmlEncode(Convert.ToString(r["DonViTinh"])) + "</td>");
                sb.Append("<td class='text-end col-nowrap tabular-nums'>" + Convert.ToInt32(r["SoLuong"]).ToString("N0") + "</td>");
                sb.Append("<td class='text-end col-nowrap tabular-nums'>" + Convert.ToDecimal(r["DonGia"]).ToString("N0") + " VND</td>");
                if (d.Nhap)
                    sb.Append("<td class='text-center col-nowrap tabular-nums'>" + (r["HanSuDungLo"] == DBNull.Value ? "-" : Convert.ToDateTime(r["HanSuDungLo"]).ToString("dd/MM/yyyy")) + "</td>");
                sb.Append("<td class='text-end fw-semibold col-nowrap tabular-nums'>" + Convert.ToDecimal(r["ThanhTien"]).ToString("N0") + " VND</td>");
                sb.Append("</tr>");
            }
            if (d.ChiTiet.Rows.Count == 0)
                sb.Append("<tr><td colspan='" + (d.Nhap ? 8 : 7) + "' class='text-center text-muted py-4'>Phiếu này chưa có chi tiết hàng hóa.</td></tr>");
            sb.Append("</tbody></table></div>");

            // Tổng tiền
            sb.Append("<div class='d-flex justify-content-end align-items-center gap-3 mt-3 pt-3 border-top'>" +
                      "<span class='text-secondary fw-semibold'>Tổng tiền thanh toán:</span>" +
                      "<span class='fs-4 fw-bold tabular-nums " + (d.Nhap ? "text-success" : "text-primary") + "'>" + d.TongTien.ToString("N0") + " VND</span></div>");

            // Chữ ký
            sb.Append("<div class='row text-center mt-5 pt-3'>" +
                      OChuKy("Người lập phiếu", d.NhanVien) +
                      OChuKy(d.Nhap ? "Người giao hàng (NCC)" : "Người nhận hàng", "") +
                      OChuKy("Thủ kho / Kế toán", "") +
                      "</div>");

            sb.Append("</div></div>");
            return sb.ToString();
        }

        private string OThongTin(string nhan, string giaTriHtml)
        {
            return "<div class='col-12 col-md-4'><div class='small text-secondary mb-1'>" + Server.HtmlEncode(nhan) +
                   "</div><div class='fw-semibold text-dark'>" + giaTriHtml + "</div></div>";
        }

        private string OChuKy(string chucDanh, string ten)
        {
            return "<div class='col-4'><div class='fw-bold small'>" + Server.HtmlEncode(chucDanh) + "</div>" +
                   "<div class='text-muted fst-italic small'>(Ký, họ tên)</div>" +
                   "<div class='sig-space'></div><div class='fw-semibold small'>" + Server.HtmlEncode(ten) + "</div></div>";
        }

        // ================= XUẤT FILE 1 PHIẾU (từ màn hình chi tiết) =================

        protected void btnXuatExcelPhieu_Click(object sender, EventArgs e)
        {
            if (!AuthHelper.RequireLogin(this))
            {
                return;
            }

            XuatPhieu(true);
        }

        protected void btnXuatWordPhieu_Click(object sender, EventArgs e)
        {
            if (!AuthHelper.RequireLogin(this))
            {
                return;
            }

            XuatPhieu(false);
        }

        private void XuatPhieu(bool excel)
        {
            try
            {
                string dangXem = Convert.ToString(ViewState["PhieuDangXem"]);
                if (dangXem.Length < 3)
                    throw new NghiepVuException("Chưa chọn phiếu nào để xuất. Hãy mở lại phiếu cần in.");

                bool nhap = dangXem.StartsWith("N:");
                string ma = dangXem.Substring(2);
                if (!MaHopLe.IsMatch(ma))
                    throw new NghiepVuException("Mã phiếu không hợp lệ.");

                PhieuData d = LayPhieu(nhap, ma);
                string tenFile = (nhap ? "PhieuNhap_" : "PhieuXuat_") + d.Ma + "_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + (excel ? ".xls" : ".doc");
                XuatFileHelper.GuiFile(Response, TaoHtmlFilePhieu(d, excel), excel ? "application/vnd.ms-excel" : "application/msword", tenFile);
            }
            catch (Exception ex)
            {
                HienThiThongBao(DatabaseHelper.LayThongBaoLoi(ex), ex is NghiepVuException ? "warning" : "danger");
            }
        }

        private string TaoHtmlFilePhieu(PhieuData d, bool excel)
        {
            SystemConfigData cfg = SystemConfigHelper.Load();
            string boPhan = LayBoPhanHienThi(cfg, d.Nhap);
            int cols = d.Nhap ? 8 : 7;
            string tieuDe = d.Nhap ? "PHIẾU NHẬP KHO" : "PHIẾU XUẤT KHO";

            StringBuilder sb = new StringBuilder();
            sb.Append(XuatFileHelper.BatDau());
            sb.Append("<table>");
            sb.Append("<tr>" + XuatFileHelper.O("lbl", XuatFileHelper.Mh(cfg.TenDonVi), cols) + "</tr>");
            sb.Append("<tr>" + XuatFileHelper.O("", "<i>" + XuatFileHelper.Mh(boPhan) + "</i>", cols) + "</tr>");
            sb.Append("<tr>" + XuatFileHelper.O("title", tieuDe, cols) + "</tr>");
            sb.Append("<tr>" + XuatFileHelper.O("sub", "Số: " + XuatFileHelper.Mh(d.Ma) + " - Ngày " + d.Ngay.ToString("dd/MM/yyyy HH:mm"), cols) + "</tr>");
            sb.Append(XuatFileHelper.DongTrong(cols));
            sb.Append(XuatFileHelper.DongTin(d.Nhap ? "Nhà cung cấp" : "Khách hàng / Đơn hàng", d.DoiTac, cols));
            sb.Append(XuatFileHelper.DongTin("Nhân viên lập phiếu", d.NhanVien, cols));
            sb.Append(XuatFileHelper.DongTin("Trạng thái thanh toán", d.TrangThai, cols));
            sb.Append(XuatFileHelper.DongTrong(cols));

            sb.Append("<tr>");
            sb.Append(XuatFileHelper.O("th", "STT", 1, "width:45px"));
            sb.Append(XuatFileHelper.O("th", "Mã hàng", 1, "width:90px"));
            sb.Append(XuatFileHelper.O("th", "Tên hàng hóa", 1, "width:240px"));
            sb.Append(XuatFileHelper.O("th", "ĐVT", 1, "width:60px"));
            sb.Append(XuatFileHelper.O("th", "Số lượng", 1, "width:80px"));
            sb.Append(XuatFileHelper.O("th", "Đơn giá (đ)", 1, "width:110px"));
            if (d.Nhap) sb.Append(XuatFileHelper.O("th", "Hạn dùng lô", 1, "width:100px"));
            sb.Append(XuatFileHelper.O("th", "Thành tiền (đ)", 1, "width:130px"));
            sb.Append("</tr>");

            int stt = 0;
            int tongSL = 0;
            foreach (DataRow r in d.ChiTiet.Rows)
            {
                stt++;
                int sl = Convert.ToInt32(r["SoLuong"]);
                tongSL += sl;
                sb.Append("<tr>");
                sb.Append(XuatFileHelper.O("b c", stt.ToString()));
                sb.Append(XuatFileHelper.O("b txt", XuatFileHelper.Mh(Convert.ToString(r["MaHangHoa"]))));
                sb.Append(XuatFileHelper.O("b", XuatFileHelper.Mh(Convert.ToString(r["TenHangHoa"]))));
                sb.Append(XuatFileHelper.O("b c", XuatFileHelper.Mh(Convert.ToString(r["DonViTinh"]))));
                sb.Append(XuatFileHelper.O("b r num", XuatFileHelper.So(excel, sl)));
                sb.Append(XuatFileHelper.O("b r num", XuatFileHelper.So(excel, Convert.ToDecimal(r["DonGia"]))));
                if (d.Nhap)
                    sb.Append(XuatFileHelper.O("b c txt", r["HanSuDungLo"] == DBNull.Value ? "-" : Convert.ToDateTime(r["HanSuDungLo"]).ToString("dd/MM/yyyy")));
                sb.Append(XuatFileHelper.O("b r num", XuatFileHelper.So(excel, Convert.ToDecimal(r["ThanhTien"]))));
                sb.Append("</tr>");
            }

            sb.Append("<tr>");
            sb.Append(XuatFileHelper.O("tot r", "TỔNG CỘNG", 4));
            sb.Append(XuatFileHelper.O("tot r num", XuatFileHelper.So(excel, tongSL)));
            sb.Append(XuatFileHelper.O("tot", "&nbsp;", d.Nhap ? 2 : 1));
            sb.Append(XuatFileHelper.O("tot r num", XuatFileHelper.So(excel, d.TongTien)));
            sb.Append("</tr>");

            sb.Append(XuatFileHelper.DongTrong(cols));
            sb.Append("<tr>" + XuatFileHelper.O("r", "<i>Ngày " + d.Ngay.Day + " tháng " + d.Ngay.Month + " năm " + d.Ngay.Year + "</i>", cols) + "</tr>");
            sb.Append(XuatFileHelper.ChuKy(d.Nhap ? new[] { 3, 3, 2 } : new[] { 2, 3, 2 },
                new[] { "Người lập phiếu", "Thủ kho", d.Nhap ? "Người giao hàng (NCC)" : "Người nhận hàng" }, d.NhanVien));
            sb.Append("</table>");
            sb.Append(XuatFileHelper.KetThuc);
            return sb.ToString();
        }

        // ================= XUẤT FILE DANH SÁCH (theo ô tick, hoặc toàn bộ kết quả lọc) =================

        protected void btnXuatExcel_Click(object sender, EventArgs e)
        {
            if (!AuthHelper.RequireLogin(this))
            {
                return;
            }

            XuatDanhSach(true);
        }

        protected void btnXuatWord_Click(object sender, EventArgs e)
        {
            if (!AuthHelper.RequireLogin(this))
            {
                return;
            }

            XuatDanhSach(false);
        }

        private void XuatDanhSach(bool excel)
        {
            try
            {
                string[] chonNhap = LayChon("chkNhap");
                string[] chonXuat = LayChon("chkXuat");
                bool coChon = chonNhap != null || chonXuat != null;

                // Có tick phiếu: chỉ xuất phần đã tick. Không tick: xuất toàn bộ kết quả đang lọc.
                DataTable dtNhap = coChon ? (chonNhap != null ? TruyVan(true, chonNhap) : null) : TruyVan(true, null);
                DataTable dtXuat = coChon ? (chonXuat != null ? TruyVan(false, chonXuat) : null) : TruyVan(false, null);

                SystemConfigData cfg = SystemConfigHelper.Load();
                const int COLS = 7;
                StringBuilder sb = new StringBuilder();
                sb.Append(XuatFileHelper.BatDau());
                sb.Append("<table>");
                sb.Append("<tr>" + XuatFileHelper.O("lbl", XuatFileHelper.Mh(cfg.TenDonVi), COLS) + "</tr>");
                string boPhan = LayBoPhanHienThi(cfg, null);
                if (!string.IsNullOrEmpty(boPhan))
                {
                    sb.Append("<tr>" + XuatFileHelper.O("", "<i>" + XuatFileHelper.Mh(boPhan) + "</i>", COLS) + "</tr>");
                }
                sb.Append("<tr>" + XuatFileHelper.O("title", "BÁO CÁO LỊCH SỬ GIAO DỊCH KHO", COLS) + "</tr>");
                sb.Append("<tr>" + XuatFileHelper.O("sub", "Ngày xuất báo cáo: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm") +
                    (coChon ? " - Chỉ gồm các phiếu đã chọn" : ""), COLS) + "</tr>");
                sb.Append(XuatFileHelper.DongTrong(COLS));

                if (dtNhap != null) ThemPhanDanhSach(sb, "1. DANH SÁCH PHIẾU NHẬP KHO", "Nhà cung cấp", dtNhap, excel, COLS);
                if (dtXuat != null) ThemPhanDanhSach(sb, "2. DANH SÁCH PHIẾU XUẤT KHO", "Khách hàng", dtXuat, excel, COLS);

                sb.Append("</table>");
                sb.Append(XuatFileHelper.KetThuc);

                string tenFile = "LichSuKho_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + (excel ? ".xls" : ".doc");
                XuatFileHelper.GuiFile(Response, sb.ToString(), excel ? "application/vnd.ms-excel" : "application/msword", tenFile);
            }
            catch (Exception ex)
            {
                HienThiThongBao(DatabaseHelper.LayThongBaoLoi(ex), ex is NghiepVuException ? "warning" : "danger");
            }
        }

        private void ThemPhanDanhSach(StringBuilder sb, string tieuDe, string nhanDoiTac, DataTable dt, bool excel, int cols)
        {
            sb.Append("<tr>" + XuatFileHelper.O("lbl", XuatFileHelper.Mh(tieuDe), cols) + "</tr>");
            sb.Append("<tr>");
            sb.Append(XuatFileHelper.O("th", "STT", 1, "width:45px"));
            sb.Append(XuatFileHelper.O("th", "Mã phiếu", 1, "width:90px"));
            sb.Append(XuatFileHelper.O("th", "Ngày", 1, "width:130px"));
            sb.Append(XuatFileHelper.O("th", XuatFileHelper.Mh(nhanDoiTac), 1, "width:200px"));
            sb.Append(XuatFileHelper.O("th", "Nhân viên lập", 1, "width:160px"));
            sb.Append(XuatFileHelper.O("th", "Thanh toán", 1, "width:110px"));
            sb.Append(XuatFileHelper.O("th", "Tổng tiền (đ)", 1, "width:130px"));
            sb.Append("</tr>");

            decimal tong = 0;
            int stt = 0;
            foreach (DataRow r in dt.Rows)
            {
                stt++;
                decimal tien = Convert.ToDecimal(r["TongTien"]);
                tong += tien;
                sb.Append("<tr>");
                sb.Append(XuatFileHelper.O("b c", stt.ToString()));
                sb.Append(XuatFileHelper.O("b c txt", XuatFileHelper.Mh(Convert.ToString(r["MaPhieu"]))));
                sb.Append(XuatFileHelper.O("b c txt", Convert.ToDateTime(r["Ngay"]).ToString("dd/MM/yyyy HH:mm")));
                sb.Append(XuatFileHelper.O("b", XuatFileHelper.Mh(Convert.ToString(r["DoiTac"]))));
                sb.Append(XuatFileHelper.O("b", XuatFileHelper.Mh(Convert.ToString(r["NhanVien"]))));
                sb.Append(XuatFileHelper.O("b c", XuatFileHelper.Mh(Convert.ToString(r["TrangThaiThanhToan"]))));
                sb.Append(XuatFileHelper.O("b r num", XuatFileHelper.So(excel, tien)));
                sb.Append("</tr>");
            }

            if (dt.Rows.Count == 0)
            {
                sb.Append("<tr>" + XuatFileHelper.O("b c", "<i>(Không có dữ liệu)</i>", cols) + "</tr>");
            }
            else
            {
                sb.Append("<tr>");
                sb.Append(XuatFileHelper.O("tot r", "TỔNG CỘNG (" + dt.Rows.Count + " phiếu)", cols - 1));
                sb.Append(XuatFileHelper.O("tot r num", XuatFileHelper.So(excel, tong)));
                sb.Append("</tr>");
            }
            sb.Append(XuatFileHelper.DongTrong(cols));
        }

        // ================= TIỆN ÍCH GIAO DIỆN =================

        // Chỉ ẩn/hiện bằng CSS để lưới dữ liệu và ô tick giữ nguyên trạng thái
        private void ChuyenCheDo(bool chiTiet)
        {
            pnlDanhSach.Style["display"] = chiTiet ? "none" : "block";
            pnlCongCu.Style["display"] = chiTiet ? "none" : "flex";
            pnlChiTiet.Style["display"] = chiTiet ? "block" : "none";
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

            lblThongBao.Text = "<div class='alert alert-" + type + " alert-dismissible fade show d-flex align-items-start shadow-sm' role='alert'>" +
                               "<i class='fa-solid " + icon + " me-2 mt-1'></i><div>" + Server.HtmlEncode(message) + "</div>" +
                               "<button type='button' class='btn-close' data-bs-dismiss='alert' aria-label='Close'></button>" +
                               "</div>";
        }
    }
}
