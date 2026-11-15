using System;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace N6_QLKHO
{
    public partial class LoaiHangHoa : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!AuthHelper.RequireLogin(this))
            {
                return;
            }

            ApDungPhanQuyenGiaoDien();

            if (!IsPostBack)
            {
                LoadData();
            }
        }

        private void ApDungPhanQuyenGiaoDien()
        {
            bool isAdmin = AuthHelper.IsAdmin();

            if (btnThemLoai != null)
            {
                btnThemLoai.Visible = isAdmin;
            }

            if (phModalsAdmin != null)
            {
                phModalsAdmin.Visible = isAdmin;
            }

            if (gvLoaiHangHoa != null && gvLoaiHangHoa.Columns.Count > 3)
            {
                gvLoaiHangHoa.Columns[3].Visible = isAdmin;
            }
        }

        // =====================================================================
        // HÀM HỖ TRỢ THÔNG BÁO VÀ MỞ / ĐÓNG FORM (MODAL)
        // =====================================================================
        // Chạy script sau khi trang tải xong (kể cả thư viện Bootstrap nằm cuối trang)
        private void ChayScriptSauKhiTaiTrang(string key, string js)
        {
            string script = "window.addEventListener('load', function () {" + js + "});";
            ScriptManager.RegisterStartupScript(this, GetType(), key, script, true);
        }

        // Hiện thông báo: hiển thị dạng banner trên trang (khi không giữ modal) hoặc toast nổi trên modal
        private void ThongBao(string message, string type = "danger", bool showOnModal = false)
        {
            if (showOnModal)
            {
                string msgJs = HttpUtility.JavaScriptStringEncode(message ?? "");
                string typeJs = HttpUtility.JavaScriptStringEncode(type ?? "danger");

                string js =
                    "var d = document.createElement('div');" +
                    "d.className = 'alert alert-" + typeJs + " alert-dismissible fade show shadow';" +
                    "d.setAttribute('role', 'alert');" +
                    "d.style.cssText = 'position:fixed;top:20px;right:20px;z-index:2000;max-width:420px;';" +
                    "d.appendChild(document.createTextNode('" + msgJs + "'));" +
                    "var b = document.createElement('button');" +
                    "b.type = 'button'; b.className = 'btn-close';" +
                    "b.setAttribute('data-bs-dismiss', 'alert'); b.setAttribute('aria-label', 'Close');" +
                    "d.appendChild(b);" +
                    "document.body.appendChild(d);" +
                    "setTimeout(function () { if (d.parentNode) { d.parentNode.removeChild(d); } }, 5000);";

                ChayScriptSauKhiTaiTrang("alert", js);
            }
            else
            {
                string safeType = HttpUtility.HtmlAttributeEncode(type ?? "danger");
                string safeMsg = HttpUtility.HtmlEncode(message ?? "");
                lblThongBao.Text = "<div class='alert alert-" + safeType + " alert-dismissible fade show mb-3' role='alert'>" +
                                   "<i class='fa-solid fa-circle-exclamation me-2'></i> " + safeMsg +
                                   "<button type='button' class='btn-close' data-bs-dismiss='alert' aria-label='Close'></button>" +
                                   "</div>";
                lblThongBao.Visible = true;
            }
        }

        // Mở form (modal) theo id
        private void MoModal(string modalId)
        {
            ChayScriptSauKhiTaiTrang("show_" + modalId,
                "var el = document.getElementById('" + modalId + "');" +
                "if (el && window.bootstrap) { bootstrap.Modal.getOrCreateInstance(el).show(); }");
        }

        // Đóng form (modal) theo id - an toàn kể cả khi form chưa từng được mở
        private void DongModal(string modalId)
        {
            ChayScriptSauKhiTaiTrang("hide_" + modalId,
                "var el = document.getElementById('" + modalId + "');" +
                "if (el && window.bootstrap) { var m = bootstrap.Modal.getInstance(el); if (m) { m.hide(); } }");
        }

        // =====================================================================
        // HIỂN THỊ DỮ LIỆU
        // =====================================================================
        private void LoadData(string keyword = "")
        {
            string safeKeyword = (keyword ?? string.Empty).Trim();
            string query = "SELECT RTRIM(LTRIM(MaLoai)) AS MaLoai, TenLoai, MoTa FROM LoaiHangHoa WHERE @Keyword = '' OR MaLoai LIKE @LikeKey OR TenLoai LIKE @LikeKey ORDER BY MaLoai";

            SqlParameter[] parameters = {
                new SqlParameter("@Keyword", safeKeyword),
                new SqlParameter("@LikeKey", "%" + safeKeyword + "%")
            };

            DataTable dt = DatabaseHelper.ExecuteQuery(query, parameters);
            int pageSize = gvLoaiHangHoa.PageSize > 0 ? gvLoaiHangHoa.PageSize : 10;
            int maxPageIndex = dt.Rows.Count > 0 ? (dt.Rows.Count - 1) / pageSize : 0;
            if (gvLoaiHangHoa.PageIndex > maxPageIndex)
            {
                gvLoaiHangHoa.PageIndex = maxPageIndex;
            }

            gvLoaiHangHoa.DataSource = dt;
            gvLoaiHangHoa.DataBind();
        }

        // =====================================================================
        // THÊM MỚI
        // =====================================================================
        protected void btnLưu_Click(object sender, EventArgs e)
        {
            if (!AuthHelper.IsAdmin())
            {
                ThongBao(AuthHelper.AccessDeniedMessage, "danger");
                return;
            }

            string maLoai = txtMaLoai.Text.Trim();
            string tenLoai = txtTenLoai.Text.Trim();
            string moTa = txtMoTa.Text.Trim();

            if (string.IsNullOrEmpty(maLoai) || string.IsNullOrEmpty(tenLoai))
            {
                ThongBao("Vui lòng điền đầy đủ Mã loại và Tên loại hàng hóa!", "danger", true);
                MoModal("modalThemLoai"); // Mở lại form để người dùng nhập tiếp
                return;
            }

            if (maLoai.Length > 10)
            {
                ThongBao("Mã loại tối đa 10 ký tự!", "danger", true);
                MoModal("modalThemLoai");
                return;
            }

            if (tenLoai.Length > 100)
            {
                ThongBao("Tên loại hàng hóa tối đa 100 ký tự!", "danger", true);
                MoModal("modalThemLoai");
                return;
            }

            try
            {
                // Kiểm tra mã loại đã tồn tại chưa
                string checkQuery = "SELECT COUNT(1) FROM LoaiHangHoa WHERE RTRIM(LTRIM(MaLoai)) = @MaLoai";
                SqlParameter[] checkParams = {
                    new SqlParameter("@MaLoai", maLoai)
                };

                int count = Convert.ToInt32(DatabaseHelper.ExecuteScalar(checkQuery, checkParams));
                if (count > 0)
                {
                    ThongBao("Mã loại này đã tồn tại trong hệ thống. Vui lòng nhập mã khác!", "danger", true);
                    MoModal("modalThemLoai");
                    return;
                }

                // Thực hiện thêm mới
                string insertQuery = "INSERT INTO LoaiHangHoa (MaLoai, TenLoai, MoTa) VALUES (@MaLoai, @TenLoai, @MoTa)";
                SqlParameter[] insertParams = {
                    new SqlParameter("@MaLoai", maLoai),
                    new SqlParameter("@TenLoai", tenLoai),
                    new SqlParameter("@MoTa", moTa)
                };

                DatabaseHelper.ExecuteNonQuery(insertQuery, insertParams);
                LoadData(txtSearch.Text.Trim());
                ClearForm();

                // Đóng form và báo thành công
                DongModal("modalThemLoai");
                ThongBao("Thêm mới loại hàng hóa " + maLoai + " thành công!", "success");
            }
            catch (Exception ex)
            {
                ThongBao("Lỗi xử lý dữ liệu: " + DatabaseHelper.LayThongBaoLoi(ex), "danger", true);
                MoModal("modalThemLoai");
            }
        }

        // =====================================================================
        // SỬA / XÓA TRÊN TỪNG DÒNG CỦA BẢNG
        // =====================================================================
        protected void gvLoaiHangHoa_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "EditItem")
            {
                if (!AuthHelper.IsAdmin())
                {
                    ThongBao(AuthHelper.AccessDeniedMessage, "danger");
                    return;
                }

                // Bấm icon bút xanh: đọc dữ liệu dòng đó đổ vào form sửa rồi mở form
                string maLoai = Convert.ToString(e.CommandArgument).Trim();
                DataTable dt = LayLoaiHang(maLoai);

                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    txtSuaMaLoai.Text = Convert.ToString(row["MaLoai"]).Trim();
                    txtSuaTenLoai.Text = Convert.ToString(row["TenLoai"]);
                    txtSuaMoTa.Text = Convert.ToString(row["MoTa"]);

                    MoModal("modalSuaLoai");
                }
                else
                {
                    ThongBao("Loại hàng hóa " + maLoai + " không còn tồn tại (có thể đã bị xóa)!", "danger");
                    LoadData(txtSearch.Text.Trim());
                }
            }
            else if (e.CommandName == "DeleteItem")
            {
                if (!AuthHelper.IsAdmin())
                {
                    ThongBao(AuthHelper.AccessDeniedMessage, "danger");
                    return;
                }

                string maLoai = Convert.ToString(e.CommandArgument).Trim();

                try
                {
                    // Kiểm tra loại hàng hóa có đang được gán cho sản phẩm nào không trước khi xóa
                    int refCount = Convert.ToInt32(DatabaseHelper.ExecuteScalar(
                        "SELECT COUNT(1) FROM HangHoa WHERE RTRIM(LTRIM(MaLoai)) = @MaLoai",
                        new SqlParameter[] { new SqlParameter("@MaLoai", maLoai) }));

                    if (refCount > 0)
                    {
                        ThongBao("Không thể xóa loại hàng hóa " + maLoai + " vì đang được sử dụng bởi " + refCount + " mặt hàng trong danh mục Hàng Hóa!", "danger");
                        return;
                    }

                    string deleteQuery = "DELETE FROM LoaiHangHoa WHERE RTRIM(LTRIM(MaLoai)) = @MaLoai";
                    SqlParameter[] deleteParams = {
                        new SqlParameter("@MaLoai", maLoai)
                    };

                    int affected = DatabaseHelper.ExecuteNonQuery(deleteQuery, deleteParams);
                    LoadData(txtSearch.Text.Trim());
                    if (affected == 0)
                    {
                        ThongBao("Loại hàng hóa " + maLoai + " không còn tồn tại trong hệ thống.", "danger");
                    }
                    else
                    {
                        ThongBao("Đã xóa loại hàng hóa " + maLoai + " thành công!", "success");
                    }
                }
                catch (Exception ex)
                {
                    ThongBao("Không thể xóa loại hàng hóa " + maLoai + ": " + DatabaseHelper.LayThongBaoLoi(ex), "danger");
                }
            }
        }

        // Lấy thông tin 1 loại hàng hóa theo mã
        private DataTable LayLoaiHang(string maLoai)
        {
            string query = "SELECT RTRIM(LTRIM(MaLoai)) AS MaLoai, TenLoai, MoTa FROM LoaiHangHoa WHERE RTRIM(LTRIM(MaLoai)) = @MaLoai";
            SqlParameter[] parameters = { new SqlParameter("@MaLoai", (maLoai ?? "").Trim()) };
            return DatabaseHelper.ExecuteQuery(query, parameters);
        }

        // =====================================================================
        // LƯU THÔNG TIN SAU KHI CHỈNH SỬA
        // =====================================================================
        protected void btnLuuSuaLoai_Click(object sender, EventArgs e)
        {
            if (!AuthHelper.IsAdmin())
            {
                ThongBao(AuthHelper.AccessDeniedMessage, "danger");
                return;
            }

            string maLoai = txtSuaMaLoai.Text.Trim();
            string tenLoai = txtSuaTenLoai.Text.Trim();
            string moTa = txtSuaMoTa.Text.Trim();

            if (string.IsNullOrEmpty(tenLoai))
            {
                ThongBao("Tên loại hàng hóa không được để trống!", "danger", true);
                MoModal("modalSuaLoai"); // Mở lại form sửa để người dùng nhập tiếp
                return;
            }

            if (tenLoai.Length > 100)
            {
                ThongBao("Tên loại hàng hóa tối đa 100 ký tự!", "danger", true);
                MoModal("modalSuaLoai");
                return;
            }

            try
            {
                string updateQuery = "UPDATE LoaiHangHoa SET TenLoai = @TenLoai, MoTa = @MoTa WHERE RTRIM(LTRIM(MaLoai)) = @MaLoai";
                SqlParameter[] updateParams = {
                    new SqlParameter("@TenLoai", tenLoai),
                    new SqlParameter("@MoTa", moTa),
                    new SqlParameter("@MaLoai", maLoai)
                };

                int n = DatabaseHelper.ExecuteNonQuery(updateQuery, updateParams);
                LoadData(txtSearch.Text.Trim());

                DongModal("modalSuaLoai");
                if (n == 0)
                    ThongBao("Loại hàng hóa " + maLoai + " không còn tồn tại nên không thể cập nhật!", "danger");
                else
                    ThongBao("Cập nhật loại hàng hóa " + maLoai + " thành công!", "success");
            }
            catch (Exception ex)
            {
                ThongBao("Lỗi cập nhật: " + DatabaseHelper.LayThongBaoLoi(ex), "danger", true);
                MoModal("modalSuaLoai"); // Giữ form sửa mở để người dùng chỉnh lại
            }
        }

        // =====================================================================
        // NÚT LÀM MỚI TRONG FORM SỬA: nạp lại dữ liệu gốc từ CSDL
        // =====================================================================
        protected void btnLamMoiSua_Click(object sender, EventArgs e)
        {
            if (!AuthHelper.IsAdmin())
            {
                ThongBao(AuthHelper.AccessDeniedMessage, "danger");
                return;
            }

            string maLoai = txtSuaMaLoai.Text.Trim();
            DataTable dt = LayLoaiHang(maLoai);

            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                txtSuaTenLoai.Text = row["TenLoai"].ToString();
                txtSuaMoTa.Text = row["MoTa"].ToString();
                MoModal("modalSuaLoai"); // Giữ form mở để tiếp tục chỉnh sửa
            }
            else
            {
                ThongBao("Loại hàng hóa " + maLoai + " không còn tồn tại trong hệ thống.", "danger");
                DongModal("modalSuaLoai");
                LoadData(txtSearch.Text.Trim());
            }
        }

        // =====================================================================
        // TÌM KIẾM, LÀM MỚI, PHÂN TRANG
        // =====================================================================
        protected void btnTimKiem_Click(object sender, EventArgs e)
        {
            gvLoaiHangHoa.PageIndex = 0;
            LoadData(txtSearch.Text.Trim());
        }

        protected void txtSearch_TextChanged(object sender, EventArgs e)
        {
            gvLoaiHangHoa.PageIndex = 0;
            LoadData(txtSearch.Text.Trim());
        }

        protected void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            gvLoaiHangHoa.PageIndex = 0;
            LoadData();
        }

        protected void gvLoaiHangHoa_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvLoaiHangHoa.PageIndex = e.NewPageIndex >= 0 ? e.NewPageIndex : 0;
            LoadData(txtSearch.Text.Trim());
        }

        private void ClearForm()
        {
            txtMaLoai.Text = "";
            txtTenLoai.Text = "";
            txtMoTa.Text = "";
        }
    }
}
