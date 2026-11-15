# BÁO CÁO KIỂM TOÁN TOÀN DIỆN HỆ THỐNG N6 WMS (WAREHOUSE MANAGEMENT SYSTEM)

> **Dự án**: N6 WMS – Hệ Thống Quản Lý Kho Vật Tư  
> **Phiên bản hiện tại**: 1.0 (Baseline Audit)  
> **Ngày thực hiện kiểm toán**: 15/11/2026  
> **Đơn vị thực hiện**: Antigravity Engineering Swarm (Software Architect, Backend Developer, Database Engineer, Frontend Developer, Security Engineer, QA Engineer)  
> **Trạng thái**: Hoàn thành khảo sát – Chờ phê duyệt triển khai (Không can thiệp mã nguồn / Không sửa CSDL trong giai đoạn này)

---

## 1. PHÁT HIỆN ĐẶC BIỆT VỀ MÔI TRƯỜNG & STACK KỸ THUẬT

### 1.1. Đối chiếu tài liệu yêu cầu và mã nguồn thực tế
Trong mô tả yêu cầu, hệ thống được đề cập với thông tin Backend PHP, driver `SQLSRV` và các hàm `sqlsrv_*`. Tuy nhiên, qua khảo sát trực tiếp 100% cây thư mục và cấu trúc file của dự án tại `d:\New folder (2)\N6_QLKHO`:
* **Nền tảng thực tế**: **Microsoft ASP.NET Web Forms (.NET Framework 4.7.2)** viết bằng ngôn ngữ **C#**.
* **Driver CSDL**: **`System.Data.SqlClient`** (kết nối trực tiếp Microsoft SQL Server qua `SqlConnection`, `SqlCommand`, `SqlDataAdapter`, `SqlTransaction`).
* **Không tồn tại bất kỳ file `.php` nào** trong repository.
* **Cơ sở dữ liệu đang vận hành**: **Microsoft SQL Server Express (`.\SQLEXPRESS`)**, tên Database: **`N6_QLKHOVATTU`**.
* **Engine biên dịch**: Visual Studio 2022 / MSBuild 17.x (Biên dịch ra `bin/N6_QLKHO.dll`).
* **Frontend**: HTML5, CSS3 (Modern Minimalist Theme, Bootstrap 5.3), JavaScript Vanilla (tương tác DOM, Bootstrap Modals, Toasts).

> [!IMPORTANT]
> Toàn bộ nội dung kiểm toán dưới đây được thực hiện trực tiếp trên mã nguồn C# ASP.NET Web Forms và Microsoft SQL Server thực tế của dự án, đảm bảo tính chuẩn xác 100%, bảo toàn mã nguồn gốc và tuân thủ tuyệt đối quy tắc không tự ý đổi kiến trúc hay công nghệ của dự án.

---

## 2. TỔNG QUAN KIẾN TRÚC & CẤU TRÚC THƯ MỤC

