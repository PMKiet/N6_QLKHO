using System;
using System.Data.SqlClient;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace N6_QLKHO
{
    public partial class HuongDan : Page
    {
        protected override void OnInit(EventArgs e)
        {
            ViewStateUserKey = Session.SessionID;
            base.OnInit(e);
        }

        protected Panel AdminGuide;
        protected void Page_Load(object sender, EventArgs e)
        {
            AdminGuide.Visible = AuthHelper.RequireLogin(this) && AuthHelper.IsAdmin();
        }
    }
}
