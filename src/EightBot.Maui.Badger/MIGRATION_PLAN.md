# EightBot.Maui.Badger - Migration Plan

## Overview

This document outlines the comprehensive plan for migrating the [Xamarin.Forms Tab Badge library](https://github.com/xabre/xamarin-forms-tab-badge) to .NET MAUI, with enhanced features inspired by popular Flutter badge libraries.

### Target Platforms
- ✅ Android
- ✅ iOS
- ✅ MacCatalyst
- ✅ Windows (new platform support)

---

## Table of Contents

1. [Git Workflow](#git-workflow)
2. [Migration Checklist](#migration-checklist)
3. [Architecture Overview](#architecture-overview)
4. [API Design](#api-design)
5. [Platform Implementation Details](#platform-implementation-details)
6. [Sample Application](#sample-application)
7. [CI/CD Pipeline](#cicd-pipeline)
8. [Flutter Feature Inspiration](#flutter-feature-inspiration)

---

## Git Workflow

### Branch Strategy

Each phase will be developed on a dedicated feature branch created from `develop`. Upon completion and approval, changes will be merged back to `develop`.

| Phase | Branch Name |
|-------|-------------|
| Phase 1: Research & Architecture | `feature/phase-1-research-architecture` |
| Phase 2: Core Library | `feature/phase-2-core-library` |
| Phase 3: Android Implementation | `feature/phase-3-android` |
| Phase 4: iOS Implementation | `feature/phase-4-ios` |
| Phase 5: MacCatalyst Implementation | `feature/phase-5-maccatalyst` |
| Phase 6: Windows Implementation | `feature/phase-6-windows` |
| Phase 7: Shell Support | `feature/phase-7-shell-support` |
| Phase 8: Sample Application | `feature/phase-8-sample-app` |
| Phase 9: Testing | `feature/phase-9-testing` |
| Phase 10: CI/CD Pipeline | `feature/phase-10-cicd` |
| Phase 11: Documentation & Release | `feature/phase-11-docs-release` |

### Workflow Process

1. **Start Phase**: Create feature branch from `develop`
   ```bash
   git checkout develop
   git pull origin develop
   git checkout -b feature/phase-X-name
   ```

2. **During Development**: Commit changes regularly
   ```bash
   git add .
   git commit -m "Phase X: description of changes"
   ```

3. **Complete Phase**: Push branch and request approval
   ```bash
   git push origin feature/phase-X-name
   ```

4. **After Approval**: Merge to develop
   ```bash
   git checkout develop
   git merge --no-ff feature/phase-X-name -m "Merge Phase X: description"
   git push origin develop
   ```

5. **Cleanup**: Delete feature branch (optional)
   ```bash
   git branch -d feature/phase-X-name
   git push origin --delete feature/phase-X-name
   ```

### Release Process

When all phases are complete:
1. Create release branch from `develop`
2. Final testing and version bump
3. Merge to `main` with version tag
4. Publish to NuGet

---

## Migration Checklist

### Phase 1: Research & Architecture
- [x] Analyze original Xamarin.Forms Tab Badge library architecture
  - [x] Document attached properties (`TabBadge.BadgeText`, `BadgeColor`, `BadgeTextColor`, `BadgeFont`, `BadgeMargin`)
  - [x] Document Android renderer approach (custom `TabLayout` badge views)
  - [x] Document iOS renderer approach (`UITabBarItem.BadgeValue` + custom drawing)
  - [x] Identify deprecated APIs and breaking changes
- [x] Research MAUI handler architecture
  - [x] Understand `TabbedPage` handler (`TabbedViewHandler`)
  - [x] Map renderer patterns to handler patterns
  - [x] Research property mapper and command mapper patterns
- [x] Research Flutter badge libraries for feature inspiration
  - [x] `badges` package - animations, positioning, shapes
  - [x] `flutter_app_badger` - app icon badges
  - [x] Identify features to add: animations, shapes, gradients, borders

### Phase 2: Core Library Implementation
- [x] Create shared attached properties
  - [x] `TabBadge.BadgeText` (string)
  - [x] `TabBadge.BadgeColor` (Color)
  - [x] `TabBadge.BadgeTextColor` (Color)
  - [x] `TabBadge.BadgeFont` (Font)
  - [x] `TabBadge.BadgePosition` (enum: TopRight, TopLeft, Center, etc.)
  - [x] `TabBadge.BadgeMargin` (Thickness)
  - [x] **New:** `TabBadge.BadgeShape` (enum: Circle, Rounded, Square)
  - [x] **New:** `TabBadge.BadgeAnimation` (enum: None, Pulse, Scale, Bounce)
  - [x] **New:** `TabBadge.BadgeBorderColor` (Color)
  - [x] **New:** `TabBadge.BadgeBorderWidth` (double)
  - [x] **New:** `TabBadge.AutoHide` (bool) - auto-hide when text is empty or "0"
- [x] Create badge view model/data class (`BadgeSettings`)
- [x] Create MAUI app builder extension method (`.UseBadger()`)

### Phase 3: Android Implementation
- [x] Create Android platform handler/decorator
  - [x] Hook into `TabbedViewHandler` using `ModifyMapping`
  - [x] Support `TabLayout` (Material Design)
  - [x] Support `BottomNavigationView` (Material Design 3)
- [x] Implement badge rendering
  - [x] Use `BadgeDrawable` from Material Components
  - [x] Handle dynamic badge text updates
  - [x] Implement color/font customization
  - [x] Support numeric and text badges
- [x] Implement animations using Android `Animator` APIs
  - [x] Scale animation with OvershootInterpolator
  - [x] Bounce animation with keyframes
  - [x] Fade animation
  - [x] Pulse (continuous) animation
- [x] Handle lifecycle events (Loaded, Appearing)
- [x] Subscribe to PageAddedToTabbedPage for initial load

### Phase 4: iOS Implementation
- [x] Create iOS platform handler/decorator
  - [x] Hook into `TabbedViewHandler` for iOS
  - [x] Access `UITabBar` and `UITabBarItem`
- [x] Implement badge rendering
  - [x] Use `UITabBarItem.BadgeValue` for simple cases
  - [x] Find badge view in hierarchy for animations
  - [x] Handle dynamic badge updates via event subscription
- [x] Implement custom colors (iOS 10+ native BadgeColor)
- [x] Implement font customization with weight support
- [x] Implement animations using `UIView.Animate` and `CAAnimation`
  - [x] Scale animation (appear/disappear)
  - [x] Bounce animation (spring effect)
  - [x] Fade animation (alpha transitions)
  - [x] Pulse animation (continuous breathing effect)
  - [x] Pop animation (update feedback)

### Phase 5: MacCatalyst Implementation
- [x] Adapt iOS implementation for MacCatalyst
  - [x] Handle Catalyst-specific `UITabBar` differences
  - [x] Shared implementation with iOS (same UIKit codebase)
- [x] Full animation support (same as iOS)
- [ ] Test with iPad multitasking/window modes
- [ ] Verify touch/mouse interaction compatibility

### Phase 6: Windows Implementation (New Platform)
- [ ] Create Windows platform handler
  - [ ] Hook into WinUI 3 `TabbedViewHandler`
  - [ ] Access `NavigationView` or tab control
- [ ] Implement badge using `InfoBadge` control (WinUI 3)
- [ ] Handle Fluent Design styling

### Phase 7: Shell Support (Enhanced Feature)
- [ ] Research Shell `TabBar` internals on each platform
- [ ] Create Shell-compatible attached properties
- [ ] Implement platform-specific Shell tab badge rendering
  - [ ] Android: Shell uses `BottomNavigationView`
  - [ ] iOS: Shell uses custom `UITabBarController`
  - [ ] MacCatalyst: Shell tab bar handling

### Phase 8: Sample Application
- [x] Create new MAUI sample project (`EightBot.Maui.Badger.Sample`)
  - [x] Used `dotnet new maui` template
  - [x] Add reference to badge library
  - [x] Configure `.UseBadger()` in `MauiProgram.cs`
- [x] Create demo pages
  - [x] Basic badge usage (text, colors)
  - [x] Dynamic badge updates (counter, notifications)
  - [x] Animation showcase (Scale, Pulse, Bounce)
  - [ ] Different badge shapes/positions
  - [ ] Shell TabBar demo
  - [x] TabbedPage demo (BadgeDemoTabbedPage)
- [ ] Add README with screenshots and GIFs
- [x] Added global.json for SDK version pinning

### Phase 9: Testing
- [ ] Unit tests for attached properties
- [ ] Unit tests for badge data models
- [ ] Device tests (UI tests) for each platform
  - [ ] Android emulator tests
  - [ ] iOS simulator tests
  - [ ] MacCatalyst tests
  - [ ] Windows tests
- [ ] Manual testing checklist
  - [ ] Tab switching with badges
  - [ ] Dynamic badge updates
  - [ ] Theme/dark mode changes
  - [ ] Device rotation
  - [ ] Accessibility (VoiceOver/TalkBack)

### Phase 10: CI/CD Pipeline
- [ ] Create GitHub Actions workflow
  - [ ] Trigger on push to `main`, `develop`, and PRs
  - [ ] Trigger on version tags (`v*`)
- [ ] Build jobs
  - [ ] Build for Android (ubuntu-latest)
  - [ ] Build for iOS/MacCatalyst (macos-latest)
  - [ ] Build for Windows (windows-latest)
- [ ] Test jobs
  - [ ] Run unit tests
  - [ ] Run device tests (optional)
- [ ] Pack NuGet package
  - [ ] Set version from tag or build number
  - [ ] Include symbols and source link
- [ ] Publish jobs
  - [ ] Push to GitHub Packages
  - [ ] Push to NuGet.org (on release tags)
  - [ ] Create GitHub Release with changelog

### Phase 11: Documentation & Release
- [ ] Update README.md
  - [ ] Installation instructions
  - [ ] Usage examples with code
  - [ ] API reference table
  - [ ] Platform support matrix
  - [ ] Screenshots/GIFs
- [ ] Add CHANGELOG.md
- [ ] Add CONTRIBUTING.md
- [ ] Add LICENSE file (MIT)
- [ ] Create NuGet package metadata
  - [ ] Package icon
  - [ ] Description
  - [ ] Tags

---

## Architecture Overview

### Xamarin.Forms vs MAUI Approach

| Aspect | Xamarin.Forms Approach | MAUI Approach |
|--------|------------------------|---------------|
| **Customization Entry Point** | Custom Renderer inheriting from `TabbedPageRenderer` | Handler decoration via `ConfigureMauiHandlers` with property mappers |
| **Property Binding** | Attached properties + `OnAttachedPropertyChanged` in renderer | Attached properties + `PropertyMapper` in handler |
| **Platform Views** | Accessed via `Control` property | Accessed via `PlatformView` property |
| **Initialization** | `ExportRenderer` attribute | `AddHandler<TView, THandler>()` or mapper modification |
| **Multi-targeting** | Separate platform projects | Single project with `Platforms/` folders |

### Handler Integration Strategy

We will use **Handler Decoration** (Option B) for maintainability:

```csharp
// Handler Decoration Pattern
TabbedViewHandler.Mapper.AppendToMapping("TabBadge", (handler, view) =>
{
    // Add badge functionality without replacing handler
    UpdateBadges(handler, view);
});
```

**Benefits:**
- Works with MAUI updates without breaking
- Cleaner separation of concerns
- Non-invasive to the MAUI framework
- Easier to maintain

### Project Structure

```
EightBot.Maui.Badger/
├── EightBot.Maui.Badger/
│   ├── TabBadge.cs                    # Attached properties (shared)
│   ├── BadgePosition.cs               # Position enum
│   ├── BadgeShape.cs                  # Shape enum
│   ├── BadgeAnimation.cs              # Animation enum
│   ├── MauiAppBuilderExtensions.cs    # .UseBadger() extension
│   ├── Platforms/
│   │   ├── Android/
│   │   │   ├── BadgeHelper.cs         # Android badge rendering
│   │   │   └── BadgeView.cs           # Custom badge view
│   │   ├── iOS/
│   │   │   ├── BadgeHelper.cs         # iOS badge rendering
│   │   │   └── UITabBarBadgeExtensions.cs
│   │   ├── MacCatalyst/
│   │   │   ├── BadgeHelper.cs         # MacCatalyst badge rendering
│   │   │   └── UITabBarBadgeExtensions.cs
│   │   └── Windows/
│   │       └── BadgeHelper.cs         # Windows badge rendering
│   └── EightBot.Maui.Badger.csproj
├── EightBot.Maui.Badger.Sample/
│   ├── MauiProgram.cs
│   ├── MainPage.xaml
│   ├── Pages/
│   │   ├── BasicBadgePage.xaml
│   │   ├── AnimatedBadgePage.xaml
│   │   └── ShellBadgePage.xaml
│   └── EightBot.Maui.Badger.Sample.csproj
├── EightBot.Maui.Badger.Tests/
│   └── EightBot.Maui.Badger.Tests.csproj
├── .github/
│   └── workflows/
│       └── build.yml
├── README.md
├── CHANGELOG.md
├── LICENSE
└── EightBot.Maui.Badger.sln
```

---

## API Design

### Attached Properties

```csharp
namespace EightBot.Maui.Badger;

public static class TabBadge
{
    // Text & Visibility
    public static readonly BindableProperty BadgeTextProperty;
    
    // Colors
    public static readonly BindableProperty BadgeColorProperty;
    public static readonly BindableProperty BadgeTextColorProperty;
    public static readonly BindableProperty BadgeBorderColorProperty;
    
    // Styling
    public static readonly BindableProperty BadgeFontProperty;
    public static readonly BindableProperty BadgeBorderWidthProperty;
    public static readonly BindableProperty BadgeMarginProperty;
    
    // Position & Shape (New)
    public static readonly BindableProperty BadgePositionProperty;
    public static readonly BindableProperty BadgeShapeProperty;
    
    // Animation (New)
    public static readonly BindableProperty BadgeAnimationProperty;
}
```

### Enums

```csharp
public enum BadgePosition
{
    TopRight,      // Default
    TopLeft,
    TopCenter,
    BottomRight,
    BottomLeft,
    BottomCenter,
    Center
}

public enum BadgeShape
{
    Circle,        // Default for single character
    Rounded,       // Default for multiple characters
    Square
}

public enum BadgeAnimation
{
    None,          // Default
    Pulse,
    Scale,
    Bounce,
    Fade
}
```

### Usage Examples

```xml
<!-- XAML Usage -->
<TabbedPage xmlns:badger="clr-namespace:EightBot.Maui.Badger;assembly=EightBot.Maui.Badger">
    <ContentPage Title="Home"
                 badger:TabBadge.BadgeText="5"
                 badger:TabBadge.BadgeColor="Red"
                 badger:TabBadge.BadgeTextColor="White"
                 badger:TabBadge.BadgePosition="TopRight"
                 badger:TabBadge.BadgeAnimation="Pulse">
        <!-- Page content -->
    </ContentPage>
    
    <ContentPage Title="Messages"
                 badger:TabBadge.BadgeText="{Binding UnreadCount}"
                 badger:TabBadge.BadgeColor="#FF5722">
        <!-- Page content -->
    </ContentPage>
</TabbedPage>
```

```csharp
// C# Usage
using EightBot.Maui.Badger;

// Set badge on a page
TabBadge.SetBadgeText(myPage, "99+");
TabBadge.SetBadgeColor(myPage, Colors.Red);
TabBadge.SetBadgeAnimation(myPage, BadgeAnimation.Pulse);

// Clear badge
TabBadge.SetBadgeText(myPage, null);
```

### Builder Extension

```csharp
// MauiProgram.cs
public static MauiApp CreateMauiApp()
{
    var builder = MauiApp.CreateBuilder();
    builder
        .UseMauiApp<App>()
        .UseBadger();  // Register badge handlers
    
    return builder.Build();
}
```

---

## Platform Implementation Details

### Android

**Target Components:**
- `TabLayout` (for traditional Material Design tabs)
- `BottomNavigationView` (for Material Design 3)

**Implementation Approach:**
```csharp
// Android Badge Helper
public static class BadgeHelper
{
    public static void UpdateBadge(TabLayout.Tab tab, string text, Color backgroundColor, Color textColor)
    {
        // Option 1: Use BadgeDrawable (API 28+)
        var badgeDrawable = tab.OrCreateBadge;
        badgeDrawable.Number = int.TryParse(text, out var num) ? num : 0;
        badgeDrawable.BackgroundColor = backgroundColor.ToPlatform();
        badgeDrawable.BadgeTextColor = textColor.ToPlatform();
        
        // Option 2: Custom View overlay for full control
        // Attach custom badge view as overlay
    }
}
```

### iOS / MacCatalyst

**Target Components:**
- `UITabBar`
- `UITabBarItem`

**Implementation Approach:**
```csharp
// iOS Badge Helper
public static class BadgeHelper
{
    public static void UpdateBadge(UITabBarItem item, string text, UIColor backgroundColor, UIColor textColor)
    {
        // Use native BadgeValue for simple text
        item.BadgeValue = text;
        
        // Use BadgeColor for background (iOS 10+)
        item.BadgeColor = backgroundColor;
        
        // For text color and advanced styling, use custom CALayer
        if (textColor != null)
        {
            // Find badge view and apply custom text color
            ApplyCustomBadgeStyle(item, textColor);
        }
    }
}
```

### Windows

**Target Components:**
- `NavigationView` (Shell/TabbedPage)
- `InfoBadge` control (WinUI 3)

**Implementation Approach:**
```csharp
// Windows Badge Helper
public static class BadgeHelper
{
    public static void UpdateBadge(NavigationViewItem item, string text, Color backgroundColor)
    {
        var badge = new InfoBadge
        {
            Value = int.TryParse(text, out var num) ? num : 0,
            Style = CreateBadgeStyle(backgroundColor)
        };
        item.InfoBadge = badge;
    }
}
```

---

## Sample Application

### Sample App Structure

```
EightBot.Maui.Badger.Sample/
├── MauiProgram.cs
├── App.xaml / App.xaml.cs
├── AppShell.xaml / AppShell.xaml.cs
├── MainPage.xaml / MainPage.xaml.cs
├── Pages/
│   ├── TabbedPageDemo.xaml           # TabbedPage with badges
│   ├── ShellDemo.xaml                 # Shell TabBar with badges
│   ├── DynamicBadgePage.xaml          # Real-time updates
│   ├── AnimationShowcase.xaml         # All animation types
│   ├── StyleShowcase.xaml             # Shapes, colors, positions
│   └── NotificationSimulator.xaml     # Real-world use case
└── ViewModels/
    ├── DynamicBadgeViewModel.cs
    └── NotificationViewModel.cs
```

### Demo Scenarios

1. **Basic Badge**: Static text and colors
2. **Dynamic Updates**: Counter increments, notification simulation
3. **Animations**: Pulse for new items, scale on update, fade on clear
4. **Styling**: Different shapes, positions, border styles
5. **Shell Integration**: Badges on Shell TabBar
6. **Real-world**: Notification center with categories and counts

---

## CI/CD Pipeline

### GitHub Actions Workflow

```yaml
# .github/workflows/build.yml
name: Build and Publish

on:
  push:
    branches: [main, develop]
    tags: ['v*']
  pull_request:
    branches: [main]

env:
  DOTNET_VERSION: '9.0.x'
  
jobs:
  build-android:
    runs-on: ubuntu-latest
    steps:
      - name: Checkout
        uses: actions/checkout@v4
        
      - name: Setup .NET
        uses: actions/setup-dotnet@v4
        with:
          dotnet-version: ${{ env.DOTNET_VERSION }}
          
      - name: Install MAUI Workload
        run: dotnet workload install maui-android
        
      - name: Restore
        run: dotnet restore
        
      - name: Build Android
        run: dotnet build -c Release -f net9.0-android --no-restore
        
      - name: Run Tests
        run: dotnet test --no-build -c Release

  build-apple:
    runs-on: macos-latest
    steps:
      - name: Checkout
        uses: actions/checkout@v4
        
      - name: Setup .NET
        uses: actions/setup-dotnet@v4
        with:
          dotnet-version: ${{ env.DOTNET_VERSION }}
          
      - name: Install MAUI Workloads
        run: dotnet workload install maui-ios maui-maccatalyst
        
      - name: Restore
        run: dotnet restore
        
      - name: Build iOS
        run: dotnet build -c Release -f net9.0-ios --no-restore
        
      - name: Build MacCatalyst
        run: dotnet build -c Release -f net9.0-maccatalyst --no-restore

  build-windows:
    runs-on: windows-latest
    steps:
      - name: Checkout
        uses: actions/checkout@v4
        
      - name: Setup .NET
        uses: actions/setup-dotnet@v4
        with:
          dotnet-version: ${{ env.DOTNET_VERSION }}
          
      - name: Install MAUI Workload
        run: dotnet workload install maui-windows
        
      - name: Restore
        run: dotnet restore
        
      - name: Build Windows
        run: dotnet build -c Release -f net9.0-windows10.0.19041.0 --no-restore

  pack:
    needs: [build-android, build-apple, build-windows]
    runs-on: ubuntu-latest
    steps:
      - name: Checkout
        uses: actions/checkout@v4
        
      - name: Setup .NET
        uses: actions/setup-dotnet@v4
        with:
          dotnet-version: ${{ env.DOTNET_VERSION }}
          
      - name: Determine Version
        id: version
        run: |
          if [[ $GITHUB_REF == refs/tags/v* ]]; then
            echo "VERSION=${GITHUB_REF#refs/tags/v}" >> $GITHUB_OUTPUT
          else
            echo "VERSION=0.0.1-preview.${{ github.run_number }}" >> $GITHUB_OUTPUT
          fi
          
      - name: Pack NuGet
        run: |
          dotnet pack src/EightBot.Maui.Badger/EightBot.Maui.Badger/EightBot.Maui.Badger.csproj \
            -c Release \
            -o ./artifacts \
            -p:PackageVersion=${{ steps.version.outputs.VERSION }} \
            -p:ContinuousIntegrationBuild=true
            
      - name: Upload Artifact
        uses: actions/upload-artifact@v4
        with:
          name: nuget-package
          path: ./artifacts/*.nupkg

  publish-github:
    needs: pack
    if: github.event_name == 'push' && (github.ref == 'refs/heads/main' || startsWith(github.ref, 'refs/tags/v'))
    runs-on: ubuntu-latest
    permissions:
      packages: write
    steps:
      - name: Download Artifact
        uses: actions/download-artifact@v4
        with:
          name: nuget-package
          path: ./artifacts
          
      - name: Setup .NET
        uses: actions/setup-dotnet@v4
        with:
          dotnet-version: ${{ env.DOTNET_VERSION }}
          
      - name: Push to GitHub Packages
        run: |
          dotnet nuget push ./artifacts/*.nupkg \
            --source "https://nuget.pkg.github.com/${{ github.repository_owner }}/index.json" \
            --api-key ${{ secrets.GITHUB_TOKEN }} \
            --skip-duplicate

  publish-nuget:
    needs: pack
    if: startsWith(github.ref, 'refs/tags/v')
    runs-on: ubuntu-latest
    steps:
      - name: Download Artifact
        uses: actions/download-artifact@v4
        with:
          name: nuget-package
          path: ./artifacts
          
      - name: Setup .NET
        uses: actions/setup-dotnet@v4
        with:
          dotnet-version: ${{ env.DOTNET_VERSION }}
          
      - name: Push to NuGet.org
        run: |
          dotnet nuget push ./artifacts/*.nupkg \
            --source https://api.nuget.org/v3/index.json \
            --api-key ${{ secrets.NUGET_API_KEY }} \
            --skip-duplicate

  release:
    needs: [publish-github, publish-nuget]
    if: startsWith(github.ref, 'refs/tags/v')
    runs-on: ubuntu-latest
    permissions:
      contents: write
    steps:
      - name: Checkout
        uses: actions/checkout@v4
        
      - name: Download Artifact
        uses: actions/download-artifact@v4
        with:
          name: nuget-package
          path: ./artifacts
          
      - name: Create GitHub Release
        uses: softprops/action-gh-release@v1
        with:
          files: ./artifacts/*.nupkg
          generate_release_notes: true
          draft: false
          prerelease: ${{ contains(github.ref, '-') }}
```

### Required Secrets

| Secret | Description |
|--------|-------------|
| `GITHUB_TOKEN` | Automatically provided, used for GitHub Packages |
| `NUGET_API_KEY` | NuGet.org API key for publishing releases |

---

## Flutter Feature Inspiration

### Research Summary

| Flutter Package | Feature | Implementation Priority |
|-----------------|---------|------------------------|
| `badges` | Position (topStart, topEnd, bottomStart, bottomEnd) | ✅ High - `BadgePosition` enum |
| `badges` | Animation (pulse, fade, scale, slide) | ✅ High - `BadgeAnimation` enum |
| `badges` | Custom shape (circle, square, rounded) | ✅ High - `BadgeShape` enum |
| `badges` | Gradient background | ⚠️ Low - Complex implementation |
| `badges` | Border/stroke color and width | ✅ Medium - `BadgeBorderColor`, `BadgeBorderWidth` |
| `badges` | Ignore pointer (doesn't consume taps) | ✅ Default behavior |
| `badges` | Show/hide animation | ✅ Medium - Animate in/out |
| `flutter_app_badger` | App icon badge (iOS) | 📋 Future - Separate feature |
| `badges` | Custom badge content (child widget) | ⚠️ Low - Tab-specific only |

### Additional Features (Beyond Original Library)

1. **Badge Animations**: Pulse, scale, bounce effects when badge updates
2. **Badge Shapes**: Circle for single digit, rounded rectangle for longer text
3. **Badge Positions**: Full control over badge placement
4. **Border Styling**: Border color and width customization
5. **Shell Support**: First-class support for MAUI Shell TabBar
6. **Windows Support**: New platform not in original library
7. **Dark Mode**: Automatic color adjustment for dark/light themes

---

## Timeline Estimate

| Phase | Estimated Duration |
|-------|-------------------|
| Phase 1: Research & Architecture | 1-2 days |
| Phase 2: Core Library | 2-3 days |
| Phase 3: Android Implementation | 3-4 days |
| Phase 4: iOS Implementation | 3-4 days |
| Phase 5: MacCatalyst Implementation | 1-2 days |
| Phase 6: Windows Implementation | 2-3 days |
| Phase 7: Shell Support | 2-3 days |
| Phase 8: Sample Application | 2-3 days |
| Phase 9: Testing | 2-3 days |
| Phase 10: CI/CD Pipeline | 1-2 days |
| Phase 11: Documentation | 1-2 days |
| **Total** | **20-31 days** |

---

## Next Steps

1. ✅ Review and approve this plan
2. ✅ Set up Git workflow (branch per phase)
3. Begin Phase 1 implementation on `feature/phase-1-research-architecture`
4. Create initial CI/CD pipeline for early feedback

---

*Last Updated: January 22, 2026*
