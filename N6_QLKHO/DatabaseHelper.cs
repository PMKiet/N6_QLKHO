using System;
using System.Web;
using System.Web.UI;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Security.Cryptography;

namespace N6_QLKHO
{
    /// <summary>
    /// Lớp tiện ích kiểm tra đăng nhập, xác thực mật khẩu (tương thích cả chuỗi thuần &amp; MD5),
    /// kiểm tra trạng thái khóa tài khoản và phân quyền ADMIN / NHÂN VIÊN tập trung phía Server.
    /// </summary>
    public static class AuthHelper
    {
        public const string LockPrefix = "[LOCKED]";
        public const string LegacyLockPrefix = "[KHOA]";
        public const string RoleAdmin = "Quản lý";
        public const string RoleStaff = "Nhân viên";
        public const string AccessDeniedMessage = "Bạn không có quyền truy cập chức năng này.";
        public const string AccountLockedMessage = "Tài khoản của bạn đã bị khóa. Vui lòng liên hệ Quản trị viên.";

        /// <summary>
        /// Mã hóa mật khẩu sang chuỗi MD5 hex chữ thường (32 ký tự).
        /// </summary>
        public static string Md5(string input)
        {
            if (input == null) return string.Empty;
            using (var md5 = MD5.Create())
            {
                byte[] hash = md5.ComputeHash(Encoding.UTF8.GetBytes(input));
                var sb = new StringBuilder(32);
                foreach (byte b in hash)
                {
                    sb.Append(b.ToString("x2"));
                }
                return sb.ToString();
            }
        }

