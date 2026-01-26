# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Added
- Initial release of EightBot.Maui.Badger for .NET MAUI
- Cross-platform support for Android and iOS
- Badge text with customizable colors (background and text)
- Auto-hide option when badge text is empty or "0"
- Bindable properties for reactive updates
- `.UseBadger()` extension method for easy setup
- Sample application demonstrating features
- CI/CD pipeline with GitHub Actions
- NuGet package publishing workflow

### Platform-Specific Notes

#### Android
- Uses Material Design `BadgeDrawable` for native badge rendering
- Supports both `TabLayout` and `BottomNavigationView`
- ViewPager2 support with deferred badge updates

#### iOS
- Uses native `UITabBarItem.BadgeValue` for badge rendering
- Supports iOS 15+ badge color customization

#### MacCatalyst
- Not currently supported due to MAUI TabbedRenderer bug in iOS 18+

#### Windows
- Windows support is planned for a future release

## [1.0.0] - TBD

Initial public release.

---

[Unreleased]: https://github.com/TheEightBot/EightBot.Maui.Badger/compare/v1.0.0...HEAD
[1.0.0]: https://github.com/TheEightBot/EightBot.Maui.Badger/releases/tag/v1.0.0
