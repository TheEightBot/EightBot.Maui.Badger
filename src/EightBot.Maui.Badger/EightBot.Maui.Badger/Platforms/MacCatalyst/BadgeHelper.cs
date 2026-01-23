using Microsoft.Maui.Handlers;
using UIKit;

namespace EightBot.Maui.Badger;

/// <summary>
/// MacCatalyst-specific helper for rendering tab badges.
/// Uses the same implementation as iOS since MacCatalyst uses UIKit.
/// </summary>
public static class BadgeHelper
{
    /// <summary>
    /// Updates all badges for a TabbedPage.
    /// </summary>
    public static void UpdateBadges(ITabbedViewHandler handler, TabbedPage tabbedPage)
    {
        for (int i = 0; i < tabbedPage.Children.Count; i++)
        {
            UpdateBadgeAtIndex(handler, tabbedPage, i);
        }
    }

    /// <summary>
    /// Updates the badge for a specific page in a TabbedPage.
    /// </summary>
    public static void UpdateBadge(ITabbedViewHandler handler, TabbedPage tabbedPage, Page page)
    {
        var index = tabbedPage.Children.IndexOf(page);
        if (index >= 0)
        {
            UpdateBadgeAtIndex(handler, tabbedPage, index);
        }
    }

    /// <summary>
    /// Updates the badge at a specific tab index.
    /// </summary>
    private static void UpdateBadgeAtIndex(ITabbedViewHandler handler, TabbedPage tabbedPage, int index)
    {
        if (index < 0 || index >= tabbedPage.Children.Count)
            return;

        var page = tabbedPage.Children[index];
        var settings = TabBadge.GetBadgeSettings(page);

        // Get the UITabBarController from the platform view
        var tabBarController = GetTabBarController(handler);
        if (tabBarController?.TabBar?.Items == null)
            return;

        if (index >= tabBarController.TabBar.Items.Length)
            return;

        var tabBarItem = tabBarController.TabBar.Items[index];
        UpdateTabBarItem(tabBarItem, settings);
    }

    /// <summary>
    /// Gets the UITabBarController from the handler.
    /// </summary>
    private static UITabBarController? GetTabBarController(ITabbedViewHandler handler)
    {
        // The PlatformView for TabbedPage on MacCatalyst is typically a UIView,
        // but we need to find the associated UITabBarController
        if (handler is IPlatformViewHandler platformHandler)
        {
            var viewController = platformHandler.ViewController;
            if (viewController is UITabBarController tabBarController)
            {
                return tabBarController;
            }
        }

        return null;
    }

    /// <summary>
    /// Updates a UITabBarItem with badge settings.
    /// </summary>
    private static void UpdateTabBarItem(UITabBarItem tabBarItem, BadgeSettings settings)
    {
        if (!settings.IsVisible)
        {
            tabBarItem.BadgeValue = null;
            return;
        }

        // Set the badge text
        tabBarItem.BadgeValue = settings.Text;

        // Set badge background color (iOS 10+)
        tabBarItem.BadgeColor = settings.BackgroundColor.ToPlatformColor();

        // Set badge text color using attributes (iOS 10+)
        var textAttributes = new UIStringAttributes
        {
            ForegroundColor = settings.TextColor.ToPlatformColor()
        };
        tabBarItem.SetBadgeTextAttributes(textAttributes, UIControlState.Normal);
    }
}

/// <summary>
/// Extension methods for MacCatalyst color conversion.
/// </summary>
public static class ColorExtensions
{
    /// <summary>
    /// Converts a MAUI Color to a UIColor.
    /// </summary>
    public static UIColor ToPlatformColor(this Color color)
    {
        return new UIColor(
            (nfloat)color.Red,
            (nfloat)color.Green,
            (nfloat)color.Blue,
            (nfloat)color.Alpha);
    }
}
