using System;
using System.Data.SqlClient;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace N6_QLKHO
{
    public partial class DoiMatKhau : Page
    {
        protected override void OnInit(EventArgs e)
        {
            ViewStateUserKey = Session.SessionID;
            base.OnInit(e);
        }

        protected TextBox CurrentPassword, NewPassword, ConfirmPassword;
        protected Label Note;
        protected void Page_Load(object sender, EventArgs e) { AuthHelper.RequireLogin(this); }

        protected void ChangePassword(object sender, EventArgs e)
        {
            if (!AuthHelper.RequireLogin(this)) return;
            Note.CssClass = "alert alert-danger d-block";
            string value = NewPassword.Text;
            if (String.IsNullOrWhiteSpace(value) || value.Length < 8 || value.Length > 50 || value != ConfirmPassword.Text || value == CurrentPassword.Text)
            {
                Note.Text = "Hai lần nhập phải khớp, đủ độ dài và khác mật khẩu hiện tại.";
                NewPassword.Focus();
                return;
            }
            try
            {
                string id = Convert.ToString(Session["MaNhanVien"]);
                string old = Convert.ToString(DatabaseHelper.ExecuteScalar(
                    "SELECT MatKhau FROM NguoiDung WHERE MaNhanVien=@id", new[] { new SqlParameter("@id", id) }));
                if (AuthHelper.IsLocked(old) || !AuthHelper.VerifyPassword(CurrentPassword.Text, old))
                {
                    Note.Text = "Mật khẩu hiện tại không đúng.";
                    CurrentPassword.Focus();
                    return;
                }
                int count = DatabaseHelper.ExecuteNonQuery(
                    "UPDATE NguoiDung SET MatKhau=@hash WHERE MaNhanVien=@id AND MatKhau=@old",
                    new[] { new SqlParameter("@id", id), new SqlParameter("@old", old),
                            new SqlParameter("@hash", AuthHelper.HashPassword(value)) });
                if (count != 1) { Note.Text = "Tài khoản vừa thay đổi. Hãy đăng nhập lại."; return; }
                Note.CssClass = "alert alert-success d-block";
                Note.Text = "Đã đổi mật khẩu. Dùng mật khẩu mới cho lần đăng nhập sau.";
            }
            catch (SqlException) { Note.Text = "Chưa lưu được. Vui lòng kiểm tra kết nối."; }
        }
    }
}
