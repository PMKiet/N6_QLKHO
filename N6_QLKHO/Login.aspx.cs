using System;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.UI;

namespace N6_QLKHO
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            AuthHelper.SetNoCache(Response);

            if (!IsPostBack)
            {
                if (Request.QueryString["logout"] == "1")
                {
                    AuthHelper.Logout(Context);
                }

                if (Request.QueryString["locked"] == "1")
                {
                    HienThiThongBao(AuthHelper.AccountLockedMessage, "danger");
                }
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string user = txtTenDangNhap.Text.Trim();
            string pass = txtMatKhau.Text.Trim();

            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
            {
                HienThiThongBao("Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu!", "danger");
                return;
            }

            try
            {
                string query = "SELECT MaNhanVien, TenDangNhap, MatKhau, HoTen, ChucVu FROM NguoiDung WHERE TenDangNhap = @User";
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@User", user)
                };

                DataTable dt = DatabaseHelper.ExecuteQuery(query, parameters);

                if (dt.Rows.Count == 0)
                {
                    HienThiThongBao("Tên đăng nhập hoặc mật khẩu không chính xác!", "danger");
                    return;
                }

                DataRow row = dt.Rows[0];
                string storedMatKhau = Convert.ToString(row["MatKhau"]);
                string chucVuRaw = Convert.ToString(row["ChucVu"]).Trim();

                // 1. Kiểm tra nếu tài khoản đã bị khóa bởi Quản trị viên
                if (AuthHelper.IsLocked(storedMatKhau, chucVuRaw))
                {
                    AuthHelper.Logout(Context);
                    HienThiThongBao(AuthHelper.AccountLockedMessage, "danger");
                    return;
                }

                // 2. Kiểm tra mật khẩu (hỗ trợ đồng thời cả mật khẩu văn bản thuần cũ và mật khẩu băm MD5)
                if (!AuthHelper.VerifyPassword(pass, storedMatKhau))
                {
                    HienThiThongBao("Tên đăng nhập hoặc mật khẩu không chính xác!", "danger");
                    return;
                }

                // 3. Lưu thông tin phiên đăng nhập chuẩn xác vào Session
                string cleanChucVu = AuthHelper.StripLockPrefix(chucVuRaw);
                if (string.IsNullOrEmpty(cleanChucVu))
                {
                    cleanChucVu = AuthHelper.RoleStaff;
                }

                Session["MaNhanVien"] = Convert.ToString(row["MaNhanVien"]).Trim();
                Session["TenDangNhap"] = Convert.ToString(row["TenDangNhap"]).Trim();
                Session["HoTen"] = Convert.ToString(row["HoTen"]).Trim();
                Session["ChucVu"] = cleanChucVu;

                // Đăng nhập thành công, chuyển hướng vào hệ thống
                Response.Redirect("~/Dashboard.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
            }
            catch (Exception ex)
            {
                HienThiThongBao("Lỗi hệ thống: " + HttpUtility.HtmlEncode(DatabaseHelper.LayThongBaoLoi(ex)), "danger");
            }
        }

        private void HienThiThongBao(string message, string type)
        {
            lblThongBao.Text = $"<div class='alert alert-{type} alert-dismissible fade show py-2 small mb-0' role='alert'>" +
                               $"<i class='fa-solid fa-triangle-exclamation me-1'></i> {HttpUtility.HtmlEncode(message)}" +
                               $"<button type='button' class='btn-close py-2' data-bs-dismiss='alert' aria-label='Close'></button>" +
                               $"</div>";
        }
    }
}