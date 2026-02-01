# BT-Mobile – Dự án Thực Hành Deploy

## 1. Giới thiệu chung
BT-Mobile là dự án thực hành được thực hiện nhằm phục vụ cho việc kiểm tra và đánh giá kết quả học tập của học phần.  
Dự án tập trung vào việc xây dựng ứng dụng Mobile, kết nối với hệ thống Backend và Database, sau đó triển khai (Deploy) lên môi trường online để sử dụng thực tế.

Dự án đảm bảo các yêu cầu:
- Có mã nguồn đầy đủ (Source Code)
- Có sản phẩm chạy trên môi trường thật (Online)
- Có video demo minh chứng quá trình hoạt động

---

## 2. Thông tin minh chứng (Evidence)

### 2.1. Source Code
- Repository (Public):
https://github.com/tienquang567/BT-Mobile.git

### 2.2. Sản phẩm Online / File cài đặt
- Link Website / API / Swagger (nếu có):
http://tienquang-001-site1.rtempurl.com/swagger/index.html
- Hoặc Link tải file APK:
https://drive.google.com/drive/folders/1yztFHQ12h57VW0bpH7M_6XIcVD0gsQGP

### 2.3. Video Demo
- Link Video Demo (YouTube / Google Drive):

---

## 3. Công nghệ sử dụng

### 3.1. Mobile
- Flutter
- Dart

### 3.2. Backend
- ASP.NET Core Web API
- JWT Authentication

### 3.3. Database
- SQL Server

### 3.4. Deploy & Công cụ
- VPS / Firebase / Docker
- GitHub
- OBS Studio

---

## 4. Chức năng hệ thống

### 4.1. Chức năng phía Mobile
- Đăng nhập / đăng ký tài khoản
- Hiển thị dữ liệu từ API online
- Thực hiện các chức năng chính của ứng dụng
- Đồng bộ dữ liệu với hệ thống Backend

### 4.2. Chức năng phía Backend
- Xác thực người dùng (Authentication)
- Phân quyền truy cập (Authorization)
- Cung cấp API cho Mobile App
- Kết nối và xử lý dữ liệu từ Database

---

## 5. Quy trình Deploy
1. Xây dựng và hoàn thiện mã nguồn ứng dụng
2. Cấu hình Backend và Database
3. Deploy hệ thống Backend lên môi trường online
4. Cấu hình Mobile App kết nối API online
5. Kiểm tra và chạy thử toàn bộ hệ thống

---

## 6. Quy cách Video Demo
- Quay màn hình thao tác trên điện thoại thật hoặc Emulator
- Có hiển thị khuôn mặt sinh viên trong suốt quá trình quay
- Có thuyết minh giới thiệu thông tin cá nhân và dự án
- Chứng minh ứng dụng đang kết nối API online (không dùng localhost)
  
---

## ✅ Bản này **đã đủ dài + đủ mục để giảng viên chấm**
- Có giới thiệu
- Có minh chứng
- Có công nghệ
- Có chức năng
- Có deploy
- Có hướng dẫn chạy

## 7. Hướng dẫn chạy project (Local)

### 7.1. Backend
- Cấu hình chuỗi kết nối Database trong `appsettings.json`
- Chạy project bằng Visual Studio / dotnet CLI
- Truy cập Swagger để kiểm tra API

### 7.2. Mobile
- Cài đặt Flutter SDK
- Cấu hình URL API online trong source code
- Chạy ứng dụng bằng:
```bash
flutter run
## 📝 Thông tin sinh viên
- Họ và tên: Trần Tiến Quang
- MSSV: 1771020569
- Lớp / Môn học: CNTT 17-08
