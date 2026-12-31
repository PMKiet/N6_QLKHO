<%@ Page Title="Đổi mật khẩu" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="DoiMatKhau.aspx.cs" Inherits="N6_QLKHO.DoiMatKhau" %>
<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
    <header class="page-header"><h1 class="page-title">Đổi mật khẩu</h1></header>
    <div class="account-layout">
        <section class="wms-card mb-0">
            <div class="wms-card-header"><h2 class="section-title"><i class="fa-solid fa-key"></i>Thông tin xác thực</h2></div>
            <div class="account-form">
                <asp:Label ID="Note" runat="server" role="alert" EnableViewState="false" />
                <div class="mb-3">
                    <asp:Label runat="server" AssociatedControlID="CurrentPassword" CssClass="form-label">Mật khẩu hiện tại</asp:Label>
                    <div class="input-group">
                        <asp:TextBox ID="CurrentPassword" runat="server" TextMode="Password" autocomplete="current-password" CssClass="form-control" />
                        <button type="button" class="btn btn-outline-secondary reveal" aria-label="Hiện mật khẩu hiện tại" aria-pressed="false">
                            <i class="fa-regular fa-eye" aria-hidden="true"></i>
                        </button>
                    </div>
                </div>
                <div class="mb-3">
                    <asp:Label runat="server" AssociatedControlID="NewPassword" CssClass="form-label">Mật khẩu mới</asp:Label>
                    <div class="input-group">
                        <asp:TextBox ID="NewPassword" runat="server" TextMode="Password" autocomplete="new-password" CssClass="form-control" />
                        <button type="button" class="btn btn-outline-secondary reveal" aria-label="Hiện mật khẩu mới" aria-pressed="false">
                            <i class="fa-regular fa-eye" aria-hidden="true"></i>
                        </button>
                    </div>
                </div>
                <div class="mb-3">
                    <asp:Label runat="server" AssociatedControlID="ConfirmPassword" CssClass="form-label">Nhập lại mật khẩu mới</asp:Label>
                    <div class="input-group">
                        <asp:TextBox ID="ConfirmPassword" runat="server" TextMode="Password" autocomplete="new-password" CssClass="form-control" />
                        <button type="button" class="btn btn-outline-secondary reveal" aria-label="Hiện nhập lại mật khẩu mới" aria-pressed="false">
                            <i class="fa-regular fa-eye" aria-hidden="true"></i>
                        </button>
                    </div>
                </div>
                <div class="d-flex justify-content-end border-top pt-3 mt-4">
                    <asp:Button runat="server" ID="SavePassword" Text="Đổi mật khẩu" CssClass="btn btn-primary px-4 py-2" OnClick="ChangePassword" />
                </div>
            </div>
        </section>
        <aside class="account-notes">
            <h2 class="section-title"><i class="fa-solid fa-shield-halved"></i>Yêu cầu mật khẩu</h2>
            <ul>
                <li>Mật khẩu mới dài từ 8 đến 50 ký tự.</li>
                <li>Dùng mật khẩu khác mật khẩu hiện tại.</li>
                <li>Nhập lại chính xác mật khẩu mới.</li>
            </ul>
            <h3>Quên mật khẩu hiện tại?</h3>
            <p>Liên hệ quản lý để đặt lại mật khẩu cho tài khoản của bạn.</p>
        </aside>
    </div>
    <script>
        document.querySelectorAll('.reveal').forEach(button => {
            button.addEventListener('click', () => {
                const input = button.previousElementSibling;
                const show = input.type === 'password';
                input.type = show ? 'text' : 'password';
                button.setAttribute('aria-pressed', String(show));
                button.firstElementChild.className = show ? 'fa-regular fa-eye-slash' : 'fa-regular fa-eye';
            });
        });
    </script>
</asp:Content>
