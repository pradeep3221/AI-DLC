import 'package:flutter/material.dart';
import 'package:provider/provider.dart';

import 'feature_provider.dart';

/// Displays the list of features fetched from the backend.
class FeatureListScreen extends StatefulWidget {
  const FeatureListScreen({super.key});

  @override
  State<FeatureListScreen> createState() => _FeatureListScreenState();
}

class _FeatureListScreenState extends State<FeatureListScreen> {
  @override
  void initState() {
    super.initState();
    // Trigger load after the first frame so Provider context is available.
    WidgetsBinding.instance.addPostFrameCallback((_) {
      context.read<FeatureProvider>().loadFeatures();
    });
  }

  @override
  Widget build(BuildContext context) {
    final provider = context.watch<FeatureProvider>();

    return Scaffold(
      appBar: AppBar(title: const Text('AI-DLC Flutter Starter')),
      body: _buildBody(provider),
    );
  }

  Widget _buildBody(FeatureProvider provider) {
    if (provider.isLoading) {
      return const Center(child: CircularProgressIndicator());
    }
    if (provider.error != null) {
      return Center(child: Text('Error: ${provider.error}'));
    }
    if (provider.features.isEmpty) {
      return const Center(child: Text('No features found.'));
    }
    return ListView.builder(
      itemCount: provider.features.length,
      itemBuilder: (context, index) {
        final feature = provider.features[index];
        return ListTile(
          title: Text(feature.name),
          subtitle: Text(feature.description),
        );
      },
    );
  }
}
