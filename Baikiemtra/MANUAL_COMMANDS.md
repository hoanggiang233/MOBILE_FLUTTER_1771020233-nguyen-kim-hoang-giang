# Hướng Dẫn Chạy Lệnh Thủ Công (Khi xóa file .bat)

Nếu bạn xóa các file `.bat`, bạn có thể chạy các lệnh sau trong Terminal (CMD/PowerShell) để thay thế.

## 1. Chạy Ứng Dụng (Thay cho `run_app.bat`)
Để chạy Backend Server:
```cmd
cd d:\Baikiemtra\PcmBackend\PcmBackend.API
dotnet run
```
Sau đó mở trình duyệt: http://localhost:5000

## 2. Chế Độ Phát Triển (Thay cho `run_dev.bat`)
Bạn cần mở 2 cửa sổ Terminal riêng biệt:

**Terminal 1 (Backend):**
```cmd
cd d:\Baikiemtra\PcmBackend\PcmBackend.API
dotnet run
```

**Terminal 2 (Flutter App):**
```cmd
cd d:\Baikiemtra\PcmMobile
flutter run -d chrome
```

## 3. Cập Nhật & Triển Khai (Thay cho `deploy_flutter.bat`)
Khi bạn muốn build bản Web và copy vào Backend:
```cmd
cd d:\Baikiemtra\PcmMobile
flutter build web --release
xcopy /s /y /q "build\web\*.*" "..\PcmBackend\PcmBackend.API\wwwroot\"
```

## 4. Reset Database (Thay cho `reset_database.bat`)
Cẩn thận: Lệnh này xóa sạch dữ liệu cũ.
```cmd
cd d:\Baikiemtra\PcmBackend\PcmBackend.API
dotnet ef database drop --force
dotnet ef migrations remove --force
dotnet ef migrations add InitialCreate
dotnet ef database update
```

## 5. Các Lệnh Khác
- **Thêm tiền:** Dùng Swagger (http://localhost:5000/swagger) hoặc gọi API `/api/wallet/deposit`.
- **Sửa lỗi MySQL/SQLServer:** Chỉ là đổi `Connection String` trong `appsettings.json` và chạy lại lệnh migration như mục 4.
