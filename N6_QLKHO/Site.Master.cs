using System;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace N6_QLKHO
{
    public partial class Site : System.Web.UI.MasterPage
    {
        protected void Page_Init(object sender, EventArgs e)
        {
            AuthHelper.SetNoCache(Response);

            if (!AuthHelper.RequireLogin(this.Page))
            {
                return;
            }

            ApDungPhanQuyenGiaoDien();
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            AuthHelper.SetNoCache(Response);

            if (!AuthHelper.RequireLogin(this.Page))
            {
                return;
            }

            ApDungPhanQuyenGiaoDien();
        }

        private void ApDungPhanQuyenGiaoDien()
        {
            bool isAdmin = AuthHelper.IsAdmin();

            // Ẩn/hiện hoàn toàn mục Quản Trị Hệ Thống / Quản Lý Tài Khoản từ phía Server (HTML không render ra client đối với Nhân viên)
            if (liQuanTriHeThong != null) liQuanTriHeThong.Visible = isAdmin;
            if (liDropdownQuanLyTaiKhoan != null) liDropdownQuanLyTaiKhoan.Visible = isAdmin;
            if (liDropdownCaiDatHeThong != null) liDropdownCaiDatHeThong.Visible = isAdmin;
            if (liDropdownDivider != null) liDropdownDivider.Visible = isAdmin;

            string hoTen = HttpUtility.HtmlEncode(Convert.ToString(Session["HoTen"] ?? "Người dùng"));
            string vaiTroHienThi = HttpUtility.HtmlEncode(isAdmin ? "Quản trị viên" : "Nhân viên");

            if (litUserFullName != null) litUserFullName.Text = hoTen;
            if (litUserRole != null) litUserRole.Text = vaiTroHienThi;
            if (litMobileUserFullName != null) litMobileUserFullName.Text = hoTen;
            if (litMobileUserRole != null) litMobileUserRole.Text = vaiTroHienThi;
        }

        protected void btnDangXuat_Click(object sender, EventArgs e)
        {
            AuthHelper.Logout(Context);
            Response.Redirect("~/Login.aspx?logout=1", false);
            Context.ApplicationInstance.CompleteRequest();
        }
    }
}