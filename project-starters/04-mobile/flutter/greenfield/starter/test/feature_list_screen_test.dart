import 'package:flutter/material.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:provider/provider.dart';

import 'package:ai_dlc_flutter_starter/features/feature_list/feature_list_screen.dart';
import 'package:ai_dlc_flutter_starter/features/feature_list/feature_provider.dart';

void main() {
  testWidgets('FeatureListScreen shows app bar title', (tester) async {
    await tester.pumpWidget(
      MaterialApp(
        home: ChangeNotifierProvider(
          create: (_) => FeatureProvider(),
          child: const FeatureListScreen(),
        ),
      ),
    );

    expect(find.text('AI-DLC Flutter Starter'), findsOneWidget);
  });
}
