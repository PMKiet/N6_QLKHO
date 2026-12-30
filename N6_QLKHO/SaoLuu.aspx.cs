using System;
using System.Data.SqlClient;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace N6_QLKHO
{
    public partial class SaoLuu : Page
    {
        protected override void OnInit(EventArgs e)
        {
            ViewStateUserKey = Session.SessionID;
            base.OnInit(e);
        }

        protected Label Status;
        protected Button Backup, Restore;
        private string Folder { get { return Server.MapPath("~/App_Data/N6Ops"); } }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!AuthHelper.RequireAdmin(this))
            {
                Response.Redirect("~/Dashboard.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            RefreshStatus();
        }

        private void RefreshStatus()
        {
            bool busy = File.Exists(Path.Combine(Folder, "pending"));
            Backup.Enabled = !busy;
            Restore.Enabled = !busy && File.Exists(Path.Combine(Folder, "ready"));
            string result = Path.Combine(Folder, "result.txt");
            Status.Text = busy ? "Đang chờ người vận hành xử lý yêu cầu." :
                File.Exists(result) ? Server.HtmlEncode(File.ReadAllText(result)) : "Chưa có bản sao được xác nhận.";
        }

        protected void Queue(object sender, EventArgs e)
        {
            if (!AuthHelper.RequireAdmin(this)) return;
            if (sender == Restore && !File.Exists(Path.Combine(Folder, "ready"))) return;
            try
            {
                Directory.CreateDirectory(Folder);
                using (var file = new FileStream(Path.Combine(Folder, "pending"), FileMode.CreateNew, FileAccess.Write, FileShare.None))
                using (var writer = new StreamWriter(file))
                    writer.Write(sender == Backup ? "BACKUP" : "RESTORE");
                RefreshStatus();
            }
            catch (IOException) { Status.Text = "Chưa thể gửi. Hãy tải lại để kiểm tra yêu cầu đang chờ."; }
            catch (UnauthorizedAccessException) { Status.Text = "Hãy nhờ quản trị viên kiểm tra quyền ghi App_Data."; }
        }
    }
}
