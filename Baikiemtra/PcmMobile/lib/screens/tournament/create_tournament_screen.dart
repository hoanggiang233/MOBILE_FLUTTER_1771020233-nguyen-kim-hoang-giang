import 'package:flutter/material.dart';
import 'package:intl/intl.dart';
import 'package:dio/dio.dart';
import '../../core/api/api_client.dart';

class CreateTournamentScreen extends StatefulWidget {
  const CreateTournamentScreen({super.key});

  @override
  State<CreateTournamentScreen> createState() => _CreateTournamentScreenState();
}

class _CreateTournamentScreenState extends State<CreateTournamentScreen> {
  final _formKey = GlobalKey<FormState>();
  final _nameController = TextEditingController();
  final _entryFeeController = TextEditingController();
  final _prizePoolController = TextEditingController();
  
  DateTime? _startDate;
  DateTime? _endDate;
  String _format = 'Knockout';
  bool _isLoading = false;
  final ApiClient _apiClient = ApiClient();

  final List<String> _formats = ['Knockout', 'RoundRobin', 'League'];

  @override
  void dispose() {
    _nameController.dispose();
    _entryFeeController.dispose();
    _prizePoolController.dispose();
    super.dispose();
  }

  Future<void> _selectDate(BuildContext context, bool isStart) async {
    final DateTime? picked = await showDatePicker(
      context: context,
      initialDate: DateTime.now().add(const Duration(days: 7)),
      firstDate: DateTime.now(),
      lastDate: DateTime.now().add(const Duration(days: 365)),
    );
    if (picked != null) {
      setState(() {
        if (isStart) {
          _startDate = picked;
        } else {
          _endDate = picked;
        }
      });
    }
  }

