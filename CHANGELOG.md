# NHẬT KÝ THAY ĐỔI & TIẾN ĐỘ DỰ ÁN N6 WMS (CHANGELOG)

Tất cả các thay đổi trên mã nguồn, cơ sở dữ liệu và cấu hình hệ thống N6 WMS được ghi nhận chi tiết tại tài liệu này theo từng mốc thời gian và phiên bản.

Định dạng ghi nhận tuân thủ theo nguyên tắc:
* **Added**: Tính năng mới được bổ sung.
* **Changed**: Cải tiến hoặc thay đổi trên các tính năng hiện có.
* **Fixed**: Các lỗi kỹ thuật hoặc nghiệp vụ đã được khắc phục.
* **Security**: Các nâng cấp và vá lỗi bảo mật, phân quyền.
* **Removed**: Các đoạn mã thừa, file trùng lặp hoặc không còn sử dụng được loại bỏ.

---

## [2.2.0] - 2026-11-15 (FEFO Lot Ledger Migration & Controlled Export Void Release)

### Cơ sở dữ liệu & Di trú (`Migrations/001_Add_ChiTietLoXuat.sql`)
- **Added (`dbo.ChiTietLoXuat`)**: Bổ sung bảng nhật ký phân bổ lô xuất FEFO trên `N6_QLKHOVATTU` (`MaPhieuXuat`, `MaHangHoa`, `HanSuDungLo`, `SoLuongTru`, khóa chính 3 cột `PK_ChiTietLoXuat`, `CK_ChiTietLoXuat_SoLuongTru`, index `IX_ChiTietLoXuat_HangHoa_HanSuDung`, khóa ngoại `FK_ChiTietLoXuat_ChiTietPhieuXuat` `ON DELETE CASCADE`) nhằm truy vết chính xác nhiều lô/hạn dùng trên một dòng phiếu xuất mà không phá vỡ cấu trúc `ChiTietPhieuXuat` và dữ liệu lịch sử (`PX01`–`PX03`).

### Nghiệp vụ Xuất kho & Hủy phiếu xuất (`PhieuXuat.aspx.cs`, `LichSuKho.aspx*`)
- **Changed (`PhieuXuat.aspx.cs` -> `TruTonKho`)**: Nhận thêm `maPX` và tự động ghi từng lô đã trừ FEFO vào `dbo.ChiTietLoXuat` ngay trong transaction lập phiếu xuất (`btnLuuPhieuXuat_Click`).
- **Added (`LichSuKho.aspx*` -> `XoaPhieuXuat`)**:
  - Hỗ trợ Admin (`AuthHelper.IsAdmin()`) hủy phiếu xuất có kiểm soát trong `DatabaseHelper.ExecuteTransaction`: khóa `PhieuXuat WITH (UPDLOCK, HOLDLOCK)`, đối chiếu tổng `ChiTietLoXuat` khớp tổng `ChiTietPhieuXuat`, khóa `TonKho WITH (UPDLOCK, HOLDLOCK)` để `UPDATE` cộng hoàn trả hoặc `INSERT` lại lô đã từng bị xóa khi về `0`, xóa `PhieuXuat` (cascade chi tiết & lô xuất), đồng thời khôi phục `DonDatHang.TrangThai = N'Đang xử lý'` khi không còn phiếu xuất nào liên kết với đơn đó.
  - Tiếp tục khóa an toàn (`CoTheHuy = 0`, nút vô hiệu hóa + chặn backend) đối với chứng từ cũ trước migration (`PX01`–`PX03`) vì không có dữ liệu `ChiTietLoXuat`.
  - Bổ sung hiển thị dòng truy vết **Lô FEFO** (`HanSuDungLo` và `SoLuongTru`) ngay trong màn hình xem chi tiết / in phiếu xuất (`LayPhieu` / `TaoHtmlManHinh`).
- **Fixed (`LichSuKho.aspx`)**: Chuyển chuỗi JS `OnClientClick` của `btnXoaXuat` sang helper server `GetXoaPhieuXuatOnClick(...)` trong `LichSuKho.aspx.cs` để tránh lỗi parse escape hex `\x27` trong C#.