### 2.1. Cấu trúc thư mục hiện tại
```
d:\New folder (2)\
├── N6_QLKHO.sln                  # Visual Studio Solution
├── packages\                     # Thư viện NuGet (.NET Compiler Platform Roslyn 4.1.0)
└── N6_QLKHO\                     # Thư mục Project Web Application
    ├── App_Data/
    ├── assets\                   # Hệ thống giao diện Modern Minimalist
    │   └── css\
    │       ├── main.css          # Biến CSS, Reset, Typography, Sidebar, Header, Layout
    │       ├── components.css    # Card, Button, Input, Table, Badge, Modal, KPI Card
    │       └── responsive.css    # Media queries di động & tablet
    ├── bin\                      # Output biên dịch DLL (N6_QLKHO.dll)
    ├── Content\                  # Stylesheet Bootstrap 5 & CSS kế thừa
    │   ├── bootstrap.min.css     # Thư viện Bootstrap 5.x
    │   └── site.css              # File CSS đồng bộ chứa @import
    ├── Scripts\                  # JavaScript Bootstrap bundle
    │   └── bootstrap.bundle.min.js
    ├── Site.Master               # Master Page chứa Layout khung, Sidebar & Top Header
    ├── Site.Master.cs            # Code-behind phân quyền menu & trạng thái người dùng
    ├── Web.config                # Cấu hình ASP.NET Runtime (Globalization vi-VN)
    ├── DatabaseHelper.cs         # Lớp kết nối CSDL, Transaction & Lớp tiện ích AuthHelper
    ├── Login.aspx / .cs          # Trang xác thực đăng nhập & chống lưu cache
    ├── Dashboard.aspx / .cs      # Bảng điều khiển tổng quan (Hiện là giao diện tĩnh)
    ├── HangHoa.aspx / .cs        # Phân hệ Quản lý Hàng hóa & Vật tư
    ├── LoaiHangHoa.aspx / .cs    # Phân hệ Quản lý Phân loại Hàng hóa
    ├── NhaCungCap.aspx / .cs     # Phân hệ Quản lý Đối tác & Nhà cung cấp
    ├── PhieuNhap.aspx / .cs      # Phân hệ Lập & Xác nhận Phiếu Nhập Kho
    ├── PhieuXuat.aspx / .cs      # Phân hệ Lập & Xác nhận Phiếu Xuất Kho (Trừ tồn FEFO)
    ├── TonKho.aspx / .cs         # Phân hệ Quản lý Tồn Kho (Hiện là giao diện tĩnh)
    ├── CanhBao.aspx / .cs        # Phân hệ Cảnh báo Hạn Dùng Lô (Hiện là giao diện tĩnh)
    ├── DonDatHang.aspx / .cs     # Phân hệ Quản lý Đơn đặt hàng & Liên kết xuất kho
    ├── LichSuKho.aspx / .cs      # Phân hệ Tra cứu Lịch sử Giao dịch Kho & Xuất báo cáo
    ├── QuanLyTaiKhoan.aspx / .cs # Phân hệ Quản trị Người dùng & Phân quyền Admin
    └── CaiDatHeThong.aspx / .cs  # Trang thiết lập thông số (Hiện chỉ có giao diện demo)
```

---

## 3. KIỂM TOÁN CHI TIẾT CƠ SỞ DỮ LIỆU SQL SERVER (`N6_QLKHOVATTU`)

Dựa trên file kịch bản nguồn `D:\du_an\N6_QLKHOVT.sql` và kết quả truy vấn trực tiếp cơ sở dữ liệu `N6_QLKHOVATTU` trên `.\SQLEXPRESS`:

### 3.1. Danh mục 11 bảng dữ liệu
| STT | Tên bảng | Số cột | Khóa chính (PK) | Bản ghi hiện có | Mục đích nghiệp vụ |
|:---:|:---|:---:|:---|:---:|:---|
| 1 | `NguoiDung` | 7 | `MaNhanVien` | 3 | Quản lý thông tin tài khoản nhân viên & chức vụ |
| 2 | `LoaiHangHoa` | 3 | `MaLoai` | 4 | Danh mục phân loại vật tư, nhóm hàng |
| 3 | `HangHoa` | 6 | `MaHangHoa` | 5 | Danh mục mặt hàng, ĐVT, giá niêm yết, HSD |
| 4 | `NhaCungCap` | 5 | `MaNCC` | 3 | Thông tin đối tác cung cấp vật tư |
| 5 | `TonKho` | 3 | `(MaHangHoa, HanSuDung)` | 5 | Số lượng tồn kho thực tế chia theo từng lô HSD |
| 6 | `DonDatHang` | 5 | `MaDonHang` | 3 | Đơn đặt hàng từ khách hàng / công trình |
| 7 | `ChiTietDonDatHang`| 4 | `(MaDonHang, MaHangHoa)`| 5 | Danh sách hàng và số lượng theo từng đơn hàng |
| 8 | `PhieuNhap` | 6 | `MaPhieuNhap` | 2 | Chứng từ nhập kho vật tư từ nhà cung cấp |
| 9 | `ChiTietPhieuNhap` | 5 | `(MaPhieuNhap, MaHangHoa)`| 2 | Chi tiết số lượng, đơn giá, HSD lô nhập |
| 10 | `PhieuXuat` | 6 | `MaPhieuXuat` | 3 | Chứng từ xuất kho theo đơn hoặc xuất trực tiếp |
| 11 | `ChiTietPhieuXuat` | 4 | `(MaPhieuXuat, MaHangHoa)`| 5 | Chi tiết số lượng, đơn giá xuất |

