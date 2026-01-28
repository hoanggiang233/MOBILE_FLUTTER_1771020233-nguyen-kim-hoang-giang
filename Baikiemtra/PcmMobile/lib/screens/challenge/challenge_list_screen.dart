import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:go_router/go_router.dart';
import 'package:intl/intl.dart';
import '../../core/api/api_client.dart';
import '../../providers/user_provider.dart';

class ChallengeListScreen extends ConsumerStatefulWidget {
  const ChallengeListScreen({super.key});

  @override
  ConsumerState<ChallengeListScreen> createState() => _ChallengeListScreenState();
}

class _ChallengeListScreenState extends ConsumerState<ChallengeListScreen> with SingleTickerProviderStateMixin {
  late TabController _tabController;
  final ApiClient _apiClient = ApiClient();
  List<dynamic> _challenges = [];
  bool _isLoading = true;

  @override
  void initState() {
    super.initState();
    _tabController = TabController(length: 2, vsync: this);
    _loadChallenges();
  }

  Future<void> _loadChallenges() async {
    setState(() => _isLoading = true);
    try {
      final challenges = await _apiClient.getMyChallenges();
      if (mounted) {
        setState(() {
          _challenges = challenges;
          _isLoading = false;
        });
      }
    } catch (e) {
      if (mounted) {
        setState(() => _isLoading = false);
        // Silently fail or show snackbar
      }
    }
  }

  Future<void> _respondToChallenge(int id, bool accept) async {
    try {
      if (accept) {
        await _apiClient.acceptChallenge(id);
      } else {
        await _apiClient.rejectChallenge(id);
      }
      
      if (mounted) {
        ScaffoldMessenger.of(context).showSnackBar(
          SnackBar(content: Text(accept ? 'Đã chấp nhận thách đấu' : 'Đã từ chối thách đấu')),
        );
        _loadChallenges();
      }
    } catch (e) {
      if (mounted) {
        ScaffoldMessenger.of(context).showSnackBar(
          SnackBar(content: Text('Lỗi: $e'), backgroundColor: Colors.red),
        );
      }
    }
  }

  @override
  Widget build(BuildContext context) {
    final receivedChallenges = _challenges.where((c) => c['isMyChallenge'] == false).toList();
    final sentChallenges = _challenges.where((c) => c['isMyChallenge'] == true).toList();

    return Scaffold(
      appBar: AppBar(
        title: const Text('Thách Đấu'),
        bottom: TabBar(
          controller: _tabController,
          tabs: const [
            Tab(text: 'Lời mời đến'),
            Tab(text: 'Đã gửi'),
          ],
        ),
      ),
      body: _isLoading
          ? const Center(child: CircularProgressIndicator())
          : TabBarView(
              controller: _tabController,
              children: [
                _buildChallengeList(receivedChallenges, isReceived: true),
                _buildChallengeList(sentChallenges, isReceived: false),
              ],
            ),
      floatingActionButton: FloatingActionButton.extended(
        onPressed: () => context.push('/challenges/create').then((_) => _loadChallenges()),
        label: const Text('Tạo Thách Đấu'),
        icon: const Icon(Icons.add),
        backgroundColor: const Color(0xFF2E3192),
        foregroundColor: Colors.white,
      ),
    );
  }

