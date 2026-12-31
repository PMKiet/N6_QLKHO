<%@ Page Title="Quản lý loại hàng hóa" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="LoaiHangHoa.aspx.cs" Inherits="N6_QLKHO.LoaiHangHoa" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="wms-shell screen-LoaiHangHoa">

        <!-- THANH TIÊU ĐỀ TRANG & NÚT HÀNH ĐỘNG -->
        <div class="wms-topbar d-flex flex-column flex-md-row justify-content-between align-items-md-center gap-3">
            <div class="d-flex align-items-center gap-3">
                <div class="page-icon">
                    <i class="fa-solid fa-tags"></i>
                </div>
                <div>
                    <div class="d-flex align-items-center gap-2 flex-wrap">
                        <h1 class="page-title mb-0">Quản lý loại hàng hóa</h1>
                    </div>
                    <p class="page-subtitle mt-1">Phân nhóm hàng hóa trong kho.</p>
                </div>
            </div>
            <div class="d-flex align-items-center gap-2">
                <button id="btnThemLoai" runat="server" type="button" class="btn btn-primary btn-icon px-4 py-2 fw-semibold" data-bs-toggle="modal" data-bs-target="#modalThemLoai">
                    <i class="fa-solid fa-plus"></i>
                    <span>Thêm loại hàng hóa</span>
                </button>
            </div>
        </div>

        <!-- Label thông báo -->
        <asp:Label ID="lblThongBao" runat="server" EnableViewState="false" Visible="false"></asp:Label>

        <!-- KHUNG TÌM KIẾM -->
        <div class="wms-card">
            <div class="query-panel" role="search" aria-label="Bộ lọc tra cứu">
                <div class="row g-3 align-items-end">
                    <div class="col-12 col-md-9">
                        <label class="form-label-wms">Tìm kiếm loại hàng hóa</label>
                        <div class="input-group">
                            <span class="input-group-text bg-white border-end-0 text-muted"><i class="fa-solid fa-magnifying-glass"></i></span>
                            <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control border-start-0 ps-0"
                                Placeholder="Nhập mã hoặc tên loại hàng hóa..."
                                AutoPostBack="true" OnTextChanged="txtSearch_TextChanged"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-12 col-md-3 d-flex align-items-end gap-2">
                        <asp:Button ID="btnTimKiem" runat="server" Text="Tìm kiếm" CssClass="btn btn-primary flex-fill py-2 fw-semibold" OnClick="btnTimKiem_Click" />
                        <asp:Button ID="btnLamMoi" runat="server" Text="Làm mới" CssClass="btn btn-outline-secondary py-2 px-3 fw-semibold" OnClick="btnLamMoi_Click" title="Đặt lại bộ lọc" />
                    </div>
                </div>
            </div>
        </div>

        <!-- BẢNG DANH SÁCH LOẠI HÀNG HÓA -->
        <div class="wms-card mb-0">
            <div class="wms-card-header">
                <h5 class="section-title">
                    <i class="fa-solid fa-layer-group"></i>
                    <span>Danh sách loại hàng hóa</span>
                </h5>
            </div>
            <div class="card-body p-0">
                <div class="table-responsive">
                    <asp:GridView ID="gvLoaiHangHoa" runat="server"
                        CssClass="table table-custom table-hover mb-0 align-middle"
                        AutoGenerateColumns="false" GridLines="None"
                        DataKeyNames="MaLoai"
                        AllowPaging="true" PageSize="10"
                        PagerStyle-CssClass="pager-custom" PagerStyle-HorizontalAlign="Center"
                        OnRowCommand="gvLoaiHangHoa_RowCommand"
                        OnPageIndexChanging="gvLoaiHangHoa_PageIndexChanging">
                        <Columns>
                            <asp:TemplateField HeaderText="Mã loại" ItemStyle-Width="140px" HeaderStyle-CssClass="col-nowrap" ItemStyle-CssClass="col-nowrap">
                                <ItemTemplate>
                                    <span class="sku-badge"><%#: Eval("MaLoai") %></span>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Tên loại hàng hóa" ItemStyle-Width="280px">
                                <ItemTemplate>
                                    <span class="fw-semibold text-dark"><%#: Eval("TenLoai") %></span>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Mô tả chi tiết">
                                <ItemTemplate>
                                    <span class="text-secondary small"><%#: Eval("MoTa") %></span>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Thao tác" ItemStyle-Width="110px" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center" HeaderStyle-CssClass="text-center col-nowrap" ItemStyle-CssClass="text-center col-nowrap">
                                <ItemTemplate>
                                    <div class="row-actions">
                                        <asp:LinkButton ID="btnEdit" runat="server" CommandName="EditItem" CommandArgument='<%# Eval("MaLoai") %>'
                                            CssClass="btn-action-icon edit" title="Sửa thông tin">
                                            <i class="fa-solid fa-pen-to-square"></i>
                                        </asp:LinkButton>
                                        <asp:LinkButton ID="btnDelete" runat="server" CommandName="DeleteItem" CommandArgument='<%# Eval("MaLoai") %>'
                                            CssClass="btn-action-icon delete" title="Xóa loại hàng hóa"
                                            OnClientClick="return confirm('Bạn có chắc chắn muốn xóa loại hàng hóa này không?');">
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
                                    <i class="fa-solid fa-boxes-stacked"></i>
                                </div>
                                <div class="fw-semibold text-dark mb-1">Không có loại hàng hóa nào trong hệ thống</div>
                                <p class="small text-muted mb-0">Chưa có loại hàng hóa nào khớp với bộ lọc hoặc danh sách đang trống.</p>
                            </div>
                        </EmptyDataTemplate>
                    </asp:GridView>
                </div>
            </div>
        </div>

        <asp:PlaceHolder ID="phModalsAdmin" runat="server">
        <!-- MODAL THÊM MỚI LOẠI HÀNG HÓA -->
        <div class="modal fade" id="modalThemLoai" tabindex="-1" aria-labelledby="modalThemLoaiLabel" aria-hidden="true">
            <div class="modal-dialog modal-lg modal-dialog-scrollable modal-dialog-centered modal-fullscreen-sm-down">
                <div class="modal-content overflow-hidden">
                    <div class="modal-header modal-header-modern">
                        <h5 class="modal-title fw-bold d-flex align-items-center gap-2" id="modalThemLoaiLabel">
                            <i class="fa-solid fa-tags text-primary"></i>
                            <span>Thêm loại hàng hóa</span>
                        </h5>
                        <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                    </div>
                    <div class="modal-body p-4">
                        <div class="row g-3">
                            <div class="col-12 col-md-6">
                                <label class="form-label-wms">Mã loại <span class="text-danger">*</span></label>
                                <asp:TextBox ID="txtMaLoai" runat="server" CssClass="form-control" MaxLength="10" Placeholder="VD: L06"></asp:TextBox>
                                <div class="form-text small">Tối đa 10 ký tự</div>
                            </div>
                            <div class="col-12 col-md-6">
                                <label class="form-label-wms">Tên loại hàng hóa <span class="text-danger">*</span></label>
                                <asp:TextBox ID="txtTenLoai" runat="server" CssClass="form-control" MaxLength="100" Placeholder="VD: Vật liệu xây dựng"></asp:TextBox>
                                <div class="form-text small">Tối đa 100 ký tự</div>
                            </div>
                            <div class="col-12">
                                <label class="form-label-wms">Mô tả</label>
                                <asp:TextBox ID="txtMoTa" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3" Placeholder="Mô tả đặc điểm nhóm loại hàng hóa..."></asp:TextBox>
                            </div>
                        </div>
                    </div>
                    <div class="modal-footer modal-footer-modern">
                        <button type="button" class="btn btn-outline-secondary px-4" data-bs-dismiss="modal">Hủy bỏ</button>
                        <asp:Button ID="btnLuu" runat="server" Text="Lưu loại hàng hóa" CssClass="btn btn-primary px-4 fw-semibold" OnClick="btnLưu_Click" />
                    </div>
                </div>
            </div>
        </div>

        <!-- MODAL CHỈNH SỬA LOẠI HÀNG HÓA -->
        <div class="modal fade" id="modalSuaLoai" tabindex="-1" aria-labelledby="modalSuaLoaiLabel" aria-hidden="true">
            <div class="modal-dialog modal-lg modal-dialog-scrollable modal-dialog-centered modal-fullscreen-sm-down">
                <div class="modal-content overflow-hidden">
                    <div class="modal-header modal-header-modern">
                        <h5 class="modal-title fw-bold d-flex align-items-center gap-2" id="modalSuaLoaiLabel">
                            <i class="fa-solid fa-pen-to-square text-warning"></i>
                            <span>Chỉnh sửa loại hàng hóa</span>
                        </h5>
                        <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                    </div>
                    <div class="modal-body p-4">
                        <div class="row g-3">
                            <div class="col-12 col-md-6">
                                <label class="form-label-wms">Mã loại (Khóa)</label>
                                <asp:TextBox ID="txtSuaMaLoai" runat="server" CssClass="form-control readonly-user" ReadOnly="true"></asp:TextBox>
                            </div>
                            <div class="col-12 col-md-6">
                                <label class="form-label-wms">Tên loại hàng hóa <span class="text-danger">*</span></label>
                                <asp:TextBox ID="txtSuaTenLoai" runat="server" CssClass="form-control" MaxLength="100" Placeholder="Nhập tên loại hàng hóa..."></asp:TextBox>
                            </div>
                            <div class="col-12">
                                <label class="form-label-wms">Mô tả</label>
                                <asp:TextBox ID="txtSuaMoTa" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3" Placeholder="Mô tả loại hàng hóa..."></asp:TextBox>
                            </div>
                        </div>
                    </div>
                    <div class="modal-footer modal-footer-modern d-flex justify-content-between">
                        <asp:Button ID="btnLamMoiSua" runat="server" Text="Khôi phục gốc" CssClass="btn btn-outline-secondary px-3" OnClick="btnLamMoiSua_Click" CausesValidation="false" />
                        <div class="d-flex gap-2">
                            <button type="button" class="btn btn-outline-secondary px-4" data-bs-dismiss="modal">Hủy bỏ</button>
                            <asp:Button ID="btnLuuSuaLoai" runat="server" Text="Lưu thay đổi" CssClass="btn btn-primary px-4 fw-semibold" OnClick="btnLuuSuaLoai_Click" />
                        </div>
                    </div>
                </div>
            </div>
        </div>
        </asp:PlaceHolder>

    </div>
</asp:Content>