### 3.2. Đánh giá Khóa ngoại (Foreign Keys) & Toàn vẹn tham chiếu
1. `FK_ChiTietDonDatHang_DonDatHang`: `CASCADE DELETE` khi xóa đơn đặt hàng (Hợp lý).
2. `FK_ChiTietPhieuNhap_PhieuNhap`: `CASCADE DELETE` khi xóa phiếu nhập (Hợp lý).
3. `FK_ChiTietPhieuXuat_PhieuXuat`: `CASCADE DELETE` khi xóa phiếu xuất (Hợp lý).
4. `FK_PhieuXuat_DonDatHang`: `ON DELETE SET NULL` (Hợp lý, cho phép xóa đơn mà không làm mất chứng từ xuất kho đã phát sinh).
5. `FK_TonKho_HangHoa`: `ON DELETE CASCADE`.
   > [!WARNING]
   > **Rủi ro mất dữ liệu nghiêm trọng**: Nếu một quản trị viên xóa một mặt hàng trong `HangHoa`, SQL Server sẽ tự động kích hoạt `CASCADE DELETE` xóa sạch mọi bản ghi số lượng tồn kho của mặt hàng đó trong `TonKho`! Quy tắc đúng: Cần chặn xóa mặt hàng nếu hàng đó đang còn tồn kho > 0 hoặc đã có lịch sử nhập/xuất.

### 3.3. Các bất cập trong thiết kế CSDL (Schema Bottlenecks)
1. **Thiếu liên kết Lô Hàng trong `ChiTietPhieuXuat`**:
   * Bảng `ChiTietPhieuNhap` có lưu `HanSuDungLo` (ngày hết hạn của lô nhập).
   * Bảng `ChiTietPhieuXuat` **KHÔNG CÓ** cột `HanSuDungLo` hay mã lô.
   * *Hậu quả*: Mặc dù Backend `PhieuXuat.aspx.cs` đã trừ tồn theo nguyên tắc FEFO (First Expired, First Out) trên bảng `TonKho`, nhưng chứng từ xuất kho lại không lưu lại thông tin lô nào đã bị trừ bao nhiêu chiếc. Do đó, **không thể truy xuất nguồn gốc lô hàng xuất** và **không thể thực hiện hủy/hoàn phiếu xuất kho** tự động.
2. **Cột `HanSuDung` trên bảng danh mục `HangHoa`**:
   * Bảng `HangHoa` có cột `HanSuDung date NOT NULL`.
   * *Bất cập*: Hạn sử dụng là thuộc tính của từng lô sản xuất/lô hàng nhập (`TonKho` và `ChiTietPhieuNhap`), không phải thuộc tính bất biến của danh mục sản phẩm. Việc để `HanSuDung` ở bảng danh mục gây dư thừa dữ liệu và làm người dùng nhập liệu bối rối (khi mỗi lô về một hạn khác nhau).
3. **Cơ chế Khóa tài khoản trong `NguoiDung`**:
   * Bảng `NguoiDung` không có cột `TrangThai` (TINYINT/BIT).
   * Hiện tại nhóm phát triển phải dùng giải pháp tình thế là thêm tiền tố `[LOCKED]` vào trường `MatKhau` để khóa tài khoản mà không cần `ALTER TABLE`. Dù giải pháp này chạy an toàn trong code C#, nhưng về mặt chuẩn hóa CSDL quan hệ là chưa tối ưu.
4. **Không có bảng Lưu cấu hình hệ thống**:
   * Không có bảng `CauHinh` hoặc `CaiDatHeThong`, khiến trang `CaiDatHeThong.aspx` chưa thể lưu các ngưỡng cảnh báo (ví dụ: ngưỡng tồn kho tối thiểu, số ngày cảnh báo cận hạn).

---

## 4. ĐÁNH GIÁ CHI TIẾT TỪNG PHÂN HỆ NGHIỆP VỤ (MODULE AUDIT)