### Kiểm thử & Xác minh Bổ sung (v2.2.0)
- **MSBuild (`N6_QLKHO.sln`, Debug)**: Thành công — `0 Warnings`, `0 Errors`.
- **SQL Server (`.\SQLEXPRESS`, DB `N6_QLKHOVATTU`)**: Bảng `dbo.ChiTietLoXuat` hoạt động đúng `CASCADE`; toàn bộ dữ liệu gốc bảo toàn nguyên vẹn (`LoaiHangHoa: 4`, `HangHoa: 5`, `NhaCungCap: 3`, `NguoiDung: 3`, `DonDatHang: 3`, `PhieuNhap: 2`, `PhieuXuat: 3`, `TonKho: 5`, tổng tồn `5,686`, `ChiTietLoXuat: 0`).
- **IIS Express Live Verification**: Chạy đầy đủ cả 4 kịch bản (`verify_chitietloxuat.ps1` kiểm thử đa lô FEFO + re-INSERT lô rỗng + khôi phục `DonDatHang` + chặn `PX03`, `verify_p3.ps1`, `verify_app.ps1`, `verify_deep.ps1`) đều `PASS` hoàn toàn.

---

## [2.1.0] - 2026-11-15 (P3 Extended Features & Hardening Release)

### Tính năng mở rộng (P3) & Chuẩn hóa Nghiệp vụ
- **Trung tâm Cảnh báo Hạn dùng & Tồn tối thiểu (`N6_QLKHO/CanhBao.aspx*`)**:
  - Bổ sung Tab **Cảnh Báo Tồn Tối Thiểu** (`gvTonThap`, phân trang 10 dòng/trang): tự động tổng hợp tồn khả dụng các lô còn hạn và phát hiện hàng hóa dưới ngưỡng `NguongTonToiThieu` từ cấu hình (`SystemConfigHelper.Load()`), kèm nút **Nhập bù** điều hướng tới `PhieuNhap.aspx?mahh=<MaHangHoa>`.
  - Bổ sung xuất báo cáo Excel (`.xls`, UTF-8 qua `XuatFileHelper`) cho cả danh sách Lô Cảnh báo Hạn sử dụng (`btnXuatExcelHanDung`) và danh sách Hàng Dưới Ngưỡng Tồn tối thiểu (`btnXuatExcelTonThap`), bám đúng bộ lọc và tiêu đề đơn vị cấu hình.
- **Lịch sử Kho & Hủy phiếu An toàn (`N6_QLKHO/LichSuKho.aspx*`)**:
  - Nâng cấp `XoaPhieuNhap` thành quy trình **Hủy phiếu nhập có kiểm soát** trong `SqlTransaction`: khóa dòng `PhieuNhap` và từng lô `TonKho` (`WITH (UPDLOCK, ROWLOCK)`), chỉ cho phép hủy khi mọi lô còn đủ `SoLuongTon >= SoLuongNhap` để trừ hoàn trả tồn kho (chặn tồn âm) và xóa lô rỗng trước khi xóa chứng từ.
  - Khóa chức năng `XoaPhieuXuat` (ẩn với Nhân viên, vô hiệu hóa trên UI và chặn tại backend bằng `NghiepVuException`) để bảo vệ toàn vẹn `TonKho` và trạng thái `DonDatHang` do bảng `ChiTietPhieuXuat` hiện chưa có cột `HanSuDungLo` để hoàn đúng lô FEFO.
  - Chuẩn hóa `AuthHelper.RequireLogin(this)` trên toàn trang; chỉ Admin (`AuthHelper.IsAdmin()`) được đổi trạng thái thanh toán hoặc hủy phiếu nhập; Nhân viên vẫn tra cứu, xem chi tiết, in và xuất file bình thường.
  - Bật phân trang (`AllowPaging="true"`, `PageSize="10"`) cho `gvPhieuNhap` và `gvPhieuXuat`; đồng bộ tên đơn vị và bộ phận từ `SystemConfigHelper.Load()` lên giao diện in và file Excel/Word.
