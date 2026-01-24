# 🛡️ ExamSafe - Hệ Thống Thi Trực Tuyến & Giám Sát Real-time

ExamSafe là nền tảng thi trắc nghiệm trực tuyến tập trung vào tính năng bảo mật và giám sát thí sinh theo thời gian thực, được phát triển bằng ASP.NET Core và Vanilla JavaScript.

## 🚀 Tính Năng Nổi Bật

- **Real-time Monitor:** Giáo viên theo dõi trực tiếp trạng thái làm bài, điểm số và các hành vi vi phạm của sinh viên thông qua SignalR.
- **Anti-Cheating:**
  - Bắt buộc chế độ toàn màn hình (Fullscreen).
  - Phát hiện hành vi rời tab (Tab switching).
  - Chặn menu chuột phải.
- **Secure Tunneling:** Tích hợp Ngrok để triển khai dễ dàng từ Localhost ra Internet.
- **Reporting:** Xuất kết quả thi chi tiết ra file Excel.

## 🛠️ Công Nghệ Sử Dụng

- **Frontend:** HTML5, CSS3, Bootstrap 5, JavaScript.
- **Backend:** ASP.NET Core Web API 6.0/8.0.
- **Database:** MySQL.
- **Real-time:** Microsoft SignalR.
- **DevOps:** Ngrok (Tunneling).

## ⚙️ Hướng Dẫn Cài Đặt (Installation)

### 1. Backend (Server)
1. Clone repository: `git clone https://github.com/username/ExamSafe.git`
2. Cấu hình chuỗi kết nối MySQL trong `appsettings.json`.
3. Chạy lệnh migration:
   ```bash
   dotnet ef database update