        /// <summary>
        /// Kiểm tra tài khoản có đang bị khóa hay không (dựa trên tiền tố [LOCKED]/[KHOA] trong MatKhau hoặc ChucVu).
        /// </summary>
        public static bool IsLocked(string matKhau, string chucVu = null)
        {
            string mk = (matKhau ?? string.Empty).Trim();
            string cv = (chucVu ?? string.Empty).Trim();

            if (mk.StartsWith(LockPrefix, StringComparison.OrdinalIgnoreCase) ||
                mk.StartsWith(LegacyLockPrefix, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            if (cv.IndexOf(LockPrefix, StringComparison.OrdinalIgnoreCase) >= 0 ||
                cv.IndexOf(LegacyLockPrefix, StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return true;
            }

            return false;
        }

        /// <summary>
        /// Gỡ bỏ tiền tố đánh dấu khóa ([LOCKED] hoặc [KHOA]) khỏi chuỗi mật khẩu hoặc chức vụ.
        /// </summary>
        public static string StripLockPrefix(string value)
        {
            string res = (value ?? string.Empty).Trim();
            while (true)
            {
                if (res.StartsWith(LockPrefix, StringComparison.OrdinalIgnoreCase))
                {
                    res = res.Substring(LockPrefix.Length).Trim();
                }
                else if (res.StartsWith(LegacyLockPrefix, StringComparison.OrdinalIgnoreCase))
                {
                    res = res.Substring(LegacyLockPrefix.Length).Trim();
                }
                else
                {
                    break;
                }
            }
            return res;
        }

        /// <summary>
        /// Kiểm tra mật khẩu nhập vào có khớp với mật khẩu trong CSDL hay không.
        /// Hỗ trợ đồng thời cả mật khẩu dạng văn bản thuần (plain text cũ) lẫn mật khẩu đã băm MD5.
        /// </summary>
        public static bool VerifyPassword(string inputPassword, string storedMatKhau)
        {
            if (string.IsNullOrEmpty(inputPassword)) return false;

            string cleanStored = StripLockPrefix(storedMatKhau);
            if (string.IsNullOrEmpty(cleanStored)) return false;

            // 1. Khớp trực tiếp (cho tài khoản cũ lưu plain text trong DB)
            if (string.Equals(cleanStored, inputPassword, StringComparison.Ordinal))
            {
                return true;
            }

            // 2. Khớp mã băm MD5 (cho tài khoản tạo mới / cập nhật qua QuanLyTaiKhoan)
            string md5Input = Md5(inputPassword);
            if (string.Equals(cleanStored, md5Input, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            return false;
        }

        /// <summary>
        /// Kiểm tra chuỗi chức vụ có phải là vai trò Quản trị viên (ADMIN) hay không.
        /// </summary>
        public static bool IsAdminRole(string chucVu)
        {
            string clean = StripLockPrefix(chucVu);
            return string.Equals(clean, RoleAdmin, StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(clean, "Admin", StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(clean, "Quản trị viên", StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(clean, "Quan ly", StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Kiểm tra phiên đăng nhập hiện tại có hợp lệ hay không.
        /// </summary>
        public static bool IsLoggedIn()
        {
            var ctx = HttpContext.Current;
            if (ctx == null || ctx.Session == null) return false;

            string maNV = Convert.ToString(ctx.Session["MaNhanVien"]).Trim();
            if (string.IsNullOrEmpty(maNV)) return false;

            // Nếu TenDangNhap chưa có trong Session (do trang cũ chỉ gán MaNhanVien),
            // GetCurrentRole() sẽ tự động đồng bộ lại từ DB.
            string role = GetCurrentRole();
            string tenDN = Convert.ToString(ctx.Session["TenDangNhap"]).Trim();

            return !string.IsNullOrEmpty(maNV) &&
                   !string.IsNullOrEmpty(tenDN) &&
                   !string.IsNullOrEmpty(role);
        }

        /// <summary>
        /// Truy vấn lại vai trò thực tế từ CSDL theo Session["MaNhanVien"] để chống giả mạo Session/Request,
        /// đồng thời tự động hủy Session nếu tài khoản đã bị xóa hoặc bị khóa.
        /// </summary>
        public static string GetCurrentRole()
        {
            var ctx = HttpContext.Current;
            if (ctx == null || ctx.Session == null) return string.Empty;

            string maNV = Convert.ToString(ctx.Session["MaNhanVien"]).Trim();
            if (string.IsNullOrEmpty(maNV)) return string.Empty;

            try
            {
                DataTable dt = DatabaseHelper.ExecuteQuery(
                    "SELECT MaNhanVien, TenDangNhap, MatKhau, HoTen, ChucVu FROM NguoiDung WHERE MaNhanVien = @MaNV",
                    new SqlParameter[] { new SqlParameter("@MaNV", maNV) });

                if (dt.Rows.Count == 0)
                {
                    Logout(ctx);
                    return string.Empty;
                }

                DataRow row = dt.Rows[0];
                string matKhau = Convert.ToString(row["MatKhau"]);
                string chucVuRaw = Convert.ToString(row["ChucVu"]).Trim();

                // Nếu tài khoản đang bị khóa thì hủy phiên ngay lập tức
                if (IsLocked(matKhau, chucVuRaw))
                {
                    Logout(ctx);
                    return string.Empty;
                }

                string cleanRole = StripLockPrefix(chucVuRaw);
                if (string.IsNullOrEmpty(cleanRole))
                {
                    cleanRole = RoleStaff;
                }

                // Đồng bộ lại thông tin thực tế từ DB vào Session để chống tự nâng quyền
                ctx.Session["MaNhanVien"] = Convert.ToString(row["MaNhanVien"]).Trim();
                ctx.Session["TenDangNhap"] = Convert.ToString(row["TenDangNhap"]).Trim();
                ctx.Session["HoTen"] = Convert.ToString(row["HoTen"]).Trim();
                ctx.Session["ChucVu"] = cleanRole;

                return cleanRole;
            }
            catch
            {
                return StripLockPrefix(Convert.ToString(ctx.Session["ChucVu"]));
            }
        }

        /// <summary>
        /// Trả về true chỉ khi người dùng đã đăng nhập và vai trò thực tế trong DB là ADMIN ("Quản lý" / "Admin").
        /// </summary>
        public static bool IsAdmin()
        {
            if (!IsLoggedIn()) return false;
            string role = GetCurrentRole();
            return IsAdminRole(role);
        }

        /// <summary>
        /// Lấy nhãn hiển thị vai trò chuẩn trên giao diện ("Quản trị viên" hoặc "Nhân viên").
        /// </summary>
        public static string GetRoleDisplayName()
        {
            return IsAdmin() ? "Quản trị viên" : "Nhân viên";
        }

        /// <summary>
        /// Thiết lập HTTP Header chống lưu cache trình duyệt để sau khi đăng xuất không thể bấm Back xem lại trang cũ.
        /// </summary>
        public static void SetNoCache(HttpResponse response)
        {
            if (response == null) return;
            response.Cache.SetCacheability(HttpCacheability.NoCache);
            response.Cache.SetNoStore();
            response.Cache.SetExpires(DateTime.UtcNow.AddMinutes(-1));
            response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        }

        /// <summary>
        /// Bắt buộc đăng nhập. Nếu chưa đăng nhập hoặc tài khoản bị khóa thì chuyển hướng về ~/Login.aspx.
        /// </summary>
        public static bool RequireLogin(Page page)
        {
            if (page == null) return false;
            SetNoCache(page.Response);

            if (!IsLoggedIn())
            {
                page.Response.Redirect("~/Login.aspx", false);
                HttpContext.Current?.ApplicationInstance?.CompleteRequest();
                return false;
            }
            return true;
        }

        /// <summary>
        /// Kiểm tra quyền Admin trên trang quản trị. Trả về true nếu là Admin, false nếu bị từ chối.
        /// </summary>
        public static bool RequireAdmin(Page page)
        {
            if (!RequireLogin(page)) return false;
            return IsAdmin();
        }

        /// <summary>
        /// Đăng xuất: xóa sạch Session, hủy Session phía Server, xóa cookie ASP.NET_SessionId và cấm cache.
        /// </summary>
        public static void Logout(HttpContext ctx = null)
        {
            ctx = ctx ?? HttpContext.Current;
            if (ctx == null) return;

            if (ctx.Session != null)
            {
                ctx.Session.Clear();
                ctx.Session.RemoveAll();
                ctx.Session.Abandon();
            }

            if (ctx.Response != null)
            {
                SetNoCache(ctx.Response);
                var sessionCookie = new HttpCookie("ASP.NET_SessionId", string.Empty)
                {
                    Expires = DateTime.UtcNow.AddDays(-1),
                    HttpOnly = true,
                    Path = "/"
                };
                ctx.Response.Cookies.Add(sessionCookie);
            }
        }
    }

    public static class DatabaseHelper
    {
        // Lấy chuỗi kết nối từ Web.config (hoặc chuỗi mặc định nếu chưa cấu hình Web.config)
        private static string connectionString = ConfigurationManager.ConnectionStrings["MyDbConnection"]?.ConnectionString
            ?? "Data Source=.\\SQLEXPRESS;Initial Catalog=N6_QLKHOVATTU;Integrated Security=True;Encrypt=False";

        /// <summary>
        /// Thực thi câu lệnh SELECT và trả về DataTable (Dùng để nạp dữ liệu lên GridView, DropDownList...)
        /// </summary>
        public static DataTable ExecuteQuery(string query, SqlParameter[] parameters = null)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    if (parameters != null)
                    {
                        cmd.Parameters.AddRange(parameters);
                    }
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        conn.Open();
                        da.Fill(dt);
                    }
                }
            }
            return dt;
        }

        /// <summary>
        /// Thực thi các câu lệnh INSERT, UPDATE, DELETE (Trả về số dòng bị ảnh hưởng)
        /// </summary>
        public static int ExecuteNonQuery(string query, SqlParameter[] parameters = null)
        {
            int rowsAffected = 0;
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    if (parameters != null)
                    {
                        cmd.Parameters.AddRange(parameters);
                    }
                    conn.Open();
                    rowsAffected = cmd.ExecuteNonQuery();
                }
            }
            return rowsAffected;
        }

        /// <summary>
        /// Thực thi câu lệnh trả về một giá trị duy nhất (Ví dụ: COUNT(*), SUM(), MAX()...)
        /// </summary>
        public static object ExecuteScalar(string query, SqlParameter[] parameters = null)
        {
            object result = null;
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    if (parameters != null)
                    {
                        cmd.Parameters.AddRange(parameters);
                    }
                    conn.Open();
                    result = cmd.ExecuteScalar();
                }
            }
            return result;
        }

        /// <summary>
        /// Tạo SqlCommand gắn với một transaction đang mở.
        /// </summary>
        public static SqlCommand TaoLenh(SqlConnection conn, SqlTransaction tran, string query, params SqlParameter[] parameters)
        {
            SqlCommand cmd = new SqlCommand(query, conn, tran);
            if (parameters != null && parameters.Length > 0)
            {
                cmd.Parameters.AddRange(parameters);
            }
            return cmd;
        }

        /// <summary>
        /// Chạy nhiều thao tác trong MỘT transaction: tất cả cùng thành công (Commit),
        /// hoặc có lỗi ở bất kỳ bước nào thì hoàn tác toàn bộ (Rollback) rồi ném lại lỗi.
        /// </summary>
        public static void ExecuteTransaction(Action<SqlConnection, SqlTransaction> work)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                using (SqlTransaction tran = conn.BeginTransaction(IsolationLevel.ReadCommitted))
                {
                    try
                    {
                        work(conn, tran);
                        tran.Commit();
                    }
                    catch
                    {
                        try { tran.Rollback(); } catch { /* kết nối đã đứt, không còn gì để hoàn tác */ }
                        throw;
                    }
                }
            }
        }

