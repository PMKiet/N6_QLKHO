# LỘ TRÌNH PHÁT TRIỂN & KẾ HOẠCH NÂNG CẤP N6 WMS (FEATURE ROADMAP)

> **Dự án**: N6 WMS – Hệ Thống Quản Lý Kho Hàng  
> **Phiên bản mục tiêu**: 2.0 (Professional Production Release)  
> **Ngày lập kế hoạch**: 15/11/2026  
> **Trạng thái**: Trình phê duyệt (Chờ Người quản lý duyệt kế hoạch trước khi viết code)

---

## 1. DANH MỤC TÍNH NĂNG THEO HIỆN TRẠNG

### 1.1. Các chức năng hiện có và đang vận hành tốt
1. **Xác thực & Phiên làm việc (`Login.aspx`, `Site.Master`)**:
   * Đăng nhập với tên tài khoản và mật khẩu (hỗ trợ cả mật khẩu băm MD5 và plain text kế thừa).
   * Kiểm tra và chặn tài khoản bị khóa phía Server.
   * Chống lưu cache trình duyệt (`SetNoCache`) ngăn bấm nút Back xem lại phiên làm việc sau khi đăng xuất.
   * Tự động điều hướng và đồng bộ quyền hiển thị menu trên Sidebar.
2. **Quản lý Tài khoản & Phân quyền Admin (`QuanLyTaiKhoan.aspx`)**:
   * Kiểm soát chặt chẽ quyền Admin (chặn nhân viên truy cập).
   * Tạo tài khoản mới với mật khẩu tự động mã hóa MD5.
   * Khóa / Mở khóa tài khoản nhân viên mà không phá vỡ cấu trúc CSDL gốc.
   * Đổi mật khẩu tài khoản và bảo vệ tài khoản Quản trị viên cuối cùng.
3. **Nghiệp vụ Nhập Kho (`PhieuNhap.aspx`)**:
   * Tạo phiếu nhập với nhiều dòng hàng hóa, số lượng, đơn giá và hạn sử dụng từng lô.
   * Tính toán thành tiền từng sản phẩm và tổng tiền phiếu nhập trên Backend.
   * Thực thi trong `SqlTransaction` an toàn tuyệt đối: Lưu đầu phiếu, lưu chi tiết và cộng dồn số lượng vào bảng `TonKho` theo lô (cơ chế Upsert).
   * Hỗ trợ xem trước chứng từ và xuất bản in ra file Excel (`.xls`) / Word (`.doc`).
4. **Nghiệp vụ Xuất Kho Theo Thuật Toán FEFO (`PhieuXuat.aspx`)**:
   * Kiểm tra tồn kho khả dụng trước khi xuất (loại trừ các lô đã hết hạn).
   * Tự động trừ kho theo thứ tự ưu tiên lô có hạn sử dụng gần nhất trước (FEFO - First Expired, First Out) với khóa hàng `WITH (UPDLOCK, ROWLOCK)`.
   * Liên kết và tự động cập nhật trạng thái đơn đặt hàng thành `Đã xuất kho`.
   * Xem trước và xuất file Excel / Word.
5. **Nghiệp vụ Đơn Đặt Hàng (`DonDatHang.aspx`)**:
   * Quản lý đơn hàng đa sản phẩm, cập nhật trạng thái đơn, lọc theo khoảng thời gian và từ khóa.
   * Đã có phân trang `DataPager` trên `ListView`.
6. **Lịch Sử Giao Dịch Kho (`LichSuKho.aspx`)**:
   * Tra cứu song song lịch sử Nhập và Xuất trên cùng một giao diện.
   * Xem chi tiết chứng từ dạng Popup Modal, hỗ trợ in ấn và xuất báo cáo Excel.

---

## 2. CÁC TÍNH NĂNG CẦN SỬA & HOÀN THIỆN (BUG FIXES & REFACTORING)

