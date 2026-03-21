import 'package:flutter/material.dart';
import 'package:provider/provider.dart';

import 'config/router.dart';
import 'config/theme.dart';
import 'features/feature_list/feature_provider.dart';

void main() {
  runApp(const AiDlcApp());
}

class AiDlcApp extends StatelessWidget {
  const AiDlcApp({super.key});

  @override
  Widget build(BuildContext context) {
    return MultiProvider(
      providers: [
        ChangeNotifierProvider(create: (_) => FeatureProvider()),
      ],
      child: MaterialApp.router(
        title: 'AI-DLC Flutter Starter',
        theme: appTheme,
        routerConfig: appRouter,
        debugShowCheckedModeBanner: false,
      ),
    );
  }
}
