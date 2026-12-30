<%@ Page Title="Quản lý tồn kho theo lô" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="TonKho.aspx.cs" Inherits="N6_QLKHO.TonKho" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="wms-shell">

        <!-- THANH TIÊU ĐỀ TRANG & NÚT ĐIỀU HƯỚNG NHANH -->
        <div class="wms-topbar d-flex flex-column flex-md-row justify-content-between align-items-md-center gap-3">
            <div class="d-flex align-items-center gap-3">
                <div class="page-icon">
                    <i class="fa-solid fa-warehouse"></i>
                </div>
                <div>
                    <div class="d-flex align-items-center gap-2 flex-wrap">
                        <h1 class="page-title mb-0">Quản lý tồn kho theo lô</h1>
                        <span class="badge badge-soft-primary">Kiểm soát FEFO</span>
                    </div>
                    <p class="page-subtitle mt-1">Theo dõi số lượng tồn khả dụng theo từng lô hạn sử dụng, tự động ưu tiên xuất lô hết hạn trước (FEFO).</p>
                </div>
            </div>
            <div class="d-flex flex-wrap align-items-center gap-2">
                <a href="LichSuKho.aspx" class="btn btn-outline-secondary btn-icon px-3 py-2 fw-semibold">
                    <i class="fa-solid fa-clock-rotate-left"></i>
                    <span>Lịch Sử Kho</span>
                </a>
                <a href="PhieuXuat.aspx" class="btn btn-outline-primary btn-icon px-3 py-2 fw-semibold">
                    <i class="fa-solid fa-file-arrow-up"></i>
                    <span>Lập Phiếu Xuất</span>
                </a>
                <a href="PhieuNhap.aspx" class="btn btn-primary btn-icon px-4 py-2 fw-semibold shadow-sm">
                    <i class="fa-solid fa-file-arrow-down"></i>
                    <span>Lập Phiếu Nhập Lô Mới</span>
                </a>
            </div>
        </div>

        <!-- THÔNG BÁO HỆ THỐNG -->
        <asp:Label ID="lblThongBao" runat="server" CssClass="d-block mb-3" EnableViewState="false"></asp:Label>

        <!-- 4 THẺ KPI TỔNG QUAN TỒN KHO (DỮ LIỆU TRỰC TIẾP TỪ SQL SERVER) -->
        <div class="row g-3 mb-4">
            <div class="col-12 col-sm-6 col-xl-3">
                <div class="stat-card stat-primary">
                    <div class="d-flex justify-content-between align-items-start">
                        <div>
                            <div class="stat-label">Tổng Số Lô Tồn Đang Có</div>
                            <div class="stat-value"><asp:Literal ID="litTongLoTon" runat="server" Text="0" /></div>
                        </div>
                        <div class="stat-icon">
                            <i class="fa-solid fa-layer-group"></i>
                        </div>
                    </div>
                    <div class="stat-sub">
                        <i class="fa-solid fa-cubes text-primary me-1"></i><span class="fw-semibold text-dark tabular-nums"><asp:Literal ID="litSoMatHang" runat="server" Text="0" /></span> mặt hàng (SKU) đang lưu kho
                    </div>
                </div>
            </div>
            <div class="col-12 col-sm-6 col-xl-3">
                <div class="stat-card stat-success">
                    <div class="d-flex justify-content-between align-items-start">
                        <div>
                            <div class="stat-label">Tổng Tồn Khả Dụng</div>
                            <div class="stat-value text-success"><asp:Literal ID="litTongTonKhaDung" runat="server" Text="0" /></div>
                        </div>
                        <div class="stat-icon">
                            <i class="fa-solid fa-boxes-stacked"></i>
                        </div>
                    </div>
                    <div class="stat-sub">
                        <i class="fa-solid fa-coins text-success me-1"></i>Giá trị: <span class="fw-semibold text-dark tabular-nums"><asp:Literal ID="litGiaTriKhaDung" runat="server" Text="0" /> VND</span>
                    </div>
                </div>
            </div>
            <div class="col-12 col-sm-6 col-xl-3">
                <div class="stat-card stat-warning">
                    <div class="d-flex justify-content-between align-items-start">
                        <div>
                            <div class="stat-label">Lô Sắp Hết Hạn (&le; <asp:Literal ID="litNguongHanDung" runat="server" Text="30" /> Ngày)</div>
                            <div class="stat-value text-warning"><asp:Literal ID="litLoSapHetHan" runat="server" Text="0" /></div>
                        </div>
                        <div class="stat-icon">
                            <i class="fa-solid fa-clock"></i>
                        </div>
                    </div>
                    <div class="stat-sub">
                        <a href="CanhBao.aspx" class="text-decoration-none fw-semibold text-warning">
                            <i class="fa-solid fa-arrow-up-right-from-square me-1"></i>Xem trang Cảnh báo hạn
                        </a>
                    </div>
                </div>
            </div>
            <div class="col-12 col-sm-6 col-xl-3">
                <div class="stat-card stat-danger">
                    <div class="d-flex justify-content-between align-items-start">
                        <div>
                            <div class="stat-label">Lô Đã Hết Hạn</div>
                            <div class="stat-value text-danger"><asp:Literal ID="litLoDaHetHan" runat="server" Text="0" /></div>
                        </div>
                        <div class="stat-icon">
                            <i class="fa-solid fa-ban"></i>
                        </div>
                    </div>
                    <div class="stat-sub">
                        <i class="fa-solid fa-lock text-danger me-1"></i>Chặn xuất FEFO (<span class="fw-semibold text-dark tabular-nums"><asp:Literal ID="litSoLuongHetHan" runat="server" Text="0" /></span> SP quá hạn)
                    </div>
                </div>
            </div>
        </div>

        <!-- KHUNG BỘ LỌC & TÌM KIẾM LÔ TỒN KHO -->
        <asp:Panel ID="pnlBoLoc" runat="server" DefaultButton="btnSearch" CssClass="wms-card filter-card">
            <div class="wms-card-header">
                <h5 class="section-title">
                    <i class="fa-solid fa-filter"></i>
                    <span>Bộ Lọc Tra Cứu Lô Hàng Tồn Kho</span>
                </h5>
                <span class="text-muted small">Tra cứu nhanh theo mã SKU, tên vật tư, loại hàng hoặc tình trạng hạn dùng</span>
            </div>
            <div class="card-body p-4">
                <div class="row g-3 align-items-end">
                    <div class="col-12 col-md-5">
                        <label class="form-label-wms">Tìm kiếm mặt hàng / mã SKU</label>
                        <div class="input-group">
                            <span class="input-group-text bg-white border-end-0 text-muted"><i class="fa-solid fa-magnifying-glass"></i></span>
                            <asp:TextBox ID="txtFilterTonKho" runat="server" CssClass="form-control border-start-0 ps-0" Placeholder="Nhập mã hàng (VD: HH01), tên vật tư hoặc loại hàng..."></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-12 col-md-4">
                        <label class="form-label-wms">Trạng thái lô hạn dùng</label>
                        <asp:DropDownList ID="ddlTrangThaiLo" runat="server" CssClass="form-select">
                            <asp:ListItem Value="" Text="-- Tất cả trạng thái lô --" />
                            <asp:ListItem Value="safe" Text="Còn hạn an toàn" />
                            <asp:ListItem Value="watch" Text="Cần theo dõi" />
                            <asp:ListItem Value="warning" Text="Sắp hết hạn (0 - 30 ngày)" />
                            <asp:ListItem Value="expired" Text="Đã hết hạn sử dụng" />
                            <asp:ListItem Value="outofstock" Text="Hết tồn kho (Số lượng = 0)" />
                        </asp:DropDownList>
                    </div>
                    <div class="col-12 col-md-3 d-flex align-items-end gap-2">
                        <asp:Button ID="btnSearch" runat="server" Text="Lọc dữ liệu" CssClass="btn btn-primary w-100 py-2 fw-semibold shadow-sm" OnClick="btnSearch_Click" />
                        <asp:Button ID="btnReset" runat="server" Text="Làm mới" CssClass="btn btn-outline-secondary py-2 px-3 fw-semibold" OnClick="btnReset_Click" CausesValidation="false" ToolTip="Đặt lại bộ lọc" />
                    </div>
                </div>
            </div>
        </asp:Panel>

        <!-- BẢNG HIỂN THỊ DANH SÁCH LÔ TỒN KHO -->
        <div class="wms-card mb-0">
            <div class="wms-card-header">
                <h5 class="section-title">
                    <i class="fa-solid fa-boxes-packing"></i>
                    <span>Bảng Chi Tiết Lô Tồn Kho Hiện Hành</span>
                </h5>
                <div class="d-flex flex-wrap align-items-center gap-2">
                    <span class="badge badge-soft-primary">
                        <i class="fa-solid fa-list-ol me-1"></i><asp:Literal ID="litTongKetQua" runat="server" Text="0" /> lô
                    </span>
                    <span class="badge badge-soft-success">
                        <i class="fa-solid fa-circle-dot me-1"></i>Ưu tiên FEFO
                    </span>
                    <asp:LinkButton ID="btnXuatExcel" runat="server" CssClass="btn btn-outline-success btn-sm fw-semibold bg-white px-3 py-2 shadow-xs" OnClick="btnXuatExcel_Click" CausesValidation="false" ToolTip="Xuất danh sách tồn kho theo bộ lọc hiện tại ra file Excel">
                        <i class="fa-solid fa-file-excel me-1"></i> Xuất Excel
                    </asp:LinkButton>
                </div>
            </div>
            <div class="card-body p-0">
                <div class="table-responsive">
                    <asp:GridView ID="gvTonKho" runat="server"
                        CssClass="table table-custom table-hover mb-0 align-middle"
                        AutoGenerateColumns="false" GridLines="None"
                        DataKeyNames="MaHangHoa,HanSuDung"
                        AllowPaging="true" PageSize="10"
                        PagerStyle-CssClass="pager-custom" PagerStyle-HorizontalAlign="Center"
                        EmptyDataText="Không tìm thấy lô tồn kho phù hợp."
                        OnPageIndexChanging="gvTonKho_PageIndexChanging">
                        <Columns>
                            <asp:TemplateField HeaderText="STT" ItemStyle-Width="60px" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center" HeaderStyle-CssClass="text-center col-nowrap" ItemStyle-CssClass="text-center col-nowrap tabular-nums">
                                <ItemTemplate>
                                    <span class="text-muted fw-semibold tabular-nums"><%#: Eval("STT") %></span>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Mã Hàng" ItemStyle-Width="110px" HeaderStyle-CssClass="col-nowrap" ItemStyle-CssClass="col-nowrap">
                                <ItemTemplate>
                                    <span class="sku-badge"><%#: Eval("MaHangHoa") %></span>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Tên Hàng Hóa">
                                <ItemTemplate>
                                    <span class="fw-semibold text-dark"><%#: Eval("TenHangHoa") %></span>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Loại Hàng" HeaderStyle-CssClass="col-nowrap" ItemStyle-CssClass="col-nowrap">
                                <ItemTemplate>
                                    <span class="badge badge-category"><%#: Eval("TenLoai") %></span>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="ĐVT" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center" HeaderStyle-CssClass="text-center col-nowrap" ItemStyle-CssClass="text-center col-nowrap fw-medium text-secondary">
                                <ItemTemplate>
                                    <%#: Eval("DonViTinh") %>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Hạn Sử Dụng Lô" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center" HeaderStyle-CssClass="text-center col-nowrap" ItemStyle-CssClass="text-center col-nowrap tabular-nums">
                                <ItemTemplate>
                                    <span class="badge badge-soft-secondary tabular-nums">
                                        <i class="fa-regular fa-calendar-days me-1"></i><%#: Eval("HanSuDung", "{0:dd/MM/yyyy}") %>
                                    </span>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Số Ngày Còn Lại" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center" HeaderStyle-CssClass="text-center col-nowrap" ItemStyle-CssClass="text-center col-nowrap tabular-nums">
                                <ItemTemplate>
                                    <%# FormatSoNgayConLai(Eval("SoNgayConLai"), Eval("SoLuongTon")) %>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Số Lượng Tồn" ItemStyle-HorizontalAlign="Right" HeaderStyle-HorizontalAlign="Right" HeaderStyle-CssClass="text-end col-nowrap" ItemStyle-CssClass="text-end col-nowrap tabular-nums">
                                <ItemTemplate>
                                    <span class='fw-bold tabular-nums <%# Convert.ToInt32(Eval("SoLuongTon")) <= 0 ? "text-muted" : "text-dark" %>'>
                                        <%#: Eval("SoLuongTon", "{0:N0}") %>
                                    </span>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Giá Trị Tồn" ItemStyle-HorizontalAlign="Right" HeaderStyle-HorizontalAlign="Right" HeaderStyle-CssClass="text-end col-nowrap" ItemStyle-CssClass="text-end col-nowrap tabular-nums">
                                <ItemTemplate>
                                    <span class='fw-bold tabular-nums <%# Convert.ToInt32(Eval("SoLuongTon")) <= 0 ? "text-muted" : "text-success" %>'>
                                        <%#: Eval("GiaTriTon", "{0:N0}") %> VND
                                    </span>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Trạng Thái Lô" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center" HeaderStyle-CssClass="text-center col-nowrap" ItemStyle-CssClass="text-center col-nowrap">
                                <ItemTemplate>
                                    <%# RenderTrangThaiBadge(Eval("SoLuongTon"), Eval("SoNgayConLai")) %>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Thao Tác Nhanh" ItemStyle-Width="110px" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center" HeaderStyle-CssClass="text-center col-nowrap" ItemStyle-CssClass="text-center col-nowrap">
                                <ItemTemplate>
                                    <div class="row-actions">
                                        <%# RenderThaoTacNhanh(Eval("MaHangHoa"), Eval("SoLuongTon"), Eval("SoNgayConLai")) %>
                                    </div>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                        <EmptyDataTemplate>
                            <div class="empty-state">
                                <div class="empty-state-icon">
                                    <i class="fa-solid fa-warehouse"></i>
                                </div>
                                <div class="fw-semibold text-dark mb-1">Không tìm thấy lô tồn kho phù hợp</div>
                                <p class="small text-muted mb-3">
                                    Chưa có dữ liệu tồn kho khớp với bộ lọc hiện tại. Số lượng tồn theo lô được cộng tự động khi lập <strong>Phiếu Nhập Kho</strong> và trừ theo nguyên tắc FEFO khi lập <strong>Phiếu Xuất Kho</strong>.
                                </p>
                                <div class="d-flex flex-wrap justify-content-center gap-2">
                                    <a href="PhieuNhap.aspx" class="btn btn-primary btn-sm px-3 fw-semibold shadow-sm">
                                        <i class="fa-solid fa-plus me-1"></i> Nhập lô hàng mới
                                    </a>
                                    <a href="HangHoa.aspx" class="btn btn-outline-secondary btn-sm px-3 fw-semibold">
                                        <i class="fa-solid fa-box me-1"></i> Xem danh mục hàng hóa
                                    </a>
                                    <a href="CanhBao.aspx" class="btn btn-outline-warning btn-sm px-3 fw-semibold">
                                        <i class="fa-solid fa-triangle-exclamation me-1"></i> Kiểm tra cảnh báo hạn dùng
                                    </a>
                                </div>
                            </div>
                        </EmptyDataTemplate>
                    </asp:GridView>
                </div>
            </div>
        </div>

    </div>
</asp:Content>