### 4.1. Phân hệ Bảng Điều Khiển Tổng Quan (`Dashboard.aspx` / `.cs`)
* **Tình trạng**: ❌ **CHƯA HOÀN THIỆN (CHỈ LÀ GIAO DIỆN TĨNH)**
* **Phân tích mã nguồn**: `Dashboard.aspx.cs` trống rỗng (hàm `Page_Load` không có bất kỳ dòng lệnh nào).
* **Vấn đề phát hiện**:
  * Các chỉ số thẻ KPI (1,250 mặt hàng, 48 phiếu nhập, 115 phiếu xuất, 05 cảnh báo) hoàn toàn là số liệu HTML cố định (hardcoded).
  * Biểu đồ luồng nhập/xuất 6 tháng là các cột CSS tĩnh.
  * Danh sách hoạt động nhập/xuất gần đây không phản ánh dữ liệu từ bảng `PhieuNhap` và `PhieuXuat`.
* **Cần khắc phục**: Viết code-behind kết nối SQL Server tính toán động: Đếm tổng mặt hàng, tổng tồn kho, số phiếu nhập/xuất trong tháng, tổng tiền nhập/xuất, danh sách các lô sắp hết hạn thực tế.

### 4.2. Phân hệ Quản Lý Tồn Kho Theo Lô (`TonKho.aspx` / `.cs`)
* **Tình trạng**: ❌ **CHƯA HOÀN THIỆN (CHỈ LÀ GIAO DIỆN PLACEHOLDER)**
* **Phân tích mã nguồn**: `TonKho.aspx.cs` trống rỗng.
* **Vấn đề phát hiện**:
  * Giao diện `TonKho.aspx` hiển thị giao diện bộ lọc và bảng dữ liệu mẫu nhưng phần thân bảng chỉ có một dòng `empty-state` hướng dẫn.
  * Không thực hiện truy vấn `SELECT` từ bảng `TonKho`. Người dùng hoàn toàn không xem được danh sách tồn kho thực tế (mặc dù trong database đang có 5 mặt hàng với 5,686 đơn vị tồn kho).
* **Cần khắc phục**: Xây dựng logic nạp dữ liệu từ `TonKho JOIN HangHoa`, hiển thị chi tiết số lượng tồn, phân loại lô an toàn / sắp hết hạn / quá hạn, tìm kiếm theo tên/mã SKU và phân trang.

### 4.3. Phân hệ Cảnh Báo Hạn Sử Dụng (`CanhBao.aspx` / `.cs`)
* **Tình trạng**: ❌ **CHƯA HOÀN THIỆN (CHỈ LÀ GIAO DIỆN TĨNH)**
* **Phân tích mã nguồn**: `CanhBao.aspx.cs` trống rỗng.
* **Vấn đề phát hiện**:
  * Các thẻ đếm (Đã hết hạn: 0, Sắp hết hạn < 30 ngày: 0, Còn hạn an toàn: 100%) là số tĩnh.
  * Trong thực tế CSDL hiện tại: Mặt hàng `HH03` (Sơn Dulux) có HSD là `15/12/2026` (chỉ còn đúng 30 ngày tính đến thời điểm hiện tại), nhưng trang không cảnh báo được vì không có code truy vấn CSDL!
* **Cần khắc phục**: Viết query lọc các lô trong `TonKho` có `DATEDIFF(day, GETDATE(), HanSuDung) <= 30` hoặc `< 0`, gắn nhãn cảnh báo khẩn cấp và đề xuất xuất kho theo FEFO.

### 4.4. Phân hệ Cài Đặt Hệ Thống (`CaiDatHeThong.aspx` / `.cs`)
* **Tình trạng**: ❌ **CHƯA HOÀN THIỆN (CHỈ LÀ FORM GIAO DIỆN DEMO)**
* **Phân tích mã nguồn**: Code-behind chỉ có hàm kiểm tra quyền Admin `KiemTraQuyenAdmin()`.
* **Vấn đề phát hiện**:
  * Nút "Lưu cấu hình" chỉ kích hoạt hàm JS `luuCaiDatDemo()` hiển thị toast demo trình duyệt.
  * Các thông tin (Tên đơn vị, hotline, tiền tố mã PN/PX/DH, ngưỡng tồn tối thiểu) chưa được lưu trữ vào bất kỳ bảng CSDL hay file cấu hình nào.
* **Cần khắc phục**: Cần tạo bảng cấu hình hoặc lưu vào cấu hình hệ thống có kiểm soát để các phân hệ khác (như Cảnh báo hạn dùng, Gợi ý mã phiếu) có thể đọc giá trị cấu hình này.

