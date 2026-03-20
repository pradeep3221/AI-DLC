# [Project Name] - Greenfield Mobile (Flutter)

## Overview
[Brief description of the project]

**Business Objective**: [Why we're building this]
**Target Users**: [Who uses it]
**Platforms**: iOS, Android
**Success Metrics**: [How we measure success]

---

## Project Setup

### Prerequisites
- Flutter 3.13+ (`flutter --version`)
- Dart 3.0+ (included with Flutter)
- Xcode 14+ (for iOS development)
- Android Studio or Android SDK (for Android development)
- Git

### Development Environment Setup

```bash
# Clone repository
git clone [repository-url]
cd [project-name]

# Get dependencies
flutter pub get

# Generate code (if using build_runner)
flutter pub run build_runner build

# Run on connected device/emulator
flutter run

# Run tests
flutter test

# Build for release
flutter build apk      # Android
flutter build ipa      # iOS
```

### Environment Variables

Create `.env` (or use Flutter configuration):
```
API_URL=http://localhost:3000
APP_ENV=development
```

---

## Project Structure

```
lib/
├── main.dart                       # App entry point
├── config/
│   ├── routes/                     # Route definitions
│   ├── theme/                      # App theme and styling
│   └── constants/                  # App-wide constants
├── core/
│   ├── errors/                     # Error handling
│   ├── usecases/                   # Base use case classes
│   └── utils/                      # Utility functions
├── features/
│   ├── feature_a/
│   │   ├── presentation/           # UI layer
│   │   │   ├── bloc/               # Business logic (BLoC or Provider)
│   │   │   ├── pages/              # Full screens
│   │   │   └── widgets/            # Custom widgets
│   │   ├── data/
│   │   │   ├── datasources/        # API, local storage
│   │   │   ├── models/             # Data models
│   │   │   └── repositories/       # Repository implementation
│   │   └── domain/
│   │       ├── entities/           # Business entities
│   │       ├── repositories/       # Repository interfaces
│   │       └── usecases/           # Business logic
│   └── feature_b/
└── shared/
    ├── widgets/                    # Shared widgets
    └── services/                   # Shared services

test/
└── ... (mirror of lib/ structure)

assets/
├── images/                         # App images
├── icons/                          # Custom icons
└── animations/                     # Lottie animations

ios/
android/
pubspec.yaml
```

---

## Architecture

### Clean Architecture
- **Presentation**: UI and user interaction
- **Domain**: Business logic and rules
- **Data**: Data access and repositories

### State Management
[Describe: Provider, Riverpod, GetX, BLoC, etc.]

### Dependency Injection
Using GetIt:
```dart
final getIt = GetIt.instance;

void setupServiceLocator() {
  getIt.registerSingleton<FeatureRepository>(
    FeatureRepositoryImpl(getIt()),
  );
}
```

---

## Development Workflow

### Creating a New Feature

1. **Create Feature Folder Structure**
   ```bash
   mkdir -p lib/features/feature_name/{presentation,data,domain}
   ```

2. **Define Domain Layer**
   - Entity: `lib/features/feature_name/domain/entities/entity.dart`
   - Repository: `lib/features/feature_name/domain/repositories/repository.dart`
   - UseCase: `lib/features/feature_name/domain/usecases/usecase.dart`

3. **Implement Data Layer**
   - Model: `lib/features/feature_name/data/models/model.dart`
   - DataSource: `lib/features/feature_name/data/datasources/datasource.dart`
   - Repository: `lib/features/feature_name/data/repositories/repository_impl.dart`

4. **Build Presentation Layer**
   - BLoC/Provider: `lib/features/feature_name/presentation/bloc/bloc.dart`
   - Page: `lib/features/feature_name/presentation/pages/page.dart`
   - Widgets: `lib/features/feature_name/presentation/widgets/widget.dart`

5. **Write Tests**
   - Unit tests for domain and data
   - Widget tests for UI
   - Integration tests for workflows

### Code Style
- **Naming**: `PascalCase` for classes, `camelCase` for functions/variables
- **Constants**: `SCREAMING_SNAKE_CASE`
- **Files**: `snake_case`
- **Imports**: Organize by dart, package, relative

---

## BLoC Pattern (if used)

### Creating a BLoC

```dart
// Event
abstract class FeatureEvent extends Equatable {}

class FetchFeatureEvent extends FeatureEvent {
  @override
  List<Object?> get props => [];
}

// State
abstract class FeatureState extends Equatable {}

class Initial extends FeatureState {
  @override
  List<Object?> get props => [];
}

// BLoC
class FeatureBloc extends Bloc<FeatureEvent, FeatureState> {
  final FeatureRepository repository;

  FeatureBloc(this.repository) : super(Initial()) {
    on<FetchFeatureEvent>(_onFetchFeature);
  }

  Future<void> _onFetchFeature(
    FetchFeatureEvent event,
    Emitter<FeatureState> emit,
  ) async {
    // Implementation
  }
}
```

---

## Testing

### Unit Tests
**Location**: `test/features/[feature]/domain/`

```dart
void main() {
  group('GetFeatures UseCase', () {
    test('should return list of features', () async {
      // Arrange
      final mockRepository = MockFeatureRepository();
      
      // Act
      final result = await GetFeaturesUseCase(mockRepository)();
      
      // Assert
      expect(result, isA<List<Feature>>());
    });
  });
}
```

### Widget Tests
```dart
void main() {
  group('FeatureWidget', () {
    testWidgets('should display feature name', (tester) async {
      await tester.pumpWidget(
        MaterialApp(
          home: FeatureWidget(feature: feature),
        ),
      );
      
      expect(find.text('Feature Name'), findsOneWidget);
    });
  });
}
```

### Test Coverage
- Target: 80%+ coverage
- Run: `flutter test --coverage`

---

## API Integration

### HTTP Client Setup
```dart
// services/api_client.dart
import 'package:http/http.dart' as http;
import 'dart:convert';

class ApiClient {
  final String baseUrl;
  final http.Client httpClient;

  ApiClient({
    required this.baseUrl,
    http.Client? httpClient,
  }) : httpClient = httpClient ?? http.Client();

  Future<Map<String, dynamic>> get(String endpoint) async {
    final response = await httpClient.get(
      Uri.parse('$baseUrl$endpoint'),
    );
    return json.decode(response.body);
  }
}
```

### Using in Repository
```dart
class FeatureRepositoryImpl implements FeatureRepository {
  final ApiClient apiClient;

  FeatureRepositoryImpl(this.apiClient);

  @override
  Future<List<Feature>> getFeatures() async {
    final data = await apiClient.get('/api/features');
    return (data['features'] as List)
        .map((f) => Feature.fromJson(f))
        .toList();
  }
}
```

---

## Local Storage

### Using Hive
```dart
// Initialize
await Hive.initFlutter();
Hive.registerAdapter(FeatureAdapter());
final box = await Hive.openBox<Feature>('features');

// Store
await box.put('key', feature);

// Retrieve
final feature = box.get('key');
```

---

## Performance

### Targets
- **Startup Time**: < 3 seconds
- **Frame Rate**: 60 FPS (120 FPS on high-refresh displays)
- **App Size**: < 100MB
- **Memory**: Efficient usage, no leaks

### Optimization
- Use `const` constructors
- Use `ListView.builder()` for long lists
- Lazy-load images
- Avoid tight loops in UI thread
- Profile with DevTools

---

## Platform-Specific Code

### iOS-Specific Code
```dart
import 'dart:io' show Platform;

if (Platform.isIOS) {
  // iOS-specific implementation
}
```

### Android-Specific Code
```dart
if (Platform.isAndroid) {
  // Android-specific implementation
}
```

### Using Method Channels (Native Code)
```dart
const platform = MethodChannel('com.example.app/channel');

try {
  final result = await platform.invokeMethod('nativeMethod');
} catch (e) {
  print('Failed: ${e.message}');
}
```

---

## Deployment

### Android Build
```bash
flutter build apk --release          # Single APK
flutter build appbundle --release    # App Bundle
```

### iOS Build
```bash
flutter build ipa --release
# Then upload using Transporter or Xcode
```

### Configuration
- **Android**: `android/app/build.gradle`
- **iOS**: `ios/Runner.xcodeproj`

---

## Debugging

### DevTools
```bash
flutter pub global activate devtools
devtools
# Then use with: flutter run --devtools-server-uri=[url]
```

### Flutter Inspector
- Available in DevTools
- Inspect widget tree
- Check layout performance

### Dart DevTools
- Monitor performance
- Check memory usage
- Profile CPU usage

---

## Contributing

1. Create feature branch: `git checkout -b feature/feature-name`
2. Make changes
3. Run tests: `flutter test`
4. Format code: `dart format .`
5. Analyze: `flutter analyze`
6. Push and create Pull Request
7. Address review feedback
8. Merge to main

### Code Review Checklist
See [Code Review Checklist](../../../../docs/guides/code-review-checklist.md)

---

## Troubleshooting

### Device Not Found
```bash
flutter devices          # List connected devices
flutter run -d [device-id]
```

### Build Cache Issues
```bash
flutter clean
flutter pub get
flutter run
```

### Hot Reload Not Working
- Check for compile errors
- Ensure connected device still available
- Try hot restart: `r` in terminal (instead of `R` for hot reload)

---

## Resources

- [Flutter Documentation](https://flutter.dev/docs)
- [Dart Documentation](https://dart.dev/guides)
- [Flutter Best Practices](https://flutter.dev/docs/testing/best-practices)
- [Firebase for Flutter](https://firebase.google.com/docs/flutter/setup)

---

## Dependencies

Key packages used:
- **State Management**: [provider, riverpod, getx, or bloc]
- **HTTP**: http, dio, retrofit
- **Local Storage**: hive, isar, sqflite
- **DI**: get_it
- **Testing**: mocktail, mockito

See `pubspec.yaml` for complete list.

---

## Team Contacts

- **Project Lead**: [Name]
- **Mobile Architect**: [Name]
- **UI Designer**: [Name]

---

**Last Updated**: [DATE]

See also:
- [Architecture & Design](docs/architecture.md)
- [API Reference](docs/api.md)
- [Widget Library](docs/widgets.md)
