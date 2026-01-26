# Phase 1: Research & Architecture

## Overview

This document contains the detailed research findings for migrating the [xamarin-forms-tab-badge](https://github.com/xabre/xamarin-forms-tab-badge) library to .NET MAUI.

---

## 1. Original Library Analysis

### 1.1 Attached Properties (Plugin.Badge.Abstractions)

The original library uses attached properties defined in `TabBadge.cs`:

| Property | Type | Default Value | Description |
|----------|------|---------------|-------------|
| `BadgeText` | `string` | `null` | The text displayed in the badge |
| `BadgeColor` | `Color` | `Color.Default` | Background color of the badge |
| `BadgeTextColor` | `Color` | `Color.Default` | Text color of the badge |
| `BadgeFont` | `Font` | `Font.Default` | Font for badge text |
| `BadgePosition` | `BadgePosition` | `PositionTopRight` | Position of the badge |
| `BadgeMargin` | `Thickness` | Platform-specific | Margin offset for badge |

### 1.2 BadgePosition Enum

```csharp
public enum BadgePosition
{
    PositionTopRight = 0,
    PositionTopLeft = 1,
    PositionBottomRight = 2,
    PositionBottomLeft = 3,
    PositionCenter = 4,
    PositionTopCenter = 5,
    PositionBottomCenter = 6,
    PositionLeftCenter = 7,
    PositionRightCenter = 8,
}
```

### 1.3 Helper Methods

```csharp
// Get the child page that has the badge (handles NavigationPage wrapping)
public static Page GetChildPageWithBadge(this TabbedPage parentTabbedPage, int tabIndex)
public static Page GetPageWithBadge(this Page element)
```

---

## 2. Platform Implementations

### 2.1 Android Implementation

**File:** `Plugin.Badge.Droid/BadgedTabbedPageRenderer.cs`

**Architecture:**
- Inherits from `TabbedPageRenderer` (Xamarin.Forms.Platform.Android.AppCompat)
- Supports both `TabLayout` (top tabs) and `BottomNavigationView` (bottom tabs)
- Uses custom `BadgeView` class for rendering badges

**Key Components:**

1. **Layout Detection:**
   ```csharp
   switch (Element.OnThisPlatform().GetToolbarPlacement())
   {
       case ToolbarPlacement.Top:
           _topTabLayout = ViewGroup.FindChildOfType<TabLayout>();
           break;
       case ToolbarPlacement.Bottom:
           _bottomTabStrip = ViewGroup.FindChildOfType<BottomNavigationView>();
           break;
   }
   ```

2. **Badge View Creation:**
   - For top tabs: Wraps tab content in `FrameLayout` with badge overlay
   - For bottom tabs: Adds badge to tab layout directly
   - Custom `BadgeView` extends `TextView` with rounded background

3. **Property Change Handling:**
   - Subscribes to `PropertyChanged` on each child page
   - Updates badge when attached properties change

**BadgeView Features:**
- Custom `ShapeDrawable` background with rounded corners
- Fade in/out animations
- Position-based layout margins
- Support for all 9 badge positions

### 2.2 iOS Implementation

**File:** `Plugin.Badge.iOS/BadgedTabbedPageRenderer.cs`

**Architecture:**
- Inherits from `TabbedRenderer` (Xamarin.Forms.Platform.iOS)
- Uses native `UITabBarItem.BadgeValue` for simple badges
- Uses `UIStringAttributes` for text styling (iOS 10+)

**Key Components:**

1. **Native Badge API:**
   ```csharp
   tabBarItem.BadgeValue = text;  // Native badge text
   tabBarItem.BadgeColor = color; // iOS 10+ only
   tabBarItem.SetBadgeTextAttributes(attrs, UIControlState.Normal); // iOS 10+
   ```

2. **Limitations:**
   - `BadgeColor` only available iOS 10+
   - `BadgeTextColor` requires `SetBadgeTextAttributes` (iOS 10+)
   - Position is fixed (top-right of icon) - native constraint
   - Font customization via `UIStringAttributes`

3. **Property Change Handling:**
   - Same pattern as Android - subscribes to child page PropertyChanged

### 2.3 Mac Implementation

**File:** `Plugin.Badge.Mac/BadgedTabbedPageRenderer.cs`

**Architecture:**
- Inherits from `TabbedPageRenderer` (Xamarin.Forms.Platform.MacOS)
- Uses `NSSegmentedControl` for tabs
- Custom `BadgeView` class for rendering

**Key Components:**
- Finds segments via `_segmentedControl.Subviews[tabIndex]`
- Creates custom `BadgeView` overlay for each segment
- Supports all badge properties (text, color, font, position)

---

## 3. MAUI Handler Architecture

### 3.1 Key Differences from Xamarin.Forms

| Aspect | Xamarin.Forms | .NET MAUI |
|--------|---------------|-----------|
| Customization | Custom Renderer | Handler with PropertyMapper |
| Base Class | `TabbedPageRenderer` | `TabbedViewHandler` |
| Platform View | `Control` property | `PlatformView` property |
| Registration | `[ExportRenderer]` attribute | `ConfigureMauiHandlers` |
| Multi-targeting | Separate projects | Single project with `Platforms/` |

### 3.2 MAUI TabbedViewHandler

**Namespace:** `Microsoft.Maui.Controls.Handlers`

**Platform Views:**
- Android: `ViewPager2` with `TabLayout` or `BottomNavigationView`
- iOS: `UITabBarController`
- MacCatalyst: `UITabBarController` (same as iOS with Catalyst adaptations)
- Windows: `NavigationView` with tabs

### 3.3 Handler Decoration Strategy (Recommended)

Instead of creating a full custom handler, we use **PropertyMapper decoration**:

```csharp
public static class BadgerHandlerConfiguration
{
    public static void ConfigureBadgeHandlers()
    {
        // Append to existing TabbedViewHandler mapper
        TabbedViewHandler.Mapper.AppendToMapping("TabBadge", (handler, view) =>
        {
            if (view is TabbedPage tabbedPage)
            {
                UpdateAllBadges(handler, tabbedPage);
            }
        });
    }
}
```

**Benefits:**
- Non-invasive - works alongside MAUI updates
- No need to replace the entire handler
- Can hook into specific property changes
- Easier maintenance

### 3.4 Platform-Specific Access

**Android:**
```csharp
// Access TabLayout
var tabLayout = handler.PlatformView.FindViewById<TabLayout>(/* resource id */);
// Or traverse view hierarchy
var tabLayout = FindChildOfType<TabLayout>(handler.PlatformView);
```

**iOS/MacCatalyst:**
```csharp
// Access UITabBar
var tabBarController = handler.PlatformView as UITabBarController;
var tabBar = tabBarController?.TabBar;
var tabBarItem = tabBar?.Items?[index];
```

**Windows:**
```csharp
// Access NavigationView
var navigationView = handler.PlatformView as NavigationView;
```

---

## 4. Flutter Badge Library Features

### 4.1 badges Package (pub.dev/packages/badges)

**Key Features:**

1. **Badge Positioning:**
   ```dart
   BadgePosition.topEnd(top: -10, end: -12)
   BadgePosition.topStart()
   BadgePosition.bottomEnd()
   BadgePosition.bottomStart()
   BadgePosition.center()
   ```

2. **Badge Shapes:**
   ```dart
   BadgeShape.circle    // Default for small badges
   BadgeShape.square    // Square with optional rounded corners
   BadgeShape.twitter   // Twitter-style notification
   BadgeShape.instagram // Instagram-style notification
   ```

3. **Badge Animations:**
   ```dart
   BadgeAnimation.rotation()  // Rotating animation
   BadgeAnimation.slide()     // Slide in/out
   BadgeAnimation.fade()      // Fade in/out
   BadgeAnimation.scale()     // Scale up/down
   BadgeAnimation.size()      // Size change animation
   ```

4. **Badge Styling:**
   ```dart
   BadgeStyle(
     shape: BadgeShape.square,
     badgeColor: Colors.blue,
     padding: EdgeInsets.all(5),
     borderRadius: BorderRadius.circular(4),
     borderSide: BorderSide(color: Colors.white, width: 2),
     borderGradient: BadgeGradient.linear(...),
     badgeGradient: BadgeGradient.linear(...),
     elevation: 0,
   )
   ```

5. **Behavior Options:**
   - `showBadge` - Toggle visibility
   - `ignorePointer` - Don't consume touch events
   - `onTap` - Tap callback
   - `loopAnimation` - Continuous animation

### 4.2 Features to Adopt for MAUI

| Flutter Feature | Priority | MAUI Implementation |
|-----------------|----------|---------------------|
| Position enum with offsets | ✅ High | `BadgePosition` enum + `BadgeMargin` |
| Shape enum (circle, rounded) | ✅ High | `BadgeShape` enum |
| Animation types | ✅ High | `BadgeAnimation` enum |
| Border color/width | ✅ Medium | `BadgeBorderColor`, `BadgeBorderWidth` |
| Gradient background | ⚠️ Low | Complex, defer to v2 |
| Twitter/Instagram shapes | ⚠️ Low | Custom shapes, defer to v2 |
| Elevation/shadow | ⚠️ Low | Platform-specific, defer to v2 |

---

## 5. API Design Decisions

### 5.1 Namespace

```csharp
namespace EightBot.Maui.Badger
```

### 5.2 Attached Properties

```csharp
public static class TabBadge
{
    // Core Properties (from original)
    public static readonly BindableProperty BadgeTextProperty;
    public static readonly BindableProperty BadgeColorProperty;
    public static readonly BindableProperty BadgeTextColorProperty;
    public static readonly BindableProperty BadgeFontProperty;
    public static readonly BindableProperty BadgeMarginProperty;
    public static readonly BindableProperty BadgePositionProperty;
    
    // New Properties (Flutter-inspired)
    public static readonly BindableProperty BadgeShapeProperty;
    public static readonly BindableProperty BadgeAnimationProperty;
    public static readonly BindableProperty BadgeBorderColorProperty;
    public static readonly BindableProperty BadgeBorderWidthProperty;
}
```

### 5.3 Enums

```csharp
public enum BadgePosition
{
    TopRight = 0,      // Default
    TopLeft = 1,
    TopCenter = 2,
    BottomRight = 3,
    BottomLeft = 4,
    BottomCenter = 5,
    Center = 6,
    LeftCenter = 7,
    RightCenter = 8
}

public enum BadgeShape
{
    Circle = 0,        // Default - circular for 1-2 chars
    Rounded = 1,       // Rounded rectangle - auto for 3+ chars
    Square = 2
}

public enum BadgeAnimation
{
    None = 0,          // Default
    Fade = 1,
    Scale = 2,
    Bounce = 3,
    Pulse = 4
}
```

### 5.4 Builder Extension

```csharp
public static class MauiAppBuilderExtensions
{
    public static MauiAppBuilder UseBadger(this MauiAppBuilder builder)
    {
        // Configure handler mappers for all platforms
        builder.ConfigureMauiHandlers(handlers =>
        {
            // Platform-specific handler configuration
        });
        
        return builder;
    }
}
```

---

## 6. Breaking Changes from Original Library

| Original API | New MAUI API | Notes |
|--------------|--------------|-------|
| `Plugin.Badge.Abstractions` namespace | `EightBot.Maui.Badger` | New namespace |
| `Color.Default` | `null` or explicit color | MAUI uses different color handling |
| `Font.Default` | `null` | MAUI font handling differs |
| `Device.RuntimePlatform` | Compiler directives | MAUI uses `#if ANDROID` etc. |
| `PositionTopRight` enum names | `TopRight` | Simplified naming |

---

## 7. Platform Support Matrix

| Platform | TabbedPage | Shell | Notes |
|----------|------------|-------|-------|
| Android | ✅ TabLayout + BottomNav | ✅ BottomNavigationView | Material Design 3 support |
| iOS | ✅ UITabBarController | ✅ UITabBarController | Native badge API |
| MacCatalyst | ✅ UITabBarController | ✅ UITabBarController | iPad-style tabs |
| Windows | ✅ NavigationView | ✅ NavigationView | WinUI 3 InfoBadge |

---

## 8. Implementation Approach

### 8.1 Phase 2: Core Library
1. Create `TabBadge` static class with all attached properties
2. Create enums (`BadgePosition`, `BadgeShape`, `BadgeAnimation`)
3. Create `MauiAppBuilderExtensions` for `.UseBadger()`
4. Set up platform-specific conditional compilation

### 8.2 Phase 3-6: Platform Implementations
1. Hook into `TabbedViewHandler` via `PropertyMapper.AppendToMapping`
2. Create platform-specific `BadgeHelper` classes
3. Implement badge rendering for each platform
4. Support both TabbedPage and Shell TabBar

### 8.3 Key Considerations
- Use `WeakEventManager` for event subscriptions
- Handle page lifecycle (appearing/disappearing)
- Support dynamic tab additions/removals
- Handle theme changes (light/dark mode)
- Ensure accessibility support

---

## 9. Research Conclusions

### 9.1 Recommended Approach
- **Handler Decoration** over full handler replacement
- **Attached Properties** remain the same pattern
- **Platform-specific rendering** with shared interface
- **Flutter-inspired features** for modern UX

### 9.2 Technical Risks
1. **MAUI Handler Changes**: Handler internals may change between MAUI versions
2. **iOS Badge Limitations**: Native badge has fixed position
3. **Shell Complexity**: Shell internals differ from TabbedPage
4. **Platform Consistency**: Achieving consistent look across platforms

### 9.3 Mitigation Strategies
1. Use `AppendToMapping` which is more stable than handler replacement
2. Provide custom badge view option for iOS advanced features
3. Create separate Shell-specific handling
4. Define "native feel" as goal rather than pixel-perfect consistency

---

## 10. Next Steps

Phase 1 is complete. Ready to proceed to **Phase 2: Core Library Implementation**.

- [x] Analyze original library architecture
- [x] Document attached properties
- [x] Document Android renderer approach
- [x] Document iOS renderer approach
- [x] Research MAUI handler architecture
- [x] Research Flutter badge libraries
- [x] Define API design
- [x] Identify breaking changes

---

*Completed: January 22, 2026*
