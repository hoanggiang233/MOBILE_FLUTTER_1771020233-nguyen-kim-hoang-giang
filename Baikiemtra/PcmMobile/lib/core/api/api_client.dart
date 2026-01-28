import 'package:dio/dio.dart';
import 'package:flutter_secure_storage/flutter_secure_storage.dart';

class ApiClient {
  // Use localhost for Windows/Web/iOS Simulator
  // For Android emulator, change to 'http://10.0.2.2:5000/api'
  // For physical device, use your computer's IP address (e.g., 'http://192.168.1.100:5000/api')
  static const String baseUrl = 'http://localhost:5000/api';
  
  final Dio _dio;
  final FlutterSecureStorage _storage = const FlutterSecureStorage();

  ApiClient() : _dio = Dio(BaseOptions(
    baseUrl: baseUrl,
    connectTimeout: const Duration(seconds: 30),
    receiveTimeout: const Duration(seconds: 30),
    headers: {
      'Content-Type': 'application/json',
    },
  )) {
    _dio.interceptors.add(InterceptorsWrapper(
      onRequest: (options, handler) async {
        final token = await _storage.read(key: 'jwt_token');
        if (token != null) {
          options.headers['Authorization'] = 'Bearer $token';
        }
        return handler.next(options);
      },
      onError: (error, handler) async {
        if (error.response?.statusCode == 401) {
          // Token expired, logout
          await _storage.delete(key: 'jwt_token');
          await _storage.delete(key: 'user_data');
          // Navigate to login
        }
        return handler.next(error);
      },
    ));
  }

  // Auth
  Future<Map<String, dynamic>> login(String email, String password) async {
    final response = await _dio.post('/auth/login', data: {
      'email': email,
      'password': password,
    });
    return response.data;
  }

  Future<Map<String, dynamic>> register(String email, String password, String fullName) async {
    final response = await _dio.post('/auth/register', data: {
      'email': email,
      'password': password,
      'fullName': fullName,
    });
    return response.data;
  }

  Future<Map<String, dynamic>> getCurrentUser() async {
    final response = await _dio.get('/auth/me');
    return response.data;
  }

  // Wallet
  Future<Map<String, dynamic>> getBalance() async {
    final response = await _dio.get('/wallet/balance');
    return response.data;
  }

  Future<void> createDepositRequest(double amount, int paymentMethod, String? proofImageUrl) async {
    await _dio.post('/wallet/deposit', data: {
      'amount': amount,
      'method': paymentMethod, // 0: Online, 1: Cash
      'proofImageUrl': proofImageUrl,
    });
  }

  Future<List<dynamic>> getTransactions(int page) async {
    final response = await _dio.get('/wallet/transactions', queryParameters: {'page': page});
    return response.data;
  }

  // Bookings
  Future<List<dynamic>> getCalendar(DateTime from, DateTime to) async {
    final response = await _dio.get('/bookings/calendar', queryParameters: {
      'from': from.toIso8601String(),
      'to': to.toIso8601String(),
    });
    return response.data;
  }

  Future<void> createBooking(int courtId, DateTime startTime, DateTime endTime) async {
    await _dio.post('/bookings', data: {
      'courtId': courtId,
      'startTime': startTime.toIso8601String(),
      'endTime': endTime.toIso8601String(),
    });
  }

  Future<void> cancelBooking(int id) async {
    await _dio.delete('/bookings/$id');
  }

  Future<List<dynamic>> getMyBookings() async {
    final response = await _dio.get('/bookings/my');
    return response.data;
  }

  // Tournaments
  Future<List<dynamic>> getTournaments(String? status) async {
    final response = await _dio.get('/tournaments', queryParameters: {
      if (status != null) 'status': status,
    });
    return response.data;
  }

  Future<Map<String, dynamic>> getTournament(int id) async {
    final response = await _dio.get('/tournaments/$id');
    return response.data;
  }

  Future<void> joinTournament(int id, String? teamName) async {
    await _dio.post('/tournaments/$id/join', data: {
      'teamName': teamName,
    });
  }

  Future<void> createTournament(Map<String, dynamic> data) async {
    await _dio.post('/tournaments', data: data);
  }

  // Courts
  Future<List<dynamic>> getCourts() async {
    final response = await _dio.get('/courts');
    return response.data;
  }

  // Challenges
  Future<List<dynamic>> getMyChallenges() async {
    final response = await _dio.get('/challenges/my');
    return response.data;
  }

  Future<void> createChallenge(int opponentId, DateTime matchDate, double wagerAmount, String? description) async {
    await _dio.post('/challenges', data: {
      'opponentId': opponentId,
      'matchDate': matchDate.toIso8601String(),
      'wagerAmount': wagerAmount,
      'description': description,
    });
  }

  Future<void> acceptChallenge(int id) async {
    await _dio.put('/challenges/$id/accept');
  }

  Future<void> rejectChallenge(int id) async {
    await _dio.put('/challenges/$id/reject');
  }

  Future<List<dynamic>> searchOpponents(String query) async {
    final response = await _dio.get('/challenges/search-opponent', queryParameters: {'query': query});
    return response.data;
  }
}