        /// <summary>
        /// Đổi ngoại lệ thành thông báo thân thiện cho người dùng (không lộ chi tiết kỹ thuật).
        /// Chi tiết lỗi thật được ghi vào Trace để quản trị viên xem.
        /// </summary>
        public static string LayThongBaoLoi(Exception ex)
        {
            if (ex is NghiepVuException)
            {
                return ex.Message;
            }

            System.Diagnostics.Trace.TraceError(ex.ToString());

            SqlException sql = ex as SqlException;
            if (sql != null)
            {
                switch (sql.Number)
                {
                    case 2627:
                    case 2601:
                        return "Dữ liệu bị trùng (mã đã tồn tại). Vui lòng kiểm tra lại.";
                    case 547:
                        return "Dữ liệu tham chiếu không hợp lệ (nhà cung cấp, nhân viên, đơn hàng hoặc hàng hóa không còn tồn tại).";
                    case 1205:
                        return "Hệ thống đang bận, vui lòng thử lại sau ít giây.";
                    case -2:
                        return "Hết thời gian chờ cơ sở dữ liệu. Vui lòng thử lại.";
                    case 2628:
                    case 8152:
                        return "Có thông tin nhập quá dài so với quy định.";
                    case 8115:
                    case 220:
                        return "Có giá trị số vượt quá giới hạn cho phép.";
                    case 53:
                    case 4060:
                    case 18456:
                        return "Không kết nối được cơ sở dữ liệu. Vui lòng liên hệ quản trị viên.";
                }
                return "Lỗi cơ sở dữ liệu. Vui lòng thử lại hoặc liên hệ quản trị viên.";
            }

            return "Đã xảy ra lỗi không mong muốn. Vui lòng thử lại.";
        }

