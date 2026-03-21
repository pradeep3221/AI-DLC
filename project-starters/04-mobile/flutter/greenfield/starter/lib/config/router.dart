import 'package:go_router/go_router.dart';

import '../features/feature_list/feature_list_screen.dart';

final GoRouter appRouter = GoRouter(
  initialLocation: '/',
  routes: [
    GoRoute(
      path: '/',
      builder: (context, state) => const FeatureListScreen(),
    ),
  ],
);
