<%@ Page Title="Quản lý tồn kho theo lô" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="TonKho.aspx.cs" Inherits="N6_QLKHO.TonKho" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="wms-shell screen-TonKho">

        <!-- THANH TIÊU ĐỀ TRANG & NÚT ĐIỀU HƯỚNG NHANH -->
        <div class="wms-topbar d-flex flex-column flex-md-row justify-content-between align-items-md-center gap-3">
            <div class="d-flex align-items-center gap-3">
                <div class="page-icon">
                    <i class="fa-solid fa-warehouse"></i>
                </div>
                <div>
                    <div class="d-flex align-items-center gap-2 flex-wrap">
                        <h1 class="page-title mb-0">Quản lý tồn kho theo lô</h1>
                    </div>
                    <p class="page-subtitle mt-1">Tra cứu số lượng, hạn sử dụng và giá trị từng lô.</p>
                </div>
            </div>
            <div class="d-flex flex-wrap align-items-center gap-2">
                <a href="LichSuKho.aspx" class="btn btn-outline-secondary btn-icon px-3 py-2 fw-semibold">
                    <i class="fa-solid fa-clock-rotate-left"></i>
                    <span>Lịch sử kho</span>
                </a>
                <a href="PhieuXuat.aspx" class="btn btn-outline-primary btn-icon px-3 py-2 fw-semibold">
                    <i class="fa-solid fa-file-arrow-up"></i>
                    <span>Lập phiếu xuất</span>
                </a>
                <a href="PhieuNhap.aspx" class="btn btn-primary btn-icon px-4 py-2 fw-semibold">
                    <i class="fa-solid fa-file-arrow-down"></i>
                    <span>Lập phiếu nhập lô mới</span>
                </a>
            </div>
        </div>

        <!-- THÔNG BÁO HỆ THỐNG -->
        <asp:Label ID="lblThongBao" runat="server" CssClass="d-block mb-3" EnableViewState="false"></asp:Label>

        <!-- 4 THẺ KPI TỔNG QUAN TỒN KHO (DỮ LIỆU TRỰC TIẾP TỪ SQL SERVER) -->
        <div class="row g-3 mb-3 metrics">
            <div class="col-12 col-sm-6 col-xl-3">
                <div class="stat-card stat-primary">
                    <div class="d-flex justify-content-between align-items-start">
                        <div>
                            <div class="stat-label">Số lô trong kho</div>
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
                            <div class="stat-label">Tổng tồn khả dụng</div>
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
                            <div class="stat-label">Lô sắp hết hạn (&le; <asp:Literal ID="litNguongHanDung" runat="server" Text="30" /> ngày)</div>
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
                            <div class="stat-label">Lô đã hết hạn</div>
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
            <div class="query-panel" role="search" aria-label="Bộ lọc tra cứu">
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
                        <asp:Button ID="btnSearch" runat="server" Text="Lọc dữ liệu" CssClass="btn btn-primary flex-fill py-2 fw-semibold" OnClick="btnSearch_Click" />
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
                    <span>Bảng chi tiết lô tồn kho hiện hành</span>
                </h5>
                <div class="d-flex flex-wrap align-items-center gap-2">
                    <span class="badge badge-soft-primary">
                        <i class="fa-solid fa-list-ol me-1"></i><asp:Literal ID="litTongKetQua" runat="server" Text="0" /> lô
                    </span>
                    <span class="badge badge-soft-success">
                        <i class="fa-solid fa-circle-dot me-1"></i>Ưu tiên FEFO
                    </span>
                    <asp:LinkButton ID="btnXuatExcel" runat="server" CssClass="btn btn-outline-success btn-sm fw-semibold bg-white px-3 py-2" OnClick="btnXuatExcel_Click" CausesValidation="false" ToolTip="Xuất danh sách tồn kho theo bộ lọc hiện tại sang Excel">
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
                            <asp:TemplateField HeaderText="Mã hàng" ItemStyle-Width="110px" HeaderStyle-CssClass="col-nowrap" ItemStyle-CssClass="col-nowrap">
                                <ItemTemplate>
                                    <span class="sku-badge"><%#: Eval("MaHangHoa") %></span>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Tên hàng hóa">
                                <ItemTemplate>
                                    <span class="fw-semibold text-dark"><%#: Eval("TenHangHoa") %></span>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Loại hàng" HeaderStyle-CssClass="col-nowrap" ItemStyle-CssClass="col-nowrap">
                                <ItemTemplate>
                                    <span class="badge badge-category"><%#: Eval("TenLoai") %></span>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="ĐVT" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center" HeaderStyle-CssClass="text-center col-nowrap" ItemStyle-CssClass="text-center col-nowrap fw-medium text-secondary">
                                <ItemTemplate>
                                    <%#: Eval("DonViTinh") %>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Hạn sử dụng lô" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center" HeaderStyle-CssClass="text-center col-nowrap" ItemStyle-CssClass="text-center col-nowrap tabular-nums">
                                <ItemTemplate>
                                    <span class="badge badge-soft-secondary tabular-nums">
                                        <i class="fa-regular fa-calendar-days me-1"></i><%#: Eval("HanSuDung", "{0:dd/MM/yyyy}") %>
                                    </span>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Số ngày còn lại" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center" HeaderStyle-CssClass="text-center col-nowrap" ItemStyle-CssClass="text-center col-nowrap tabular-nums">
                                <ItemTemplate>
                                    <%# FormatSoNgayConLai(Eval("SoNgayConLai"), Eval("SoLuongTon")) %>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Số lượng tồn" ItemStyle-HorizontalAlign="Right" HeaderStyle-HorizontalAlign="Right" HeaderStyle-CssClass="text-end col-nowrap" ItemStyle-CssClass="text-end col-nowrap tabular-nums">
                                <ItemTemplate>
                                    <span class='fw-bold tabular-nums <%# Convert.ToInt32(Eval("SoLuongTon")) <= 0 ? "text-muted" : "text-dark" %>'>
                                        <%#: Eval("SoLuongTon", "{0:N0}") %>
                                    </span>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Giá trị tồn" ItemStyle-HorizontalAlign="Right" HeaderStyle-HorizontalAlign="Right" HeaderStyle-CssClass="text-end col-nowrap" ItemStyle-CssClass="text-end col-nowrap tabular-nums">
                                <ItemTemplate>
                                    <span class='fw-bold tabular-nums <%# Convert.ToInt32(Eval("SoLuongTon")) <= 0 ? "text-muted" : "text-success" %>'>
                                        <%#: Eval("GiaTriTon", "{0:N0}") %> VND
                                    </span>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Trạng thái lô" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center" HeaderStyle-CssClass="text-center col-nowrap" ItemStyle-CssClass="text-center col-nowrap">
                                <ItemTemplate>
                                    <%# RenderTrangThaiBadge(Eval("SoLuongTon"), Eval("SoNgayConLai")) %>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Thao tác nhanh" ItemStyle-Width="110px" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center" HeaderStyle-CssClass="text-center col-nowrap" ItemStyle-CssClass="text-center col-nowrap">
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
                                    Chưa có dữ liệu tồn kho khớp với bộ lọc hiện tại. Số lượng tồn theo lô được cộng tự động khi lập <strong>Phiếu nhập kho</strong> và trừ theo nguyên tắc FEFO khi lập <strong>Phiếu xuất kho</strong>.
                                </p>
                                <div class="d-flex flex-wrap justify-content-center gap-2">
                                    <a href="PhieuNhap.aspx" class="btn btn-primary btn-sm px-3 fw-semibold">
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