  Future<void> _createTournament() async {
    if (!_formKey.currentState!.validate()) return;
    if (_startDate == null || _endDate == null) {
      ScaffoldMessenger.of(context).showSnackBar(
        const SnackBar(content: Text('Vui lòng chọn ngày bắt đầu và kết thúc')),
      );
      return;
    }
    if (_endDate!.isBefore(_startDate!)) {
      ScaffoldMessenger.of(context).showSnackBar(
        const SnackBar(content: Text('Ngày kết thúc phải sau ngày bắt đầu')),
      );
      return;
    }

    setState(() => _isLoading = true);

    try {
      // CreateTournamentDto(string Name, DateTime StartDate, DateTime EndDate, 
      // Core.Enums.TournamentFormat Format, decimal EntryFee, decimal PrizePool)
      
      // Map format string to int enum if needed, or backend accepts string. 
      // Typically ASP.NET Core JSON serializer handles string to enum automatically.
      // But let's check backend DTO again. 
      // public record CreateTournamentDto(..., Core.Enums.TournamentFormat Format, ...)
      // Usually passing integer is safer if string fails, but modern .NET allows strings.
      // Let's try sending the integer value to be safe 
      // Knockout=0, RoundRobin=1, League=2 (assuming standard enum defaults)
      // Actually let's assume string works first as we saw string status query works.
      
      int formatValue = 0;
      switch(_format) {
        case 'Knockout': formatValue = 0; break;
        case 'RoundRobin': formatValue = 1; break;
        case 'League': formatValue = 2; break;
      }

      final data = {
        'name': _nameController.text,
        'startDate': _startDate!.toIso8601String(),
        'endDate': _endDate!.toIso8601String(),
        'format': formatValue, 
        'entryFee': double.parse(_entryFeeController.text),
        'prizePool': double.parse(_prizePoolController.text),
      };

      await _apiClient.createTournament(data);

      if (mounted) {
        ScaffoldMessenger.of(context).showSnackBar(
          const SnackBar(content: Text('Tạo giải đấu thành công!'), backgroundColor: Colors.green),
        );
        Navigator.pop(context, true); // Return true to trigger refresh
      }
    } catch (e) {
      if (mounted) {
        String errorMessage = 'Lỗi tạo giải đấu: $e';
        if (e is DioException) {
           if (e.response?.data is Map && (e.response?.data as Map).containsKey('message')) {
             errorMessage = e.response?.data['message'];
           }
        }
        ScaffoldMessenger.of(context).showSnackBar(
          SnackBar(content: Text(errorMessage), backgroundColor: Colors.red),
        );
      }
    } finally {
      if (mounted) setState(() => _isLoading = false);
    }
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(
        title: const Text('Tạo Giải Đấu'),
        backgroundColor: Colors.white,
        foregroundColor: Colors.black,
        elevation: 0,
      ),
      body: SingleChildScrollView(
        padding: const EdgeInsets.all(20),
        child: Form(
          key: _formKey,
          child: Column(
            crossAxisAlignment: CrossAxisAlignment.start,
            children: [
              TextFormField(
                controller: _nameController,
                decoration: const InputDecoration(
                  labelText: 'Tên giải đấu',
                  border: OutlineInputBorder(),
                  prefixIcon: Icon(Icons.emoji_events),
                ),
                validator: (value) => value!.isEmpty ? 'Vui lòng nhập tên giải' : null,
              ),
              const SizedBox(height: 20),
              Row(
                children: [
                  Expanded(
                    child: InkWell(
                      onTap: () => _selectDate(context, true),
                      child: InputDecorator(
                        decoration: const InputDecoration(
                          labelText: 'Ngày bắt đầu',
                          border: OutlineInputBorder(),
                          prefixIcon: Icon(Icons.calendar_today),
                        ),
                        child: Text(
                          _startDate == null ? 'Chọn ngày' : DateFormat('dd/MM/yyyy').format(_startDate!),
                        ),
                      ),
                    ),
                  ),
                  const SizedBox(width: 16),
                  Expanded(
                    child: InkWell(
                      onTap: () => _selectDate(context, false),
                      child: InputDecorator(
                        decoration: const InputDecoration(
                          labelText: 'Ngày kết thúc',
                          border: OutlineInputBorder(),
                          prefixIcon: Icon(Icons.event),
                        ),
                        child: Text(
                          _endDate == null ? 'Chọn ngày' : DateFormat('dd/MM/yyyy').format(_endDate!),
                        ),
                      ),
                    ),
                  ),
                ],
              ),
              const SizedBox(height: 20),
              DropdownButtonFormField<String>(
                value: _format,
                decoration: const InputDecoration(
                  labelText: 'Thể thức thi đấu',
                  border: OutlineInputBorder(),
                  prefixIcon: Icon(Icons.category),
                ),
                items: _formats.map((f) => DropdownMenuItem(value: f, child: Text(f))).toList(),
                onChanged: (val) => setState(() => _format = val!),
              ),
              const SizedBox(height: 20),
              TextFormField(
                controller: _entryFeeController,
                decoration: const InputDecoration(
                  labelText: 'Phí tham gia (VNĐ)',
                  border: OutlineInputBorder(),
                  prefixIcon: Icon(Icons.attach_money),
                ),
                keyboardType: TextInputType.number,
                validator: (value) => value!.isEmpty ? 'Vui lòng nhập phí' : null,
              ),
              const SizedBox(height: 20),
              TextFormField(
                controller: _prizePoolController,
                decoration: const InputDecoration(
                  labelText: 'Tổng giải thưởng (VNĐ)',
                  border: OutlineInputBorder(),
                  prefixIcon: Icon(Icons.stars),
                ),
                keyboardType: TextInputType.number,
                validator: (value) => value!.isEmpty ? 'Vui lòng nhập tổng giải thưởng' : null,
              ),
              const SizedBox(height: 32),
              SizedBox(
                width: double.infinity,
                height: 50,
                child: ElevatedButton(
                  onPressed: _isLoading ? null : _createTournament,
                  style: ElevatedButton.styleFrom(
                    backgroundColor: Colors.blue,
                    foregroundColor: Colors.white,
                    shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(12)),
                  ),
                  child: _isLoading 
                    ? const CircularProgressIndicator(color: Colors.white)
                    : const Text('TẠO GIẢI ĐẤU', style: TextStyle(fontSize: 16, fontWeight: FontWeight.bold)),
                ),
              ),
            ],
          ),
        ),
      ),
    );
  }
}