- **Tích hợp Cấu hình & Bảo mật Chứng từ (`N6_QLKHO/PhieuNhap.aspx*`, `PhieuXuat.aspx*`, `DonDatHang.aspx*`)**:
  - Chuẩn hóa `AuthHelper.RequireLogin(this)` cho `PhieuNhap`, `PhieuXuat`, `DonDatHang`; phân quyền chỉ Admin (`AuthHelper.IsAdmin()`) mới được xóa đơn hàng trên `DonDatHang`.
  - Đồng bộ `PrefixPN`, `PrefixPX`, `PrefixDH` từ `SystemConfigHelper.Load()` vào logic gợi ý mã chứng từ (`<= 10` ký tự vừa `VARCHAR(10)`), đọc `?mahh=` / `?ma=` an toàn trên `PhieuNhap` và `PhieuXuat`.
  - Áp dụng `TenDonVi`, `BoPhan` lên mẫu xem trước & file xuất Word/Excel, và tuân thủ tùy chọn `AutoUpdateOrder` khi lập phiếu xuất theo đơn đặt hàng.

### Kiểm thử & Xác minh Bổ sung (v2.1.0)
- **MSBuild (`N6_QLKHO.sln`, Debug)**: Thành công — `0 Warnings`, `0 Errors`.
- **SQL Server (`.\SQLEXPRESS`, DB `N6_QLKHOVATTU`)**: Xác nhận trực tiếp `FK_ChiTietPhieuNhap_PhieuNhap` có `ON DELETE CASCADE`; số bản ghi gốc bảo toàn nguyên vẹn (`LoaiHangHoa: 4`, `HangHoa: 5`, `NhaCungCap: 3`, `NguoiDung: 3`, `DonDatHang: 3`, `PhieuNhap: 2`, `PhieuXuat: 3`, `TonKho: 5`, tổng tồn `5,686`).
- **IIS Express Live Functional & RBAC Verification**: Chạy toàn bộ 3 kịch bản (`verify_p3.ps1` 17 kiểm tra P3 + round-trip tạo/hủy `PhieuNhap` hoàn trả `TonKho`, `verify_app.ps1`, `verify_deep.ps1`) đều `PASS` hoàn toàn.

---

## [2.0.0] - 15/11/2026

### Thực hiện: Antigravity Engineering Swarm (`system`, `tonkho`, `canhbao`, `dashboard`, `hanghoa`, `danhmuc`, `verifier`)
### Nhóm chức năng: Hoàn thiện các phân hệ P0, tăng cường phân quyền/bảo mật P1 và tối ưu giao diện/cấu hình P2
* **Files đã thêm**:
  * Không thêm tệp mã nguồn mới (bảo toàn cấu trúc `N6_QLKHO.csproj`). Cấu hình lưu động được tạo tự động tại `N6_QLKHO/App_Data/system_config.json` khi quản trị viên bấm lưu cấu hình.
