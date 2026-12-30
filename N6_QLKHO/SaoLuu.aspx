<%@ Page Title="Sao lưu và phục hồi" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="SaoLuu.aspx.cs" Inherits="N6_QLKHO.SaoLuu" %>
<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
    <header class="page-header"><h1 class="page-title">Sao lưu và phục hồi</h1></header>
    <section class="wms-card guide p-4">
        <h2 class="mt-0">Yêu cầu xử lý</h2>
        <p>Chỉ quản lý được gửi yêu cầu. Người vận hành chạy công cụ quản trị trên máy chủ SQL và kiểm tra kết quả. Tải lại trang để cập nhật trạng thái.</p>
        <asp:Label runat="server" ID="Status" role="status" CssClass="d-block alert alert-info" EnableViewState="false" />
        <asp:Button runat="server" ID="Backup" OnClick="Queue" CssClass="btn btn-primary" Text="Yêu cầu sao lưu" />
        <h2>Kiểm tra bản sao gần nhất</h2>
        <p>Phục hồi sang một cơ sở dữ liệu mới để đối chiếu. Dữ liệu đang dùng không bị ghi đè. Bản sao chỉ gồm dữ liệu SQL, không gồm cấu hình giao diện.</p>
        <asp:Button runat="server" ID="Restore" OnClick="Queue" CssClass="btn btn-outline-primary" Text="Yêu cầu phục hồi thử" OnClientClick="return confirm('Phục hồi vào cơ sở dữ liệu mới để đối chiếu?');" />
    </section>
</asp:Content>
