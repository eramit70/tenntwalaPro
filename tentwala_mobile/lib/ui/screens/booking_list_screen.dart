import 'package:flutter/material.dart';
import '../../core/constants.dart';
import 'package:intl/intl.dart';

class BookingListScreen extends StatelessWidget {
  const BookingListScreen({super.key});

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(title: const Text('My Bookings')),
      body: ListView.builder(
        padding: const EdgeInsets.all(16),
        itemCount: 5, // Mock data for now
        itemBuilder: (context, index) {
          final hasConflict = index == 0; // Simulate a conflict for the first item
          
          return Card(
            margin: const EdgeInsets.bottom(16),
            shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(16)),
            child: Column(
              children: [
                if (hasConflict)
                  Container(
                    padding: const EdgeInsets.symmetric(vertical: 4, horizontal: 16),
                    width: double.infinity,
                    decoration: const BoxDecoration(
                      color: Color(AppConstants.errorColor),
                      borderRadius: BorderRadius.only(topLeft: Radius.circular(16), topRight: Radius.circular(16)),
                    ),
                    child: const Row(
                      mainAxisAlignment: MainAxisAlignment.center,
                      children: [
                        Icon(Icons.warning_amber_rounded, color: Colors.white, size: 16),
                        SizedBox(width: 8),
                        Text('Stock Conflict Detected', style: TextStyle(color: Colors.white, fontSize: 12, fontWeight: FontWeight.bold)),
                      ],
                    ),
                  ),
                ListTile(
                  contentPadding: const EdgeInsets.all(16),
                  title: Text(
                    'Customer: ${index == 0 ? "Aman Sharma" : "Rahul Gupta"}',
                    style: const TextStyle(fontWeight: FontWeight.bold),
                  ),
                  subtitle: Column(
                    crossAxisAlignment: CrossAxisAlignment.start,
                    children: [
                      const SizedBox(height: 8),
                      Row(
                        children: [
                          const Icon(Icons.calendar_today, size: 14, color: Colors.grey),
                          const SizedBox(width: 4),
                          Text(DateFormat('dd MMM yyyy').format(DateTime.now().add(Duration(days: index)))),
                        ],
                      ),
                      const SizedBox(height: 4),
                      const Row(
                        children: [
                          Icon(Icons.phone, size: 14, color: Colors.grey),
                          const SizedBox(width: 4),
                          Text('+91 9876543210'),
                        ],
                      ),
                    ],
                  ),
                  trailing: Column(
                    mainAxisAlignment: MainAxisAlignment.center,
                    crossAxisAlignment: CrossAxisAlignment.end,
                    children: [
                      const Text('Total Amount', style: TextStyle(fontSize: 10, color: Colors.grey)),
                      Text(
                        '₹ ${5000 + (index * 1000)}',
                        style: const TextStyle(fontWeight: FontWeight.bold, fontSize: 16, color: Color(AppConstants.primaryColor)),
                      ),
                    ],
                  ),
                ),
                Padding(
                  padding: const EdgeInsets.fromLTRB(16, 0, 16, 16),
                  child: Row(
                    mainAxisAlignment: MainAxisAlignment.spaceBetween,
                    children: [
                      _buildStatusBadge(index == 0 ? 'Pending' : 'Confirmed'),
                      OutlinedButton(
                        onPressed: () {},
                        style: OutlinedButton.styleFrom(
                          minimumSize: const Size(100, 36),
                          side: const BorderSide(color: Color(AppConstants.primaryColor)),
                        ),
                        child: const Text('View Details'),
                      ),
                    ],
                  ),
                )
              ],
            ),
          );
        },
      ),
      floatingActionButton: FloatingActionButton(
        onPressed: () {},
        backgroundColor: const Color(AppConstants.secondaryColor),
        child: const Icon(Icons.add, color: Color(AppConstants.primaryColor)),
      ),
    );
  }

  Widget _buildStatusBadge(String status) {
    return Container(
      padding: const EdgeInsets.symmetric(horizontal: 12, vertical: 4),
      decoration: BoxDecoration(
        color: status == 'Confirmed' ? Colors.green[50] : Colors.orange[50],
        borderRadius: BorderRadius.circular(20),
        border: Border.all(color: status == 'Confirmed' ? Colors.green : Colors.orange),
      ),
      child: Text(
        status,
        style: TextStyle(
          color: status == 'Confirmed' ? Colors.green : Colors.orange,
          fontSize: 12,
          fontWeight: FontWeight.bold,
        ),
      ),
    );
  }
}
