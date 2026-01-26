# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Added
- Initial release of EightBot.Maui.Badger for .NET MAUI
- Cross-platform support for Android, iOS, MacCatalyst, and Windows
- Badge text with customizable colors (background, text, border)
- Badge positioning options (TopRight, TopLeft, TopCenter, BottomRight, BottomLeft, BottomCenter, Center)
- Badge shape options (Circle, Rounded, Square)
- Badge animations (Scale, Bounce, Fade, Pulse)
- Auto-hide option when badge text is empty or "0"
- Bindable properties for reactive updates
- `.UseBadger()` extension method for easy setup
- Sample application demonstrating all features
- CI/CD pipeline with GitHub Actions
- NuGet package publishing workflow

### Migration from Xamarin.Forms Tab Badge
- Migrated from Xamarin.Forms renderer pattern to MAUI handler decoration
- Updated namespace from `Plugin.Badge` to `EightBot.Maui.Badger`
- Uses handler `PropertyMapper` instead of custom renderers
- Single multi-targeted project instead of separate platform projects

### Platform-Specific Notes

#### Android
- Uses Material Design `BadgeDrawable` for native badge rendering
- Supports both `TabLayout` and `BottomNavigationView`
- Added ViewPager2 support with deferred badge updates

#### iOS / MacCatalyst
- Uses native `UITabBarItem.BadgeValue` for simple badges
- Custom badge view traversal for animations
- Supports iOS 15+ badge color customization

#### Windows
- Uses WinUI 3 `InfoBadge` control (pending implementation)
- Follows Fluent Design guidelines

## [1.0.0] - TBD

Initial public release.

---

[Unreleased]: https://github.com/TheEightBot/EightBot.Maui.Badger/compare/v1.0.0...HEAD
[1.0.0]: https://github.com/TheEightBot/EightBot.Maui.Badger/releases/tag/v1.0.0
