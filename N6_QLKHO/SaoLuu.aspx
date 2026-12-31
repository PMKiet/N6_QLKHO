<%@ Page Title="Sao lưu và phục hồi" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="SaoLuu.aspx.cs" Inherits="N6_QLKHO.SaoLuu" %>
<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
    <header class="page-header"><h1 class="page-title">Sao lưu và phục hồi</h1></header>
    <div class="ops-layout">
        <section class="wms-card mb-0">
            <div class="wms-card-header">
                <h2 class="section-title"><i class="fa-solid fa-database"></i>Trạng thái xử lý</h2>
                <a href="SaoLuu.aspx" class="btn btn-sm btn-outline-secondary"><i class="fa-solid fa-arrows-rotate me-1"></i>Cập nhật trạng thái</a>
            </div>
            <div class="ops-body">
                <asp:Label runat="server" ID="Status" role="status" CssClass="d-block alert alert-info mb-0" EnableViewState="false" />
                <div class="ops-action">
                    <div>
                        <h3>Sao lưu dữ liệu</h3>
                        <p>Tạo bản sao cơ sở dữ liệu SQL và kiểm tra tệp. Cấu hình giao diện được lưu riêng.</p>
                    </div>
                    <asp:Button runat="server" ID="Backup" OnClick="Queue" CssClass="btn btn-primary" Text="Yêu cầu sao lưu" />
                </div>
                <div class="ops-action">
                    <div>
                        <h3>Phục hồi thử từ bản sao gần nhất</h3>
                        <p>Khôi phục sang cơ sở dữ liệu mới để đối chiếu. Dữ liệu đang sử dụng được giữ nguyên.</p>
                    </div>
                    <asp:Button runat="server" ID="Restore" OnClick="Queue" CssClass="btn btn-outline-primary" Text="Yêu cầu phục hồi thử" OnClientClick="return confirm('Phục hồi vào cơ sở dữ liệu mới để đối chiếu?');" />
                </div>
            </div>
        </section>
        <aside class="ops-steps">
            <h2 class="section-title">Quy trình thực hiện</h2>
            <ol>
                <li><b>Quản lý gửi yêu cầu</b><p>Mỗi lần chỉ xử lý một yêu cầu. Cần có bản sao đã xác minh để phục hồi thử.</p></li>
                <li><b>Người vận hành xử lý</b><p>Người vận hành chạy công cụ quản trị trên máy chủ SQL và kiểm tra kết quả.</p></li>
                <li><b>Quản lý xem kết quả</b><p>Chọn “Cập nhật trạng thái” sau khi người vận hành xử lý xong.</p></li>
            </ol>
        </aside>
    </div>
</asp:Content>