### 2.1. Phân nhóm Ưu tiên P0 (Khẩn cấp – Ảnh hưởng trực tiếp đến vận hành kho)
1. **Hoàn thiện Phân hệ Quản lý Tồn kho (`TonKho.aspx`)**:
   * *Hiện trạng*: Code-behind trống, chỉ hiển thị bảng mẫu rỗng.
   * *Nhiệm vụ*: Viết toàn bộ code C# nạp dữ liệu từ bảng `TonKho JOIN HangHoa`, gom nhóm theo mặt hàng hoặc chi tiết từng lô hạn dùng, hiển thị tổng tồn khả dụng, phân biệt trạng thái lô an toàn/cảnh báo/quá hạn.
2. **Hoàn thiện Phân hệ Cảnh báo Hạn dùng (`CanhBao.aspx`)**:
   * *Hiện trạng*: Chỉ là giao diện HTML tĩnh, không phát hiện được sản phẩm cận hạn trong thực tế (mặt hàng `HH03` hiện còn đúng 30 ngày hạn dùng nhưng không xuất hiện cảnh báo).
   * *Nhiệm vụ*: Viết query tự động phân loại: Lô quá hạn (`DATEDIFF <= 0`), Lô cận hạn khẩn cấp (`DATEDIFF` từ 1 đến 30 ngày), Lô theo dõi (`DATEDIFF` 31 đến 60 ngày); cập nhật số liệu động lên 3 thẻ KPI.
3. **Hoàn thiện Bảng điều khiển Tổng quan (`Dashboard.aspx`)**:
   * *Hiện trạng*: 100% số liệu và biểu đồ là số tĩnh cố định.
   * *Nhiệm vụ*: Viết logic tổng hợp tự động từ CSDL: Tổng số mặt hàng SKU đang có, số phiếu nhập/xuất trong tháng hiện tại, số lượng cảnh báo cận hạn, tổng giá trị kho hàng ước tính, bảng top 5 giao dịch nhập xuất gần nhất.
4. **Bảo vệ toàn vẹn dữ liệu xóa Hàng hóa (`HangHoa.aspx.cs`)**:
   * *Hiện trạng*: Bảng `TonKho` có khóa ngoại `FK_TonKho_HangHoa` đặt thuộc tính `ON DELETE CASCADE`. Khi người dùng xóa một mặt hàng trong `HangHoa`, SQL Server tự động xóa sạch tồn kho của mặt hàng đó mà không hề cảnh báo!
   * *Nhiệm vụ*: Bổ sung kiểm tra trước khi xóa: Nếu mặt hàng đang có số lượng tồn kho > 0 hoặc đã có phát sinh chứng từ nhập/xuất thì chặn không cho xóa và thông báo lý do rõ ràng.

### 2.2. Phân nhóm Ưu tiên P1 (Quan trọng – Bảo mật & Ổn định)
1. **Phân quyền Backend cho các danh mục cơ bản**:
   * *Hiện trạng*: Các trang `HangHoa.aspx`, `LoaiHangHoa.aspx`, `NhaCungCap.aspx` chỉ phân quyền ẩn menu ở Sidebar, chưa kiểm tra quyền ở Backend. Nhân viên truy cập trực tiếp URL vẫn bấm được nút Sửa hoặc Xóa!
   * *Nhiệm vụ*: Kiểm tra `AuthHelper.IsAdmin()` ở các sự kiện `RowCommand` (Edit/Delete). Nếu là Nhân viên, chỉ cho phép Xem và Tìm kiếm, ẩn nút Thao tác nguy hiểm.
2. **Chuẩn hóa cấu hình kết nối CSDL trong `Web.config`**:
   * *Hiện trạng*: `Web.config` chưa có khối `<connectionStrings>`, code đang dựa vào chuỗi kết nối dự phòng mặc định trong `DatabaseHelper.cs`.
   * *Nhiệm vụ*: Khai báo thẻ `<connectionStrings>` chính thức trong `Web.config` trỏ đến `Data Source=.\SQLEXPRESS;Initial Catalog=N6_QLKHOVATTU;Integrated Security=True;Encrypt=False`.
