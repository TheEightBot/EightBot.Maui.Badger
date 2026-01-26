<p align="center">
  <img src="logo.png" alt="EightBot.Maui.Badger Logo" width="128" height="128">
</p>

# EightBot.Maui.Badger

A .NET MAUI library for adding badges to TabbedPage tabs with support for custom colors.

[![Build and Publish](https://github.com/TheEightBot/EightBot.Maui.Badger/actions/workflows/build.yml/badge.svg)](https://github.com/TheEightBot/EightBot.Maui.Badger/actions/workflows/build.yml)
[![NuGet](https://img.shields.io/nuget/v/EightBot.Maui.Badger.svg)](https://www.nuget.org/packages/EightBot.Maui.Badger/)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](https://opensource.org/licenses/MIT)

## Features

- 🏷️ **Badge Text** - Display text or numbers on tab badges
- 🎨 **Custom Colors** - Customize badge background and text colors
- 📱 **Cross-Platform** - Supports Android, iOS, and MacCatalyst

## Platform Support

| Platform | Support |
|----------|---------|
| Android | ✅ |
| iOS | ✅ |
| MacCatalyst | ❌ |
| Windows | 🚧 |

> **Note:** MacCatalyst is not currently supported due to a MAUI framework bug with TabbedPage on .NET 9 with iOS/macOS 18+. Support may be added in a future release once the MAUI issue is resolved.

## Installation

Install via NuGet Package Manager:

```bash
dotnet add package EightBot.Maui.Badger
```

Or via the Package Manager Console:

```powershell
Install-Package EightBot.Maui.Badger
```

## Setup

Add `.UseBadger()` in your `MauiProgram.cs`:

```csharp
using EightBot.Maui.Badger;

public static MauiApp CreateMauiApp()
{
    var builder = MauiApp.CreateBuilder();
    builder
        .UseMauiApp<App>()
        .UseBadger();  // Add this line

    return builder.Build();
}
```

## Usage

### XAML

```xml
<TabbedPage xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
            xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
            xmlns:badger="clr-namespace:EightBot.Maui.Badger;assembly=EightBot.Maui.Badger">
    
    <ContentPage Title="Home"
                 badger:TabBadge.BadgeText="5"
                 badger:TabBadge.BadgeColor="Red"
                 badger:TabBadge.BadgeTextColor="White">
        <!-- Page content -->
    </ContentPage>
    
    <ContentPage Title="Messages"
                 badger:TabBadge.BadgeText="{Binding UnreadCount}"
                 badger:TabBadge.BadgeColor="#FF5722">
        <!-- Page content -->
    </ContentPage>
    
</TabbedPage>
```

### C#

```csharp
using EightBot.Maui.Badger;

// Set badge on a page
TabBadge.SetBadgeText(myPage, "99+");
TabBadge.SetBadgeColor(myPage, Colors.Red);
TabBadge.SetBadgeTextColor(myPage, Colors.White);

// Clear badge
TabBadge.SetBadgeText(myPage, null);
```

## API Reference

### Attached Properties

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `BadgeText` | `string` | `null` | The text to display in the badge |
| `BadgeColor` | `Color` | `Colors.Red` | Badge background color |
| `BadgeTextColor` | `Color` | `Colors.White` | Badge text color |
| `AutoHide` | `bool` | `true` | Auto-hide when text is empty or "0" |

## Sample Application

A sample application demonstrating all features is included in the repository under `EightBot.Maui.Badger.Sample`.

## License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## Acknowledgments

- Inspired by the original [Xamarin.Forms Tab Badge](https://github.com/xabre/xamarin-forms-tab-badge) library

## Contributing

Contributions are welcome! Please feel free to submit a Pull Request.
