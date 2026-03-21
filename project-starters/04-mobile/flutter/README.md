# Flutter Mobile

Cross-platform mobile application projects for the AI-DLC Framework.

## Project Types
| Folder | Description |
|--------|-------------|
| `greenfield/` | New development with Flutter 3 |
| `legacy-modernization/` | Native iOS/Android → Flutter migration |
| `digital-transformation/` | Adding mobile channel to existing systems |
| `cloud-migration/` | Migrating mobile backends to cloud |

## Greenfield Starter
A ready-to-run Flutter scaffold lives in [`greenfield/starter/`](greenfield/starter/).

```bash
cd greenfield/starter
flutter pub get
flutter run          # launch on connected device / emulator
flutter test         # run unit & widget tests
```

### Features
- Flutter 3.3+ with Dart SDK ≥ 3.3
- Material Design 3
- GoRouter for declarative navigation
- Provider for state management
- Typed HTTP client (`package:http`)
- Mocktail for test mocking
- flutter_lints for static analysis
