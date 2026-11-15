<%@ Page Title="Cảnh Báo Hạn Sử Dụng" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="CanhBao.aspx.cs" Inherits="N6_QLKHO.CanhBao" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="wms-shell">

        <!-- Thanh tiêu đề trang -->
        <div class="wms-topbar d-flex flex-wrap justify-content-between align-items-center gap-3">
            <div class="d-flex align-items-center gap-3">
                <div class="page-icon">
                    <i class="fa-solid fa-triangle-exclamation"></i>
                </div>
                <div>
                    <h1 class="page-title mb-1">Cảnh Báo Hạn Sử Dụng &amp; Tồn Tối Thiểu</h1>
                    <p class="page-subtitle">Giám sát các lô hàng sắp hết hạn theo nguyên tắc FEFO và cảnh báo mặt hàng chạm ngưỡng tồn kho tối thiểu</p>
                </div>
            </div>
            <div class="d-flex flex-wrap gap-2">
                <a href="PhieuNhap.aspx" class="btn btn-outline-primary btn-icon fw-semibold px-3 py-2">
                    <i class="fa-solid fa-file-arrow-down"></i>
                    <span>Lập phiếu nhập lô</span>
                </a>
                <a href="HangHoa.aspx" class="btn btn-primary btn-icon fw-semibold px-3 py-2 shadow-sm">
                    <i class="fa-solid fa-box"></i>
                    <span>Quản lý hàng hóa</span>
                </a>
            </div>
        </div>

        <!-- Thông báo lỗi / hệ thống -->
        <asp:Label ID="lblThongBao" runat="server" Visible="false" EnableViewState="false"></asp:Label>

        <!-- 3 Thẻ KPI thống kê trạng thái hạn dùng -->
        <div class="row g-3 mb-4">
            <div class="col-12 col-md-4">
                <div class="stat-card stat-danger">
                    <div class="d-flex justify-content-between align-items-start">
                        <div>
                            <div class="stat-label">Đã Hết Hạn</div>
                            <div class="stat-value text-danger">
                                <asp:Literal ID="litSoLoHetHan" runat="server" Text="0" />
                            </div>
                            <div class="stat-sub">
                                <span class="badge badge-soft-danger me-1"><i class="fa-solid fa-circle-xmark me-1"></i>Khẩn cấp</span>
                                <asp:Literal ID="litSubHetHan" runat="server" Text="Cần khoanh vùng &amp; xử lý hủy" />
                            </div>
                        </div>
                        <div class="stat-icon">
                            <i class="fa-solid fa-calendar-xmark"></i>
                        </div>
                    </div>
                </div>
            </div>

            <div class="col-12 col-md-4">
                <div class="stat-card stat-warning">
                    <div class="d-flex justify-content-between align-items-start">
                        <div>
                            <div class="stat-label"><asp:Literal ID="litLabelSapHetHan" runat="server" Text="Sắp Hết Hạn (&le; 30 Ngày)" /></div>
                            <div class="stat-value text-warning">
                                <asp:Literal ID="litSoLoSapHetHan" runat="server" Text="0" />
                            </div>
                            <div class="stat-sub">
                                <span class="badge badge-soft-warning me-1"><i class="fa-solid fa-clock me-1"></i>Ưu tiên FEFO</span>
                                <asp:Literal ID="litSubSapHetHan" runat="server" Text="Cần ưu tiên xuất kho trước" />
                            </div>
                        </div>
                        <div class="stat-icon">
                            <i class="fa-solid fa-hourglass-half"></i>
                        </div>
                    </div>
                </div>
            </div>

            <div class="col-12 col-md-4">
                <div class="stat-card stat-success">
                    <div class="d-flex justify-content-between align-items-start">
                        <div>
                            <div class="stat-label">Còn Hạn An Toàn</div>
                            <div class="stat-value text-success">
                                <asp:Literal ID="litTyLeAnToan" runat="server" Text="100%" />
                            </div>
                            <div class="stat-sub">
                                <span class="badge badge-soft-success me-1"><i class="fa-solid fa-shield-check me-1"></i>Ổn định</span>
                                <asp:Literal ID="litSubAnToan" runat="server" Text="Đạt tiêu chuẩn lưu kho" />
                            </div>
                        </div>
                        <div class="stat-icon">
                            <i class="fa-solid fa-calendar-check"></i>
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <!-- Bộ lọc cảnh báo -->
        <asp:Panel ID="pnlBoLoc" runat="server" CssClass="filter-card p-4" DefaultButton="btnTimKiem">
            <div class="row g-3 align-items-end">
                <div class="col-12 col-md-5 col-lg-4">
                    <label for="<%= txtTimLo.ClientID %>" class="form-label-wms">Từ khóa tìm kiếm</label>
                    <div class="search-box">
                        <i class="fa-solid fa-magnifying-glass search-icon"></i>
                        <asp:TextBox ID="txtTimLo" runat="server" CssClass="form-control" MaxLength="100"
                            placeholder="Tìm theo mã hàng, tên hàng hoặc mã phiếu nhập..."></asp:TextBox>
                    </div>
                </div>
                <div class="col-12 col-sm-6 col-md-4 col-lg-3">
                    <label for="<%= ddlMucDoCanhBao.ClientID %>" class="form-label-wms">Mức độ cảnh báo hạn dùng</label>
                    <asp:DropDownList ID="ddlMucDoCanhBao" runat="server" CssClass="form-select"
                        AutoPostBack="true" OnSelectedIndexChanged="ddlFilter_SelectedIndexChanged">
                        <asp:ListItem Text="Tất cả lô tồn (Ưu tiên FEFO)" Value=""></asp:ListItem>
                        <asp:ListItem Text="Cần cảnh báo (&le; 60 ngày)" Value="alerts"></asp:ListItem>
                        <asp:ListItem Text="Đã hết hạn sử dụng" Value="expired"></asp:ListItem>
                        <asp:ListItem Text="Sắp hết hạn (&le; 30 ngày)" Value="expiring30"></asp:ListItem>
                        <asp:ListItem Text="Cần theo dõi (31 - 60 ngày)" Value="expiring60"></asp:ListItem>
                        <asp:ListItem Text="Còn hạn an toàn (&gt; 60 ngày)" Value="safe"></asp:ListItem>
                    </asp:DropDownList>
                </div>
                <div class="col-12 col-sm-6 col-md-3 col-lg-3">
                    <label for="<%= ddlNhomHang.ClientID %>" class="form-label-wms">Nhóm hàng hóa</label>
                    <asp:DropDownList ID="ddlNhomHang" runat="server" CssClass="form-select"
                        AutoPostBack="true" OnSelectedIndexChanged="ddlFilter_SelectedIndexChanged">
                    </asp:DropDownList>
                </div>
                <div class="col-12 col-lg-2 d-flex align-items-end gap-2">
                    <asp:Button ID="btnTimKiem" runat="server" Text="Tra cứu"
                        CssClass="btn btn-primary btn-search fw-semibold shadow-sm flex-fill"
                        OnClick="btnTimKiem_Click" />
                    <asp:LinkButton ID="btnLamMoi" runat="server"
                        CssClass="btn btn-outline-secondary btn-search fw-semibold px-3 d-inline-flex align-items-center justify-content-center"
                        OnClick="btnLamMoi_Click" CausesValidation="false"
                        ToolTip="Đặt lại bộ lọc" aria-label="Đặt lại bộ lọc">
                        <i class="fa-solid fa-rotate-right"></i>
                    </asp:LinkButton>
                </div>
            </div>
        </asp:Panel>

        <!-- Card cảnh báo theo 2 Tab: Hạn sử dụng & Tồn kho tối thiểu -->
        <div class="wms-card mb-0">
            <div class="wms-card-header">
                <h2 class="section-title">
                    <i class="fa-solid fa-bell"></i>
                    <span>Danh Sách Cảnh Báo Hạn Dùng &amp; Tồn Tối Thiểu</span>
                </h2>
                <div class="d-flex flex-wrap align-items-center gap-2">
                    <span id="badgeTrangThaiTong" runat="server" class="badge badge-soft-success px-3 py-2 rounded-pill">
                        <asp:Literal ID="litBadgeTrangThaiTong" runat="server" />
                    </span>
                    <span id="badgeTonThapTong" runat="server" class="badge badge-soft-success px-3 py-2 rounded-pill">
                        <asp:Literal ID="litBadgeTonThapTong" runat="server" />
                    </span>
                </div>
            </div>

            <ul class="nav nav-tabs wms-tabs m-0" id="canhBaoTabs" role="tablist">
                <li class="nav-item" role="presentation">
                    <button class="nav-link active" id="handung-tab" data-bs-toggle="tab" data-bs-target="#handung-content" type="button" role="tab" aria-controls="handung-content" aria-selected="true">
                        <i class="fa-solid fa-hourglass-half text-warning me-2"></i>Cảnh Báo Hạn Sử Dụng
                        <asp:Literal ID="litTabHanDungBadge" runat="server" />
                    </button>
                </li>
                <li class="nav-item" role="presentation">
                    <button class="nav-link" id="tonthap-tab" data-bs-toggle="tab" data-bs-target="#tonthap-content" type="button" role="tab" aria-controls="tonthap-content" aria-selected="false">
                        <i class="fa-solid fa-boxes-stacked text-danger me-2"></i>Hàng Dưới Ngưỡng Tồn Tối Thiểu
                        <asp:Literal ID="litTabTonThapBadge" runat="server" />
                    </button>
                </li>
            </ul>
            <asp:HiddenField ID="hfTab" runat="server" Value="handung" />

            <div class="tab-content" id="canhBaoTabsContent">

                <!-- Tab 1: Cảnh báo hạn sử dụng lô hàng -->
                <div class="tab-pane fade show active" id="handung-content" role="tabpanel" aria-labelledby="handung-tab">
                    <div class="px-4 py-3 bg-light border-bottom d-flex flex-wrap justify-content-between align-items-center gap-2">
                        <span class="small text-secondary">
                            <i class="fa-solid fa-circle-info text-primary me-1"></i>
                            <asp:Literal ID="litThongTinNguongHanDung" runat="server" />
                        </span>
                        <asp:LinkButton ID="btnXuatExcelHanDung" runat="server"
                            CssClass="btn btn-outline-success btn-sm fw-semibold bg-white px-3 py-2 shadow-xs"
                            OnClick="btnXuatExcelHanDung_Click" CausesValidation="false"
                            ToolTip="Xuất danh sách lô cảnh báo hạn sử dụng đang lọc ra file Excel">
                            <i class="fa-solid fa-file-excel me-1"></i> Xuất Excel hạn dùng
                        </asp:LinkButton>
                    </div>

                    <div class="table-responsive">
                        <asp:GridView ID="gvCanhBao" runat="server"
                            CssClass="table table-custom table-hover align-middle mb-0"
                            AutoGenerateColumns="false"
                            GridLines="None"
                            AllowPaging="true"
                            PageSize="10"
                            PagerStyle-CssClass="pager-custom"
                            PagerStyle-HorizontalAlign="Center"
                            OnPageIndexChanging="gvCanhBao_PageIndexChanging">
                            <Columns>
                                <asp:TemplateField HeaderText="Mã Phiếu Nhập" HeaderStyle-CssClass="col-nowrap" ItemStyle-CssClass="col-nowrap">
                                    <ItemTemplate>
                                        <%# RenderMaPhieuNhap(Eval("MaPhieuNhap")) %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Mã Hàng" HeaderStyle-CssClass="col-nowrap" ItemStyle-CssClass="col-nowrap">
                                    <ItemTemplate>
                                        <span class="sku-badge"><%#: Convert.ToString(Eval("MaHangHoa")).Trim() %></span>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Tên Hàng Hóa">
                                    <ItemTemplate>
                                        <div class="fw-semibold text-dark"><%#: Eval("TenHangHoa") %></div>
                                        <div class="small text-muted mt-1">
                                            <i class="fa-solid fa-tag me-1 opacity-75"></i><%#: Eval("TenLoai") %>
                                        </div>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="ĐVT" HeaderStyle-CssClass="col-nowrap" ItemStyle-CssClass="col-nowrap fw-medium text-secondary">
                                    <ItemTemplate>
                                        <%#: Eval("DonViTinh") %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Số Lượng Lô" HeaderStyle-HorizontalAlign="Right" ItemStyle-HorizontalAlign="Right" HeaderStyle-CssClass="text-end col-nowrap" ItemStyle-CssClass="text-end col-nowrap fw-bold tabular-nums">
                                    <ItemTemplate>
                                        <%#: Eval("SoLuongTon", "{0:N0}") %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Ngày Nhập" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" HeaderStyle-CssClass="text-center col-nowrap" ItemStyle-CssClass="text-center col-nowrap tabular-nums text-secondary">
                                    <ItemTemplate>
                                        <%# RenderNgayNhap(Eval("NgayNhap")) %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Hạn Sử Dụng Lô" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" HeaderStyle-CssClass="text-center col-nowrap" ItemStyle-CssClass="text-center col-nowrap tabular-nums">
                                    <ItemTemplate>
                                        <div class="fw-semibold text-dark"><%#: Eval("HanSuDung", "{0:dd/MM/yyyy}") %></div>
                                        <%# RenderSoNgayConLai(Eval("SoNgayConLai")) %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Mức Cảnh Báo" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" HeaderStyle-CssClass="text-center col-nowrap" ItemStyle-CssClass="text-center col-nowrap">
                                    <ItemTemplate>
                                        <%# RenderMucCanhBaoBadge(Eval("SoNgayConLai")) %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                            <EmptyDataTemplate>
                                <div class="empty-state">
                                    <div class="empty-state-icon">
                                        <i class="fa-solid fa-shield-heart text-success"></i>
                                    </div>
                                    <h6 class="fw-bold text-dark mb-1">Không có lô hàng nào phù hợp với điều kiện lọc</h6>
                                    <p class="small text-muted mb-3">Hiện không có lô hàng thuộc nhóm cảnh báo hoặc từ khóa đang chọn. Để kiểm tra chi tiết hạn dùng từng lô nhập, vui lòng xem tại Lịch Sử Giao Dịch Kho.</p>
                                    <div class="d-inline-flex flex-wrap justify-content-center gap-2">
                                        <a href="LichSuKho.aspx" class="btn btn-sm btn-outline-primary fw-semibold px-3">
                                            <i class="fa-solid fa-clock-rotate-left me-1"></i> Xem lịch sử lô nhập
                                        </a>
                                        <a href="PhieuXuat.aspx" class="btn btn-sm btn-primary fw-semibold px-3">
                                            <i class="fa-solid fa-file-arrow-up me-1"></i> Lập phiếu xuất kho
                                        </a>
                                    </div>
                                </div>
                            </EmptyDataTemplate>
                        </asp:GridView>
                    </div>

                    <div id="divFooterSummary" runat="server" visible="false"
                        class="card-footer bg-white border-top px-4 py-3 small text-secondary d-flex flex-wrap justify-content-between align-items-center gap-2">
                        <span><asp:Literal ID="litFooterSummary" runat="server" /></span>
                        <span class="text-muted"><i class="fa-solid fa-arrow-down-short-wide me-1"></i>Sắp xếp ưu tiên FEFO (hạn sử dụng gần nhất trước)</span>
                    </div>
                </div>

                <!-- Tab 2: Hàng hóa dưới ngưỡng tồn tối thiểu -->
                <div class="tab-pane fade" id="tonthap-content" role="tabpanel" aria-labelledby="tonthap-tab">
                    <div class="px-4 py-3 bg-light border-bottom d-flex flex-wrap justify-content-between align-items-center gap-2">
                        <span class="small text-secondary">
                            <i class="fa-solid fa-triangle-exclamation text-warning me-1"></i>
                            <asp:Literal ID="litThongTinNguongTonThap" runat="server" />
                        </span>
                        <asp:LinkButton ID="btnXuatExcelTonThap" runat="server"
                            CssClass="btn btn-outline-success btn-sm fw-semibold bg-white px-3 py-2 shadow-xs"
                            OnClick="btnXuatExcelTonThap_Click" CausesValidation="false"
                            ToolTip="Xuất danh sách hàng hóa dưới ngưỡng tồn tối thiểu ra file Excel">
                            <i class="fa-solid fa-file-excel me-1"></i> Xuất Excel tồn thấp
                        </asp:LinkButton>
                    </div>

                    <div class="table-responsive">
                        <asp:GridView ID="gvTonThap" runat="server"
                            CssClass="table table-custom table-hover align-middle mb-0"
                            AutoGenerateColumns="false"
                            GridLines="None"
                            AllowPaging="true"
                            PageSize="10"
                            PagerStyle-CssClass="pager-custom"
                            PagerStyle-HorizontalAlign="Center"
                            OnPageIndexChanging="gvTonThap_PageIndexChanging">
                            <Columns>
                                <asp:TemplateField HeaderText="Mã Hàng" HeaderStyle-CssClass="col-nowrap" ItemStyle-CssClass="col-nowrap">
                                    <ItemTemplate>
                                        <span class="sku-badge"><%#: Convert.ToString(Eval("MaHangHoa")).Trim() %></span>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Tên Hàng Hóa">
                                    <ItemTemplate>
                                        <div class="fw-semibold text-dark"><%#: Eval("TenHangHoa") %></div>
                                        <div class="small text-muted mt-1">
                                            <i class="fa-solid fa-tag me-1 opacity-75"></i><%#: Eval("TenLoai") %>
                                        </div>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="ĐVT" HeaderStyle-CssClass="col-nowrap" ItemStyle-CssClass="col-nowrap fw-medium text-secondary">
                                    <ItemTemplate>
                                        <%#: Eval("DonViTinh") %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Tồn Khả Dụng" HeaderStyle-HorizontalAlign="Right" ItemStyle-HorizontalAlign="Right" HeaderStyle-CssClass="text-end col-nowrap" ItemStyle-CssClass="text-end col-nowrap tabular-nums">
                                    <ItemTemplate>
                                        <%# RenderTonKhaDung(Eval("TonKhaDung")) %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Tổng Tồn Vật Lý" HeaderStyle-HorizontalAlign="Right" ItemStyle-HorizontalAlign="Right" HeaderStyle-CssClass="text-end col-nowrap" ItemStyle-CssClass="text-end col-nowrap text-secondary tabular-nums">
                                    <ItemTemplate>
                                        <%#: Eval("TongTonVatLy", "{0:N0}") %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Ngưỡng Tối Thiểu" HeaderStyle-HorizontalAlign="Right" ItemStyle-HorizontalAlign="Right" HeaderStyle-CssClass="text-end col-nowrap" ItemStyle-CssClass="text-end col-nowrap text-muted tabular-nums">
                                    <ItemTemplate>
                                        <%# RenderNguongToiThieu() %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Trạng Thái" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" HeaderStyle-CssClass="text-center col-nowrap" ItemStyle-CssClass="text-center col-nowrap">
                                    <ItemTemplate>
                                        <%# RenderTrangThaiTonThap(Eval("TonKhaDung")) %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Thao Tác" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" HeaderStyle-CssClass="text-center col-nowrap" ItemStyle-CssClass="text-center col-nowrap">
                                    <ItemTemplate>
                                        <%# RenderLinkNhapBu(Eval("MaHangHoa")) %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                            <EmptyDataTemplate>
                                <div class="empty-state">
                                    <div class="empty-state-icon">
                                        <i class="fa-solid fa-boxes-stacked text-success"></i>
                                    </div>
                                    <h6 class="fw-bold text-dark mb-1">Không có mặt hàng nào dưới ngưỡng tồn tối thiểu</h6>
                                    <p class="small text-muted mb-3">Tất cả mặt hàng phù hợp bộ lọc đều đang có lượng tồn kho khả dụng đạt ngưỡng tối thiểu theo cấu hình hệ thống.</p>
                                    <div class="d-inline-flex flex-wrap justify-content-center gap-2">
                                        <a href="TonKho.aspx" class="btn btn-sm btn-outline-primary fw-semibold px-3">
                                            <i class="fa-solid fa-warehouse me-1"></i> Xem tồn kho chi tiết
                                        </a>
                                        <a href="PhieuNhap.aspx" class="btn btn-sm btn-primary fw-semibold px-3">
                                            <i class="fa-solid fa-file-arrow-down me-1"></i> Lập phiếu nhập kho
                                        </a>
                                    </div>
                                </div>
                            </EmptyDataTemplate>
                        </asp:GridView>
                    </div>

                    <div id="divFooterTonThap" runat="server" visible="false"
                        class="card-footer bg-white border-top px-4 py-3 small text-secondary d-flex flex-wrap justify-content-between align-items-center gap-2">
                        <span><asp:Literal ID="litFooterTonThap" runat="server" /></span>
                        <span class="text-muted"><i class="fa-solid fa-arrow-up-short-wide me-1"></i>Ưu tiên mặt hàng tồn khả dụng thấp nhất lên trước</span>
                    </div>
                </div>

            </div>
        </div>

    </div>

    <script>
        (function () {
            var hfTab = document.getElementById('<%= hfTab.ClientID %>');
            function dongBoTab() {
                if (!hfTab) return;
                document.querySelectorAll('#canhBaoTabs button[data-bs-toggle="tab"]').forEach(function (b) {
                    b.addEventListener('shown.bs.tab', function () {
                        hfTab.value = (b.id === 'tonthap-tab') ? 'tonthap' : 'handung';
                    });
                });
                if (hfTab.value === 'tonthap' && window.bootstrap) {
                    var b = document.getElementById('tonthap-tab');
                    if (b) bootstrap.Tab.getOrCreateInstance(b).show();
                }
            }
            if (document.readyState === 'loading') {
                document.addEventListener('DOMContentLoaded', dongBoTab);
            } else {
                dongBoTab();
            }
        })();
    </script>
</asp:Content>
