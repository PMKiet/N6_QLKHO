<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="N6_QLKHO.Login" %>

<!DOCTYPE html>
<html lang="vi">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Đăng nhập hệ thống - N6 WMS</title>
    <link href="~/Content/bootstrap.min.css" rel="stylesheet" />
    <link href="~/assets/fa/css/fontawesome.min.css" rel="stylesheet" />
    <link href="~/assets/fa/css/solid.min.css" rel="stylesheet" />
    <link href="~/assets/fa/css/regular.min.css" rel="stylesheet" />
    <link href="~/assets/fa/css/brands.min.css" rel="stylesheet" />
    <link href="~/assets/css/main.css" rel="stylesheet" />
    <link href="~/assets/css/components.css" rel="stylesheet" />
    <link href="~/assets/css/responsive.css" rel="stylesheet" />
    <link href="~/Content/site.css" rel="stylesheet" />
</head>
<body class="login-page">
    <form id="form1" runat="server" class="w-100 d-flex justify-content-center">
        <div class="login-wrapper">
            <div class="row g-0">
                <div class="col-lg-6 brand-panel d-none d-lg-flex">
                    <div class="d-flex gap-3 align-items-center"><div class="brand-logo-box"><i class="fa-solid fa-boxes-stacked"></i></div><strong>N6 WMS</strong></div>
                    <div class="my-5">
                        <h1 class="fw-bold mb-4">Quản lý kho vật tư</h1>
                        <div class="feature-item"><i class="fa-solid fa-arrow-right-arrow-left feature-icon"></i><div><strong>Nhập và xuất kho</strong><p class="feature-desc mb-0">Lập phiếu, xem trước và in chứng từ.</p></div></div>
                        <div class="feature-item"><i class="fa-solid fa-boxes-stacked feature-icon"></i><div><strong>Tồn kho theo lô</strong><p class="feature-desc mb-0">Tra cứu số lượng có thể xuất và hạn sử dụng.</p></div></div>
                        <div class="feature-item"><i class="fa-solid fa-chart-column feature-icon"></i><div><strong>Báo cáo kho</strong><p class="feature-desc mb-0">Đối chiếu đơn hàng, giá trị nhập và xuất.</p></div></div>
                    </div>
                    <small class="brand-panel-footer">Nhóm 6 · Hệ thống nội bộ</small>
                </div>
                <!-- Right Login Form Panel -->
                <div class="col-lg-6 form-panel d-flex flex-column justify-content-center">
                    <div class="d-flex d-lg-none align-items-center gap-3 mb-4">
                        <div class="brand-logo-box">
                            <i class="fa-solid fa-boxes-stacked"></i>
                        </div>
                        <div>
                            <h5 class="mb-0 fw-bold text-dark">N6 WMS</h5>
                            <small class="text-muted">HỆ THỐNG QUẢN LÝ KHO HÀNG</small>
                        </div>
                    </div>

                    <div class="mb-4">
                        <span class="badge bg-primary bg-opacity-10 text-primary fw-semibold px-3 py-2 rounded-pill mb-2">
                            <i class="fa-solid fa-shield-halved me-1"></i> Cổng xác thực nội bộ
                        </span>
                        <h3 class="fw-bold text-dark mb-1 form-panel-title">Đăng nhập</h3>
                        <p class="text-secondary small mb-0">Sử dụng tài khoản do quản lý cấp.</p>
                    </div>

                    <asp:Label ID="lblThongBao" runat="server" CssClass="d-block mb-3" EnableViewState="false"></asp:Label>

                    <div class="mb-3">
                        <label class="form-label-wms" for="<%= txtTenDangNhap.ClientID %>">Tên đăng nhập</label>
                        <div class="input-group input-group-wms">
                            <span class="input-group-text"><i class="fa-regular fa-user"></i></span>
                            <asp:TextBox ID="txtTenDangNhap" runat="server" CssClass="form-control" placeholder="Nhập tên đăng nhập..." autocomplete="username"></asp:TextBox>
                        </div>
                    </div>

                    <div class="mb-4">
                        <div class="d-flex justify-content-between align-items-center">
                            <label class="form-label-wms" for="<%= txtMatKhau.ClientID %>">Mật khẩu</label>
                        </div>
                        <div class="input-group input-group-wms">
                            <span class="input-group-text"><i class="fa-solid fa-key"></i></span>
                            <asp:TextBox ID="txtMatKhau" runat="server" CssClass="form-control with-toggle" TextMode="Password" placeholder="Nhập mật khẩu..." autocomplete="current-password"></asp:TextBox>
                            <button type="button" class="btn btn-toggle-pw" onclick="batTatMatKhau(this)" title="Hiện/Ẩn mật khẩu" aria-label="Hiện hoặc ẩn mật khẩu">
                                <i class="fa-regular fa-eye"></i>
                            </button>
                        </div>
                    </div>

                    <div class="d-grid mb-4">
                        <asp:Button ID="btnLogin" runat="server" Text="Đăng nhập" CssClass="btn btn-primary btn-login-submit text-white" OnClick="btnLogin_Click" />
                    </div>

                    <div class="p-3 rounded-3 d-flex align-items-center gap-3 login-help-box">
                        <div class="login-help-icon">
                            <i class="fa-solid fa-headset"></i>
                        </div>
                        <div class="small text-secondary">
                            Quên mật khẩu hoặc cần cấp quyền truy cập? Vui lòng liên hệ <strong class="text-dark">Quản trị viên hệ thống (Admin)</strong> để được hỗ trợ đặt lại mật khẩu.
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </form>

    <script src='<%= ResolveUrl("~/Scripts/bootstrap.bundle.min.js") %>'></script>
    <script>
        function batTatMatKhau(btn) {
            var input = document.getElementById('<%= txtMatKhau.ClientID %>');
            var icon = btn.querySelector('i');
            if (!input) return;
            if (input.type === 'password') {
                input.type = 'text';
                icon.className = 'fa-regular fa-eye-slash';
            } else {
                input.type = 'password';
                icon.className = 'fa-regular fa-eye';
            }
        }
    </script>
</body>
</html>
