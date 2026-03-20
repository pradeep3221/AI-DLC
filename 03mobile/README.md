# Mobile Projects

## Overview
This directory contains mobile projects using Flutter under the AI-DLC framework. Projects are organized by project type: Greenfield, Legacy Modernization, Digital Transformation, and Cloud Migration.

## Mobile Framework

### Flutter
**Location**: `flutter/`

Cross-platform mobile development:
- Single codebase for iOS and Android
- Fast development with hot reload
- Rich UI components
- Native performance
- Growing ecosystem

**Best For:**
- Cross-platform mobile apps
- Teams wanting code reuse
- Fast time-to-market
- Apps requiring native performance

**Tech Stack:**
- Flutter 3.13+
- Dart 3.0+
- Provider/Riverpod for state management
- Firebase for backend services
- GetIt for dependency injection

---

## Project Types

### 1. Greenfield / New Development
**Location**: `flutter/greenfield/`

Building mobile apps from scratch:
- Modern Flutter architecture
- Clean code principles
- Comprehensive testing
- Responsive design
- Performance optimization

**Common Use Cases:**
- New mobile apps
- Startups
- MVP requirements
- Cross-platform launch

**Architecture Pattern:**
- Clean architecture with layers
- Repository pattern for data
- BLoC or Provider for state management
- Dependency injection

---

### 2. Legacy Modernization & Maintenance
**Location**: `flutter/legacy-modernization/`

Updating existing mobile apps:
- Gradual refactoring
- Performance improvements
- Modern Flutter best practices
- Testing implementation
- Technical debt reduction

**Common Use Cases:**
- Native to Flutter migration
- Performance optimization
- Adding new features to legacy apps
- Framework version upgrades

**Considerations:**
- Backward compatibility
- User data preservation
- Gradual rollout strategies
- Performance during migration

---

### 3. Digital Transformation Projects
**Location**: `flutter/digital-transformation/`

Enabling mobile business capabilities:
- Process automation apps
- Real-time collaboration features
- Advanced data visualization
- Offline-first architectures
- Push notification systems

**Common Use Cases:**
- Field operations apps
- Customer engagement apps
- Real-time dashboards
- Mobile workplace solutions

**Tech Enhancements:**
- WebSocket for real-time data
- Local caching with Hive/Isar
- Background processing
- Advanced gestures and animations

---

### 4. Cloud Migration & Optimization
**Location**: `flutter/cloud-migration/`

Moving to cloud backends:
- Cloud service integration (Firebase, AWS, Azure)
- API-driven architecture
- Secure authentication
- Efficient data sync
- Cost optimization

**Common Use Cases:**
- Migrating from on-premises to cloud
- Scaling backend infrastructure
- Multi-tenant support
- Global deployment

**Tech Stack:**
- Firebase (Firestore, Realtime Database, Auth)
- AWS Amplify / AWS AppSync
- Azure Mobile Apps
- REST/GraphQL APIs

---

## Getting Started

### Setup Development Environment
```bash
# Install Flutter SDK
# Then navigate to your project type
cd flutter/[project-type]/

# Follow project-specific README
cat README.md
```

### Development Workflow
1. Start with Mob Elaboration for requirements
2. Design app architecture and screens
3. Plan feature implementation in Bolts
4. Execute development sprints
5. Test on physical devices

---

## Flutter AI-DLC Best Practices

### Code Architecture
- **Clean Architecture**: Separation of concerns
- **Dependency Injection**: GetIt for service location
- **Repository Pattern**: Abstract data sources
- **State Management**: Provider or Riverpod
- **BLoC Pattern**: Business Logic Component (alternative to Provider)

### Code Standards
- **Dart Style Guide**: Follow official conventions
- **Linting**: Lint rules in analysis_options.yaml
- **Formatting**: dartfmt for consistent formatting
- **Naming**: Clear, descriptive names
- **Documentation**: Dartdoc comments for public APIs

### Testing Strategy
- **Unit Tests**: Business logic and utilities, 80%+ coverage
- **Widget Tests**: UI component behavior
- **Integration Tests**: Full app workflows
- **Performance Tests**: Frame rates and memory usage
- **Golden Tests**: UI consistency

### Performance Targets
- **Startup Time**: < 3 seconds on real devices
- **Frame Rate**: 60 FPS (120 FPS on high-refresh displays)
- **Memory**: Minimal memory footprint
- **App Size**: Keep under 100MB for download
- **Battery**: Efficient battery usage

---

## Flutter Project Structure

