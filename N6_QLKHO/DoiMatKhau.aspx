<%@ Page Title="Đổi mật khẩu" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="DoiMatKhau.aspx.cs" Inherits="N6_QLKHO.DoiMatKhau" %>
<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
    <header class="page-header"><h1 class="page-title">Đổi mật khẩu</h1></header>
    <section class="wms-card p-4" style="max-width: 35rem">
        <p>Nhập mật khẩu hiện tại để xác nhận tài khoản. Mật khẩu mới dài từ 8 đến 50 ký tự.</p>
        <asp:Label ID="Note" runat="server" role="alert" EnableViewState="false" />
        <asp:Label runat="server" AssociatedControlID="CurrentPassword" CssClass="form-label fw-semibold">Mật khẩu hiện tại</asp:Label>
        <asp:TextBox ID="CurrentPassword" runat="server" TextMode="Password" autocomplete="current-password" CssClass="form-control mb-3" />
        <asp:Label runat="server" AssociatedControlID="NewPassword" CssClass="form-label fw-semibold">Mật khẩu mới</asp:Label>
        <asp:TextBox ID="NewPassword" runat="server" TextMode="Password" autocomplete="new-password" CssClass="form-control mb-3" />
        <asp:Label runat="server" AssociatedControlID="ConfirmPassword" CssClass="form-label fw-semibold">Nhập lại mật khẩu mới</asp:Label>
        <asp:TextBox ID="ConfirmPassword" runat="server" TextMode="Password" autocomplete="new-password" CssClass="form-control mb-3" />
        <asp:Button runat="server" ID="SavePassword" Text="Đổi mật khẩu" CssClass="btn btn-primary" OnClick="ChangePassword" />
    </section>
</asp:Content>