        public static SqlConnection TaoKetNoi()
        {
            return new SqlConnection(connectionString);
        }

        
        /// <summary>
        /// Tạo SqlConnection mới (chưa mở) để các trang tự dùng khi cần transaction
        /// </summary>

    }

    public class NghiepVuException : Exception
    {
        public NghiepVuException(string message) : base(message) { }
    }


    /// <summary>
    /// Hỗ trợ xuất bản xem trước phiếu ra file Excel (.xls) / Word (.doc).
    /// Tạo tài liệu HTML mà Excel và Word đều mở được, không cần cài thêm thư viện.
    /// </summary>
    public static class XuatFileHelper
    {
        public const string KetThuc = "</body></html>";

        public static string Mh(string s)
        {
            return HttpUtility.HtmlEncode(s ?? "");
        }

        // Excel: số thô để Excel hiểu là số; Word: số có dấu phân cách hàng nghìn
        public static string So(bool excel, decimal v)
        {
            return excel ? v.ToString("0.##") : v.ToString("N0");
        }

        public static string O(string cls, string html, int colspan = 1, string style = "")
        {
            return "<td" +
                   (colspan > 1 ? " colspan=\"" + colspan + "\"" : "") +
                   (string.IsNullOrEmpty(cls) ? "" : " class=\"" + cls + "\"") +
                   (string.IsNullOrEmpty(style) ? "" : " style=\"" + style + "\"") +
                   ">" + html + "</td>";
        }