3. **Bổ sung Phân trang cho các bảng dữ liệu danh mục**:
   * *Hiện trạng*: `HangHoa`, `LoaiHangHoa`, `NhaCungCap` đang nạp toàn bộ danh sách lên giao diện.
   * *Nhiệm vụ*: Bật `AllowPaging="true"`, thiết lập `PageSize=10` hoặc `15`, xử lý sự kiện `PageIndexChanging`.

### 2.3. Phân nhóm Ưu tiên P2 (Cải tiến Giao diện & Hiệu năng)
1. **Tối ưu hóa cấu trúc nạp Stylesheet CSS**:
   * *Hiện trạng*: `Site.Master` nhúng các file CSS riêng lẻ, nhưng bên trong `Content/site.css` lại `@import` lại chính các file đó, khiến trình duyệt tải trùng lặp 2 lần.
   * *Nhiệm vụ*: Xóa bỏ các dòng `@import` thừa trong `Content/site.css`, chuẩn hóa đường dẫn để tối ưu thời gian tải trang.
2. **Hoàn thiện Lưu trữ Cài đặt Hệ thống (`CaiDatHeThong.aspx`)**:
   * *Hiện trạng*: Chỉ có giao diện form demo, bấm Lưu chỉ hiện toast demo, chưa lưu được dữ liệu.
   * *Nhiệm vụ*: Cho phép quản trị viên cấu hình thông tin hiển thị của đơn vị kho vận và thiết lập ngưỡng cảnh báo tồn kho tối thiểu / số ngày cảnh báo hạn dùng.

---

## 3. CÁC TÍNH NĂNG MỞ RỘNG ĐỀ XUẤT (P3 - EXTENDED FEATURES)

1. **Xuất báo cáo Tồn kho & Cảnh báo hạn ra Excel**:
   * Cho phép thủ kho tải toàn bộ bảng kiểm kê tồn kho theo lô ra file Excel phục vụ kiểm kê thực tế tại kho hàng.
2. **Hủy phiếu nhập / Phiếu xuất có kiểm soát (Void Slip)**:
   * Cho phép Quản trị viên hủy một phiếu đã lập nhầm kèm theo quy trình hoàn trả số lượng tồn kho tự động trong Transaction.
3. **Cảnh báo hàng chạm ngưỡng tồn kho tối thiểu (Low Stock Alert)**:
   * Cảnh báo khi một mặt hàng có tổng tồn khả dụng nhỏ hơn ngưỡng an toàn (ví dụ: < 10 sản phẩm).

---

## 4. NHỮNG TÍNH NĂNG KHÔNG CẦN THIẾT / CHƯA NÊN TRIỂN KHAI

Để tránh làm phức tạp hóa hệ thống, phát sinh lỗi không đáng có và vi phạm quy tắc không tự ý đổi kiến trúc CSDL:
1. ❌ **Không tự ý viết lại toàn bộ hệ thống bằng Framework khác** (như Laravel, Node.js, Spring Boot hay ASP.NET Core). Tiếp tục duy trì và tối ưu trên nền tảng ASP.NET Web Forms hiện tại.
2. ❌ **Không chuyển đổi hệ quản trị CSDL sang MySQL, PostgreSQL hay SQLite**. Duy trì Microsoft SQL Server Express.
3. ❌ **Chưa nên triển khai quản lý vị trí sơ đồ kho (Vị trí dãy/kệ/tầng 3D)**: CSDL hiện tại chưa có bảng vị trí kho (`ViTriKho`), việc thêm bảng này trong giai đoạn hiện tại sẽ làm xáo trộn lớn toàn bộ quy trình nhập xuất.
4. ❌ **Chưa nên tích hợp thanh toán trực tuyến hoặc cổng API bên thứ ba**: N6 WMS là phần mềm quản lý kho nội bộ, quy trình thanh toán là ghi nhận trạng thái công nợ đối tác (`Đã thanh toán` / `Chưa thanh toán`), không cần tích hợp cổng thanh toán trực tuyến.

