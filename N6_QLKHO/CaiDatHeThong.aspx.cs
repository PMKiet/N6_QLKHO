using System;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace N6_QLKHO
{
    public partial class CaiDatHeThong : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            AuthHelper.SetNoCache(Response);

            if (!KiemTraQuyenAdmin())
            {
                return;
            }
        }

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
                if (lblThongBao != null)
                {
                    lblThongBao.Text = Server.HtmlEncode(AuthHelper.AccessDeniedMessage);
                    lblThongBao.CssClass = "d-block mb-3 alert alert-danger";
                    lblThongBao.Visible = true;
                }
                return false;
            }

            if (pnlNoiDungQuanTri != null) pnlNoiDungQuanTri.Visible = true;
            if (pnlCamTruyCap != null) pnlCamTruyCap.Visible = false;
            return true;
        }
    }
}