<%@ Page Title="Quản lý hàng hóa" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="HangHoa.aspx.cs" Inherits="N6_QLKHO.HangHoa" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="wms-shell screen-HangHoa">

        <!-- THANH TIÊU ĐỀ TRANG & NÚT HÀNH ĐỘNG -->
        <div class="wms-topbar d-flex flex-column flex-md-row justify-content-between align-items-md-center gap-3">
            <div class="d-flex align-items-center gap-3">
                <div class="page-icon">
                    <i class="fa-solid fa-box-open"></i>
                </div>
                <div>
                    <div class="d-flex align-items-center gap-2 flex-wrap">
                        <h1 class="page-title mb-0">Quản lý hàng hóa</h1>
                    </div>
                    <p class="page-subtitle mt-1">Tra cứu đơn vị tính, đơn giá và hạn sử dụng.</p>
                </div>
            </div>
            <div class="d-flex align-items-center gap-2">
                <button id="btnThemHangHoa" runat="server" type="button" class="btn btn-primary btn-icon px-4 py-2 fw-semibold" data-bs-toggle="modal" data-bs-target="#modalThemHang">
                    <i class="fa-solid fa-plus"></i>
                    <span>Thêm hàng hóa mới</span>
                </button>
            </div>
        </div>

        <!-- THÔNG BÁO TRẠNG THÁI -->
        <asp:Label ID="lblThongBao" runat="server" CssClass="d-block" EnableViewState="false" Visible="false"></asp:Label>

        <!-- KHUNG TÌM KIẾM & LỌC DỮ LIỆU -->
        <div class="wms-card">
            <div class="query-panel" role="search" aria-label="Bộ lọc tra cứu">
                <div class="row g-3 align-items-end">
                    <div class="col-12 col-md-5">
                        <label class="form-label-wms">Tìm kiếm hàng hóa</label>
                        <div class="input-group">
                            <span class="input-group-text bg-white border-end-0 text-muted"><i class="fa-solid fa-magnifying-glass"></i></span>
                            <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control border-start-0 ps-0" Placeholder="Nhập mã hoặc tên hàng hóa cần tìm..."></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-12 col-md-4">
                        <label class="form-label-wms">Lọc theo loại hàng</label>
                        <asp:DropDownList ID="ddlLoaiHang" runat="server" CssClass="form-select">
                        </asp:DropDownList>
                    </div>
                    <div class="col-12 col-md-3 d-flex align-items-end gap-2">
                        <asp:Button ID="btnSearch" runat="server" Text="Tìm kiếm" CssClass="btn btn-primary flex-fill py-2 fw-semibold" OnClick="btnSearch_Click" />
                        <asp:Button ID="btnReset" runat="server" Text="Làm mới" CssClass="btn btn-outline-secondary py-2 px-3 fw-semibold" OnClick="btnReset_Click" title="Đặt lại bộ lọc" />
                    </div>
                </div>
            </div>
        </div>

        <!-- BẢNG HIỂN THỊ DANH SÁCH HÀNG HÓA -->
        <div class="wms-card mb-0">
            <div class="wms-card-header">
                <h5 class="section-title">
                    <i class="fa-solid fa-boxes-stacked"></i>
                    <span>Danh sách hàng hóa trong hệ thống</span>
                </h5>
            </div>
            <div class="card-body p-0">
                <div class="table-responsive">
                    <asp:GridView ID="gvHangHoa" runat="server" CssClass="table table-custom table-hover mb-0 align-middle" 
                        AutoGenerateColumns="false" DataKeyNames="MaHangHoa"
                        AllowPaging="true" PageSize="10"
                        PagerStyle-CssClass="pager-custom" PagerStyle-HorizontalAlign="Center"
                        OnRowCommand="gvHangHoa_RowCommand"
                        OnPageIndexChanging="gvHangHoa_PageIndexChanging"
                        GridLines="None">
                        <Columns>
                            <asp:TemplateField HeaderText="Mã hàng" ItemStyle-Width="130px" HeaderStyle-CssClass="col-nowrap" ItemStyle-CssClass="col-nowrap">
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
                            <asp:BoundField DataField="DonViTinh" HeaderText="Đơn vị tính" HeaderStyle-CssClass="col-nowrap" ItemStyle-CssClass="col-nowrap fw-medium text-secondary" />
                            <asp:TemplateField HeaderText="Đơn giá" ItemStyle-HorizontalAlign="Right" HeaderStyle-HorizontalAlign="Right" HeaderStyle-CssClass="text-end col-nowrap" ItemStyle-CssClass="text-end col-nowrap tabular-nums">
                                <ItemTemplate>
                                    <span class="text-success fw-bold tabular-nums"><%#: Eval("DonGia", "{0:N0}") %> VND</span>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Hạn sử dụng" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center" HeaderStyle-CssClass="text-center col-nowrap" ItemStyle-CssClass="text-center col-nowrap tabular-nums">
                                <ItemTemplate>
                                    <span class="badge badge-soft-secondary tabular-nums"><i class="fa-regular fa-calendar-days me-1"></i><%#: Eval("HanSuDung", "{0:dd/MM/yyyy}") %></span>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Thao tác" ItemStyle-Width="110px" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center" HeaderStyle-CssClass="text-center col-nowrap" ItemStyle-CssClass="text-center col-nowrap">
                                <ItemTemplate>
                                    <div class="row-actions">
                                        <asp:LinkButton ID="btnEdit" runat="server" CommandName="EditItem" CommandArgument='<%# Eval("MaHangHoa") %>' CssClass="btn-action-icon edit" title="Sửa thông tin">
                                            <i class="fa-solid fa-pen-to-square"></i>
                                        </asp:LinkButton>
                                        <asp:LinkButton ID="btnDelete" runat="server" CommandName="DeleteItem" CommandArgument='<%# Eval("MaHangHoa") %>' CssClass="btn-action-icon delete" title="Xóa hàng hóa" OnClientClick="return confirm('Bạn có chắc chắn muốn xóa hàng hóa này không?');">
                                            <i class="fa-solid fa-trash"></i>
                                        </asp:LinkButton>
                                    </div>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                        <PagerSettings Mode="NumericFirstLast" PageButtonCount="5" FirstPageText="&laquo;" LastPageText="&raquo;" />
                        <EmptyDataTemplate>
                            <div class="empty-state">
                                <div class="empty-state-icon">
                                    <i class="fa-solid fa-box-open"></i>
                                </div>
                                <div class="fw-semibold text-dark mb-1">Không tìm thấy dữ liệu hàng hóa</div>
                                <p class="small text-muted mb-0">Không tìm thấy hàng hóa phù hợp.</p>
                            </div>
                        </EmptyDataTemplate>
                    </asp:GridView>
                </div>
            </div>
        </div>

        <asp:PlaceHolder ID="phModalsAdmin" runat="server">
        <!-- MODAL THÊM MỚI HÀNG HÓA -->
        <div class="modal fade" id="modalThemHang" tabindex="-1" aria-labelledby="modalThemHangLabel" aria-hidden="true">
            <div class="modal-dialog modal-lg modal-dialog-scrollable modal-dialog-centered modal-fullscreen-sm-down">
                <div class="modal-content overflow-hidden">
                    <div class="modal-header modal-header-modern">
                        <h5 class="modal-title fw-bold d-flex align-items-center gap-2" id="modalThemHangLabel">
                            <i class="fa-solid fa-box-open text-primary"></i>
                            <span>Thêm hàng hóa mới</span>
                        </h5>
                        <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                    </div>
                    <div class="modal-body p-4">
                        <div class="row g-3">
                            <div class="col-12 col-md-6">
                                <label class="form-label-wms">Mã hàng hóa <span class="text-danger">*</span></label>
                                <asp:TextBox ID="txtMaHang" runat="server" CssClass="form-control" MaxLength="10" Placeholder="VD: HH001"></asp:TextBox>
                            </div>
                            <div class="col-12 col-md-6">
                                <label class="form-label-wms">Tên hàng hóa <span class="text-danger">*</span></label>
                                <asp:TextBox ID="txtTenHang" runat="server" CssClass="form-control" MaxLength="150" Placeholder="VD: Khẩu trang y tế..."></asp:TextBox>
                            </div>
                            <div class="col-12 col-md-6">
                                <label class="form-label-wms">Loại hàng hóa <span class="text-danger">*</span></label>
                                <asp:DropDownList ID="ddlThemLoaiHang" runat="server" CssClass="form-select">
                                </asp:DropDownList>
                            </div>
                            <div class="col-12 col-md-6">
                                <label class="form-label-wms">Đơn vị tính <span class="text-danger">*</span></label>
                                <asp:TextBox ID="txtDonViTinh" runat="server" CssClass="form-control" MaxLength="20" Placeholder="Hộp, Cái, Thùng, Lốc..."></asp:TextBox>
                            </div>
                            <div class="col-12 col-md-6">
                                <label class="form-label-wms">Đơn giá (VNĐ) <span class="text-danger">*</span></label>
                                <asp:TextBox ID="txtDonGia" runat="server" CssClass="form-control" TextMode="Number" Placeholder="0"></asp:TextBox>
                            </div>
                            <div class="col-12 col-md-6">
                                <label class="form-label-wms">Hạn sử dụng <span class="text-danger">*</span></label>
                                <asp:TextBox ID="txtHanSuDung" runat="server" CssClass="form-control" TextMode="Date"></asp:TextBox>
                            </div>
                        </div>
                    </div>
                    <div class="modal-footer modal-footer-modern">
                        <button type="button" class="btn btn-outline-secondary px-4" data-bs-dismiss="modal">Hủy bỏ</button>
                        <asp:Button ID="btnLưuHang" runat="server" Text="Lưu hàng hóa" CssClass="btn btn-primary px-4 fw-semibold" OnClick="btnLưuHang_Click" />
                    </div>
                </div>
            </div>
        </div>

        <!-- MODAL CHỈNH SỬA HÀNG HÓA -->
        <div class="modal fade" id="modalSuaHang" tabindex="-1" aria-labelledby="modalSuaHangLabel" aria-hidden="true">
            <div class="modal-dialog modal-lg modal-dialog-scrollable modal-dialog-centered modal-fullscreen-sm-down">
                <div class="modal-content overflow-hidden">
                    <div class="modal-header modal-header-modern">
                        <h5 class="modal-title fw-bold d-flex align-items-center gap-2" id="modalSuaHangLabel">
                            <i class="fa-solid fa-pen-to-square text-warning"></i>
                            <span>Chỉnh sửa thông tin hàng hóa</span>
                        </h5>
                        <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                    </div>
                    <div class="modal-body p-4">
                        <div class="row g-3">
                            <div class="col-12 col-md-6">
                                <label class="form-label-wms">Mã hàng hóa (Khóa)</label>
                                <asp:TextBox ID="txtSuaMaHang" runat="server" CssClass="form-control readonly-user" ReadOnly="true"></asp:TextBox>
                            </div>
                            <div class="col-12 col-md-6">
                                <label class="form-label-wms">Tên hàng hóa <span class="text-danger">*</span></label>
                                <asp:TextBox ID="txtSuaTenHang" runat="server" CssClass="form-control" MaxLength="150" Placeholder="Nhập tên hàng hóa..."></asp:TextBox>
                            </div>
                            <div class="col-12 col-md-6">
                                <label class="form-label-wms">Loại hàng hóa <span class="text-danger">*</span></label>
                                <asp:DropDownList ID="ddlSuaLoaiHang" runat="server" CssClass="form-select">
                                </asp:DropDownList>
                            </div>
                            <div class="col-12 col-md-6">
                                <label class="form-label-wms">Đơn vị tính <span class="text-danger">*</span></label>
                                <asp:TextBox ID="txtSuaDonViTinh" runat="server" CssClass="form-control" MaxLength="20" Placeholder="Hộp, Cái, Thùng..."></asp:TextBox>
                            </div>
                            <div class="col-12 col-md-6">
                                <label class="form-label-wms">Đơn giá (VNĐ) <span class="text-danger">*</span></label>
                                <asp:TextBox ID="txtSuaDonGia" runat="server" CssClass="form-control" TextMode="Number" Placeholder="0"></asp:TextBox>
                            </div>
                            <div class="col-12 col-md-6">
                                <label class="form-label-wms">Hạn sử dụng <span class="text-danger">*</span></label>
                                <asp:TextBox ID="txtSuaHanSuDung" runat="server" CssClass="form-control" TextMode="Date"></asp:TextBox>
                            </div>
                        </div>
                    </div>
                    <div class="modal-footer modal-footer-modern d-flex justify-content-between">
                        <asp:Button ID="btnLamMoiSua" runat="server" Text="Khôi phục gốc" CssClass="btn btn-outline-secondary px-3" OnClick="btnLamMoiSua_Click" CausesValidation="false" />
                        <div class="d-flex gap-2">
                            <button type="button" class="btn btn-outline-secondary px-4" data-bs-dismiss="modal">Hủy bỏ</button>
                            <asp:Button ID="btnLuuSuaHang" runat="server" Text="Lưu thay đổi" CssClass="btn btn-primary px-4 fw-semibold" OnClick="btnLuuSuaHang_Click" />
                        </div>
                    </div>
                </div>
            </div>
        </div>
        </asp:PlaceHolder>

    </div>
</asp:Content>
