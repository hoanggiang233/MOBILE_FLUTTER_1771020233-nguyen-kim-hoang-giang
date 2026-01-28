import 'package:flutter_riverpod/flutter_riverpod.dart';
import '../core/api/api_client.dart';

final userProvider = StateNotifierProvider<UserNotifier, UserState>((ref) {
  return UserNotifier();
});

class UserState {
  final double balance;
  final String tier;
  final String fullName;
  final String avatarUrl;
  final List<String> roles;

  UserState({
    this.balance = 0,
    this.tier = 'Standard',
    this.fullName = '',
    this.avatarUrl = '',
    this.roles = const [],
  });

  UserState copyWith({
    double? balance,
    String? tier,
    String? fullName,
    String? avatarUrl,
    List<String>? roles,
  }) {
    return UserState(
      balance: balance ?? this.balance,
      tier: tier ?? this.tier,
      fullName: fullName ?? this.fullName,
      avatarUrl: avatarUrl ?? this.avatarUrl,
      roles: roles ?? this.roles,
    );
  }
}

class UserNotifier extends StateNotifier<UserState> {
  UserNotifier() : super(UserState());
  final ApiClient _apiClient = ApiClient();

  Future<void> loadUserData() async {
    try {
      final data = await _apiClient.getCurrentUser();
      state = state.copyWith(
        balance: (data['walletBalance'] ?? 0).toDouble(),
        tier: data['tier'] ?? 'Standard',
        fullName: data['fullName'] ?? '',
        avatarUrl: data['avatarUrl'] ?? '',
        roles: (data['roles'] as List<dynamic>?)?.map((e) => e.toString()).toList() ?? [],
      );
    } catch (e) {
      print('Error loading user data: $e');
    }
  }

  Future<void> refreshBalance() async {
    try {
      final data = await _apiClient.getBalance();
      state = state.copyWith(
        balance: (data['balance'] ?? 0).toDouble(),
        tier: data['tier'] ?? 'Standard',
      );
    } catch (e) {
      print('Error refreshing balance: $e');
    }
  }
}