---

## 5. KẾ HOẠCH TRIỂN KHAI THEO TỪNG GIAI ĐOẠN (SPRINT PLAN)

### 📌 Giai đoạn 1: Khảo sát, Kiểm toán & Lập tài liệu kế hoạch (HIỆN TẠI - ĐÃ HOÀN THÀNH)
* Khảo sát 100% mã nguồn, cấu trúc CSDL và các quy tắc nghiệp vụ.
* Lập 3 báo cáo: `PROJECT_AUDIT.md`, `FEATURE_ROADMAP.md`, `CHANGELOG.md`.
* Báo cáo kết quả và trình Người quản lý phê duyệt.

---

### 🚀 Giai đoạn 2 (Dự kiến sau khi được phê duyệt): Hoàn thiện các trang nghiệp vụ khuyết (P0)
* **Mục tiêu**: Xóa bỏ hoàn toàn tình trạng trang giao diện tĩnh/trống rỗng; đưa toàn bộ các chức năng cốt lõi vào hoạt động thực tế với CSDL.
* **Các module triển khai**:
  1. Module 1: `TonKho.aspx.cs` – Hoàn thiện trang Quản lý tồn kho theo lô.
  2. Module 2: `CanhBao.aspx.cs` – Hoàn thiện trang Cảnh báo hạn dùng và tính toán FEFO.
  3. Module 3: `Dashboard.aspx.cs` – Hoàn thiện các chỉ số KPI động và biểu đồ luồng hàng.
* **Thời gian ước tính**: 1 - 2 ngày làm việc.
* **Rủi ro**: Không ảnh hưởng đến dữ liệu đã có.

---

### 🛡️ Giai đoạn 3 (Dự kiến): Tăng cường Bảo mật, Phân quyền & Khắc phục rủi ro CSDL (P1)
* **Mục tiêu**: Khóa chặt các lỗ hổng quyền hạn người dùng, bảo vệ dữ liệu khi xóa danh mục và chuẩn hóa cấu hình.
* **Các module triển khai**:
  1. Thêm bộ chặn kiểm tra vai trò `Admin` trên các nút Sửa/Xóa của `HangHoa`, `LoaiHangHoa`, `NhaCungCap`.
  2. Thêm kiểm tra chặn xóa mặt hàng có phát sinh tồn kho/giao dịch trong `HangHoa.aspx.cs`.
  3. Bổ sung cấu hình kết nối chuẩn vào `Web.config`.
  4. Bổ sung phân trang chuẩn trên các bảng GridView.
* **Thời gian ước tính**: 1 ngày làm việc.

---

### 🎨 Giai đoạn 4 (Dự kiến): Tinh chỉnh Giao diện, Hiệu năng & Hoàn thiện trang Cài đặt (P2)
* **Mục tiêu**: Tối ưu hóa tải trang, dọn dẹp CSS trùng lặp, hoàn thiện trang cấu hình đơn vị kho.
* **Các module triển khai**:
  1. Dọn dẹp `@import` trong `Content/site.css`.
  2. Hoàn thiện lưu trữ thông tin đơn vị kho trong `CaiDatHeThong.aspx`.
  3. Kiểm thử toàn diện quy trình liên thông: Thêm hàng -> Lập phiếu nhập -> Kiểm tra tồn kho -> Cảnh báo hạn -> Lập phiếu xuất (FEFO) -> Xem lịch sử giao dịch -> Xem Dashboard.
* **Thời gian ước tính**: 1 ngày làm việc.
