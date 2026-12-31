<%@ Page Title="Hướng dẫn sử dụng" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="HuongDan.aspx.cs" Inherits="N6_QLKHO.HuongDan" %>
<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
    <header class="page-header">
        <h1 class="page-title">Hướng dẫn sử dụng</h1>
        <p class="page-subtitle">Chọn tên chức năng để mở trực tiếp màn hình thao tác.</p>
    </header>
    <article class="guide">
        <h2>Nghiệp vụ kho</h2>
        <div class="guide-grid">
            <section>
                <h3><i class="fa-solid fa-file-import"></i><a href="PhieuNhap.aspx">Lập phiếu nhập</a></h3>
                <ol>
                    <li>Chọn nhà cung cấp, mặt hàng và ngày nhập.</li>
                    <li>Nhập số lượng, đơn giá và hạn lô. Nhấn <b>+ Thêm dòng</b> cho từng mặt hàng.</li>
                    <li>Chọn <b>Xem trước phiếu nhập</b>, kiểm tra tổng tiền rồi xác nhận. Tồn kho chỉ tăng sau bước này.</li>
                </ol>
            </section>
            <section>
                <h3><i class="fa-solid fa-file-export"></i><a href="PhieuXuat.aspx">Lập phiếu xuất</a></h3>
                <ol>
                    <li>Chọn đơn đặt hàng hoặc xuất trực tiếp.</li>
                    <li>Kiểm tra lượng khả dụng, thêm từng dòng rồi chọn <b>Xem trước phiếu xuất</b>.</li>
                    <li>Xác nhận để trừ lô còn hạn gần nhất trước. Nếu thiếu hàng, giảm số lượng hoặc kiểm tra lại tồn.</li>
                </ol>
            </section>
            <section>
                <h3><i class="fa-solid fa-cart-shopping"></i><a href="DonDatHang.aspx">Đơn đặt hàng</a></h3>
                <p>Chọn <b>Thêm đơn đặt hàng</b>, nhập thông tin khách và chọn hàng. Đối chiếu số lượng, đơn giá và tổng tiền trước khi chọn <b>Lưu đơn</b>.</p>
                <p>Mở <b>Chi tiết</b> để kiểm tra đơn trước khi lập phiếu xuất.</p>
            </section>
            <section>
                <h3><i class="fa-solid fa-boxes-stacked"></i><a href="TonKho.aspx">Tồn kho theo lô</a></h3>
                <p>Tìm mã hàng và lọc theo hạn trước khi xuất Excel. Số khả dụng tính cả lô hết hạn hôm nay.</p>
                <p>Mở <a href="CanhBao.aspx">Cảnh báo</a> để tra lô gần hết hạn và các mặt hàng dưới mức tối thiểu.</p>
            </section>
            <section>
                <h3><i class="fa-solid fa-clock-rotate-left"></i><a href="LichSuKho.aspx">Lịch sử giao dịch</a></h3>
                <p>Chọn nhập hoặc xuất, tra mã phiếu rồi mở chi tiết để in chứng từ.</p>
                <p>Nếu trùng mã hoặc mất kết nối khi lưu, kiểm tra phiếu đã lập trước khi gửi lại.</p>
            </section>
            <section>
                <h3><i class="fa-solid fa-key"></i><a href="DoiMatKhau.aspx">Tài khoản cá nhân</a></h3>
                <p>Nhập mật khẩu hiện tại và xác nhận mật khẩu mới. Nếu quên mật khẩu, liên hệ quản lý để đặt lại.</p>
                <p>Khi rời máy, mở menu tài khoản ở góc trên bên phải và chọn <b>Đăng xuất</b>.</p>
            </section>
        </div>
        <asp:Panel ID="AdminGuide" runat="server" Visible="false">
            <h2>Dành cho quản lý</h2>
            <div class="guide-grid">
                <section>
                    <h3>Thiết lập danh mục</h3>
                    <p>Tạo <a href="LoaiHangHoa.aspx">loại hàng</a> trước khi thêm <a href="HangHoa.aspx">hàng hóa</a>. Khai báo <a href="NhaCungCap.aspx">nhà cung cấp</a> trước khi nhập. Giữ lại hồ sơ đã có chứng từ liên quan.</p>
                </section>
                <section>
                    <h3>Kiểm soát chứng từ</h3>
                    <p>Trong <a href="LichSuKho.aspx">Lịch sử</a>, kiểm tra mã trước khi hủy. Lô nhập phải còn đủ số lượng. Phiếu xuất thiếu phân bổ lô cần được đối chiếu trước khi xử lý.</p>
                </section>
                <section>
                    <h3>Quản trị hệ thống</h3>
                    <p>Chọn vai trò khi tạo <a href="QuanLyTaiKhoan.aspx">tài khoản</a>. Nút chìa khóa đặt lại mật khẩu, mở khóa là thao tác riêng. Điều chỉnh ngưỡng và tự cập nhật đơn ở <a href="CaiDatHeThong.aspx">Cài đặt</a>. Gửi <a href="SaoLuu.aspx">yêu cầu sao lưu</a> cho người vận hành.</p>
                </section>
            </div>
        </asp:Panel>
    </article>
</asp:Content>