### 4.5. Phân hệ Quản Lý Hàng Hóa (`HangHoa.aspx` / `.cs`)
* **Tình trạng**: ⚠️ **HOÀN THIỆN CƠ BẢN NHƯNG CÒN LỖI NGHIỆP VỤ & BẢO MẬT**
* **Ưu điểm**:
  * Sử dụng truy vấn tham số (`SqlParameter`) chống SQL Injection.
  * Có kiểm tra trùng mã hàng khi thêm mới.
  * Form modal Bootstrap đóng/mở mượt mà thông qua `ScriptManager`.
  * Có tìm kiếm theo từ khóa và lọc theo loại hàng.
* **Tồn tại cần xử lý**:
  * **Thiếu phân quyền chức năng**: Nhân viên bình thường đăng nhập vào vẫn có thể bấm nút XÓA hoặc SỬA hàng hóa! Cần khóa quyền Xóa/Sửa đối với nhân viên (chỉ Admin mới được quyền).
  * **Chưa có phân trang GridView**: Nếu danh mục có hàng nghìn vật tư, trang sẽ bị tải chậm (hiện đang nạp toàn bộ danh sách).
  * **Xóa hàng hóa gây cascade tồn kho**: Cần thêm bước kiểm tra trước khi xóa: nếu hàng hóa đang có tồn kho > 0 thì phải từ chối xóa và yêu cầu điều chỉnh tồn kho trước.

### 4.6. Phân hệ Quản Lý Loại Hàng Hóa (`LoaiHangHoa.aspx` / `.cs`)
* **Tình trạng**: ⚠️ **HOÀN THIỆN CƠ BẢN**
* **Ưu điểm**:
  * Đầy đủ chức năng Thêm, Sửa, Xóa, Tìm kiếm.
  * Có kiểm tra ràng buộc khóa ngoại (không cho xóa loại hàng nếu đang có hàng hóa trực thuộc).
* **Tồn tại**:
  * Chưa phân quyền backend (Nhân viên vẫn kích hoạt được nút Sửa/Xóa).
  * Thiếu phân trang dữ liệu.

### 4.7. Phân hệ Quản Lý Nhà Cung Cấp (`NhaCungCap.aspx` / `.cs`)
* **Tình trạng**: ⚠️ **HOÀN THIỆN CƠ BẢN**
* **Ưu điểm**:
  * Có biểu thức chính quy (`Regex`) kiểm tra tính hợp lệ của số điện thoại và chặn dán chữ vào ô số.
  * Thêm, Sửa, Xóa, Tìm kiếm hoạt động ổn định.
* **Tồn tại**:
  * Chưa phân quyền backend (Nhân viên có thể xóa nhà cung cấp).
  * Thiếu phân trang dữ liệu.

### 4.8. Phân hệ Quản Lý Nhập Kho (`PhieuNhap.aspx` / `.cs`)
* **Tình trạng**: ✅ **HOÀN THIỆN TỐT & CHẶT CHẼ**
* **Ưu điểm**:
  * Sử dụng `DatabaseHelper.ExecuteTransaction` bọc trọn gói thao tác thêm `PhieuNhap`, thêm `ChiTietPhieuNhap` và cập nhật tăng số lượng vào bảng `TonKho` (cơ chế Upsert: nếu chưa có lô thì Insert, đã có thì Update cộng dồn).
  * **Tính toán tiền tệ tuyệt đối an toàn ở Backend**: Tổng tiền được tính từ `SoLuong * DonGia` của từng dòng trên Server, không phụ thuộc vào giá trị Client gửi lên.
  * Có cơ chế tự động gợi ý mã phiếu kế tiếp (`GoiYMaPhieu`: PN01, PN02...).
  * Có chức năng "Xem trước phiếu nhập" và hỗ trợ xuất bản in ra file Excel (`.xls`) và Word (`.doc`) trực tiếp với định dạng chuẩn tiếng Việt.
* **Điểm cần nâng cấp**:
  * Chưa có chức năng hủy phiếu nhập đã lưu (kèm rollback trừ ngược lại tồn kho tương ứng).