* **Files đã sửa (24 files)**:
  * `N6_QLKHO/TonKho.aspx`, `TonKho.aspx.cs`, `TonKho.aspx.designer.cs`: Triển khai truy vấn tồn kho theo lô từ SQL Server (`TonKho JOIN HangHoa LEFT JOIN LoaiHangHoa`), 4 thẻ KPI động, bộ lọc trạng thái (`safe`/`warning`/`expired`/`outofstock`), phân trang `AllowPaging="true"` (10 dòng/trang), xuất Excel qua `XuatFileHelper` và đọc ngưỡng cảnh báo động từ `SystemConfigHelper.Load()`.
  * `N6_QLKHO/CanhBao.aspx`, `CanhBao.aspx.cs`, `CanhBao.aspx.designer.cs`: Nạp danh mục động từ `LoaiHangHoa`, tính 3 KPI động (`Đã Hết Hạn`, `Sắp Hết Hạn`, `Còn Hạn An Toàn %`), truy vấn ưu tiên FEFO kèm `OUTER APPLY` lấy phiếu nhập gần nhất, đồng bộ ngưỡng động từ `SystemConfigHelper.Load()`.
  * `N6_QLKHO/Dashboard.aspx`, `Dashboard.aspx.cs`, `Dashboard.aspx.designer.cs`: Thay thế toàn bộ số liệu/biểu đồ tĩnh bằng dữ liệu SQL Server thực tế (4 KPI tổng quan, biểu đồ luồng nhập-xuất 6 tháng, tổng giá trị tồn kho/nhập/xuất, cơ cấu nhóm hàng tồn kho, top 8 hoạt động nhập-xuất gần đây).
  * `N6_QLKHO/HangHoa.aspx`, `HangHoa.aspx.cs`, `HangHoa.aspx.designer.cs`: Bổ sung kiểm tra an toàn trước khi xóa trong Transaction (`UPDLOCK, HOLDLOCK` trên `TonKho` và kiểm tra tham chiếu `ChiTietPhieuNhap`, `ChiTietPhieuXuat`, `ChiTietDonDatHang`) ngăn chặn `CASCADE DELETE` làm mất tồn kho; phân quyền Admin (`AuthHelper.IsAdmin()`) cho Thêm/Sửa/Xóa; bật phân trang GridView 10 dòng/trang.
  * `N6_QLKHO/LoaiHangHoa.aspx`, `LoaiHangHoa.aspx.cs`, `LoaiHangHoa.aspx.designer.cs` & `N6_QLKHO/NhaCungCap.aspx`, `NhaCungCap.aspx.cs`, `NhaCungCap.aspx.designer.cs`: Phân quyền Admin cho Thêm/Sửa/Xóa (ẩn nút thao tác và modal đối với Nhân viên, chặn request backend), kiểm tra khóa ngoại an toàn trước khi xóa (`HangHoa` / `PhieuNhap`), bật phân trang GridView 10 dòng/trang.
  * `N6_QLKHO/DatabaseHelper.cs`: Bổ sung `SystemConfigData` và `SystemConfigHelper` (lưu/đọc `~/App_Data/system_config.json` an toàn luồng qua `JavaScriptSerializer`), giữ nguyên toàn bộ API `AuthHelper`, `DatabaseHelper`, `NghiepVuException`, `XuatFileHelper`.
  * `N6_QLKHO/CaiDatHeThong.aspx`, `CaiDatHeThong.aspx.cs`, `CaiDatHeThong.aspx.designer.cs`: Chuyển form demo sang Server Controls thực tế (`TextBox`, `CheckBox`, `Button`), kiểm tra dữ liệu đầu vào, lưu/đọc qua `SystemConfigHelper` và giữ nguyên kiểm soát quyền Admin (`KiemTraQuyenAdmin()`).
  * `N6_QLKHO/Web.config`: Khai báo chuỗi kết nối `MyDbConnection` (`.\SQLEXPRESS`, `N6_QLKHOVATTU`, `System.Data.SqlClient`), bổ sung `<httpCookies httpOnlyCookies="true" />` và `<sessionState timeout="60" />`.
  * `N6_QLKHO/Content/site.css`: Gỡ bỏ 3 dòng `@import` trùng lặp với `Site.Master` và `Login.aspx`.
* **Cơ sở dữ liệu**:
  * Không thay đổi cấu trúc bảng, cột, khóa ngoại hay dữ liệu gốc trên SQL Server (`N6_QLKHOVATTU`). Toàn bộ số lượng bản ghi kiểm tra giữ nguyên (`LoaiHangHoa: 4`, `HangHoa: 5`, `NhaCungCap: 3`, `NguoiDung: 3`, `DonDatHang: 3`, `PhieuNhap: 2`, `PhieuXuat: 3`, `TonKho: 5`).
* **Lỗi đã khắc phục**:
  * Đã giải quyết toàn bộ nhóm lỗi **P0** (`BUG-01` đến `BUG-04`), **P1** (`BUG-05` đến `BUG-07`), và **P2** (`BUG-08`, `BUG-09`).
* **Kết quả kiểm thử**:
  * **MSBuild (`N6_QLKHO.sln` Debug)**: Biên dịch thành công `N6_QLKHO\bin\N6_QLKHO.dll` (**0 Error, 0 Warning**).
  * **Kiểm thử tĩnh & bảo mật**: Toàn bộ `.aspx` / `.designer.cs` / `.cs` khớp khai báo; truy vấn dùng `SqlParameter`; hiển thị mã hóa HTML chống XSS; kiểm tra đối chiếu SQL trực tiếp qua `sqlcmd`.
  * **Kiểm thử tích hợp HTTP trên IIS Express**:
    * Chặn truy cập chưa đăng nhập (chuyển hướng về `Login.aspx`).
    * Tài khoản Admin (`admin`): Truy cập HTTP 200 toàn bộ 12 trang không lỗi Runtime; `Dashboard.aspx` hiển thị số liệu động (giá trị tồn `491,458,000`, tổng nhập `166,200,000`, giao dịch `PX03`); `TonKho.aspx` hiển thị 5 lô (`5,686` sản phẩm) và xuất file Excel (`application/vnd.ms-excel`) thành công; `CanhBao.aspx` phát hiện chính xác `HH03` cận hạn `15/12/2026` và danh mục `L01..L04`; kiểm tra xóa `HH01` bị từ chối an toàn vì còn tồn kho; lưu `CaiDatHeThong.aspx` (ngưỡng `45` ngày) đồng bộ tức thì sang `CanhBao.aspx` và `TonKho.aspx` (sau kiểm thử đã khôi phục trạng thái mặc định).
    * Tài khoản Nhân viên (`thukho1`): Truy cập HTTP 200 các trang nghiệp vụ được phép; bị chặn truy cập `QuanLyTaiKhoan.aspx` và `CaiDatHeThong.aspx`; các nút Thêm/Sửa/Xóa trên `HangHoa`, `LoaiHangHoa`, `NhaCungCap` được ẩn khỏi giao diện và từ chối khi giả mạo POST.
    * `Content/site.css` trả HTTP 200, không còn `@import` trùng lặp.
