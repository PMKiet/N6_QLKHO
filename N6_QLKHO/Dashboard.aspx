<%@ Page Title="Tổng quan hệ thống" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="N6_QLKHO.Dashboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="wms-shell">
        <!-- Page Header -->
        <div class="wms-topbar d-flex flex-column flex-md-row justify-content-between align-items-md-center gap-3">
            <div class="d-flex align-items-center gap-3">
                <div class="page-icon">
                    <i class="fa-solid fa-chart-pie"></i>
                </div>
                <div>
                    <h1 class="page-title">Tổng quan kho</h1>
                    <p class="page-subtitle">Theo dõi chỉ số tồn kho, luồng nhập xuất và truy cập nhanh các phân hệ nghiệp vụ</p>
                </div>
            </div>
            <div class="d-flex flex-wrap gap-2">
                <a href="PhieuNhap.aspx" class="btn btn-primary btn-icon fw-semibold shadow-sm">
                    <i class="fa-solid fa-file-import me-1"></i> Lập Phiếu Nhập
                </a>
                <a href="PhieuXuat.aspx" class="btn btn-success btn-icon fw-semibold shadow-sm">
                    <i class="fa-solid fa-file-export me-1"></i> Lập Phiếu Xuất
                </a>
                <a href="TonKho.aspx" class="btn btn-outline-secondary btn-icon fw-semibold">
                    <i class="fa-solid fa-boxes-stacked me-1"></i> Kiểm Kê Tồn Kho
                </a>
            </div>
        </div>

        <asp:Label ID="lblThongBao" runat="server" CssClass="d-block" EnableViewState="false"></asp:Label>

        <!-- 4 KPI Stat Cards -->
        <div class="row g-3 mb-4">
            <div class="col-sm-6 col-xl-3">
                <div class="stat-card stat-primary">
                    <div class="d-flex justify-content-between align-items-start">
                        <div>
                            <div class="stat-label">Tổng mặt hàng</div>
                            <div class="stat-value"><asp:Literal ID="litTongMatHang" runat="server" Text="0" /></div>
                            <div class="stat-sub text-primary fw-medium">
                                <i class="fa-solid fa-layer-group me-1"></i><asp:Literal ID="litSubMatHang" runat="server" />
                            </div>
                        </div>
                        <div class="stat-icon">
                            <i class="fa-solid fa-box-open"></i>
                        </div>
                    </div>
                </div>
            </div>

            <div class="col-sm-6 col-xl-3">
                <div class="stat-card stat-success">
                    <div class="d-flex justify-content-between align-items-start">
                        <div>
                            <div class="stat-label">Phiếu nhập · <%: DateTime.Today.ToString("MM/yyyy") %></div>
                            <div class="stat-value"><asp:Literal ID="litPhieuNhapThang" runat="server" Text="0" /></div>
                            <div class="stat-sub text-success fw-medium">
                                <i class="fa-solid fa-arrow-trend-up me-1"></i><asp:Literal ID="litSubPhieuNhap" runat="server" />
                            </div>
                        </div>
                        <div class="stat-icon">
                            <i class="fa-solid fa-cart-flatbed"></i>
                        </div>
                    </div>
                </div>
            </div>

            <div class="col-sm-6 col-xl-3">
                <div class="stat-card stat-warning">
                    <div class="d-flex justify-content-between align-items-start">
                        <div>
                            <div class="stat-label">Phiếu xuất · <%: DateTime.Today.ToString("MM/yyyy") %></div>
                            <div class="stat-value"><asp:Literal ID="litPhieuXuatThang" runat="server" Text="0" /></div>
                            <div class="stat-sub text-warning fw-medium">
                                <i class="fa-solid fa-truck-fast me-1"></i><asp:Literal ID="litSubPhieuXuat" runat="server" />
                            </div>
                        </div>
                        <div class="stat-icon">
                            <i class="fa-solid fa-truck-ramp-box"></i>
                        </div>
                    </div>
                </div>
            </div>

            <div class="col-sm-6 col-xl-3">
                <div class="stat-card stat-danger">
                    <div class="d-flex justify-content-between align-items-start">
                        <div>
                            <div class="stat-label">Cảnh báo tồn &amp; hạn dùng</div>
                            <div class="stat-value"><asp:Literal ID="litCanhBaoTong" runat="server" Text="0" /></div>
                            <div class="stat-sub text-danger fw-medium">
                                <i class="fa-solid fa-triangle-exclamation me-1"></i><asp:Literal ID="litSubCanhBao" runat="server" />
                            </div>
                        </div>
                        <div class="stat-icon">
                            <i class="fa-solid fa-bell"></i>
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <!-- Warehouse Movement Overview & Category Structure -->
        <div class="row g-4 mb-4">
            <div class="col-lg-8">
                <div class="wms-card h-100 mb-0">
                    <div class="wms-card-header">
                        <h2 class="section-title">
                            <i class="fa-solid fa-chart-column"></i>
                            Số phiếu theo tháng · 6 tháng gần nhất
                        </h2>
                        <div class="d-flex align-items-center gap-3 small fw-semibold text-secondary">
                            <span class="d-inline-flex align-items-center gap-2">
                                <span class="dash-legend-dot dot-import"></span> Nhập kho
                            </span>
                            <span class="d-inline-flex align-items-center gap-2">
                                <span class="dash-legend-dot dot-export"></span> Xuất kho
                            </span>
                        </div>
                    </div>
                    <div class="p-4">
                        <asp:Literal runat="server" ID="EmptyChart" Visible="false" Text="Chưa phát sinh phiếu nhập hoặc xuất trong 6 tháng này." />
                        <div class="dash-chart-grid mb-3">
                            <asp:Repeater ID="rptBieuDo6Thang" runat="server">
                                <ItemTemplate>
                                    <div class="dash-bar-col">
                                        <div class="flow-counts"><span><%# Eval("ImportCount") %></span> / <span><%# Eval("ExportCount") %></span></div>
                                        <div class="dash-bar-pair">
                                            <div class="dash-bar bar-import" style='<%# "height: " + Eval("ImportHeightPct") + "%;" %>' title='<%# Server.HtmlEncode(Convert.ToString(Eval("ImportTooltip"))) %>'></div>
                                            <div class="dash-bar bar-export" style='<%# "height: " + Eval("ExportHeightPct") + "%;" %>' title='<%# Server.HtmlEncode(Convert.ToString(Eval("ExportTooltip"))) %>'></div>
                                        </div>
                                        <span class="dash-bar-label"><%# Server.HtmlEncode(Convert.ToString(Eval("MonthLabel"))) %></span>
                                    </div>
                                </ItemTemplate>
                            </asp:Repeater>
                        </div>

                        <div class="row g-3 pt-2">
                            <div class="col-sm-4">
                                <div class="p-3 rounded-3 bg-light border h-100">
                                    <div class="text-secondary small fw-semibold">Tổng giá trị tồn kho</div>
                                    <div class="fs-5 fw-bold text-dark mt-1 tabular-nums"><asp:Literal ID="litGiaTriTonKho" runat="server" Text="0 VND" /></div>
                                    <div class="text-primary small mt-1"><i class="fa-solid fa-boxes-stacked me-1"></i><asp:Literal ID="litSubGiaTriTon" runat="server" /></div>
                                </div>
                            </div>
                            <div class="col-sm-4">
                                <div class="p-3 rounded-3 bg-light border h-100">
                                    <div class="text-secondary small fw-semibold">Tổng giá trị nhập kho</div>
                                    <div class="fs-5 fw-bold text-dark mt-1 tabular-nums"><asp:Literal ID="litTongGiaTriNhap" runat="server" Text="0 VND" /></div>
                                    <div class="text-success small mt-1"><i class="fa-solid fa-file-import me-1"></i><asp:Literal ID="litSubGiaTriNhap" runat="server" /></div>
                                </div>
                            </div>
                            <div class="col-sm-4">
                                <div class="p-3 rounded-3 bg-light border h-100">
                                    <div class="text-secondary small fw-semibold">Tổng giá trị xuất kho</div>
                                    <div class="fs-5 fw-bold text-dark mt-1 tabular-nums"><asp:Literal ID="litTongGiaTriXuat" runat="server" Text="0 VND" /></div>
                                    <div class="text-warning small mt-1"><i class="fa-solid fa-clipboard-check me-1"></i><asp:Literal ID="litSubGiaTriXuat" runat="server" /></div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>

            <div class="col-lg-4">
                <div class="wms-card h-100 mb-0">
                    <div class="wms-card-header">
                        <h2 class="section-title">
                            <i class="fa-solid fa-layer-group"></i>
                            Cơ Cấu Nhóm Hàng Tồn Kho
                        </h2>
                        <span class="badge badge-soft-primary"><asp:Literal ID="litCoCauBadge" runat="server" Text="Theo tỷ trọng" /></span>
                    </div>
                    <div class="p-4">
                        <asp:Repeater ID="rptCoCauNhomHang" runat="server">
                            <ItemTemplate>
                                <div class="mb-4">
                                    <div class="d-flex justify-content-between align-items-center small mb-1 gap-2">
                                        <span class="fw-semibold text-dark text-truncate" title='<%# Server.HtmlEncode(Convert.ToString(Eval("TenLoai"))) %>'><%# Server.HtmlEncode(Convert.ToString(Eval("TenLoai"))) %></span>
                                        <span class='fw-bold text-nowrap tabular-nums <%# Eval("TextClass") %>'><%# Server.HtmlEncode(Convert.ToString(Eval("ShareText"))) %></span>
                                    </div>
                                    <div class="dash-progress-track">
                                        <div class="dash-progress-fill" style='<%# "width: " + Eval("WidthCss") + "%; background: " + Eval("ColorCss") + ";" %>'></div>
                                    </div>
                                    <div class="d-flex justify-content-between text-secondary mt-1" style="font-size: 0.74rem;">
                                        <span><%# Server.HtmlEncode(Convert.ToString(Eval("SkuText"))) %></span>
                                        <span class="tabular-nums"><%# Server.HtmlEncode(Convert.ToString(Eval("QtyText"))) %></span>
                                    </div>
                                </div>
                            </ItemTemplate>
                        </asp:Repeater>

                        <asp:Panel ID="pnlEmptyNhomHang" runat="server" Visible="false" CssClass="text-center text-secondary small py-4">
                            <i class="fa-solid fa-layer-group d-block fs-4 mb-2 text-muted"></i>
                            Chưa có dữ liệu nhóm hàng hóa.
                        </asp:Panel>

                        <div class="p-3 rounded-3 bg-light border d-flex align-items-center justify-content-between gap-2">
                            <div>
                                <div class="fw-semibold text-dark small">Cảnh báo tồn kho &amp; hạn dùng</div>
                                <div class="text-secondary small"><asp:Literal ID="litCanhBaoBoxSub" runat="server" /></div>
                            </div>
                            <a href="CanhBao.aspx" class="btn btn-sm btn-outline-primary fw-semibold text-nowrap">
                                Xem ngay <i class="fa-solid fa-arrow-right ms-1"></i>
                            </a>
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <!-- Recent Import/Export Activity -->
        <div class="wms-card mb-4">
            <div class="wms-card-header">
                <h2 class="section-title">
                    <i class="fa-solid fa-clock-rotate-left"></i>
                    Hoạt Động Nhập - Xuất Gần Đây
                </h2>
                <a href="LichSuKho.aspx" class="btn btn-sm btn-outline-primary fw-semibold">
                    Xem tất cả <i class="fa-solid fa-arrow-right ms-1"></i>
                </a>
            </div>
            <div class="card-body p-0">
                <div class="table-responsive">
                    <asp:GridView ID="gvHoatDongGanDay" runat="server" CssClass="table table-custom table-hover align-middle mb-0"
                        AutoGenerateColumns="false" GridLines="None">
                        <Columns>
                            <asp:TemplateField HeaderText="Loại Phiếu" HeaderStyle-CssClass="col-nowrap" ItemStyle-CssClass="col-nowrap">
                                <ItemTemplate>
                                    <span class='badge rounded-pill px-3 py-2 <%# Convert.ToString(Eval("LoaiCode")) == "IMPORT" ? "badge-soft-primary" : "badge-soft-success" %>'>
                                        <i class='fa-solid <%# Convert.ToString(Eval("LoaiCode")) == "IMPORT" ? "fa-file-arrow-down" : "fa-file-arrow-up" %> me-1'></i><%# Server.HtmlEncode(Convert.ToString(Eval("LoaiGiaoDich"))) %>
                                    </span>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Mã Phiếu" HeaderStyle-CssClass="col-nowrap" ItemStyle-CssClass="col-nowrap">
                                <ItemTemplate>
                                    <span class="sku-badge"><%# Server.HtmlEncode(Convert.ToString(Eval("MaPhieu"))) %></span>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Thời Gian" HeaderStyle-CssClass="col-nowrap" ItemStyle-CssClass="col-nowrap text-secondary tabular-nums">
                                <ItemTemplate>
                                    <%# Server.HtmlEncode(FormatNgayGio(Eval("NgayGiaoDich"))) %>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Đối Tác (NCC / Khách Hàng)">
                                <ItemTemplate>
                                    <span class="fw-medium text-dark"><%# Server.HtmlEncode(Convert.ToString(Eval("DoiTac"))) %></span>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Nhân Viên Lập" HeaderStyle-CssClass="col-nowrap" ItemStyle-CssClass="col-nowrap">
                                <ItemTemplate>
                                    <%# Server.HtmlEncode(Convert.ToString(Eval("NhanVien"))) %>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Thanh Toán" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" HeaderStyle-CssClass="text-center col-nowrap" ItemStyle-CssClass="text-center col-nowrap">
                                <ItemTemplate>
                                    <span class='pay-badge <%# Convert.ToString(Eval("TrangThaiThanhToan")) == "Đã thanh toán" ? "paid" : "unpaid" %>'>
                                        <%# Server.HtmlEncode(Convert.ToString(Eval("TrangThaiThanhToan"))) %>
                                    </span>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Tổng Tiền" HeaderStyle-HorizontalAlign="Right" ItemStyle-HorizontalAlign="Right" HeaderStyle-CssClass="text-end col-nowrap" ItemStyle-CssClass="text-end col-nowrap tabular-nums">
                                <ItemTemplate>
                                    <span class='fw-bold tabular-nums <%# Convert.ToString(Eval("LoaiCode")) == "IMPORT" ? "text-primary" : "text-success" %>'>
                                        <%# Server.HtmlEncode(FormatTien(Eval("TongTien"))) %>
                                    </span>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                        <EmptyDataTemplate>
                            <div class="empty-state">
                                <div class="empty-state-icon">
                                    <i class="fa-solid fa-file-circle-xmark"></i>
                                </div>
                                <div class="fw-semibold text-dark mb-1">Chưa có hoạt động nhập - xuất kho nào</div>
                                <p class="small text-muted mb-0">Các phiếu nhập và xuất kho mới nhất sẽ hiển thị tại đây.</p>
                            </div>
                        </EmptyDataTemplate>
                    </asp:GridView>
                </div>
            </div>
        </div>

        <!-- Quick Operations Shortcuts -->
        <div class="wms-card mb-0">
            <div class="wms-card-header">
                <h2 class="section-title">
                    <i class="fa-solid fa-bolt"></i>
                    Lối Tắt Nghiệp Vụ Kho Hàng
                </h2>
                <span class="text-secondary small">Truy cập nhanh các phân hệ quản lý cốt lõi</span>
            </div>
            <div class="p-4">
                <div class="row g-3">
                    <div class="col-md-6 col-xl-4">
                        <a href="HangHoa.aspx" class="dash-quick-card">
                            <div class="dash-quick-icon icon-blue">
                                <i class="fa-solid fa-box-archive"></i>
                            </div>
                            <div class="flex-grow-1">
                                <div class="fw-bold">Quản Lý Hàng Hóa</div>
                                <div class="text-secondary small">Tra cứu, thêm mới và cập nhật thông tin sản phẩm</div>
                            </div>
                            <i class="fa-solid fa-chevron-right text-secondary small"></i>
                        </a>
                    </div>

                    <div class="col-md-6 col-xl-4">
                        <a href="PhieuNhap.aspx" class="dash-quick-card">
                            <div class="dash-quick-icon icon-green">
                                <i class="fa-solid fa-file-import"></i>
                            </div>
                            <div class="flex-grow-1">
                                <div class="fw-bold">Nghiệp Vụ Nhập Kho</div>
                                <div class="text-secondary small">Tạo phiếu nhập mới, theo dõi công nợ nhà cung cấp</div>
                            </div>
                            <i class="fa-solid fa-chevron-right text-secondary small"></i>
                        </a>
                    </div>

                    <div class="col-md-6 col-xl-4">
                        <a href="PhieuXuat.aspx" class="dash-quick-card">
                            <div class="dash-quick-icon icon-amber">
                                <i class="fa-solid fa-file-export"></i>
                            </div>
                            <div class="flex-grow-1">
                                <div class="fw-bold">Nghiệp Vụ Xuất Kho</div>
                                <div class="text-secondary small">Lập phiếu xuất hàng và đối soát số lượng thực xuất</div>
                            </div>
                            <i class="fa-solid fa-chevron-right text-secondary small"></i>
                        </a>
                    </div>

                    <div class="col-md-6 col-xl-4">
                        <a href="DonDatHang.aspx" class="dash-quick-card">
                            <div class="dash-quick-icon icon-purple">
                                <i class="fa-solid fa-clipboard-list"></i>
                            </div>
                            <div class="flex-grow-1">
                                <div class="fw-bold">Đơn Đặt Hàng (PO)</div>
                                <div class="text-secondary small">Quản lý đơn đặt hàng mua và trạng thái giao nhận</div>
                            </div>
                            <i class="fa-solid fa-chevron-right text-secondary small"></i>
                        </a>
                    </div>

                    <div class="col-md-6 col-xl-4">
                        <a href="LichSuKho.aspx" class="dash-quick-card">
                            <div class="dash-quick-icon icon-cyan">
                                <i class="fa-solid fa-clock-rotate-left"></i>
                            </div>
                            <div class="flex-grow-1">
                                <div class="fw-bold">Lịch Sử Giao Dịch Kho</div>
                                <div class="text-secondary small">Nhật ký chi tiết biến động nhập - xuất theo thời gian</div>
                            </div>
                            <i class="fa-solid fa-chevron-right text-secondary small"></i>
                        </a>
                    </div>

                    <div class="col-md-6 col-xl-4">
                        <a href="CanhBao.aspx" class="dash-quick-card">
                            <div class="dash-quick-icon icon-red">
                                <i class="fa-solid fa-triangle-exclamation"></i>
                            </div>
                            <div class="flex-grow-1">
                                <div class="fw-bold">Cảnh Báo &amp; Hạn Sử Dụng</div>
                                <div class="text-secondary small">Theo dõi mặt hàng dưới định mức hoặc sắp hết hạn</div>
                            </div>
                            <i class="fa-solid fa-chevron-right text-secondary small"></i>
                        </a>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
