import 'dart:convert';

class Category {
  final String id;
  final String name;
  final String? icon;

  Category({required this.id, required this.name, this.icon});

  factory Category.fromJson(Map<String, dynamic> json) {
    return Category(
      id: json['id'],
      name: json['name'],
      icon: json['icon'],
    );
  }

  Map<String, dynamic> toJson() => {
    'id': id,
    'name': name,
    'icon': icon,
  };
}

class InventoryItem {
  final String id;
  final String name;
  final String categoryId;
  final String? categoryName;
  final double rentPerUnit;
  final int totalStock;
  final String? imageUrl;

  InventoryItem({
    required this.id,
    required this.name,
    required this.categoryId,
    this.categoryName,
    required this.rentPerUnit,
    required this.totalStock,
    this.imageUrl,
  });

  factory InventoryItem.fromJson(Map<String, dynamic> json) {
    return InventoryItem(
      id: json['id'],
      name: json['name'],
      categoryId: json['categoryId'],
      categoryName: json['category'] != null ? json['category']['name'] : null,
      rentPerUnit: (json['rentPerUnit'] as num).toDouble(),
      totalStock: json['totalStock'],
      imageUrl: json['imageUrl'],
    );
  }
}

class Booking {
  final String id;
  final String customerName;
  final String mobile;
  final String? address;
  final DateTime bookingDate;
  final double totalAmount;
  final double advancePaid;
  final String status;
  final bool hasConflict;
  final List<BookingItem> items;

  Booking({
    required this.id,
    required this.customerName,
    required this.mobile,
    this.address,
    required this.bookingDate,
    required this.totalAmount,
    required this.advancePaid,
    required this.status,
    required this.hasConflict,
    required this.items,
  });

  factory Booking.fromJson(Map<String, dynamic> json) {
    return Booking(
      id: json['id'],
      customerName: json['customerName'],
      mobile: json['mobile'],
      address: json['address'],
      bookingDate: DateTime.parse(json['bookingDate']),
      totalAmount: (json['totalAmount'] as num).toDouble(),
      advancePaid: (json['advancePaid'] as num).toDouble(),
      status: json['status'].toString(),
      hasConflict: json['hasConflict'] ?? false,
      items: json['bookingItems'] != null
          ? (json['bookingItems'] as List).map((i) => BookingItem.fromJson(i)).toList()
          : [],
    );
  }
}

class BookingItem {
  final String itemId;
  final String itemName;
  final int quantity;
  final double rate;

  BookingItem({
    required this.itemId,
    required this.itemName,
    required this.quantity,
    required this.rate,
  });

  factory BookingItem.fromJson(Map<String, dynamic> json) {
    return BookingItem(
      itemId: json['itemId'],
      itemName: json['item'] != null ? json['item']['name'] : '',
      quantity: json['quantity'],
      rate: (json['rateAtBooking'] as num).toDouble(),
    );
  }
}
