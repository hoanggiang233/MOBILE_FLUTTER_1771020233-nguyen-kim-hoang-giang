import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:intl/intl.dart';
import 'package:dio/dio.dart';
import '../../core/api/api_client.dart';

import 'create_tournament_screen.dart';
import '../../providers/user_provider.dart';

class TournamentScreen extends ConsumerStatefulWidget {
  const TournamentScreen({super.key});

  @override
  ConsumerState<TournamentScreen> createState() => _TournamentScreenState();
}

class _TournamentScreenState extends ConsumerState<TournamentScreen>
    with SingleTickerProviderStateMixin {
  final ApiClient _apiClient = ApiClient();
  late TabController _tabController;
  List<dynamic> _allTournaments = [];
  bool _isLoading = true;

  @override
  void initState() {
    super.initState();
    _tabController = TabController(length: 3, vsync: this);
    _loadTournaments();
  }

  // ... (rest of the file until build)

  @override
  Widget build(BuildContext context) {
    final userState = ref.watch(userProvider);
    final isAdmin = userState.roles.contains('Admin');

    return DefaultTabController(
      length: 3,
      child: Scaffold(
        backgroundColor: Colors.grey[50],
        appBar: AppBar(
          title: const Text('Giải Đấu', style: TextStyle(fontWeight: FontWeight.bold)),
          centerTitle: true,
          elevation: 0,
          backgroundColor: Colors.white,
          foregroundColor: Colors.black,
          bottom: TabBar(
            controller: _tabController,
            labelColor: const Color(0xFF43E97B),
            unselectedLabelColor: Colors.grey,
            indicatorColor: const Color(0xFF43E97B),
            indicatorWeight: 3,
            labelStyle: const TextStyle(fontWeight: FontWeight.bold),
            tabs: const [
              Tab(text: 'Đăng Ký'),
              Tab(text: 'Diễn Ra'),
              Tab(text: 'Kết Thúc'),
            ],
          ),
        ),
        body: _isLoading
            ? const Center(child: CircularProgressIndicator())
            : TabBarView(
                controller: _tabController,
                children: [
                  _buildTournamentList(_filterTournaments('Registering')),
                  _buildTournamentList(_filterTournaments('Ongoing')),
                  _buildTournamentList(_filterTournaments('Finished')),
                ],
              ),
        floatingActionButton: isAdmin
            ? FloatingActionButton(
                onPressed: () async {
                  final result = await Navigator.push(
                    context,
                    MaterialPageRoute(builder: (context) => const CreateTournamentScreen()),
                  );
                  if (result == true) {
                    _loadTournaments();
                  }
                },
                backgroundColor: const Color(0xFF43E97B),
                child: const Icon(Icons.add),
              )
            : null,
      ),
    );
  }
  @override
  void dispose() {
    _tabController.dispose();
    super.dispose();
  }

  Future<void> _loadTournaments() async {
    setState(() => _isLoading = true);
    try {
      final tournaments = await _apiClient.getTournaments(null);
      setState(() {
        _allTournaments = tournaments;
        _isLoading = false;
      });
    } catch (e) {
      setState(() => _isLoading = false);
      if (mounted) {
        ScaffoldMessenger.of(context).showSnackBar(
          SnackBar(content: Text('Lỗi tải dữ liệu: $e'), backgroundColor: Colors.red),
        );
      }
    }
  }

  List<dynamic> _filterTournaments(String status) {
    return _allTournaments
        .where((t) => t['status'] == status)
        .toList();
  }

  void _showJoinDialog(dynamic tournament) {
    final teamNameController = TextEditingController();

    showDialog(
      context: context,
      builder: (context) => AlertDialog(
        title: Text('Tham gia ${tournament['name']}'),
        content: Column(
          mainAxisSize: MainAxisSize.min,
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            Text('Entry Fee: ${NumberFormat.currency(locale: 'vi_VN', symbol: '₫').format(tournament['entryFee'])}'),
            Text('Prize Pool: ${NumberFormat.currency(locale: 'vi_VN', symbol: '₫').format(tournament['prizePool'])}'),
            const SizedBox(height: 16),
            TextField(
              controller: teamNameController,
              decoration: const InputDecoration(
                labelText: 'Tên đội (tùy chọn)',
                border: OutlineInputBorder(),
              ),
            ),
            const SizedBox(height: 8),
            const Text(
              'Phí tham gia sẽ được trừ từ ví của bạn',
              style: TextStyle(fontSize: 12, color: Colors.orange),
            ),
          ],
        ),
        actions: [
          TextButton(
            onPressed: () => Navigator.pop(context),
            child: const Text('Hủy'),
          ),
          ElevatedButton(
            onPressed: () async {
              Navigator.pop(context);

              try {
                await _apiClient.joinTournament(
                  tournament['id'],
                  teamNameController.text.isEmpty ? null : teamNameController.text,
                );

                if (mounted) {
                  ScaffoldMessenger.of(context).showSnackBar(
                    const SnackBar(
                      content: Text('Tham gia giải đấu thành công! Entry fee đã được trừ.'),
                      backgroundColor: Colors.green,
                    ),
                  );
                  _loadTournaments();
                }
                } catch (e) {
                  if (mounted) {
                    String errorMessage = 'Lỗi tham gia: $e';
                    if (e is DioException) {
                      if (e.response?.data is Map && (e.response?.data as Map).containsKey('message')) {
                        errorMessage = e.response?.data['message'];
                      }
                    }

                    ScaffoldMessenger.of(context).showSnackBar(
                      SnackBar(
                        content: Text(errorMessage),
                        backgroundColor: Colors.red,
                      ),
                    );
                  }
                }
            },
            child: const Text('THAM GIA'),
          ),
        ],
      ),
    );
  }

  void _showTournamentDetails(int tournamentId) async {
    try {
      final tournament = await _apiClient.getTournament(tournamentId);
      if (!mounted) return;

      showModalBottomSheet(
        context: context,
        isScrollControlled: true,
        builder: (context) => DraggableScrollableSheet(
          initialChildSize: 0.7,
          maxChildSize: 0.9,
          minChildSize: 0.5,
          expand: false,
          builder: (context, scrollController) => Container(
            padding: const EdgeInsets.all(16),
            child: ListView(
              controller: scrollController,
              children: [
                Text(
                  tournament['name'],
                  style: const TextStyle(
                    fontSize: 24,
                    fontWeight: FontWeight.bold,
                  ),
                ),
                const SizedBox(height: 16),
                _InfoRow(icon: Icons.calendar_today, label: 'Thời gian',
                    value: '${DateFormat('dd/MM/yyyy').format(DateTime.parse(tournament['startDate']))} - ${DateFormat('dd/MM/yyyy').format(DateTime.parse(tournament['endDate']))}'),
                _InfoRow(icon: Icons.emoji_events, label: 'Thể thức', value: tournament['format']),
                _InfoRow(icon: Icons.attach_money, label: 'Entry Fee',
                    value: NumberFormat.currency(locale: 'vi_VN', symbol: '₫').format(tournament['entryFee'])),
                _InfoRow(icon: Icons.stars, label: 'Prize Pool',
                    value: NumberFormat.currency(locale: 'vi_VN', symbol: '₫').format(tournament['prizePool'])),
                _InfoRow(icon: Icons.people, label: 'Số người tham gia',
                    value: '${tournament['participants']?.length ?? 0} người'),
                const SizedBox(height: 24),
                if (tournament['participants']?.isNotEmpty ?? false) ...[
                  const Text(
                    'Danh Sách Tham Gia',
                    style: TextStyle(fontSize: 18, fontWeight: FontWeight.bold),
                  ),
                  const SizedBox(height: 8),
                  ...List.generate(
                    tournament['participants'].length,
                    (index) {
                      final participant = tournament['participants'][index];
                      return ListTile(
                        leading: CircleAvatar(child: Text('${index + 1}')),
                        title: Text(participant['memberName']),
                        subtitle: participant['teamName'] != null
                            ? Text('Team: ${participant['teamName']}')
                            : null,
                        trailing: participant['paymentCompleted']
                            ? const Icon(Icons.check_circle, color: Colors.green)
                            : const Icon(Icons.pending, color: Colors.orange),
                      );
                    },
                  ),
                ],
                if (tournament['matches']?.isNotEmpty ?? false) ...[
                  const SizedBox(height: 24),
                  const Text(
                    'Lịch Thi Đấu',
                    style: TextStyle(fontSize: 18, fontWeight: FontWeight.bold),
                  ),
                  const SizedBox(height: 8),
                  ...List.generate(
                    tournament['matches'].length,
                    (index) {
                      final match = tournament['matches'][index];
                      return Card(
                        child: ListTile(
                          title: Text(match['roundName'] ?? 'Unknown Round'),
                          subtitle: Text(
                            'Player ${match['team1_Player1Id']} vs Player ${match['team2_Player1Id']}',
                          ),
                          trailing: match['status'] == 'Finished'
                              ? Text('${match['score1']} - ${match['score2']}',
                                  style: const TextStyle(fontWeight: FontWeight.bold))
                              : Text(match['status']),
                        ),
                      );
                    },
                  ),
                ],
              ],
            ),
          ),
        ),
      );
    } catch (e) {
      if (mounted) {
        ScaffoldMessenger.of(context).showSnackBar(
          SnackBar(content: Text('Lỗi: $e'), backgroundColor: Colors.red),
        );
      }
    }
  }

  Widget _buildTournamentCard(dynamic tournament) {
    final status = tournament['status'];
    Color statusColor;
    String statusText;
    IconData statusIcon;

    switch (status) {
      case 'Registering':
        statusColor = const Color(0xFF43E97B);
        statusText = 'Đang nhận đăng ký';
        statusIcon = Icons.app_registration;
        break;
      case 'Ongoing':
        statusColor = const Color(0xFFFA709A);
        statusText = 'Đang diễn ra';
        statusIcon = Icons.play_circle_fill;
        break;
      case 'Finished':
        statusColor = Colors.grey;
        statusText = 'Đã kết thúc';
        statusIcon = Icons.emoji_events;
        break;
      default:
        statusColor = Colors.blue;
        statusText = status;
        statusIcon = Icons.info;
    }

    return Container(
      margin: const EdgeInsets.only(bottom: 20),
      decoration: BoxDecoration(
        color: Colors.white,
        borderRadius: BorderRadius.circular(24),
        boxShadow: [
          BoxShadow(
            color: Colors.grey.withOpacity(0.1),
            blurRadius: 10,
            offset: const Offset(0, 4),
          ),
        ],
      ),
      child: Material(
        color: Colors.transparent,
        child: InkWell(
          onTap: () => _showTournamentDetails(tournament['id']),
          borderRadius: BorderRadius.circular(24),
          child: Column(
            crossAxisAlignment: CrossAxisAlignment.start,
            children: [
              // Header Image Placeholder (Gradient)
              Container(
                height: 100,
                decoration: BoxDecoration(
                  gradient: LinearGradient(
                    colors: [statusColor.withOpacity(0.8), statusColor],
                    begin: Alignment.topLeft,
                    end: Alignment.bottomRight,
                  ),
                  borderRadius: const BorderRadius.only(
                    topLeft: Radius.circular(24),
                    topRight: Radius.circular(24),
                  ),
                ),
                padding: const EdgeInsets.all(20),
                width: double.infinity,
                child: Column(
                  crossAxisAlignment: CrossAxisAlignment.start,
                  mainAxisAlignment: MainAxisAlignment.spaceBetween,
                  children: [
                    Container(
                      padding: const EdgeInsets.symmetric(horizontal: 10, vertical: 4),
                      decoration: BoxDecoration(
                        color: Colors.white.withOpacity(0.2),
                        borderRadius: BorderRadius.circular(20),
                      ),
                      child: Row(
                        mainAxisSize: MainAxisSize.min,
                        children: [
                          Icon(statusIcon, color: Colors.white, size: 14),
                          const SizedBox(width: 4),
                          Text(
                            statusText,
                            style: const TextStyle(
                              color: Colors.white,
                              fontSize: 12,
                              fontWeight: FontWeight.bold,
                            ),
                          ),
                        ],
                      ),
                    ),
                    Text(
                      tournament['name'],
                      style: const TextStyle(
                        color: Colors.white,
                        fontSize: 20,
                        fontWeight: FontWeight.bold,
                      ),
                    ),
                  ],
                ),
              ),
              Padding(
                padding: const EdgeInsets.all(20),
                child: Column(
                  children: [
                    Row(
                      children: [
                        _DetailBrief(
                          icon: Icons.calendar_month,
                          label: '${DateFormat('dd/MM').format(DateTime.parse(tournament['startDate']))}',
                          color: Colors.blue,
                        ),
                        const SizedBox(width: 16),
                        _DetailBrief(
                          icon: Icons.people,
                          label: '${tournament['participantCount']} VĐV',
                          color: Colors.purple,
                        ),
                        const Spacer(),
                        Container(
                          padding: const EdgeInsets.all(8),
                          decoration: BoxDecoration(
                            color: Colors.amber.withOpacity(0.1),
                            borderRadius: BorderRadius.circular(8),
                          ),
                          child: Text(
                            NumberFormat.currency(locale: 'vi_VN', symbol: '₫').format(tournament['prizePool']),
                            style: TextStyle(
                              color: Colors.amber[800],
                              fontWeight: FontWeight.bold,
                            ),
                          ),
                        ),
                      ],
                    ),
                    if (status == 'Registering') ...[
                      const SizedBox(height: 20),
                      SizedBox(
                        width: double.infinity,
                        height: 48,
                        child: ElevatedButton(
                          onPressed: () => _showJoinDialog(tournament),
                          style: ElevatedButton.styleFrom(
                            backgroundColor: const Color(0xFF43E97B),
                            foregroundColor: Colors.white,
                            elevation: 0,
                            shape: RoundedRectangleBorder(
                              borderRadius: BorderRadius.circular(16),
                            ),
                          ),
                          child: const Text(
                            'ĐĂNG KÝ NGAY',
                            style: TextStyle(fontSize: 16, fontWeight: FontWeight.bold),
                          ),
                        ),
                      ),
                    ],
                  ],
                ),
              ),
            ],
          ),
        ),
      ),
    );
  }



  Widget _buildTournamentList(List<dynamic> tournaments) {
    if (tournaments.isEmpty) {
      return Center(
        child: Column(
          mainAxisAlignment: MainAxisAlignment.center,
          children: [
            Icon(Icons.emoji_events_outlined, size: 64, color: Colors.grey[300]),
            const SizedBox(height: 16),
            Text(
              'Không có giải đấu nào',
              style: TextStyle(color: Colors.grey[500]),
            ),
          ],
        ),
      );
    }

    return RefreshIndicator(
      onRefresh: _loadTournaments,
      child: ListView.builder(
        padding: const EdgeInsets.all(20),
        itemCount: tournaments.length,
        itemBuilder: (context, index) {
          return _buildTournamentCard(tournaments[index]);
        },
      ),
    );
  }
}

class _DetailBrief extends StatelessWidget {
  final IconData icon;
  final String label;
  final Color color;

  const _DetailBrief({required this.icon, required this.label, required this.color});

  @override
  Widget build(BuildContext context) {
    return Row(
      children: [
        Icon(icon, size: 16, color: color),
        const SizedBox(width: 4),
        Text(
          label,
          style: TextStyle(color: Colors.grey[800], fontSize: 13),
        ),
      ],
    );
  }
}
class _InfoRow extends StatelessWidget {
  final IconData icon;
  final String label;
  final String value;

  const _InfoRow({
    required this.icon,
    required this.label,
    required this.value,
  });

  @override
  Widget build(BuildContext context) {
    return Padding(
      padding: const EdgeInsets.symmetric(vertical: 8),
      child: Row(
        children: [
          Icon(icon, size: 20, color: Colors.grey.shade600),
          const SizedBox(width: 12),
          Text(
            '$label: ',
            style: const TextStyle(fontWeight: FontWeight.w500),
          ),
          Expanded(
            child: Text(
              value,
              style: const TextStyle(color: Colors.grey),
            ),
          ),
        ],
      ),
    );
  }
}
