import 'dart:convert';

import 'package:flutter/foundation.dart';
import 'package:http/http.dart' as http;

import 'feature_model.dart';

/// Provides feature data and loading state to the widget tree.
class FeatureProvider extends ChangeNotifier {
  List<Feature> _features = [];
  bool _isLoading = false;
  String? _error;

  List<Feature> get features => _features;
  bool get isLoading => _isLoading;
  String? get error => _error;

  /// Base URL for the API.
  /// - Android emulator: http://10.0.2.2:8000
  /// - iOS simulator:    http://localhost:8000
  /// - Web / desktop:    http://localhost:8000
  /// Override via the `API_BASE_URL` compile-time variable:
  ///   flutter run --dart-define=API_BASE_URL=http://my-server:8000
  static const _baseUrl = String.fromEnvironment(
    'API_BASE_URL',
    defaultValue: 'http://10.0.2.2:8000',
  );

  Future<void> loadFeatures() async {
    _isLoading = true;
    _error = null;
    notifyListeners();

    try {
      final response = await http.get(Uri.parse('$_baseUrl/api/v1/features'));
      if (response.statusCode == 200) {
        final List<dynamic> body = jsonDecode(response.body) as List<dynamic>;
        _features = body
            .map((json) => Feature.fromJson(json as Map<String, dynamic>))
            .toList();
      } else {
        _error = 'API error: ${response.statusCode}';
      }
    } catch (e) {
      _error = e.toString();
    } finally {
      _isLoading = false;
      notifyListeners();
    }
  }
}
