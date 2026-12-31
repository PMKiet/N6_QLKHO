<%@ Page Title="Cài đặt hệ thống" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="CaiDatHeThong.aspx.cs" Inherits="N6_QLKHO.CaiDatHeThong" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="wms-shell screen-CaiDatHeThong">

        <!-- Thông báo trạng thái -->
        <asp:Label ID="lblThongBao" runat="server" CssClass="d-block mb-3" EnableViewState="false" Visible="false" />

        <!-- Panel chặn truy cập trái phép đối với Nhân viên -->
        <asp:Panel ID="pnlCamTruyCap" runat="server" Visible="false" CssClass="wms-card p-5 text-center my-3">
            <div class="mb-3">
                <span class="d-inline-flex align-items-center justify-content-center rounded-circle badge-soft-danger" style="width: 64px; height: 64px; font-size: 1.75rem;">
                    <i class="fa-solid fa-user-lock"></i>
                </span>
            </div>
            <h4 class="fw-bold text-danger mb-2">Bạn không có quyền truy cập chức năng này.</h4>
            <p class="text-secondary mb-4">
                Chỉ quản trị viên được thay đổi cài đặt hệ thống.
            </p>
            <div>
                <a href="Dashboard.aspx" class="btn btn-primary btn-icon fw-semibold px-4 py-2">
                    <i class="fa-solid fa-house"></i>
                    <span>Về trang tổng quan</span>
                </a>
            </div>
        </asp:Panel>

        <!-- Panel nội dung quản trị (chỉ hiển thị cho ADMIN) -->
        <asp:Panel ID="pnlNoiDungQuanTri" runat="server">

        <!-- Thanh tiêu đề trang -->
        <div class="wms-topbar d-flex flex-wrap justify-content-between align-items-center gap-3">
            <div class="d-flex align-items-center gap-3">
                <div class="page-icon">
                    <i class="fa-solid fa-sliders"></i>
                </div>
                <div>
                    <h1 class="page-title mb-1">Cài đặt hệ thống</h1>
                    <p class="page-subtitle">Thiết lập thông tin kho, quy tắc chứng từ và ngưỡng cảnh báo.</p>
                </div>
            </div>
            <div class="d-flex flex-wrap gap-2">
                <a href="QuanLyTaiKhoan.aspx" class="btn btn-outline-secondary btn-icon fw-semibold px-3 py-2">
                    <i class="fa-solid fa-users-gear"></i>
                    <span>Quản lý tài khoản</span>
                </a>
                <asp:Button ID="btnLuuCauHinh" runat="server" Text="Lưu cấu hình" CssClass="btn btn-primary btn-icon fw-semibold px-3 py-2" OnClick="btnLuuCauHinh_Click" />
            </div>
        </div>

        <div class="row g-4">
            <!-- CỘT TRÁI: THÔNG TIN ĐƠN VỊ & QUY TẮC VẬN HÀNH KHO -->
            <div class="col-12 col-xl-7">

                <!-- Card 1: Thông tin đơn vị & kho hàng -->
                <div class="wms-card">
                    <div class="wms-card-header">
                        <h2 class="section-title">
                            <i class="fa-solid fa-building-shield"></i>
                            <span>Thông tin đơn vị và kho hàng</span>
                        </h2>
                        <span class="badge badge-soft-primary px-3 py-1 rounded-pill">Hiển thị trên phiếu in</span>
                    </div>
                    <div class="p-4">
                        <div class="row g-3">
                            <div class="col-12 col-md-8">
                                <label for="<%= txtTenDonVi.ClientID %>" class="form-label-wms">Tên hệ thống hoặc đơn vị chủ quản</label>
                                <asp:TextBox ID="txtTenDonVi" runat="server" CssClass="form-control" MaxLength="200" />
                            </div>
                            <div class="col-12 col-md-4">
                                <label for="<%= txtMaKho.ClientID %>" class="form-label-wms">Mã kho trung tâm</label>
                                <asp:TextBox ID="txtMaKho" runat="server" CssClass="form-control readonly-user" ReadOnly="true" MaxLength="50" />
                            </div>
                            <div class="col-12 col-md-6">
                                <label for="<%= txtBoPhan.ClientID %>" class="form-label-wms">Bộ phận phụ trách</label>
                                <asp:TextBox ID="txtBoPhan" runat="server" CssClass="form-control" MaxLength="200" />
                            </div>
                            <div class="col-12 col-md-6">
                                <label for="<%= txtHotline.ClientID %>" class="form-label-wms">Số điện thoại liên hệ</label>
                                <asp:TextBox ID="txtHotline" runat="server" CssClass="form-control" MaxLength="50" />
                            </div>
                            <div class="col-12">
                                <label for="<%= txtDiaChiKho.ClientID %>" class="form-label-wms">Địa chỉ kho</label>
                                <asp:TextBox ID="txtDiaChiKho" runat="server" CssClass="form-control" MaxLength="300" />
                            </div>
                        </div>
                    </div>
                </div>

                <!-- Card 2: Cấu hình quy tắc mã chứng từ & cảnh báo -->
                <div class="wms-card mb-0">
                    <div class="wms-card-header">
                        <h2 class="section-title">
                            <i class="fa-solid fa-gears"></i>
                            <span>Quy tắc chứng từ và ngưỡng cảnh báo</span>
                        </h2>
                    </div>
                    <div class="p-4">
                        <div class="row g-3">
                            <div class="col-6 col-md-4">
                                <label for="<%= txtPrefixPN.ClientID %>" class="form-label-wms">Tiền tố phiếu nhập</label>
                                <div class="input-group">
                                    <span class="input-group-text">Mã</span>
                                    <asp:TextBox ID="txtPrefixPN" runat="server" CssClass="form-control fw-semibold" MaxLength="15" />
                                </div>
                            </div>
                            <div class="col-6 col-md-4">
                                <label for="<%= txtPrefixPX.ClientID %>" class="form-label-wms">Tiền tố phiếu xuất</label>
                                <div class="input-group">
                                    <span class="input-group-text">Mã</span>
                                    <asp:TextBox ID="txtPrefixPX" runat="server" CssClass="form-control fw-semibold" MaxLength="15" />
                                </div>
                            </div>
                            <div class="col-12 col-md-4">
                                <label for="<%= txtPrefixDH.ClientID %>" class="form-label-wms">Tiền tố đơn hàng</label>
                                <div class="input-group">
                                    <span class="input-group-text">Mã</span>
                                    <asp:TextBox ID="txtPrefixDH" runat="server" CssClass="form-control fw-semibold" MaxLength="15" />
                                </div>
                            </div>

                            <div class="col-12 col-md-6">
                                <label for="<%= txtNguongTonToiThieu.ClientID %>" class="form-label-wms">Ngưỡng cảnh báo tồn kho thấp</label>
                                <div class="input-group">
                                    <asp:TextBox ID="txtNguongTonToiThieu" runat="server" CssClass="form-control" TextMode="Number" min="1" />
                                    <span class="input-group-text">Đơn vị</span>
                                </div>
                            </div>
                            <div class="col-12 col-md-6">
                                <label for="<%= txtCanhBaoHanDung.ClientID %>" class="form-label-wms">Cảnh báo trước khi hết hạn</label>
                                <div class="input-group">
                                    <asp:TextBox ID="txtCanhBaoHanDung" runat="server" CssClass="form-control" TextMode="Number" min="1" />
                                    <span class="input-group-text">Ngày</span>
                                </div>
                            </div>

                            <div class="col-12 pt-2">
                                <div class="bg-light border rounded-3 p-3 d-flex flex-column gap-2">
                                    <div class="form-check form-switch">
                                        <asp:CheckBox ID="chkChongAmKho" runat="server" />
                                        <label class="form-check-label fw-semibold text-dark" for="<%= chkChongAmKho.ClientID %>">
                                            Chặn xuất vượt số lượng tồn kho
                                        </label>
                                    </div>
                                    <div class="form-check form-switch">
                                        <asp:CheckBox ID="chkAutoUpdateOrder" runat="server" />
                                        <label class="form-check-label fw-semibold text-dark" for="<%= chkAutoUpdateOrder.ClientID %>">
                                            Chuyển đơn đặt hàng sang “Đã xuất kho” khi lập phiếu xuất
                                        </label>
                                    </div>
                                    <div class="form-check form-switch">
                                        <asp:CheckBox ID="chkPrintA4" runat="server" />
                                        <label class="form-check-label fw-semibold text-dark" for="<%= chkPrintA4.ClientID %>">
                                            In phiếu nhập và phiếu xuất trên giấy A4 (mẫu 01-VT và 02-VT)
                                        </label>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>

            </div>

            <!-- CỘT PHẢI: THÔNG TIN HỆ THỐNG -->
            <div class="col-12 col-xl-5">

                <div class="wms-card">
                    <div class="wms-card-header">
                        <h2 class="section-title">
                            <i class="fa-solid fa-server"></i>
                            <span>Thông tin hệ thống</span>
                        </h2>
                    </div>
                    <div class="px-4 py-2">
                        <dl class="system-facts mb-0">
                            <div><dt>Nền tảng</dt><dd>ASP.NET Web Forms</dd></div>
                            <div><dt>Hệ quản trị dữ liệu</dt><dd>SQL Server</dd></div>
                            <div><dt>Cơ sở dữ liệu</dt><dd id="databaseName"><%: DatabaseDisplayName %></dd></div>
                            <div><dt>Mật khẩu mới</dt><dd>PBKDF2-HMAC-SHA256</dd></div>
                        </dl>
                        <p class="text-secondary small border-top pt-3 mb-2">
                            Mỗi mật khẩu mới được băm với một giá trị ngẫu nhiên riêng.
                            Hệ thống vẫn xác thực được mật khẩu cũ khi đăng nhập.
                        </p>
                    </div>
                </div>

                <!-- Card 4: Lối tắt quản trị nhanh -->
                <div class="wms-card mb-0">
                    <div class="wms-card-header">
                        <h2 class="section-title">
                            <i class="fa-solid fa-bolt"></i>
                            <span>Quản trị kho</span>
                        </h2>
                    </div>
                    <div class="p-4">
                        <div class="d-grid gap-2">
                            <a href="QuanLyTaiKhoan.aspx" class="btn btn-light border text-start p-3 d-flex align-items-center justify-content-between">
                                <span class="d-flex align-items-center gap-3">
                                    <span class="badge badge-soft-primary p-2 rounded-3"><i class="fa-solid fa-users-gear fs-6"></i></span>
                                    <span>
                                        <span class="d-block fw-bold text-dark">Tài khoản và phân quyền</span>
                                        <small class="text-muted">Tạo tài khoản và chọn vai trò cho từng nhân viên.</small>
                                    </span>
                                </span>
                                <i class="fa-solid fa-chevron-right text-muted"></i>
                            </a>

                            <a href="LichSuKho.aspx" class="btn btn-light border text-start p-3 d-flex align-items-center justify-content-between">
                                <span class="d-flex align-items-center gap-3">
                                    <span class="badge badge-soft-info p-2 rounded-3"><i class="fa-solid fa-file-export fs-6"></i></span>
                                    <span>
                                        <span class="d-block fw-bold text-dark">Lịch sử giao dịch kho</span>
                                        <small class="text-muted">Xuất danh sách phiếu nhập, phiếu xuất sang Excel hoặc Word.</small>
                                    </span>
                                </span>
                                <i class="fa-solid fa-chevron-right text-muted"></i>
                            </a>

                            <a href="CanhBao.aspx" class="btn btn-light border text-start p-3 d-flex align-items-center justify-content-between">
                                <span class="d-flex align-items-center gap-3">
                                    <span class="badge badge-soft-warning p-2 rounded-3"><i class="fa-solid fa-triangle-exclamation fs-6"></i></span>
                                    <span>
                                        <span class="d-block fw-bold text-dark">Cảnh báo hạn sử dụng</span>
                                        <small class="text-muted">Kiểm tra các lô sắp hết hạn và mặt hàng tồn thấp.</small>
                                    </span>
                                </span>
                                <i class="fa-solid fa-chevron-right text-muted"></i>
                            </a>
                        </div>
                    </div>
                </div>

            </div>
        </div>

        </asp:Panel>

    </div>
</asp:Content>
