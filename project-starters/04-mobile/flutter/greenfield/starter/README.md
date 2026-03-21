# Flutter Starter

Material 3 Flutter application with Provider state management, go_router, and clean architecture.

## Quick Start

```bash
flutter pub get
flutter run
```

## Project Structure

```
├── pubspec.yaml
├── analysis_options.yaml         # Strict static analysis
├── lib/
│   ├── main.dart
│   ├── config/
│   │   ├── router.dart           # go_router setup
│   │   └── theme.dart            # Material 3 theme
│   └── features/
│       └── feature_list/
│           ├── feature_model.dart
│           ├── feature_provider.dart   # ChangeNotifier state
│           └── feature_list_screen.dart
└── test/
    ├── feature_list_screen_test.dart
    └── feature_model_test.dart
```

## Key Features

- **Material 3** theming
- **go_router** for declarative routing
- **Provider / ChangeNotifier** for state management
- **Configurable API URL** via `--dart-define=API_BASE_URL=...`
- **Strict analysis** (strict-casts, strict-inference, strict-raw-types)

## API URL Configuration

```bash
# Android emulator (default)
flutter run

# iOS simulator
flutter run --dart-define=API_BASE_URL=http://localhost:8000

# Custom server
flutter run --dart-define=API_BASE_URL=https://api.example.com
```

## Running Tests

```bash
flutter test
```

## Conventions

This starter follows the [AI-DLC Mobile Guide](../../../README.md).
