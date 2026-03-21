import 'package:flutter_test/flutter_test.dart';

import 'package:ai_dlc_flutter_starter/features/feature_list/feature_model.dart';

void main() {
  group('Feature model', () {
    test('fromJson creates instance correctly', () {
      final json = {'id': '1', 'name': 'Test', 'isEnabled': true};
      final feature = Feature.fromJson(json);

      expect(feature.id, '1');
      expect(feature.name, 'Test');
      expect(feature.isEnabled, true);
    });

    test('fromJson handles disabled feature', () {
      final json = {'id': '2', 'name': 'Disabled', 'isEnabled': false};
      final feature = Feature.fromJson(json);

      expect(feature.isEnabled, false);
    });
  });
}
