using Microsoft.Maui.Platform;
using UIKit;

namespace EightBot.Maui.Badger;

/// <summary>
/// MacCatalyst-specific helper for rendering tab badges.
/// </summary>
public static class BadgeHelper
{
    private static readonly Dictionary<nint, BadgeSettings> _previousSettings = new();

    /// <summary>
    /// Updates all badges for a TabbedPage.
    /// </summary>
    public static void UpdateBadges(UITabBarController tabBarController, TabbedPage tabbedPage)
    {
        for (int i = 0; i < tabbedPage.Children.Count; i++)
        {
            UpdateBadgeAtIndex(tabBarController, tabbedPage, i);
        }
    }

    /// <summary>
    /// Updates the badge for a specific page in a TabbedPage.
    /// </summary>
    public static void UpdateBadge(UITabBarController tabBarController, TabbedPage tabbedPage, Page page)
    {
        var index = tabbedPage.Children.IndexOf(page);
        if (index >= 0)
        {
            UpdateBadgeAtIndex(tabBarController, tabbedPage, index);
        }
    }

    /// <summary>
    /// Updates the badge at a specific tab index.
    /// </summary>
    private static void UpdateBadgeAtIndex(UITabBarController tabBarController, TabbedPage tabbedPage, int index)
    {
        if (index < 0 || index >= tabbedPage.Children.Count)
            return;

        var page = tabbedPage.Children[index];
        var settings = TabBadge.GetBadgeSettings(page);

        if (tabBarController.TabBar?.Items == null)
            return;

        if (index >= tabBarController.TabBar.Items.Length)
            return;

        var tabBarItem = tabBarController.TabBar.Items[index];
        var itemHandle = tabBarItem.Handle;

        _previousSettings.TryGetValue(itemHandle, out var previousSettings);

        UpdateTabBarItem(tabBarItem, settings, previousSettings);

        _previousSettings[itemHandle] = settings.Clone();
    }

    private static void UpdateTabBarItem(UITabBarItem tabBarItem, BadgeSettings settings, BadgeSettings? previousSettings)
    {
        var isVisible = settings.IsVisible;

        if (!isVisible)
        {
            tabBarItem.BadgeValue = null;
            return;
        }

        // Set badge value
        tabBarItem.BadgeValue = settings.Text;

        // Apply badge color using MAUI's color conversion
        tabBarItem.BadgeColor = settings.BackgroundColor.ToPlatform();

        // Apply text attributes
        ApplyBadgeTextAttributes(tabBarItem, settings);
    }

    private static void ApplyBadgeTextAttributes(UITabBarItem tabBarItem, BadgeSettings settings)
    {
        var textAttributes = new UIStringAttributes
        {
            ForegroundColor = settings.TextColor.ToPlatform()
        };

        tabBarItem.SetBadgeTextAttributes(textAttributes, UIControlState.Normal);
    }
}
