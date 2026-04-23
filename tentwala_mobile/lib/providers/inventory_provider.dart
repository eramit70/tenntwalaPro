import 'package:flutter/material.dart';
import '../core/api_client.dart';
import '../models/api_response.dart';
import '../models/entities.dart';

class InventoryProvider extends ChangeNotifier {
  final ApiClient _apiClient = ApiClient();
  List<Category> _categories = [];
  List<InventoryItem> _items = [];
  bool _isLoading = false;

  List<Category> get categories => _categories;
  List<InventoryItem> get items => _items;
  bool get isLoading => _isLoading;

  Future<void> fetchCategories() async {
    _isLoading = true;
    notifyListeners();
    try {
      final response = await _apiClient.dio.get('/inventory/categories');
      final apiResponse = ApiResponse<List<Category>>.fromJson(
        response.data,
        (data) => (data as List).map((e) => Category.fromJson(e)).toList(),
      );
      if (apiResponse.success) {
        _categories = apiResponse.data ?? [];
      }
    } catch (e) { /* error handling */ }
    _isLoading = false;
    notifyListeners();
  }

  Future<void> fetchItems() async {
    _isLoading = true;
    notifyListeners();
    try {
      final response = await _apiClient.dio.get('/inventory/items');
      final apiResponse = ApiResponse<List<InventoryItem>>.fromJson(
        response.data,
        (data) => (data as List).map((e) => InventoryItem.fromJson(e)).toList(),
      );
      if (apiResponse.success) {
        _items = apiResponse.data ?? [];
      }
    } catch (e) { /* error handling */ }
    _isLoading = false;
    notifyListeners();
  }
}
