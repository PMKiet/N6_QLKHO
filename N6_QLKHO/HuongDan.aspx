<%@ Page Title="Hướng dẫn sử dụng" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="HuongDan.aspx.cs" Inherits="N6_QLKHO.HuongDan" %>
<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
    <header class="page-header"><h1 class="page-title">Hướng dẫn sử dụng</h1></header>
    <article class="wms-card p-4 guide">
        <h2 class="mt-0">Nhân viên kho</h2>
        <ol>
            <li>Tra cứu mặt hàng trên <a href="TonKho.aspx">Tồn kho</a>. Đọc từng lô theo hạn. Số khả dụng chỉ gồm hàng có hạn từ hôm nay trở đi.</li>
            <li>Mở <a href="PhieuNhap.aspx">Phiếu nhập</a>, chọn nhà cung cấp, hàng, số lượng, đơn giá và hạn lô. Nhấn <b>+ Thêm dòng</b> cho từng mặt hàng. Xem trước, đối chiếu tổng tiền rồi nhấn <b>Xác nhận lập phiếu nhập</b>. Xem trước chưa tăng tồn.</li>
            <li>Ở <a href="DonDatHang.aspx">Đơn đặt hàng</a>, thêm đơn, chọn khách và hàng, nhập số lượng và đơn giá, nhấn <b>Lưu đơn</b>. Kiểm tra chi tiết trước khi xuất.</li>
            <li>Mở <a href="PhieuXuat.aspx">Phiếu xuất</a>. Chọn đơn hoặc xuất trực tiếp, thêm từng dòng, xem trước rồi nhấn <b>Xác nhận lập phiếu xuất</b>. Kho trừ lô còn hạn gần nhất trước. Nếu thiếu hàng, kiểm tra lại số khả dụng và giảm số lượng.</li>
            <li>Tra cứu mã phiếu trong <a href="LichSuKho.aspx">Lịch sử</a> trước khi gửi lại nếu mạng bị ngắt. Nếu trùng mã, kiểm tra phiếu cũ rồi dùng mã mới cho giao dịch khác. Dùng biểu tượng in để xem chứng từ.</li>
            <li>Xem <a href="CanhBao.aspx">Cảnh báo</a> để lọc lô sắp hết hạn hoặc hàng tồn thấp. Trên trang Tồn kho, lọc trước khi chọn xuất Excel.</li>
            <li>Chọn <a href="DoiMatKhau.aspx">Đổi mật khẩu</a> để tự thay mật khẩu. Khi rời máy, mở menu tài khoản ở góc trên và chọn <b>Đăng xuất</b>.</li>
        </ol>
        <asp:Panel ID="AdminGuide" runat="server" Visible="false">
            <h2>Quản lý</h2>
            <ul>
                <li>Tạo <a href="LoaiHangHoa.aspx">loại hàng</a> trước khi thêm <a href="HangHoa.aspx">hàng hóa</a>. Tạo <a href="NhaCungCap.aspx">nhà cung cấp</a> trước khi nhập. Giữ hồ sơ nếu đã có chứng từ liên quan.</li>
                <li>Trong <a href="QuanLyTaiKhoan.aspx">Quản lý tài khoản</a>, chọn vai trò khi thêm. Dùng nút chìa khóa để nhập mật khẩu mới và lưu thay đổi. Mở khóa là thao tác riêng.</li>
                <li>Trong Lịch sử, chọn đúng tab và mã phiếu trước khi hủy. Không hủy phiếu nhập nếu lô đã xuất quá số còn lại. Phiếu xuất thiếu phân bổ lô cần được đối chiếu trước khi xử lý.</li>
                <li>Mở <a href="CaiDatHeThong.aspx">Cài đặt</a> để chỉnh ngưỡng và tùy chọn tự cập nhật đơn. Mở <a href="SaoLuu.aspx">Sao lưu và phục hồi</a> để gửi yêu cầu cho người vận hành.</li>
            </ul>
        </asp:Panel>
    </article>
</asp:Content>