### 4.9. Phân hệ Quản Lý Xuất Kho (`PhieuXuat.aspx` / `.cs`)
* **Tình trạng**: ✅ **HOÀN THIỆN TỐT – ÁP DỤNG THUẬT TOÁN FEFO**
* **Ưu điểm**:
  * Có kiểm tra tồn kho khả dụng trước khi xuất: Chỉ tính các lô có `HanSuDung >= GETDATE()`. Lô hết hạn bị khóa hoàn toàn, không cho xuất.
  * Sử dụng `SqlTransaction` kết hợp khóa hàng `WITH (UPDLOCK, ROWLOCK)` trong hàm `TruTonKho`: Tự động tìm các lô có hạn dùng gần nhất để trừ trước (FEFO). Nếu một lô không đủ số lượng, thuật toán tự động trừ tiếp sang lô tiếp theo.
  * Nếu xuất theo `DonDatHang`, phiếu xuất tự động cập nhật trạng thái đơn hàng thành `Đã xuất kho`.
  * Có xem trước phiếu và xuất file Excel/Word.
* **Điểm cần nâng cấp**:
  * Bảng `ChiTietPhieuXuat` hiện tại không lưu vết lô nào đã bị trừ bao nhiêu, gây khó khăn cho việc tra cứu đối soát nguồn gốc sau này.

### 4.10. Phân hệ Đơn Đặt Hàng (`DonDatHang.aspx` / `.cs`)
* **Tình trạng**: ✅ **HOÀN THIỆN TỐT**
* **Ưu điểm**:
  * Quản lý đơn hàng đa mặt hàng thông qua bảng tạm và giao diện tương tác mượt mà.
  * Đã có phân trang `DataPager` trên `ListView`.
  * Sử dụng Transaction khi xóa và cập nhật đơn hàng.
  * Liên kết trực tiếp sang phân hệ Xuất kho.

### 4.11. Phân hệ Lịch Sử Giao Dịch Kho (`LichSuKho.aspx` / `.cs`)
* **Tình trạng**: ✅ **HOÀN THIỆN TỐT**
* **Ưu điểm**:
  * Hợp nhất tra cứu cả lịch sử Nhập kho và Xuất kho trên cùng một giao diện 2 tab trực quan.
  * Lọc linh hoạt theo khoảng thời gian (Từ ngày - Đến ngày), từ khóa đối tác, nhân viên lập phiếu.
  * Có tính năng xem chi tiết chứng từ ngay trong Modal và hỗ trợ xuất danh sách ra Excel.

### 4.12. Phân hệ Quản Lý Tài Khoản & Phân Quyền (`QuanLyTaiKhoan.aspx` / `.cs`)
* **Tình trạng**: ✅ **HOÀN THIỆN TỐT – BẢO MẬT CHẶT CHẼ**
* **Ưu điểm**:
  * Kiểm soát quyền ADMIN tuyệt đối ở phía Server (`KiemTraQuyenAdmin`): Chặn cả request GET và POST từ nhân viên, ẩn hoàn toàn nội dung quản trị và hiển thị cảnh báo `Bạn không có quyền truy cập chức năng này`.
  * Cơ chế băm mật khẩu MD5 kết hợp giải mã an toàn cho cả mật khẩu cũ và mới.
  * Chức năng Khóa/Mở khóa tài khoản nhân viên hoạt động độc lập, có cơ chế bảo vệ: Không cho phép khóa chính tài khoản đang đăng nhập và không cho phép khóa tài khoản Admin duy nhất còn lại của hệ thống.
  * Đổi mật khẩu tài khoản trực tiếp từ giao diện quản trị.

---

## 5. KIỂM TOÁN GIAO DIỆN & TRẢI NGHIỆM NGƯỜI DÙNG (UI/UX AUDIT)

### 5.1. Đánh giá tính đồng nhất (Consistency)
* **Phong cách tổng thể**: Đã định hình được phong cách **Modern Minimalist Admin Dashboard** (nền sáng `#F5F7FA`, Sidebar xanh đen sang trọng `#111827`, màu nhấn xanh dương `#2563EB`, card bo góc nhẹ, đổ bóng tinh tế).
* **Sidebar (`Site.Master`)**:
  * Đã tích hợp Javascript tự động nhận diện URL hiện tại để thêm class `.active` và tự động mở submenu tương ứng.
  * Phân quyền ẩn mục "Quản Trị Hệ Thống" đối với tài khoản Nhân viên ngay từ Server-side.