* **Vấn đề còn tồn tại / Hướng phát triển tiếp theo (P3)**:
  * Chức năng mở rộng P3 (hủy phiếu nhập/xuất hoàn tồn có kiểm soát, lưu vết lô xuất trên `ChiTietPhieuXuat` nếu được phê duyệt sửa schema CSDL) để dành cho giai đoạn sau khi có phê duyệt thay đổi DB.

---

## [1.0.0-Audit] - 15/11/2026

### Added (Khởi tạo tài liệu kiểm toán & Đánh giá dự án)
* **Tài liệu**: Khởi tạo tài liệu `PROJECT_AUDIT.md` - Báo cáo kiểm toán toàn diện mã nguồn, kiến trúc, cơ sở dữ liệu SQL Server, phân quyền và bảo mật hệ thống.
* **Tài liệu**: Khởi tạo tài liệu `FEATURE_ROADMAP.md` - Lộ trình phát triển và kế hoạch hành động phân kỳ chi tiết theo mức độ ưu tiên P0 -> P3.
* **Tài liệu**: Khởi tạo tài liệu `CHANGELOG.md` - Theo dõi toàn bộ lịch sử thay đổi của dự án N6 WMS.

### Status Assessment (Ghi nhận hiện trạng hệ thống)
* **Môi trường & Nền tảng**: Xác định chính xác dự án đang hoạt động trên nền tảng **C# ASP.NET Web Forms (.NET Framework 4.7.2)**, kết nối cơ sở dữ liệu **Microsoft SQL Server Express (`.\SQLEXPRESS`)**, CSDL `N6_QLKHOVATTU` thông qua `System.Data.SqlClient`.
* **Biên dịch & Build**: Kiểm thử biên dịch toàn bộ Solution `N6_QLKHO.sln` với công cụ MSBuild 17.x – Kết quả: **Build thành công (0 Warning, 0 Error)**.
* **Cơ sở dữ liệu**: Đã kiểm tra và đối chiếu toàn bộ 11 bảng CSDL trong file kịch bản `N6_QLKHOVT.sql` với cơ sở dữ liệu thực tế đang chạy trên dịch vụ `MSSQL$SQLEXPRESS`.
* **Bảo vệ mã nguồn**: Tuân thủ tuyệt đối quy tắc giai đoạn khảo sát: Không chỉnh sửa mã nguồn, không sửa CSDL, không xóa file gốc.

---

### Mẫu biểu ghi nhận cho các lần cập nhật tiếp theo (Template)

```markdown
## [Phiên bản - Version] - YYYY-MM-DD
### Người thực hiện: [Tên người thực hiện / Role]
### Nhóm chức năng: [Tên module]
* **Files đã thêm**:
  * `Đường dẫn file`
* **Files đã sửa**:
  * `Đường dẫn file`: [Chi tiết thay đổi và lý do]
* **Cơ sở dữ liệu**:
  * [Có ảnh hưởng hay không? Câu lệnh SQL thực thi nếu có]
* **Lỗi đã khắc phục**:
  * [Mã lỗi / Mô tả lỗi đã giải quyết]
* **Kết quả kiểm thử**:
  * [Kịch bản kiểm thử & Kết quả PASS/FAIL]
* **Vấn đề còn tồn tại**:
  * [Nếu có]
* **Công việc tiếp theo**:
  * [Mô tả công việc kế tiếp]
```