  Widget _buildChallengeList(List<dynamic> challenges, {required bool isReceived}) {
    if (challenges.isEmpty) {
      return Center(
        child: Column(
          mainAxisAlignment: MainAxisAlignment.center,
          children: [
            Icon(Icons.sports_tennis, size: 64, color: Colors.grey[300]),
            const SizedBox(height: 16),
            Text(
              isReceived ? 'Chưa có lời mời nào' : 'Bạn chưa gửi lời mời nào',
              style: TextStyle(color: Colors.grey[500]),
            ),
          ],
        ),
      );
    }

    return ListView.builder(
      padding: const EdgeInsets.all(16),
      itemCount: challenges.length,
      itemBuilder: (context, index) {
        final challenge = challenges[index];
        final opponentName = isReceived ? challenge['challengerName'] : challenge['opponentName'];
        final matchDate = DateTime.parse(challenge['matchDate']);
        final status = challenge['status'];
        final wagerAmount = challenge['wagerAmount'];
        final description = challenge['description'];

        Color statusColor;
        switch (status) {
          case 'Pending':
            statusColor = Colors.orange;
            break;
          case 'Accepted':
            statusColor = Colors.green;
            break;
          case 'Rejected':
            statusColor = Colors.red;
            break;
          default:
            statusColor = Colors.grey;
        }

        return Card(
          elevation: 2,
          margin: const EdgeInsets.only(bottom: 12),
          shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(12)),
          child: Padding(
            padding: const EdgeInsets.all(16),
            child: Column(
              crossAxisAlignment: CrossAxisAlignment.start,
              children: [
                Row(
                  children: [
                    CircleAvatar(
                      backgroundColor: const Color(0xFF2E3192).withOpacity(0.1),
                      child: Text(opponentName[0].toUpperCase()),
                    ),
                    const SizedBox(width: 12),
                    Expanded(
                      child: Column(
                        crossAxisAlignment: CrossAxisAlignment.start,
                        children: [
                          Text(
                            isReceived ? 'Lời mời từ $opponentName' : 'Thách đấu $opponentName',
                            style: const TextStyle(fontWeight: FontWeight.bold, fontSize: 16),
                          ),
                          Text(
                            DateFormat('dd/MM/yyyy HH:mm').format(matchDate),
                            style: TextStyle(color: Colors.grey[600], fontSize: 13),
                          ),
                        ],
                      ),
                    ),
                    Container(
                      padding: const EdgeInsets.symmetric(horizontal: 8, vertical: 4),
                      decoration: BoxDecoration(
                        color: statusColor.withOpacity(0.1),
                        borderRadius: BorderRadius.circular(12),
                      ),
                      child: Text(
                        status,
                        style: TextStyle(
                          color: statusColor,
                          fontWeight: FontWeight.bold,
                          fontSize: 12,
                        ),
                      ),
                    ),
                  ],
                ),
                if (wagerAmount > 0) ...[
                  const SizedBox(height: 12),
                  Row(
                    children: [
                      const Icon(Icons.attach_money, color: Colors.orange, size: 20),
                      Text(
                        'Cược: ${NumberFormat.currency(locale: 'vi_VN', symbol: '₫').format(wagerAmount)}',
                        style: const TextStyle(fontWeight: FontWeight.bold, color: Colors.orange),
                      ),
                    ],
                  ),
                ],
                if (description != null && description.isNotEmpty) ...[
                  const SizedBox(height: 8),
                  Text(
                    'Note: $description',
                    style: const TextStyle(fontStyle: FontStyle.italic, color: Colors.grey),
                  ),
                ],
                if (isReceived && status == 'Pending') ...[
                  const Divider(height: 24),
                  Row(
                    mainAxisAlignment: MainAxisAlignment.end,
                    children: [
                      OutlinedButton(
                        onPressed: () => _respondToChallenge(challenge['id'], false),
                        style: OutlinedButton.styleFrom(
                          foregroundColor: Colors.red,
                          side: const BorderSide(color: Colors.red),
                        ),
                        child: const Text('Từ chối'),
                      ),
                      const SizedBox(width: 12),
                      ElevatedButton(
                        onPressed: () => _respondToChallenge(challenge['id'], true),
                        style: ElevatedButton.styleFrom(
                          backgroundColor: Colors.green,
                          foregroundColor: Colors.white,
                        ),
                        child: const Text('Chấp nhận'),
                      ),
                    ],
                  ),
                ],
              ],
            ),
          ),
        );
      },
    );
  }
}
