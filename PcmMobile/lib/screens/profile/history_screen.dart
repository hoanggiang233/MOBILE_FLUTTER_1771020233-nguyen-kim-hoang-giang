import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:intl/intl.dart';
import 'package:dio/dio.dart';
import '../../core/api/api_client.dart';

class HistoryScreen extends ConsumerStatefulWidget {
  const HistoryScreen({super.key});

  @override
  ConsumerState<HistoryScreen> createState() => _HistoryScreenState();
}

class _HistoryScreenState extends ConsumerState<HistoryScreen> {
  final ApiClient _apiClient = ApiClient();
  List<dynamic> _bookings = [];
  bool _isLoading = true;

  @override
  void initState() {
    super.initState();
    _loadData();
  }

  Future<void> _loadData() async {
    setState(() => _isLoading = true);
    try {
      final bookings = await _apiClient.getMyBookings();
      setState(() {
        _bookings = bookings;
        _isLoading = false;
      });
    } catch (e) {
      if (mounted) {
        setState(() => _isLoading = false);
        ScaffoldMessenger.of(context).showSnackBar(
          SnackBar(content: Text('Lỗi tải lịch sử: $e')),
        );
      }
    }
  }

  Future<void> _cancelBooking(int id) async {
    try {
      await _apiClient.cancelBooking(id);
      if (mounted) {
        ScaffoldMessenger.of(context).showSnackBar(
          const SnackBar(content: Text('Hủy đặt sân thành công')),
        );
        _loadData();
      }
    } catch (e) {
      if (mounted) {
        String message = e.toString();
        if (e is DioException && e.response?.data is Map) {
          message = e.response?.data['message'] ?? message;
        }
        ScaffoldMessenger.of(context).showSnackBar(
          SnackBar(content: Text('Lỗi hủy: $message')),
        );
      }
    }
  }

  @override
  Widget build(BuildContext context) {
    if (_isLoading) {
      return const Center(child: CircularProgressIndicator());
    }

    if (_bookings.isEmpty) {
      return const Center(child: Text('Bạn chưa có lịch đặt sân nào'));
    }

    return Scaffold(
      appBar: AppBar(title: const Text("Lịch sử đặt sân")),
      body: ListView.builder(
        padding: const EdgeInsets.all(16),
        itemCount: _bookings.length,
        itemBuilder: (context, index) {
          final booking = _bookings[index];
          final startTime = DateTime.parse(booking['startTime']);
          final endTime = DateTime.parse(booking['endTime']);
          final courtName = booking['courtName'] ?? 'Sân ?';
          final price = booking['totalPrice'];
          final status = booking['status'];
          final canCancel = status == 'Confirmed' && 
              startTime.isAfter(DateTime.now().add(const Duration(hours: 24)));

          return Card(
            margin: const EdgeInsets.only(bottom: 12),
            child: ListTile(
              leading: CircleAvatar(
                backgroundColor: status == 'Confirmed' ? Colors.blue.shade100 : Colors.grey.shade200,
                child: Icon(
                  Icons.sports_tennis, 
                  color: status == 'Confirmed' ? Colors.blue : Colors.grey
                ),
              ),
              title: Text(courtName, style: const TextStyle(fontWeight: FontWeight.bold)),
              subtitle: Column(
                crossAxisAlignment: CrossAxisAlignment.start,
                children: [
                  const SizedBox(height: 4),
                  Text('${DateFormat('dd/MM/yyyy').format(startTime)}'),
                  Text('${DateFormat('HH:mm').format(startTime)} - ${DateFormat('HH:mm').format(endTime)}'),
                  Text(
                    NumberFormat.currency(locale: 'vi_VN', symbol: '₫').format(price),
                    style: const TextStyle(fontWeight: FontWeight.bold, color: Colors.green),
                  ),
                  Text('Trạng thái: $status', style: TextStyle(
                    color: status == 'Confirmed' ? Colors.blue : Colors.red
                  )),
                ],
              ),
              trailing: canCancel 
                  ? IconButton(
                      icon: const Icon(Icons.cancel, color: Colors.red),
                      tooltip: "Hủy đặt sân",
                      onPressed: () => showDialog(
                        context: context,
                        builder: (context) => AlertDialog(
                          title: const Text('Xác nhận hủy'),
                          content: const Text('Bạn có chắc chắn muốn hủy lịch này không? Tiền sẽ được hoàn lại.'),
                          actions: [
                            TextButton(onPressed: () => Navigator.pop(context), child: const Text('Không')),
                            TextButton(
                              onPressed: () {
                                Navigator.pop(context);
                                _cancelBooking(booking['id']);
                              }, 
                              child: const Text('Có, Hủy')
                            ),
                          ],
                        ),
                      ),
                    )
                  : null,
            ),
          );
        },
      ),
    );
  }
}
