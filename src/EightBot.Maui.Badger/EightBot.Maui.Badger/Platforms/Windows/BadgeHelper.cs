using Microsoft.Maui.Handlers;
using Microsoft.UI.Xaml.Controls;

namespace EightBot.Maui.Badger;

/// <summary>
/// Windows-specific helper for rendering tab badges.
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

        // Get the NavigationView from the platform view
        if (handler is not IPlatformViewHandler platformHandler)
            return;

        var platformView = platformHandler.PlatformView;

        // Placeholder - full implementation in Phase 6
        // Windows uses NavigationView or TabView depending on the MAUI version
        // We'll need to find the appropriate control and add InfoBadge
    }
}