```
mobile/flutter/[project-type]/[app-name]/
├── lib/
│   ├── main.dart                   # App entry point
│   ├── config/                     # App configuration
│   │   ├── routes/                 # Route definitions
│   │   ├── theme/                  # App theme
│   │   └── constants/              # App constants
│   ├── core/
│   │   ├── errors/                 # Error handling
│   │   ├── usecases/               # Use cases (Clean Architecture)
│   │   └── utils/                  # Utility functions
│   ├── data/
│   │   ├── datasources/            # API and local data sources
│   │   ├── models/                 # Data models
│   │   └── repositories/           # Repository implementations
│   ├── domain/
│   │   ├── entities/               # Domain entities
│   │   ├── repositories/           # Repository interfaces
│   │   └── usecases/               # Business use cases
│   ├── features/
│   │   ├── feature_a/
│   │   │   ├── presentation/       # UI layer
│   │   │   │   ├── bloc/           # BLoC or Provider
│   │   │   │   ├── pages/          # Full screens
│   │   │   │   └── widgets/        # Custom widgets
│   │   │   ├── data/               # Feature data layer
│   │   │   └── domain/             # Feature domain layer
│   │   └── feature_b/
│   └── shared/
│       ├── widgets/                # Shared widgets
│       └── services/               # Shared services
├── test/
│   ├── unit/                       # Unit tests
│   ├── widget/                     # Widget tests
│   └── integration/                # Integration tests
├── assets/
│   ├── images/                     # App images
│   ├── icons/                      # App icons
│   ├── animations/                 # Lottie animations
│   └── fonts/                      # Custom fonts
├── docs/
│   ├── architecture.md             # Architecture documentation
│   ├── features.md                 # Feature documentation
│   └── setup.md                    # Development setup
├── pubspec.yaml                    # Package dependencies
├── pubspec.lock
├── analysis_options.yaml            # Lint rules
├── android/                        # Android-specific code
├── ios/                            # iOS-specific code
└── README.md
```

---

## Mob Elaboration Focus for Mobile

**Key Topics:**
- User workflows and navigation
- Screen design and layout
- Offline-first strategy
- Data synchronization approach
- Performance and responsiveness
- Platform-specific considerations
- Push notification strategy
- App permission requirements

**Outputs:**
- Wireframes/mockups
- Navigation flow documentation
- API contract definitions
- Data model diagrams
- Performance requirements

---

## Bolt Sprint Deliverables

**Typical Sprint Produces:**
- Feature screens/widgets
- Business logic (BLoC/Provider)
- Data layer implementation
- Comprehensive tests
- Platform-specific code
- Documentation

---

## State Management Options

### Provider (Recommended for most projects)
```dart
// Simple and powerful
// Good learning curve
// Excellent performance
```

### Riverpod (Advanced alternative)
```dart
// More type-safe than Provider
// Better testing support
// More complex API
```

### GetX (Batteries-included)
```dart
// All-in-one solution
// Includes routing, state, DI
// Opinionated approach
```

---

## Integration Patterns

### Firebase Integration
- User authentication
- Real-time database
- Cloud Firestore
- Cloud Functions
- Push notifications

### REST API Integration
- HTTP client setup with Dio
- Request/response models
- Error handling
- Timeout configuration
- Retry logic

### Local Storage
- SharedPreferences for simple data
- Hive for complex objects
- Isar for relational data
- SQLite when needed

---

## Platform-Specific Considerations

### iOS
- Safe area handling
- Custom fonts
- Native push notifications
- App Store requirements
- Xcode build settings

### Android
- Material design compliance
- System navigation
- Firebase Cloud Messaging
- Play Store requirements
- ProGuard configuration

---

## Tools & Technologies

| Purpose | Tool | Notes |
|---------|------|-------|
| **State Management** | Provider / Riverpod | Recommended alternatives |
| **Dependency Injection** | GetIt | Service locator pattern |
| **API Client** | Dio | HTTP client |
| **Local Storage** | Hive / Isar | Database options |
| **Testing** | Mocktail / Mockito | Mocking libraries |
| **Firebase** | firebase_core | Backend services |
| **Navigation** | Go Router | Modern routing |
| **Linting** | Lint | Dart lint rules |

---

## Testing Checklist

- [ ] Unit test coverage 80%+
- [ ] Widget tests for all screens
- [ ] Integration tests for critical flows
- [ ] Test on multiple devices
- [ ] Performance profiling done
- [ ] Memory leak testing
- [ ] Golden file tests created
- [ ] E2E test scenarios documented

---

## Performance Optimization

- **Code Split**: Lazy load features
- **Image Optimization**: Proper sizing and caching
- **Widget Tree**: Avoid rebuild cascades
- **Async Operations**: Proper Future handling
- **Memory Management**: Dispose resources properly
- **Build Optimization**: Use const constructors

---

## Resources

- [Flutter Documentation](https://flutter.dev/docs)
- [Dart Language](https://dart.dev)
- [Flutter Best Practices](https://flutter.dev/docs/testing/best-practices)
- [Firebase for Flutter](https://firebase.google.com/docs/flutter/setup)
- [Clean Architecture in Flutter](https://resocoder.com/flutter-clean-architecture)

---

## Quick Links

- [Mob Elaboration Template](../../templates/mob-elaboration-template.md)
- [Bolt Sprint Template](../../templates/bolt-sprint-template.md)
- [Framework Principles](../../docs/framework/ai-dlc-principles.md)

---

**Ready to start?** Choose your project type and begin building!
