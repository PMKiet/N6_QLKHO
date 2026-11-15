using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace N6_QLKHO
{
    public partial class QuanLyTaiKhoan : System.Web.UI.Page
    {
        // =====================================================================
        // 1. KHAI BÁO HẰNG SỐ VÀ BIỂU THỨC CHÍNH QUY (REGEX)
        // =====================================================================
        private const string ChucVuQuanLy = "Quản lý";
        private const string ChucVuNhanVien = "Nhân viên";

        // Regex kiểm tra Mã nhân viên: chỉ gồm chữ, số, gạch dưới, tối đa 10 ký tự
        private static readonly Regex RegexMa = new Regex(@"^[A-Za-z0-9_]{1,10}$");

        // Regex kiểm tra Tên đăng nhập: 3-50 ký tự, không dấu, có thể chứa dấu chấm/gạch dưới
        private static readonly Regex RegexTenDN = new Regex(@"^[A-Za-z0-9_.]{3,50}$");

        // Regex kiểm tra Số điện thoại: bắt buộc bắt đầu bằng số 0 và có từ 10 đến 11 chữ số (tuyệt đối không chứa chữ cái)
        private static readonly Regex RegexSDT = new Regex(@"^0\d{9,10}$");

        // =====================================================================
        // 2. SỰ KIỆN VÒNG ĐỜI TRANG & KIỂM TRA PHÂN QUYỀN SERVER-SIDE
        // =====================================================================
        protected void Page_Load(object sender, EventArgs e)
        {
            AuthHelper.SetNoCache(Response);

            if (!KiemTraQuyenAdmin())
            {
                return;
            }

            // Chỉ nạp dữ liệu danh sách vào lần đầu tiên tải trang (tránh load lại khi bấm nút)
            if (!IsPostBack)
            {
                LoadData();
            }
        }

        /// <summary>
        /// Kiểm tra chặt chẽ quyền ADMIN ở phía Server cho cả GET và POST.
        /// Nếu là NHÂN VIÊN -> ẩn toàn bộ nội dung quản trị và hiển thị thông báo cấm truy cập.
        /// </summary>
        private bool KiemTraQuyenAdmin()
        {
            if (!AuthHelper.RequireLogin(this))
            {
                return false;
            }

            if (!AuthHelper.IsAdmin())
            {
                if (pnlNoiDungQuanTri != null) pnlNoiDungQuanTri.Visible = false;
                if (pnlCamTruyCap != null) pnlCamTruyCap.Visible = true;
                ShowMessage(AuthHelper.AccessDeniedMessage, false);
                return false;
            }

            if (pnlNoiDungQuanTri != null) pnlNoiDungQuanTri.Visible = true;
            if (pnlCamTruyCap != null) pnlCamTruyCap.Visible = false;
            return true;
        }

        /// <summary>
        /// Kiểm tra trạng thái khóa của một dòng tài khoản trên GridView.
        /// </summary>
        protected bool IsAccountLocked(object matKhauObj, object chucVuObj)
        {
            return AuthHelper.IsLocked(Convert.ToString(matKhauObj), Convert.ToString(chucVuObj));
        }

        // =====================================================================
        // 3. CÁC HÀM TIỆN ÍCH DÙNG CHUNG (HELPER FUNCTIONS)
        // =====================================================================

        // Hàm rút gọn thực thi truy vấn trả về một giá trị duy nhất (Ví dụ: đếm số lượng COUNT(*))
        private int Count(string sql, params SqlParameter[] ps)
        {
            object val = DatabaseHelper.ExecuteScalar(sql, ps);
            if (val == null || val == DBNull.Value) return 0;
            return Convert.ToInt32(val);
        }

        // Hàm rút gọn tạo tham số SQL để phòng chống lỗi SQL Injection
        private static SqlParameter P(string name, SqlDbType type, int size, object value)
        {
            var p = new SqlParameter(name, type, size);
            p.Value = value ?? DBNull.Value;
            return p;
        }

        // Hàm mã hóa mật khẩu người dùng sang định dạng MD5 trước khi lưu vào CSDL
        private static string Md5(string input)
        {
            using (var md5 = MD5.Create())
            {
                byte[] hash = md5.ComputeHash(Encoding.UTF8.GetBytes(input));
                var sb = new StringBuilder();
                foreach (byte b in hash) sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }

        // =====================================================================
        // 3.1. HÀM HỖ TRỢ MỞ / ĐÓNG FORM (MODAL) VÀ THÔNG BÁO
        // =====================================================================
        // Chạy script sau khi trang tải xong (kể cả thư viện Bootstrap nằm cuối trang)
        private void ChayScriptSauKhiTaiTrang(string key, string js)
        {
            string script = "window.addEventListener('load', function () {" + js + "});";
            ScriptManager.RegisterStartupScript(this, GetType(), key, script, true);
        }

        // Mở form (modal) theo id
        private void MoModal(string modalId)
        {
            ChayScriptSauKhiTaiTrang("show_" + modalId,
                "var el = document.getElementById('" + modalId + "');" +
                "if (el && window.bootstrap) { new bootstrap.Modal(el).show(); }");
        }

        // Đóng form (modal) theo id - an toàn kể cả khi form chưa từng được mở
        private void DongModal(string modalId)
        {
            ChayScriptSauKhiTaiTrang("hide_" + modalId,
                "var el = document.getElementById('" + modalId + "');" +
                "if (el && window.bootstrap) { var m = bootstrap.Modal.getInstance(el); if (m) { m.hide(); } }");
        }

        // Hiển thị thông báo trạng thái (thành công hoặc lỗi) ở đầu trang
        private void ShowMessage(string text, bool ok)
        {
            lblThongBao.Text = Server.HtmlEncode(text);
            lblThongBao.CssClass = "d-block mb-3 alert " + (ok ? "alert-success" : "alert-danger");
            lblThongBao.Visible = true;
        }

        // Hiển thị lỗi ngay trong form và mở lại form để người dùng sửa tiếp
        private void LoiTrongModal(Label lbl, string text, string modalId)
        {
            lbl.Text = Server.HtmlEncode(text);
            MoModal(modalId);
        }

        // =====================================================================
        // 4. XỬ LÝ VÀ GHI LOG NGOẠI LỆ (EXCEPTION HANDLING)
        // =====================================================================
        // Chuyển đổi các mã lỗi hệ thống/SQL khó hiểu thành thông báo thân thiện cho người dùng
        private string DescribeError(Exception ex, string hanhDong)
        {
            System.Diagnostics.Trace.TraceError("[QuanLyTaiKhoan] Lỗi khi " + hanhDong + ": " + ex);

            var sqlEx = ex as SqlException;
            if (sqlEx != null)
            {
                switch (sqlEx.Number)
                {
                    case 547: // Vi phạm ràng buộc khóa ngoại (Foreign Key Constraint)
                        return "Không thể " + hanhDong + ": dữ liệu đang được sử dụng ở nơi khác (đã lập phiếu nhập hoặc phiếu xuất).";
                    case 2627:
                    case 2601: // Vi phạm khóa chính hoặc UNIQUE (trùng mã / trùng tên đăng nhập)
                        return "Không thể " + hanhDong + ": mã nhân viên hoặc tên đăng nhập đã tồn tại.";
                    case 515: // Chèn giá trị NULL vào cột bắt buộc NOT NULL
                        return "Không thể " + hanhDong + ": còn thiếu thông tin bắt buộc.";
                    case 8152:
                    case 2628: // Dữ liệu nhập vào vượt quá độ dài cho phép của cột
                        return "Không thể " + hanhDong + ": có thông tin nhập quá dài.";
                    case 1205: // Lỗi kẹt dòng (Deadlock)
                        return "Hệ thống đang bận, vui lòng thử lại sau vài giây.";
                    case -2: // Timeout kết nối CSDL
                        return "Máy chủ phản hồi quá lâu, vui lòng thử lại.";
                    case 4060: // Không tìm thấy hoặc không mở được Database
                        return "Không mở được cơ sở dữ liệu N6_QLKHOVATTU. Hãy kiểm tra tên database trong Web.config.";
                    case 18456: // Lỗi đăng nhập SQL Server (sai tài khoản/mật khẩu SQL)
                        return "Đăng nhập SQL Server thất bại. Hãy kiểm tra tài khoản trong chuỗi kết nối.";
                    case -1:
                    case 2:
                    case 53:
                    case 1231: // Lỗi mất kết nối tới máy chủ chứa SQL Server
                        return "Không kết nối được SQL Server. Hãy kiểm tra dịch vụ SQL Server và Web.config.";
                    default:
                        return "Lỗi cơ sở dữ liệu khi " + hanhDong + " (mã " + sqlEx.Number + ").";
                }
            }

            if (ex is InvalidOperationException)
                return "Không thể kết nối cơ sở dữ liệu. Vui lòng kiểm tra chuỗi kết nối trong Web.config.";

            return "Đã xảy ra lỗi không mong muốn khi " + hanhDong + ". Vui lòng thử lại.";
        }

        // =====================================================================
        // 5. KIỂM TRA TÍNH HỢP LỆ DỮ LIỆU ĐẦU VÀO (VALIDATION)
        // =====================================================================
        // Kiểm tra toàn bộ thông tin trên form trước khi thực hiện thêm mới hoặc cập nhật
        private string ValidateInput(bool isEdit, string ma, string tenDN, string mk,
                                   string hoTen, string sdt, string diaChi, string chucVu)
        {
            // Kiểm tra các trường bắt buộc không được bỏ trống
            if (ma.Length == 0 || tenDN.Length == 0 || hoTen.Length == 0 || sdt.Length == 0 || diaChi.Length == 0)
                return "Vui lòng nhập đầy đủ thông tin.";

            // Kiểm tra định dạng Mã nhân viên bằng Regex
            if (!RegexMa.IsMatch(ma))
                return "Mã nhân viên chỉ gồm chữ, số hoặc dấu gạch dưới, tối đa 10 ký tự.";

            // Kiểm tra định dạng Tên đăng nhập bằng Regex
            if (!RegexTenDN.IsMatch(tenDN))
                return "Tên đăng nhập gồm 3 đến 50 ký tự, chỉ dùng chữ không dấu, số, dấu chấm hoặc gạch dưới.";

            // Khi thêm mới thì mật khẩu không được để trống
            if (!isEdit && mk.Length == 0)
                return "Vui lòng nhập mật khẩu.";

            // Kiểm tra độ dài mật khẩu nếu có nhập
            if (mk.Length > 0 && (mk.Length < 6 || mk.Length > 50))
                return "Mật khẩu phải từ 6 đến 50 ký tự.";

            // Kiểm tra độ dài họ tên tối đa
            if (hoTen.Length > 100)
                return "Họ tên tối đa 100 ký tự.";

            // Kiểm tra tính hợp lệ của Số điện thoại (bắt buộc bắt đầu bằng 0, chỉ chứa số)
            if (!RegexSDT.IsMatch(sdt))
                return "Số điện thoại phải bắt đầu bằng 0 và gồm đúng 10 hoặc 11 chữ số (không chứa chữ cái).";

            // Kiểm tra độ dài địa chỉ tối đa
            if (diaChi.Length > 255)
                return "Địa chỉ tối đa 255 ký tự.";

            // Kiểm tra giá trị chức vụ hợp lệ
            if (chucVu != ChucVuQuanLy && chucVu != ChucVuNhanVien)
                return "Chức vụ không hợp lệ.";

            return null; // Trả về null nghĩa là dữ liệu hoàn toàn hợp lệ
        }

        // =====================================================================
        // 6. HIỂN THỊ VÀ TÌM KIẾM DỮ LIỆU (READ)
        // =====================================================================
        // Tải danh sách người dùng lên GridView (có hỗ trợ lọc theo từ khóa tìm kiếm)
        private void LoadData()
        {
            if (!KiemTraQuyenAdmin()) return;

            try
            {
                string kw = txtTimKiem.Text.Trim();
                string sql = "SELECT MaNhanVien, TenDangNhap, MatKhau, HoTen, SoDienThoai, DiaChi, ChucVu FROM NguoiDung";
                DataTable dt;

                if (kw.Length > 0)
                {
                    // Lọc và bảo mật chuỗi tìm kiếm chống lỗi ký tự đặc biệt trong lệnh LIKE
                    string safe = kw.Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]");
                    sql += " WHERE MaNhanVien LIKE @kw OR TenDangNhap LIKE @kw OR HoTen LIKE @kw OR SoDienThoai LIKE @kw ORDER BY MaNhanVien";
                    dt = DatabaseHelper.ExecuteQuery(sql, new SqlParameter[] { P("@kw", SqlDbType.NVarChar, 120, "%" + safe + "%") });
                }
                else
                {
                    sql += " ORDER BY MaNhanVien";
                    dt = DatabaseHelper.ExecuteQuery(sql);
                }

                gvNguoiDung.DataSource = dt;
                gvNguoiDung.DataBind();
            }
            catch (Exception ex)
            {
                gvNguoiDung.DataSource = null;
                gvNguoiDung.DataBind();
                ShowMessage(DescribeError(ex, "tải danh sách tài khoản"), false);
            }
        }

        // Xóa trắng các ô nhập liệu trong form thêm tài khoản
        private void ClearFormThem()
        {
            txtMaNV.Text = txtTenDN.Text = txtMatKhau.Text = txtHoTen.Text = txtSDT.Text = txtDiaChi.Text = "";
            ddlChucVu.SelectedIndex = 0;
        }

        // =====================================================================
        // 7. CÁC SỰ KIỆN TƯƠNG TÁC GIAO DIỆN (UI EVENTS)
        // =====================================================================

        // Sự kiện bấm nút Tìm kiếm
        protected void btnTimKiem_Click(object sender, EventArgs e)
        {
            if (!KiemTraQuyenAdmin()) return;
            LoadData();
        }

        // Sự kiện điều hướng các thao tác trên từng dòng của GridView (Sửa, Khóa/Mở khóa, Đặt lại mật khẩu, Xóa)
        protected void gvNguoiDung_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (!KiemTraQuyenAdmin()) return;

            string ma = Convert.ToString(e.CommandArgument).Trim();
            if (string.IsNullOrWhiteSpace(ma))
            {
                ShowMessage("Không xác định được tài khoản cần thao tác.", false);
                return;
            }

            switch (e.CommandName)
            {
                case "Sua": MoFormSua(ma); break;
                case "KhoaMoKhoa": KhoaMoKhoaTaiKhoan(ma); break;
                case "DatLai": DatLaiMatKhau(ma); break;
                case "Xoa": XoaTaiKhoan(ma); break;
            }
        }

        // =====================================================================
        // 8. CHỨC NĂNG SỬA TÀI KHOẢN (BẤM ICON BÚT XANH -> MỞ FORM SỬA)
        // =====================================================================
        // Đọc thông tin tài khoản từ CSDL đổ vào form sửa. Trả về false nếu tài khoản không còn tồn tại.
        private bool NapDuLieuFormSua(string ma)
        {
            if (!KiemTraQuyenAdmin()) return false;

            DataTable dt = DatabaseHelper.ExecuteQuery(
                "SELECT TenDangNhap, HoTen, SoDienThoai, DiaChi, ChucVu FROM NguoiDung WHERE MaNhanVien = @ma",
                new SqlParameter[] { P("@ma", SqlDbType.VarChar, 10, ma) });

            if (dt.Rows.Count == 0) return false;

            DataRow r = dt.Rows[0];
            hfMaGoc.Value = ma;
            txtSuaMaNV.Text = ma;
            txtSuaTenDN.Text = Convert.ToString(r["TenDangNhap"]).Trim();
            txtSuaMatKhau.Text = ""; // Để trống (không nhập nghĩa là giữ nguyên mật khẩu cũ)
            txtSuaHoTen.Text = Convert.ToString(r["HoTen"]).Trim();
            txtSuaSDT.Text = Convert.ToString(r["SoDienThoai"]).Trim();
            txtSuaDiaChi.Text = Convert.ToString(r["DiaChi"]).Trim();

            string cv = AuthHelper.StripLockPrefix(Convert.ToString(r["ChucVu"]));
            ddlSuaChucVu.ClearSelection();
            ddlSuaChucVu.SelectedValue = ddlSuaChucVu.Items.FindByValue(cv) != null ? cv : ChucVuNhanVien;
            return true;
        }

        // Mở form sửa với dữ liệu của tài khoản được chọn
        private void MoFormSua(string ma)
        {
            if (!KiemTraQuyenAdmin()) return;

            try
            {
                if (!NapDuLieuFormSua(ma))
                {
                    ShowMessage("Tài khoản " + ma + " không còn tồn tại (có thể đã bị xoá).", false);
                    LoadData();
                    return;
                }

                MoModal("modalSuaTK");
            }
            catch (Exception ex)
            {
                ShowMessage(DescribeError(ex, "mở thông tin tài khoản"), false);
            }
        }

        // Nút Làm mới trong form sửa: nạp lại dữ liệu gốc từ CSDL
        protected void btnLamMoiSua_Click(object sender, EventArgs e)
        {
            if (!KiemTraQuyenAdmin()) return;

            string ma = hfMaGoc.Value.Trim();
            try
            {
                if (!NapDuLieuFormSua(ma))
                {
                    DongModal("modalSuaTK");
                    ShowMessage("Tài khoản " + ma + " không còn tồn tại (có thể đã bị xoá).", false);
                    LoadData();
                    return;
                }

                MoModal("modalSuaTK"); // Giữ form mở để tiếp tục chỉnh sửa
            }
            catch (Exception ex)
            {
                LoiTrongModal(lblLoiSua, DescribeError(ex, "làm mới thông tin tài khoản"), "modalSuaTK");
            }
        }

        // Nút Lưu Thay Đổi trong form sửa
        protected void btnLuuSua_Click(object sender, EventArgs e)
        {
            if (!KiemTraQuyenAdmin()) return;

            string ma = hfMaGoc.Value.Trim();
            string tenDN = txtSuaTenDN.Text.Trim();
            string mk = txtSuaMatKhau.Text;
            string hoTen = txtSuaHoTen.Text.Trim();
            string sdt = txtSuaSDT.Text.Trim();
            string diaChi = txtSuaDiaChi.Text.Trim();
            string chucVu = ddlSuaChucVu.SelectedValue;

            if (ma.Length == 0)
            {
                ShowMessage("Không xác định được tài khoản cần cập nhật.", false);
                return;
            }

            // Bước kiểm tra định dạng dữ liệu đầu vào
            string loi = ValidateInput(true, ma, tenDN, mk, hoTen, sdt, diaChi, chucVu);
            if (loi != null)
            {
                LoiTrongModal(lblLoiSua, loi, "modalSuaTK");
                return;
            }

            try
            {
                DataTable cu = DatabaseHelper.ExecuteQuery(
                    "SELECT TenDangNhap, MatKhau, ChucVu FROM NguoiDung WHERE MaNhanVien = @ma",
                    new SqlParameter[] { P("@ma", SqlDbType.VarChar, 10, ma) });

                if (cu.Rows.Count == 0)
                {
                    LoadData();
                    DongModal("modalSuaTK");
                    ShowMessage("Tài khoản " + ma + " không còn tồn tại nên không thể cập nhật.", false);
                    return;
                }

                string matKhauCu = Convert.ToString(cu.Rows[0]["MatKhau"]);
                string chucVuCu = AuthHelper.StripLockPrefix(Convert.ToString(cu.Rows[0]["ChucVu"]));
                bool dangBiKhoa = AuthHelper.IsLocked(matKhauCu, Convert.ToString(cu.Rows[0]["ChucVu"]));

                // Kiểm tra trùng lặp tên đăng nhập với các tài khoản khác
                int trungTen = Count(
                    "SELECT COUNT(*) FROM NguoiDung WHERE TenDangNhap = @tdn AND MaNhanVien <> @ma",
                    P("@tdn", SqlDbType.VarChar, 50, tenDN), P("@ma", SqlDbType.VarChar, 10, ma));
                if (trungTen > 0)
                {
                    LoiTrongModal(lblLoiSua, "Tên đăng nhập \"" + tenDN + "\" đã tồn tại.", "modalSuaTK");
                    return;
                }

                // Ràng buộc an toàn: Không cho phép hạ chức vụ nếu đó là tài khoản Quản lý duy nhất còn lại
                if (chucVu != ChucVuQuanLy && AuthHelper.IsAdminRole(chucVuCu))
                {
                    if (Count("SELECT COUNT(*) FROM NguoiDung WHERE ChucVu = @cv", P("@cv", SqlDbType.NVarChar, 50, ChucVuQuanLy)) <= 1)
                    {
                        LoiTrongModal(lblLoiSua, "Không thể đổi chức vụ: hệ thống phải còn ít nhất một tài khoản Quản lý.", "modalSuaTK");
                        return;
                    }
                }

                // Xây dựng câu lệnh SQL cập nhật (nếu có nhập mật khẩu mới thì cập nhật luôn mật khẩu và giữ nguyên trạng thái khóa nếu đang khóa)
                string sql = "UPDATE NguoiDung SET TenDangNhap=@tdn, HoTen=@ht, SoDienThoai=@sdt, DiaChi=@dc, ChucVu=@cv"
                           + (mk.Length > 0 ? ", MatKhau=@mk" : "") + " WHERE MaNhanVien=@ma";

                var ps = new List<SqlParameter>
                {
                    P("@tdn", SqlDbType.VarChar, 50, tenDN),
                    P("@ht", SqlDbType.NVarChar, 100, hoTen),
                    P("@sdt", SqlDbType.VarChar, 15, sdt),
                    P("@dc", SqlDbType.NVarChar, 255, diaChi),
                    P("@cv", SqlDbType.NVarChar, 50, chucVu),
                    P("@ma", SqlDbType.VarChar, 10, ma)
                };
                if (mk.Length > 0)
                {
                    string mkLuu = (dangBiKhoa ? AuthHelper.LockPrefix : string.Empty) + Md5(mk);
                    ps.Add(P("@mk", SqlDbType.VarChar, 255, mkLuu));
                }

                int n = DatabaseHelper.ExecuteNonQuery(sql, ps.ToArray());

                LoadData();
                DongModal("modalSuaTK");
                if (n == 0)
                    ShowMessage("Tài khoản " + ma + " không còn tồn tại nên không thể cập nhật.", false);
                else
                    ShowMessage("Đã cập nhật tài khoản " + ma + ".", true);
            }
            catch (Exception ex)
            {
                LoiTrongModal(lblLoiSua, DescribeError(ex, "cập nhật tài khoản"), "modalSuaTK");
            }
        }

        // =====================================================================
        // 8.1. CHỨC NĂNG KHÓA / MỞ KHÓA TÀI KHOẢN (LOCK / UNLOCK ACCOUNT)
        // =====================================================================
        // Sử dụng tiền tố [LOCKED] trên cột MatKhau để tương thích 100% với bảng NguoiDung hiện tại mà không cần ALTER TABLE
        private void KhoaMoKhoaTaiKhoan(string ma)
        {
            if (!KiemTraQuyenAdmin()) return;

            try
            {
                DataTable dt = DatabaseHelper.ExecuteQuery(
                    "SELECT MaNhanVien, TenDangNhap, MatKhau, ChucVu FROM NguoiDung WHERE MaNhanVien = @ma",
                    new SqlParameter[] { P("@ma", SqlDbType.VarChar, 10, ma) });

                if (dt.Rows.Count == 0)
                {
                    ShowMessage("Tài khoản " + ma + " không còn tồn tại.", false);
                    LoadData();
                    return;
                }

                DataRow row = dt.Rows[0];
                string tenDN = Convert.ToString(row["TenDangNhap"]).Trim();
                string matKhauHienTai = Convert.ToString(row["MatKhau"]);
                string chucVuHienTai = Convert.ToString(row["ChucVu"]).Trim();
                string chucVuSach = AuthHelper.StripLockPrefix(chucVuHienTai);
                bool dangKhoa = AuthHelper.IsLocked(matKhauHienTai, chucVuHienTai);

                if (!dangKhoa)
                {
                    // Chuẩn bị KHÓA tài khoản
                    string currentMaNV = Convert.ToString(Session["MaNhanVien"]).Trim();
                    string currentTenDN = Convert.ToString(Session["TenDangNhap"]).Trim();

                    if ((!string.IsNullOrEmpty(currentMaNV) && string.Equals(ma, currentMaNV, StringComparison.OrdinalIgnoreCase)) ||
                        (!string.IsNullOrEmpty(currentTenDN) && string.Equals(tenDN, currentTenDN, StringComparison.OrdinalIgnoreCase)))
                    {
                        ShowMessage("Không thể khóa tài khoản đang đăng nhập.", false);
                        return;
                    }

                    // Không cho phép khóa tài khoản Quản lý duy nhất còn hoạt động
                    if (AuthHelper.IsAdminRole(chucVuSach))
                    {
                        int soAdminHoatDong = Count(
                            "SELECT COUNT(*) FROM NguoiDung WHERE ChucVu = @cv AND MatKhau NOT LIKE '[[]LOCKED]%' AND MatKhau NOT LIKE '[[]KHOA]%' AND MaNhanVien <> @ma",
                            P("@cv", SqlDbType.NVarChar, 50, ChucVuQuanLy),
                            P("@ma", SqlDbType.VarChar, 10, ma));

                        if (soAdminHoatDong < 1)
                        {
                            ShowMessage("Không thể khóa: hệ thống phải còn ít nhất một tài khoản Quản lý đang hoạt động.", false);
                            return;
                        }
                    }

                    string matKhauKhoa = AuthHelper.LockPrefix + AuthHelper.StripLockPrefix(matKhauHienTai);
                    DatabaseHelper.ExecuteNonQuery(
                        "UPDATE NguoiDung SET MatKhau = @mk, ChucVu = @cv WHERE MaNhanVien = @ma",
                        new SqlParameter[]
                        {
                            P("@mk", SqlDbType.VarChar, 255, matKhauKhoa),
                            P("@cv", SqlDbType.NVarChar, 50, chucVuSach),
                            P("@ma", SqlDbType.VarChar, 10, ma)
                        });

                    ShowMessage("Đã khóa tài khoản " + ma + " (" + tenDN + ").", true);
                }
                else
                {
                    // Chuẩn bị MỞ KHÓA tài khoản
                    string matKhauMo = AuthHelper.StripLockPrefix(matKhauHienTai);
                    if (string.IsNullOrEmpty(matKhauMo))
                    {
                        matKhauMo = Md5("123456");
                    }

                    DatabaseHelper.ExecuteNonQuery(
                        "UPDATE NguoiDung SET MatKhau = @mk, ChucVu = @cv WHERE MaNhanVien = @ma",
                        new SqlParameter[]
                        {
                            P("@mk", SqlDbType.VarChar, 255, matKhauMo),
                            P("@cv", SqlDbType.NVarChar, 50, chucVuSach),
                            P("@ma", SqlDbType.VarChar, 10, ma)
                        });

                    ShowMessage("Đã mở khóa tài khoản " + ma + " (" + tenDN + ").", true);
                }

                LoadData();
            }
            catch (Exception ex)
            {
                ShowMessage(DescribeError(ex, "thay đổi trạng thái khóa tài khoản"), false);
            }
        }

        // =====================================================================
        // 9. CHỨC NĂNG ĐẶT LẠI MẬT KHẨU (RESET PASSWORD)
        // =====================================================================
        // Đặt lại mật khẩu mặc định của một tài khoản về chuỗi "123456" (đã mã hóa MD5)
        private void DatLaiMatKhau(string ma)
        {
            if (!KiemTraQuyenAdmin()) return;

            try
            {
                DataTable dt = DatabaseHelper.ExecuteQuery(
                    "SELECT MatKhau, ChucVu FROM NguoiDung WHERE MaNhanVien = @ma",
                    new SqlParameter[] { P("@ma", SqlDbType.VarChar, 10, ma) });

                if (dt.Rows.Count == 0)
                {
                    ShowMessage("Tài khoản " + ma + " không còn tồn tại.", false);
                    LoadData();
                    return;
                }

                bool dangKhoa = AuthHelper.IsLocked(
                    Convert.ToString(dt.Rows[0]["MatKhau"]),
                    Convert.ToString(dt.Rows[0]["ChucVu"]));

                string mkMoi = (dangKhoa ? AuthHelper.LockPrefix : string.Empty) + Md5("123456");

                int n = DatabaseHelper.ExecuteNonQuery(
                    "UPDATE NguoiDung SET MatKhau = @mk WHERE MaNhanVien = @ma",
                    new SqlParameter[] {
                        P("@mk", SqlDbType.VarChar, 255, mkMoi),
                        P("@ma", SqlDbType.VarChar, 10, ma)
                    });

                LoadData();
                if (n == 0)
                    ShowMessage("Tài khoản " + ma + " không còn tồn tại.", false);
                else
                    ShowMessage("Đã đặt lại mật khẩu của " + ma + " về 123456.", true);
            }
            catch (Exception ex)
            {
                ShowMessage(DescribeError(ex, "đặt lại mật khẩu"), false);
            }
        }

        // =====================================================================
        // 10. CHỨC NĂNG XÓA TÀI KHOẢN (DELETE)
        // =====================================================================
        // Xóa một tài khoản khỏi hệ thống (có kiểm tra an toàn: không được xóa chính mình, phải còn ít nhất 1 Quản lý)
        private void XoaTaiKhoan(string ma)
        {
            if (!KiemTraQuyenAdmin()) return;

            try
            {
                DataTable dt = DatabaseHelper.ExecuteQuery(
                    "SELECT TenDangNhap, ChucVu FROM NguoiDung WHERE MaNhanVien = @ma",
                    new SqlParameter[] { P("@ma", SqlDbType.VarChar, 10, ma) });

                if (dt.Rows.Count == 0)
                {
                    ShowMessage("Tài khoản " + ma + " không còn tồn tại (có thể đã bị xoá).", false);
                    LoadData();
                    return;
                }

                string tenDN = Convert.ToString(dt.Rows[0]["TenDangNhap"]).Trim();
                string chucVu = AuthHelper.StripLockPrefix(Convert.ToString(dt.Rows[0]["ChucVu"]));

                // Kiểm tra ràng buộc 1: Không cho phép tự xóa tài khoản đang đăng nhập
                string currentMaNV = Convert.ToString(Session["MaNhanVien"]).Trim();
                string currentTenDN = Convert.ToString(Session["TenDangNhap"]).Trim();
                if ((!string.IsNullOrEmpty(currentMaNV) && string.Equals(ma, currentMaNV, StringComparison.OrdinalIgnoreCase)) ||
                    (!string.IsNullOrEmpty(currentTenDN) && string.Equals(tenDN, currentTenDN, StringComparison.OrdinalIgnoreCase)))
                {
                    ShowMessage("Không thể xoá tài khoản đang đăng nhập.", false);
                    return;
                }

                // Kiểm tra ràng buộc 2: Hệ thống bắt buộc phải còn duy trì ít nhất một tài khoản Quản lý
                if (AuthHelper.IsAdminRole(chucVu) &&
                    Count("SELECT COUNT(*) FROM NguoiDung WHERE ChucVu = @cv", P("@cv", SqlDbType.NVarChar, 50, ChucVuQuanLy)) <= 1)
                {
                    ShowMessage("Không thể xoá: hệ thống phải còn ít nhất một tài khoản Quản lý.", false);
                    return;
                }

                int n = DatabaseHelper.ExecuteNonQuery(
                    "DELETE FROM NguoiDung WHERE MaNhanVien = @ma",
                    new SqlParameter[] { P("@ma", SqlDbType.VarChar, 10, ma) });

                if (n == 0)
                    ShowMessage("Tài khoản " + ma + " không còn tồn tại.", false);
                else
                    ShowMessage("Đã xoá tài khoản " + ma + ".", true);

                LoadData();
            }
            catch (Exception ex)
            {
                ShowMessage(DescribeError(ex, "xoá tài khoản"), false);
            }
        }

        // =====================================================================
        // 11. CHỨC NĂNG THÊM TÀI KHOẢN MỚI
        // =====================================================================
        // Nút Lưu Tài Khoản trong form thêm
        protected void btnLuu_Click(object sender, EventArgs e)
        {
            if (!KiemTraQuyenAdmin()) return;
            string ma = txtMaNV.Text.Trim();
            string tenDN = txtTenDN.Text.Trim();
            string mk = txtMatKhau.Text;
            string hoTen = txtHoTen.Text.Trim();
            string sdt = txtSDT.Text.Trim();
            string diaChi = txtDiaChi.Text.Trim();
            string chucVu = ddlChucVu.SelectedValue;

            // Bước kiểm tra định dạng dữ liệu đầu vào
            string loi = ValidateInput(false, ma, tenDN, mk, hoTen, sdt, diaChi, chucVu);
            if (loi != null)
            {
                LoiTrongModal(lblLoiThem, loi, "modalThemTK");
                return;
            }

            try
            {
                // Kiểm tra trùng Mã nhân viên
                if (Count("SELECT COUNT(*) FROM NguoiDung WHERE MaNhanVien = @ma", P("@ma", SqlDbType.VarChar, 10, ma)) > 0)
                {
                    LoiTrongModal(lblLoiThem, "Mã nhân viên \"" + ma + "\" đã tồn tại.", "modalThemTK");
                    return;
                }

                // Kiểm tra trùng Tên đăng nhập
                if (Count("SELECT COUNT(*) FROM NguoiDung WHERE TenDangNhap = @tdn", P("@tdn", SqlDbType.VarChar, 50, tenDN)) > 0)
                {
                    LoiTrongModal(lblLoiThem, "Tên đăng nhập \"" + tenDN + "\" đã tồn tại.", "modalThemTK");
                    return;
                }

                DatabaseHelper.ExecuteNonQuery(
                    "INSERT INTO NguoiDung (MaNhanVien, TenDangNhap, MatKhau, HoTen, SoDienThoai, DiaChi, ChucVu) " +
                    "VALUES (@ma, @tdn, @mk, @ht, @sdt, @dc, @cv)",
                    new SqlParameter[] {
                        P("@ma", SqlDbType.VarChar, 10, ma),
                        P("@tdn", SqlDbType.VarChar, 50, tenDN),
                        P("@mk", SqlDbType.VarChar, 255, Md5(mk)),
                        P("@ht", SqlDbType.NVarChar, 100, hoTen),
                        P("@sdt", SqlDbType.VarChar, 15, sdt),
                        P("@dc", SqlDbType.NVarChar, 255, diaChi),
                        P("@cv", SqlDbType.NVarChar, 50, chucVu)
                    });

                ClearFormThem();
                LoadData();
                DongModal("modalThemTK");
                ShowMessage("Đã thêm tài khoản " + ma + ".", true);
            }
            catch (Exception ex)
            {
                LoiTrongModal(lblLoiThem, DescribeError(ex, "thêm tài khoản"), "modalThemTK");
            }
        }
    }
}
