using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace N6_QLKHO
{
    public partial class CaiDatHeThong : System.Web.UI.Page
    {
        // Only the catalog name belongs in the admin view. Never render the connection string.
        protected string DatabaseDisplayName
        {
            get
            {
                try
                {
                    var config = ConfigurationManager.ConnectionStrings["MyDbConnection"];
                    if (config != null)
                    {
                        string name = new SqlConnectionStringBuilder(config.ConnectionString).InitialCatalog;
                        if (!string.IsNullOrWhiteSpace(name) && Regex.IsMatch(name, @"^[\p{L}\p{N}_. -]{1,128}$"))
                            return name;
                    }
                }
                catch (ArgumentException) { }
                catch (ConfigurationErrorsException) { }
                return "Không xác định";
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            AuthHelper.SetNoCache(Response);

            if (!KiemTraQuyenAdmin())
            {
                return;
            }

            ConfigureSwitchControls();

            if (!IsPostBack)
            {
                LoadCauHinh();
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
                ShowMessage(AuthHelper.AccessDeniedMessage, false);
                return false;
            }

            if (pnlNoiDungQuanTri != null) pnlNoiDungQuanTri.Visible = true;
            if (pnlCamTruyCap != null) pnlCamTruyCap.Visible = false;
            return true;
        }

        private void ConfigureSwitchControls()
        {
            ConfigureSwitchInput(chkChongAmKho);
            ConfigureSwitchInput(chkAutoUpdateOrder);
            ConfigureSwitchInput(chkPrintA4);
        }

        private static void ConfigureSwitchInput(CheckBox chk)
        {
            if (chk == null) return;
            chk.InputAttributes["class"] = "form-check-input";
            chk.InputAttributes["role"] = "switch";
        }

        private void LoadCauHinh()
        {
            SystemConfigData config = SystemConfigHelper.Load();
            ApplyConfigToControls(config);
        }

        private void ApplyConfigToControls(SystemConfigData config)
        {
            if (config == null) return;

            txtTenDonVi.Text = config.TenDonVi;
            txtMaKho.Text = config.MaKho;
            txtBoPhan.Text = config.BoPhan;
            txtHotline.Text = config.Hotline;
            txtDiaChiKho.Text = config.DiaChiKho;
            txtPrefixPN.Text = config.PrefixPN;
            txtPrefixPX.Text = config.PrefixPX;
            txtPrefixDH.Text = config.PrefixDH;
            txtNguongTonToiThieu.Text = config.NguongTonToiThieu.ToString(CultureInfo.InvariantCulture);
            txtCanhBaoHanDung.Text = config.CanhBaoHanDung.ToString(CultureInfo.InvariantCulture);
            chkChongAmKho.Checked = config.ChongAmKho;
            chkAutoUpdateOrder.Checked = config.AutoUpdateOrder;
            chkPrintA4.Checked = config.PrintA4;
        }

        protected void btnLuuCauHinh_Click(object sender, EventArgs e)
        {
            if (!KiemTraQuyenAdmin())
            {
                return;
            }

            SystemConfigData current = SystemConfigHelper.Load();
            SystemConfigData updated;
            string errorMessage;
            if (!TryBuildValidatedConfig(current, out updated, out errorMessage))
            {
                ShowMessage(errorMessage, false);
                return;
            }

            try
            {
                SystemConfigHelper.Save(updated);
                ApplyConfigToControls(updated);
                ShowMessage("Đã lưu thông số cấu hình hệ thống thành công!", true);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("[CaiDatHeThong] Lỗi khi lưu cấu hình: " + ex);
                ShowMessage("Không thể lưu cấu hình hệ thống. Vui lòng thử lại.", false);
            }
        }

        private bool TryBuildValidatedConfig(SystemConfigData current, out SystemConfigData config, out string errorMessage)
        {
            config = null;
            errorMessage = null;

            string tenDonVi = (txtTenDonVi.Text ?? string.Empty).Trim();
            string boPhan = (txtBoPhan.Text ?? string.Empty).Trim();
            string hotline = (txtHotline.Text ?? string.Empty).Trim();
            string diaChiKho = (txtDiaChiKho.Text ?? string.Empty).Trim();
            string prefixPN = (txtPrefixPN.Text ?? string.Empty).Trim();
            string prefixPX = (txtPrefixPX.Text ?? string.Empty).Trim();
            string prefixDH = (txtPrefixDH.Text ?? string.Empty).Trim();
            string nguongTonRaw = (txtNguongTonToiThieu.Text ?? string.Empty).Trim();
            string hanDungRaw = (txtCanhBaoHanDung.Text ?? string.Empty).Trim();

            if (string.IsNullOrWhiteSpace(tenDonVi))
            {
                errorMessage = "Vui lòng nhập tên hệ thống / đơn vị chủ quản.";
                return false;
            }
            if (tenDonVi.Length > 200)
            {
                errorMessage = "Tên hệ thống / đơn vị chủ quản tối đa 200 ký tự.";
                return false;
            }
            if (boPhan.Length > 200)
            {
                errorMessage = "Bộ phận phụ trách tối đa 200 ký tự.";
                return false;
            }
            if (hotline.Length > 50)
            {
                errorMessage = "Số điện thoại liên hệ tối đa 50 ký tự.";
                return false;
            }
            if (diaChiKho.Length > 300)
            {
                errorMessage = "Địa chỉ kho lưu trữ tối đa 300 ký tự.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(prefixPN))
            {
                errorMessage = "Tiền tố Phiếu Nhập không được để trống.";
                return false;
            }
            if (string.IsNullOrWhiteSpace(prefixPX))
            {
                errorMessage = "Tiền tố Phiếu Xuất không được để trống.";
                return false;
            }
            if (string.IsNullOrWhiteSpace(prefixDH))
            {
                errorMessage = "Tiền tố Đơn Hàng không được để trống.";
                return false;
            }
            if (prefixPN.Length > 15 || prefixPX.Length > 15 || prefixDH.Length > 15)
            {
                errorMessage = "Tiền tố chứng từ tối đa 15 ký tự.";
                return false;
            }
            if (HasWhitespace(prefixPN) || HasWhitespace(prefixPX) || HasWhitespace(prefixDH))
            {
                errorMessage = "Tiền tố chứng từ không được chứa khoảng trắng.";
                return false;
            }

            int nguongTon;
            if (!int.TryParse(nguongTonRaw, NumberStyles.Integer, CultureInfo.InvariantCulture, out nguongTon) || nguongTon <= 0)
            {
                errorMessage = "Ngưỡng cảnh báo tồn kho thấp phải là số nguyên dương (lớn hơn 0).";
                return false;
            }

            int canhBaoHanDung;
            if (!int.TryParse(hanDungRaw, NumberStyles.Integer, CultureInfo.InvariantCulture, out canhBaoHanDung) || canhBaoHanDung <= 0)
            {
                errorMessage = "Số ngày cảnh báo trước khi hết hạn phải là số nguyên dương (lớn hơn 0).";
                return false;
            }

            string maKho = current != null && !string.IsNullOrWhiteSpace(current.MaKho)
                ? current.MaKho.Trim()
                : "KHO-TT-N6";

            config = new SystemConfigData
            {
                TenDonVi = tenDonVi,
                MaKho = maKho,
                BoPhan = boPhan,
                Hotline = hotline,
                DiaChiKho = diaChiKho,
                PrefixPN = prefixPN,
                PrefixPX = prefixPX,
                PrefixDH = prefixDH,
                NguongTonToiThieu = nguongTon,
                CanhBaoHanDung = canhBaoHanDung,
                ChongAmKho = chkChongAmKho.Checked,
                AutoUpdateOrder = chkAutoUpdateOrder.Checked,
                PrintA4 = chkPrintA4.Checked
            };

            return true;
        }

        private static bool HasWhitespace(string value)
        {
            return !string.IsNullOrEmpty(value) && Regex.IsMatch(value, @"\s");
        }

        private void ShowMessage(string message, bool isSuccess)
        {
            if (lblThongBao == null) return;
            string icon = isSuccess ? "fa-circle-check" : "fa-circle-exclamation";
            lblThongBao.Text = "<i class=\"fa-solid " + icon + " me-2\"></i>" + Server.HtmlEncode(message);
            lblThongBao.CssClass = "d-block mb-3 alert " + (isSuccess ? "alert-success" : "alert-danger");
            lblThongBao.Visible = true;
        }
    }
}