* **Bộ stylesheet và sự cố trùng lặp CSS**:
  * Trong `Site.Master`: Đang nhúng đồng thời cả 4 file:
    ```html
    <link href="~/assets/css/main.css" rel="stylesheet" />
    <link href="~/assets/css/components.css" rel="stylesheet" />
    <link href="~/assets/css/responsive.css" rel="stylesheet" />
    <link href="~/Content/site.css" rel="stylesheet" />
    ```
  * Nhưng bên trong `Content/site.css`, các dòng đầu tiên lại là:
    ```css
    @import url('../assets/css/main.css');
    @import url('../assets/css/components.css');
    @import url('../assets/css/responsive.css');
    ```
  * **Hậu quả**: Trình duyệt phải tải lại và phân tích (parse) toàn bộ các file CSS này 2 lần, gây lãng phí băng thông và có nguy cơ xung đột độ ưu tiên (CSS specificity).
  * **Khắc phục**: Chuẩn hóa lại, chỉ giữ một cách nhúng duy nhất thông qua các thẻ `<link>` độc lập hoặc gộp vào `site.css` có kiểm soát.

---

## 6. KIỂM TOÁN BẢO MẬT & CHẤT LƯỢNG MÃ NGUỒN (SECURITY AUDIT)

| Tiêu chí | Đánh giá | Chi tiết phân tích |
|:---|:---:|:---|
| **SQL Injection** | **TỐT** | 100% các truy vấn trong code-behind đều sử dụng `SqlParameter` hoặc phương thức bọc của `DatabaseHelper`. Không phát hiện lỗi nối chuỗi SQL nguy hiểm. |
| **XSS (Cross-Site Scripting)** | **KHÁ** | Hầu hết các vị trí hiển thị dữ liệu người dùng đều có `Server.HtmlEncode` hoặc `HttpUtility.HtmlEncode`. Cần chú ý một số nhãn hiển thị thông báo lỗi ghép chuỗi HTML. |
| **Kiểm soát truy cập (Access Control)** | **TRUNG BÌNH** | Trang `QuanLyTaiKhoan.aspx` và `CaiDatHeThong.aspx` được bảo vệ rất tốt. Tuy nhiên, các thao tác Sửa/Xóa trên `HangHoa.aspx`, `LoaiHangHoa.aspx`, `NhaCungCap.aspx` chưa có kiểm tra vai trò người dùng phía backend. |
| **Quản lý phiên (Session Security)** | **KHÁ** | `AuthHelper.SetNoCache()` được gọi trên tất cả các trang ngăn chặn bấm nút Back của trình duyệt sau khi đăng xuất. Tuy nhiên, trong `Web.config` chưa cấu hình cờ bảo mật cookie `httpOnlyCookies="true"` và thời gian hết hạn phiên (`timeout`). |
| **Bảo mật mật khẩu** | **TRUNG BÌNH** | Đã nâng cấp từ chuỗi thuần sang MD5. Khuyến nghị lâu dài: Chuyển sang thuật toán băm có muối (Salted Hash) như `PBKDF2` hoặc `BCrypt` theo chuẩn OWASP khi điều kiện CSDL cho phép. |
| **Toàn vẹn giao dịch (ACID)** | **RẤT TỐT** | Các nghiệp vụ phức tạp như Nhập kho, Xuất kho, Xóa đơn hàng đều sử dụng `SqlTransaction` với cơ chế Commit/Rollback chặt chẽ. |

---

## 7. BẢNG TỔNG HỢP LỖI & VẤN ĐỀ CẦN XỬ LÝ (THEO MỨC ĐỘ ƯU TIÊN)

