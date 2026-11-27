# 🔄 Campus Barter & Item Exchange
**Hệ thống Quản lý Đổi đồ & Tái sử dụng Đồ cũ Cộng đồng**

Nền tảng web kết nối sinh viên và cộng đồng trong khuôn viên trường học để trao đổi, cho tặng và tái sử dụng các vật dụng cũ (giáo trình, đồ dùng học tập, đồ gia dụng, thiết bị điện tử...), giúp tiết kiệm chi phí sinh hoạt và giảm thiểu rác thải.

---

## ✨ Tính năng nổi bật

### 👤 Dành cho Người dùng (Sinh viên / Thành viên)
- **Tài khoản & Hồ sơ cá nhân:** Đăng ký, đăng nhập, quản lý thông tin cá nhân và theo dõi lịch sử hoạt động.
- **Đăng tin & Quản lý món đồ:** Đăng bài trao đổi/cho tặng kèm hình ảnh, mô tả chi tiết, phân loại danh mục và quản lý danh sách đồ cá nhân.
- **Tìm kiếm & Khám phá:** Lọc và tìm kiếm vật phẩm theo danh mục, từ khóa và trạng thái sẵn có.
- **Đề nghị trao đổi:** Gửi yêu cầu đổi đồ trực tiếp, theo dõi trạng thái xử lý và lưu trữ lịch sử giao dịch.
- **Nhắn tin trực tiếp (Phòng chat):** Trao đổi thông tin, thương lượng và hẹn địa điểm giao nhận đồ ngay trên hệ thống.
- **Đánh giá & Báo cáo vi phạm:** Chấm điểm độ uy tín sau giao dịch và gửi báo cáo đối với các bài đăng/tài khoản vi phạm quy định.

### 🛡️ Dành cho Quản trị viên (Admin)
- **Dashboard tổng quan:** Thống kê số lượng người dùng, bài đăng, giao dịch và tình trạng hệ thống.
- **Quản lý danh mục & Món đồ:** Thêm/sửa/xóa danh mục sản phẩm, kiểm duyệt và quản lý các món đồ được đăng tải.
- **Quản lý giao dịch:** Theo dõi và giám sát toàn bộ quá trình đề nghị trao đổi giữa các thành viên.
- **Quản lý người dùng & Phân quyền:** Quản lý tài khoản thành viên, phân quyền vai trò (`User` / `Admin`).
- **Xử lý báo cáo vi phạm:** Tiếp nhận, xem xét và xử lý các khiếu nại từ cộng đồng.

---

## 🛠️ Công nghệ sử dụng

- **Backend:** C# / ASP.NET Core MVC (.NET 9.0)
- **ORM & Database:** Entity Framework Core, Microsoft SQL Server
- **Frontend:** Razor Views, HTML5, CSS3, JavaScript, Bootstrap 5, jQuery
- **Authentication & Authorization:** Session / Custom Role-based Filter (`PhanQuyenAttribute`)

---

## 📂 Cấu trúc thư mục chính

```text
CampusBarter/
├── Controllers/        # Xử lý luồng nghiệp vụ (MonDo, DeNghi, TinNhan, TaiKhoan, Admin...)
├── Data/               # DbContext (CampusBarterContext) kết nối cơ sở dữ liệu
├── Filters/            # Bộ lọc phân quyền truy cập (PhanQuyenAttribute)
├── Models/             # Các thực thể dữ liệu (NguoiDung, MonDo, DeNghiTraoDoi, TinNhan...)
├── Views/              # Giao diện người dùng và trang quản trị (Razor Views)
├── wwwroot/            # Tài nguyên tĩnh (CSS, JS, thư viện Bootstrap/jQuery, hình ảnh upload)
├── appsettings.json    # Cấu hình hệ thống và chuỗi kết nối Database
└── Program.cs          # Điểm khởi chạy và cấu hình dịch vụ ứng dụng
