import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:intl/intl.dart';
import '../../core/api/api_client.dart';
import '../../providers/user_provider.dart';

class WalletScreen extends ConsumerStatefulWidget {
  const WalletScreen({super.key});

  @override
  ConsumerState<WalletScreen> createState() => _WalletScreenState();
}

class _WalletScreenState extends ConsumerState<WalletScreen> {
  final ApiClient _apiClient = ApiClient();
  List<dynamic> _transactions = [];
  bool _isLoading = true;

  @override
  void initState() {
    super.initState();
    _loadWalletData();
  }

  Future<void> _loadWalletData() async {
    setState(() => _isLoading = true);
    try {
      // Refresh global user state for balance
      await ref.read(userProvider.notifier).refreshBalance();
      // Fetch local transaction history
      final transactions = await _apiClient.getTransactions(1);
      
      if (mounted) {
        setState(() {
          _transactions = transactions;
          _isLoading = false;
        });
      }
    } catch (e) {
      if (mounted) {
        setState(() => _isLoading = false);
        ScaffoldMessenger.of(context).showSnackBar(
          SnackBar(content: Text('Lỗi tải dữ liệu: $e'), backgroundColor: Colors.red),
        );
      }
    }
  }

  void _showDepositMethodSelection() {
    showModalBottomSheet(
      context: context,
      shape: const RoundedRectangleBorder(
        borderRadius: BorderRadius.vertical(top: Radius.circular(20)),
      ),
      builder: (context) => Container(
        padding: const EdgeInsets.all(20),
        child: Column(
          mainAxisSize: MainAxisSize.min,
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            const Text(
              'Chọn Phương Thức Nạp Tiền',
              style: TextStyle(fontSize: 18, fontWeight: FontWeight.bold),
            ),
            const SizedBox(height: 20),
            ListTile(
              leading: const Icon(Icons.qr_code, color: Colors.blue),
              title: const Text('Chuyển khoản Online (QR Code)'),
              subtitle: const Text('Duyệt nhanh, tiện lợi'),
              onTap: () {
                Navigator.pop(context);
                _showOnlineDepositDialog();
              },
            ),
            const Divider(),
            ListTile(
              leading: const Icon(Icons.money, color: Colors.green),
              title: const Text('Nạp tiền mặt tại quầy'),
              subtitle: const Text('Thanh toán trực tiếp'),
              onTap: () {
                Navigator.pop(context);
                _showCashDepositDialog();
              },
            ),
          ],
        ),
      ),
    );
  }

  void _showOnlineDepositDialog() {
    final amountController = TextEditingController();
    
    showDialog(
      context: context,
      builder: (context) => AlertDialog(
        title: const Text('Nạp Online (Chuyển khoản)'),
        content: Column(
          mainAxisSize: MainAxisSize.min,
          children: [
             const Text(
              'MB Bank: 999999999\nChủ TK: PCM CLUB\nNội dung: NAP [SĐT]',
              style: TextStyle(fontWeight: FontWeight.bold, color: Colors.blue),
              textAlign: TextAlign.center,
            ),
            const SizedBox(height: 16),
            TextField(
              controller: amountController,
              decoration: const InputDecoration(
                labelText: 'Số tiền nạp (VND)',
                prefixText: '₫ ',
                border: OutlineInputBorder(),
              ),
              keyboardType: TextInputType.number,
            ),
             const SizedBox(height: 8),
            const Text(
              'Vui lòng tải ảnh hóa đơn sau khi chuyển khoản.',
              style: TextStyle(fontSize: 12, color: Colors.grey),
            ),
          ],
        ),
        actions: [
          TextButton(onPressed: () => Navigator.pop(context), child: const Text('Hủy')),
          ElevatedButton(
            onPressed: () => _submitDepositRequest(amountController.text, 0),
            child: const Text('Xác nhận & Tải ảnh'),
          ),
        ],
      ),
    );
  }

  void _showCashDepositDialog() {
    final amountController = TextEditingController();
    
    showDialog(
      context: context,
      builder: (context) => AlertDialog(
        title: const Text('Nạp Tiền Mặt'),
        content: Column(
          mainAxisSize: MainAxisSize.min,
          children: [
            const Text(
              'Vui lòng đến quầy thu ngân để nạp tiền sau khi tạo yêu cầu.',
              style: TextStyle(fontStyle: FontStyle.italic),
            ),
            const SizedBox(height: 16),
            TextField(
              controller: amountController,
              decoration: const InputDecoration(
                labelText: 'Số tiền muốn nạp (VND)',
                prefixText: '₫ ',
                border: OutlineInputBorder(),
              ),
              keyboardType: TextInputType.number,
            ),
          ],
        ),
        actions: [
          TextButton(onPressed: () => Navigator.pop(context), child: const Text('Hủy')),
          ElevatedButton(
            onPressed: () => _submitDepositRequest(amountController.text, 1),
            child: const Text('Tạo Yêu Cầu'),
          ),
        ],
      ),
    );
  }

  Future<void> _submitDepositRequest(String amountStr, int method) async {
    final amount = double.tryParse(amountStr);
    if (amount == null || amount <= 0) {
      ScaffoldMessenger.of(context).showSnackBar(
        const SnackBar(content: Text('Số tiền không hợp lệ')),
      );
      return;
    }

    Navigator.pop(context);
    
    // Todo: Implement Image Upload for Online Method if needed
    // For now, passing null for proofImageUrl

    try {
      await _apiClient.createDepositRequest(amount, method, null);
      if (mounted) {
        ScaffoldMessenger.of(context).showSnackBar(
           SnackBar(
            content: Text(method == 0 
              ? 'Đã gửi yêu cầu nạp Online. Đang chờ duyệt.' 
              : 'Đã tạo yêu cầu nạp tiền mặt. Vui lòng thanh toán tại quầy.'),
            backgroundColor: Colors.green,
          ),
        );
        _loadWalletData();
      }
    } catch (e) {
      if (mounted) {
        ScaffoldMessenger.of(context).showSnackBar(
          SnackBar(content: Text('Lỗi: $e'), backgroundColor: Colors.red),
        );
      }
    }
  }

  Color _getTierColor(String tier) {
    switch (tier) {
      case 'Diamond':
        return Colors.blue.shade900;
      case 'Gold':
        return Colors.amber.shade700;
      case 'Silver':
        return Colors.grey.shade400;
      default:
        return Colors.brown.shade300;
    }
  }

  IconData _getTransactionIcon(String type) {
    switch (type) {
      case 'Deposit':
        return Icons.add_circle;
      case 'Payment':
        return Icons.remove_circle;
      case 'Refund':
        return Icons.replay;
      case 'Reward':
        return Icons.emoji_events;
      default:
        return Icons.swap_horiz;
    }
  }

  Color _getTransactionColor(String type) {
    switch (type) {
      case 'Deposit':
      case 'Refund':
      case 'Reward':
        return Colors.green;
      case 'Payment':
        return Colors.red;
      default:
        return Colors.grey;
    }
  }

  @override
  Widget build(BuildContext context) {
    final userState = ref.watch(userProvider);
  
    if (_isLoading) {
      return const Center(child: CircularProgressIndicator());
    }

    return Scaffold(
      backgroundColor: Colors.grey[50],
      body: RefreshIndicator(
        onRefresh: _loadWalletData,
        child: ListView(
          padding: const EdgeInsets.all(20),
          children: [
            // Balance Card
            Container(
              decoration: BoxDecoration(
                gradient: const LinearGradient(
                  colors: [Color(0xFF2E3192), Color(0xFF1BFFFF)],
                  begin: Alignment.topLeft,
                  end: Alignment.bottomRight,
                ),
                borderRadius: BorderRadius.circular(24),
                boxShadow: [
                  BoxShadow(
                    color: const Color(0xFF2E3192).withOpacity(0.3),
                    blurRadius: 15,
                    offset: const Offset(0, 8),
                  ),
                ],
              ),
              padding: const EdgeInsets.all(24),
              child: Column(
                crossAxisAlignment: CrossAxisAlignment.start,
                children: [
                  Row(
                    mainAxisAlignment: MainAxisAlignment.spaceBetween,
                    children: [
                      const Text(
                        'Số Dư Khả Dụng',
                        style: TextStyle(
                          color: Colors.white70,
                          fontSize: 14,
                          fontWeight: FontWeight.w500,
                        ),
                      ),
                      Container(
                        padding: const EdgeInsets.symmetric(horizontal: 10, vertical: 4),
                        decoration: BoxDecoration(
                          color: Colors.white.withOpacity(0.2),
                          borderRadius: BorderRadius.circular(20),
                        ),
                        child: Text(
                          userState.tier,
                          style: const TextStyle(
                            color: Colors.white,
                            fontWeight: FontWeight.bold,
                            fontSize: 12,
                          ),
                        ),
                      ),
                    ],
                  ),
                  const SizedBox(height: 8),
                  Text(
                    NumberFormat.currency(locale: 'vi_VN', symbol: '₫').format(userState.balance),
                    style: const TextStyle(
                      color: Colors.white,
                      fontSize: 40,
                      fontWeight: FontWeight.w800,
                      letterSpacing: 1,
                    ),
                  ),
                  const SizedBox(height: 24),
                  ElevatedButton.icon(
                    onPressed: _showDepositMethodSelection,
                    icon: const Icon(Icons.add_card),
                    label: const Text('NẠP TIỀN NGAY'),
                    style: ElevatedButton.styleFrom(
                      backgroundColor: Colors.white,
                      foregroundColor: const Color(0xFF2E3192),
                      minimumSize: const Size(double.infinity, 50),
                      elevation: 0,
                      shape: RoundedRectangleBorder(
                        borderRadius: BorderRadius.circular(16),
                      ),
                      textStyle: const TextStyle(fontWeight: FontWeight.bold, fontSize: 16),
                    ),
                  ),
                ],
              ),
            ),
            const SizedBox(height: 32),

            // Transactions Header
            const Text(
              'Lịch Sử Giao Dịch',
              style: TextStyle(
                fontSize: 18,
                fontWeight: FontWeight.bold,
                color: Colors.black87,
              ),
            ),
            const SizedBox(height: 16),

            // Transactions List
            if (_transactions.isEmpty)
              Center(
                child: Padding(
                  padding: const EdgeInsets.all(32),
                  child: Column(
                    children: [
                      Icon(Icons.receipt_long, size: 48, color: Colors.grey[300]),
                      const SizedBox(height: 16),
                      Text('Chưa có giao dịch nào', style: TextStyle(color: Colors.grey[500])),
                    ],
                  ),
                ),
              )
            else
              ..._transactions.map((transaction) {
                final type = transaction['type'] ?? 'Unknown';
                final amount = transaction['amount']?.toDouble() ?? 0;
                final description = transaction['description'] ?? '';
                final createdDate = transaction['createdDate'] != null
                    ? DateTime.parse(transaction['createdDate'])
                    : DateTime.now();
                final status = transaction['status'] ?? '';

                return Container(
                  margin: const EdgeInsets.only(bottom: 12),
                  decoration: BoxDecoration(
                    color: Colors.white,
                    borderRadius: BorderRadius.circular(16),
                    boxShadow: [
                      BoxShadow(
                        color: Colors.grey.withOpacity(0.05),
                        blurRadius: 10,
                        offset: const Offset(0, 4),
                      ),
                    ],
                  ),
                  child: ListTile(
                    contentPadding: const EdgeInsets.symmetric(horizontal: 20, vertical: 8),
                    leading: Container(
                      padding: const EdgeInsets.all(10),
                      decoration: BoxDecoration(
                        color: _getTransactionColor(type).withOpacity(0.1),
                        shape: BoxShape.circle,
                      ),
                      child: Icon(
                        _getTransactionIcon(type),
                        color: _getTransactionColor(type),
                        size: 20,
                      ),
                    ),
                    title: Text(
                      description,
                      style: const TextStyle(fontWeight: FontWeight.bold, fontSize: 14),
                    ),
                    subtitle: Padding(
                      padding: const EdgeInsets.only(top: 4),
                      child: Text(
                        '${DateFormat('dd/MM HH:mm').format(createdDate)} • $status',
                        style: TextStyle(fontSize: 12, color: Colors.grey[600]),
                      ),
                    ),
                    trailing: Text(
                      '${amount >= 0 ? '+' : ''}${NumberFormat.currency(locale: 'vi_VN', symbol: '₫').format(amount)}',
                      style: TextStyle(
                        fontSize: 16,
                        fontWeight: FontWeight.bold,
                        color: amount >= 0 ? Colors.green : Colors.red,
                      ),
                    ),
                  ),
                );
              }).toList(),
          ],
        ),
      ),
    );
  }
}