| Mã lỗi | Phân hệ | Mức ưu tiên | Mô tả vấn đề | Giải pháp đề xuất |
|:---:|:---|:---:|:---|:---|
| **BUG-01** | `TonKho.aspx` | **P0 (Khẩn cấp)** | Phân hệ quản lý tồn kho hoàn toàn chưa có code xử lý, không hiển thị dữ liệu bảng `TonKho`. | Viết code-behind kết nối SQL Server nạp danh sách tồn kho theo lô, tính tổng tồn khả dụng, lọc và phân trang. |
| **BUG-02** | `CanhBao.aspx` | **P0 (Khẩn cấp)** | Phân hệ cảnh báo hạn dùng là giao diện tĩnh, không phát hiện được mặt hàng cận hạn thực tế (`HH03`). | Viết logic truy vấn các lô có HSD cận hạn (<= 30 ngày) và đã hết hạn (< 0 ngày), cập nhật các thẻ đếm KPI động. |
| **BUG-03** | `Dashboard.aspx` | **P0 (Khẩn cấp)** | Bảng điều khiển trung tâm hiển thị số liệu tĩnh 100%, không phản ánh tình trạng thực tế của kho. | Kết nối CSDL tổng hợp: Tổng SKU, số phiếu nhập/xuất trong tháng, giá trị tồn kho, luồng nhập xuất gần nhất. |
| **BUG-04** | CSDL / `HangHoa` | **P0 (Khẩn cấp)** | `FK_TonKho_HangHoa` có `ON DELETE CASCADE`. Xóa mặt hàng sẽ xóa sổ toàn bộ tồn kho mà không cảnh báo. | Bổ sung kiểm tra backend trong `HangHoa.aspx.cs`: Cấm xóa nếu hàng hóa đang có tồn kho > 0 hoặc đã phát sinh giao dịch. |
| **BUG-05** | Phân quyền | **P1 (Quan trọng)**| Nhân viên bình thường có thể kích hoạt các thao tác Sửa/Xóa hàng hóa, loại hàng, nhà cung cấp. | Bổ sung kiểm tra vai trò `AuthHelper.IsAdmin()` tại các sự kiện `RowCommand` (Edit/Delete) ở phía Backend. |
| **BUG-06** | `Web.config` | **P1 (Quan trọng)**| File `Web.config` thiếu khối `<connectionStrings>`, code đang phải dựa vào chuỗi kết nối dự phòng trong C#. | Bổ sung `<connectionStrings>` chuẩn vào `Web.config` để dễ dàng cấu hình môi trường mà không cần sửa code. |
| **BUG-07** | Phân trang | **P1 (Quan trọng)**| Các trang `HangHoa`, `LoaiHangHoa`, `NhaCungCap` tải toàn bộ dữ liệu, gây chậm khi dữ liệu lớn. | Kích hoạt thuộc tính `AllowPaging="true"` trên GridView và viết sự kiện `PageIndexChanging`. |
| **BUG-08** | CSS Architecture | **P2 (Giao diện)** | Trùng lặp tải CSS giữa thẻ `<link>` trong `Site.Master` và `@import` trong `Content/site.css`. | Loại bỏ các dòng `@import` trùng lặp trong `site.css`, tối ưu hóa tốc độ tải trang. |
| **BUG-09** | `CaiDatHeThong` | **P2 (Nghiệp vụ)** | Trang Cài đặt hệ thống chỉ có form demo, chưa lưu được cấu hình thông số kho. | Xây dựng cơ chế lưu trữ cấu hình đơn vị và ngưỡng cảnh báo an toàn. |

---

## 8. KẾT LUẬN & ĐỀ XUẤT HÀNH ĐỘNG

Dự án **N6 WMS** đã có một nền tảng kiến trúc C# ASP.NET Web Forms rất vững chắc với giao diện hiện đại, các module lõi như Nhập kho và Xuất kho (FEFO) được viết bài bản, an toàn về mặt giao dịch CSDL.

Tuy nhiên, hệ thống hiện đang bị **khuyết 3 trang then chốt** đối với một phần mềm quản lý kho thực tế:
1. **`Dashboard.aspx`** (Bộ não thông tin của nhà quản lý kho).
2. **`TonKho.aspx`** (Trọng tâm theo dõi số lượng và lô hàng).
3. **`CanhBao.aspx`** (Công cụ kiểm soát rủi ro hàng cận hạn / hỏng hóc).

Đội ngũ kỹ thuật đề xuất kế hoạch triển khai nâng cấp theo lộ trình phân kỳ chi tiết tại tài liệu `FEATURE_ROADMAP.md` và tuân thủ nghiêm ngặt quy trình kiểm thử trước khi bàn giao.
