# PCM Mobile - Pickleball Club Management

Flutter mobile application for managing pickleball club operations.

## 🚀 QUICK START

### ⚠️ IMPORTANT: Project Setup Required

**If you're seeing errors**, the project is missing Android/iOS folders. Run this:

```bash
# Option 1: Automated (Recommended)
cd d:\Baikiemtra
rebuild_flutter.bat

# Option 2: Manual
cd d:\Baikiemtra
flutter create --platforms android,ios PcmMobile
cd PcmMobile
flutter pub get
flutter run
```

See [REBUILD_GUIDE.md](REBUILD_GUIDE.md) for detailed instructions.

---

## 📋 Prerequisites

1. **Flutter SDK** (3.x or higher)
   ```bash
   flutter --version
   ```

2. **Backend API Running**
   ```bash
   cd d:\Baikiemtra\PcmBackend\PcmBackend.API
   dotnet run
   ```
   API should be available at: `http://localhost:5000`

3. **Android Studio** with Android Emulator
   - OR physical Android device with USB debugging enabled

---

## 🛠️ Setup & Run

### 1. Install Dependencies

```bash
cd d:\Baikiemtra\PcmMobile
flutter pub get
```

### 2. Configure API URL

Edit `lib/core/api/api_client.dart`:

```dart
// For Android Emulator (default)
static const String baseUrl = 'http://10.0.2.2:5000/api';

// For iOS Simulator
static const String baseUrl = 'http://localhost:5000/api';

// For Physical Device (replace with your PC's IP)
static const String baseUrl = 'http://192.168.1.XXX:5000/api';
```

### 3. Run the App

```bash
# Check available devices
flutter devices

# Run on default device
flutter run

# Run on specific device
flutter run -d <device-id>
```

---

## 🔑 Test Credentials

**Member Account:**
- Email: `member1@pcm.com`
- Password: `Member@123`
- Wallet: ~2-10M VND

**Admin Account:**
- Email: `admin@pcm.com`
- Password: `Admin@123`
- Full access to all features

---

## 📱 Features Implemented

### ✅ Authentication
- Login with JWT tokens
- Secure token storage
- Auto-logout on 401

### ✅ Home Dashboard
- Wallet balance display
- Membership tier badge
- Quick action buttons
- Upcoming matches

### ✅ Booking System
- Interactive calendar view
- Court selection
- Time slot picker
- Real-time availability check
- Auto-payment from wallet

### ✅ Wallet Management
- View balance
- Create deposit requests
- Transaction history
- Tier system (Standard/Silver/Gold/Diamond)

### ✅ Tournament System
- Browse tournaments
- Join tournaments
- View match schedules
- Entry fee payment

### ✅ User Profile
- View user information
- DUPR rating display
- Match history
- Logout

---

## 📁 Project Structure

```
lib/
├── core/
│   └── api/
│       └── api_client.dart         # API service with Dio
├── screens/
│   ├── auth/
│   │   └── login_screen.dart       # Login page
│   ├── home/
│   │   └── home_screen.dart        # Dashboard
│   ├── booking/
│   │   └── booking_screen.dart     # Court booking
│   ├── wallet/
│   │   └── wallet_screen.dart      # Wallet management
│   ├── tournament/
│   │   └── tournament_screen.dart  # Tournaments
│   └── profile/
│       └── profile_screen.dart     # User profile
└── main.dart                       # App entry point
```

---

## 🔧 Troubleshooting

### Problem: "No devices available"

**Solution:**
```bash
# Start Android emulator from Android Studio
# OR connect physical device via USB
flutter devices
```

### Problem: "Connection refused" or API errors

**Solution:**
1. Make sure backend is running (`dotnet run` in PcmBackend.API)
2. Check API URL in `api_client.dart`
3. For emulator, use `10.0.2.2` instead of `localhost`

### Problem: "Gradle build failed"

**Solution:**
```bash
cd android
gradlew clean
cd ..
flutter clean
flutter pub get
flutter run
```

### Problem: Package version conflicts

**Solution:**
```bash
flutter pub upgrade
flutter pub get
```

---

## 🎨 Tech Stack

- **Framework**: Flutter 3.x
- **State Management**: Riverpod
- **Navigation**: GoRouter
- **HTTP Client**: Dio
- **Secure Storage**: flutter_secure_storage
- **UI Components**:
  - table_calendar (booking calendar)
  - fl_chart (statistics charts)
  - cached_network_image (image caching)

---

## 📖 API Integration

All API calls are handled through `ApiClient` in `lib/core/api/api_client.dart`.

**Example endpoints:**
- `POST /api/auth/login` - User login
- `GET /api/wallet/balance` - Get wallet balance
- `POST /api/bookings` - Create booking
- `GET /api/tournaments` - Get tournament list

JWT tokens are automatically injected via Dio interceptors.

---

## 🧪 Testing

### Manual Testing Flow

1. **Login** → Use test credentials
2. **View Dashboard** → Check wallet balance
3. **Booking** → Select court and time
4. **Wallet** → View transactions
5. **Tournament** → Join a tournament
6. **Profile** → View user info and logout

---

## 📝 Notes

- All monetary values are in Vietnamese Dong (₫)
- Dates are formatted in `dd/MM/yyyy` (Vietnamese format)
- Backend must be running on `localhost:5000` or adjust `baseUrl`
- Database uses prefix `378_` for all tables (from MSSV 1771020298)

---

## 🎓 Development Info

**Student**: Nguyễn Huy Hoàng 
**MSSV**: 1771020298 
**Project**: Mobile Flutter - Pickleball Club Management  
**Backend**: ASP.NET Core Web API  
**Database**: SQL Server (Entity Framework Core)

---

## 📧 Support

For issues or questions, refer to:
- [REBUILD_GUIDE.md](REBUILD_GUIDE.md) - Project rebuild instructions
- [QUICK_START.md](QUICK_START.md) - Quick start guide
- [../HUONG_DAN_CHAY.md](../HUONG_DAN_CHAY.md) - Vietnamese setup guide

---

**Happy Coding! 🎉**
