<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="N6_QLKHO.Login" %>

<!DOCTYPE html>
<html lang="vi">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Đăng nhập hệ thống - N6 WMS</title>
    <link rel="preconnect" href="https://fonts.googleapis.com" />
    <link rel="preconnect" href="https://fonts.gstatic.com" crossorigin="anonymous" />
    <link href="https://fonts.googleapis.com/css2?family=Inter:wght@400;500;600;700;800&display=swap" rel="stylesheet" />
    <link href="~/Content/bootstrap.min.css" rel="stylesheet" />
    <link href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css" rel="stylesheet" />
    <link href="~/assets/css/main.css" rel="stylesheet" />
    <link href="~/assets/css/components.css" rel="stylesheet" />
    <link href="~/assets/css/responsive.css" rel="stylesheet" />
    <link href="~/Content/site.css" rel="stylesheet" />
</head>
<body class="login-page">
    <form id="form1" runat="server" class="w-100 d-flex justify-content-center">
        <div class="login-wrapper">
            <div class="row g-0">
                <!-- Left Branding Panel -->
                <div class="col-lg-6 brand-panel d-none d-lg-flex">
                    <div>
                        <div class="d-flex align-items-center justify-content-between mb-4">
                            <div class="d-flex align-items-center gap-3">
                                <div class="brand-logo-box">
                                    <i class="fa-solid fa-boxes-stacked"></i>
                                </div>
                                <div>
                                    <h5 class="mb-0 fw-bold brand-title-text text-white">N6 WMS</h5>
                                    <small class="brand-desc-text">Warehouse Management System</small>
                                </div>
                            </div>
                            <span class="status-pill">
                                <span class="status-dot"></span> Hệ thống sẵn sàng
                            </span>
                        </div>

                        <h2 class="fw-bold mb-2 mt-2 brand-heading-text text-white">HỆ THỐNG QUẢN LÝ KHO HÀNG</h2>
                        <p class="mb-4 brand-subtitle">
                            Phần mềm quản lý kho vật tư tập trung giúp doanh nghiệp kiểm soát chặt chẽ quy trình nhập xuất, tồn kho theo lô và phân quyền nhân sự an toàn.
                        </p>

                        <div class="mt-2">
                            <div class="feature-item">
                                <div class="feature-icon">
                                    <i class="fa-solid fa-right-left"></i>
                                </div>
                                <div>
                                    <div class="fw-semibold small feature-title text-white">1. Quản lý nhập và xuất kho</div>
                                    <div class="small feature-desc">Lập phiếu nhập, phiếu xuất nhanh chóng, đối chiếu đơn hàng và in chứng từ chuẩn.</div>
                                </div>
                            </div>
                            <div class="feature-item">
                                <div class="feature-icon">
                                    <i class="fa-solid fa-warehouse"></i>
                                </div>
                                <div>
                                    <div class="fw-semibold small feature-title text-white">2. Theo dõi số lượng tồn kho</div>
                                    <div class="small feature-desc">Kiểm soát chính xác số lượng tồn thực tế theo từng lô hàng và mặt hàng.</div>
                                </div>
                            </div>
                            <div class="feature-item">
                                <div class="feature-icon">
                                    <i class="fa-solid fa-bell"></i>
                                </div>
                                <div>
                                    <div class="fw-semibold small feature-title text-white">3. Cảnh báo hàng hóa và hạn sử dụng</div>
                                    <div class="small feature-desc">Phát hiện kịp thời các mặt hàng sắp chạm ngưỡng tồn tối thiểu hoặc cận hạn dùng.</div>
                                </div>
                            </div>
                            <div class="feature-item mb-0">
                                <div class="feature-icon">
                                    <i class="fa-solid fa-user-shield"></i>
                                </div>
                                <div>
                                    <div class="fw-semibold small feature-title text-white">4. Quản lý tài khoản và phân quyền</div>
                                    <div class="small feature-desc">Phân quyền rõ ràng giữa Quản trị viên (Admin) và Nhân viên kho, bảo mật phiên làm việc.</div>
                                </div>
                            </div>
                        </div>
                    </div>

                    <div class="pt-3 mt-4 d-flex justify-content-between align-items-center small brand-panel-footer">
                        <span>&copy; <%: DateTime.Now.Year %> N6 WMS - Bản quyền thuộc Nhóm 6</span>
                        <span>Phiên bản Enterprise 2.4</span>
                    </div>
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
                        <h3 class="fw-bold text-dark mb-1 form-panel-title">Đăng nhập tài khoản</h3>
                        <p class="text-secondary small mb-0">Vui lòng nhập tên đăng nhập và mật khẩu được cấp để truy cập hệ thống.</p>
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
                        <asp:Button ID="btnLogin" runat="server" Text="ĐĂNG NHẬP" CssClass="btn btn-primary btn-login-submit text-white" OnClick="btnLogin_Click" />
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