        public static string DongTrong(int cols)
        {
            return "<tr>" + O("", "&nbsp;", cols) + "</tr>";
        }

        public static string DongTin(string nhan, string giaTri, int cols)
        {
            return "<tr>" + O("lbl", Mh(nhan), 2) + O("txt val", Mh(giaTri), cols - 2) + "</tr>";
        }

        public static string ChuKy(int[] doRong, string[] tieuDe, string tenNguoiLap)
        {
            string style = "mso-data-placement:same-cell";
            string dong1 = "<tr>";
            string dong2 = "<tr>";
            for (int i = 0; i < tieuDe.Length; i++)
            {
                dong1 += O("c", "<b>" + Mh(tieuDe[i]) + "</b><br/><i>(Ký, ghi rõ họ tên)</i>", doRong[i], style);
                dong2 += O("c", "<br/><br/><br/>" + (i == 0 ? "<b>" + Mh(tenNguoiLap) + "</b>" : "&nbsp;"), doRong[i], style);
            }
            return dong1 + "</tr>" + dong2 + "</tr>";
        }

        public static string BatDau()
        {
            return "<html xmlns:o=\"urn:schemas-microsoft-com:office:office\" " +
                   "xmlns:x=\"urn:schemas-microsoft-com:office:excel\" " +
                   "xmlns=\"http://www.w3.org/TR/REC-html40\">" +
                   "<head><meta http-equiv=\"Content-Type\" content=\"text/html; charset=utf-8\"/>" +
                   "<style>" +
                   "table{border-collapse:collapse;font-family:'Times New Roman',serif;font-size:13px}" +
                   "td{padding:4px 6px;vertical-align:middle}" +
                   ".title{font-size:20px;font-weight:bold;text-align:center}" +
                   ".sub{text-align:center;font-style:italic}" +
                   ".lbl{font-weight:bold}" +
                   ".val{text-align:left}" +
                   ".th{background:#D9E2F3;border:1px solid #000;font-weight:bold;text-align:center}" +
                   ".b{border:1px solid #000}" +
                   ".tot{border:1px solid #000;font-weight:bold;background:#F2F2F2}" +
                   ".c{text-align:center}" +
                   ".r{text-align:right}" +
                   ".txt{mso-number-format:'\\@'}" +
                   ".num{mso-number-format:'#,##0'}" +
                   "</style></head><body>";
        }

        /// <summary>
        /// Gửi file về trình duyệt dưới dạng tải xuống (UTF-8 có BOM để Excel/Word hiển thị đúng tiếng Việt).
        /// </summary>
        public static void GuiFile(HttpResponse res, string html, string contentType, string tenFile)
        {
            res.Clear();
            res.Buffer = true;
            res.Charset = "utf-8";
            res.ContentEncoding = new UTF8Encoding(false);
            res.ContentType = contentType;
            res.AddHeader("Content-Disposition", "attachment; filename=\"" + tenFile + "\"");
            res.Write("\uFEFF" + html);
            res.Flush();
            res.SuppressContent = true;
            HttpContext.Current.ApplicationInstance.CompleteRequest();
        }
    }
}

