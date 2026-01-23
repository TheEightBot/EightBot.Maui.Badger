using Android.Views;
using Google.Android.Material.Tabs;
using Google.Android.Material.BottomNavigation;
using Microsoft.Maui.Handlers;
using Microsoft.Maui.Platform;

namespace EightBot.Maui.Badger;

/// <summary>
/// Android-specific helper for rendering tab badges.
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

        // Get the platform view
        if (handler is not IPlatformViewHandler platformHandler)
            return;

        var platformView = platformHandler.PlatformView;

        // Handle BottomNavigationView (Material Design 3)
        if (platformView is BottomNavigationView bottomNav)
        {
            UpdateBottomNavigationBadge(bottomNav, index, settings);
        }
        // Handle TabLayout (older Material Design)
        else if (platformView is TabLayout tabLayout)
        {
            UpdateTabLayoutBadge(tabLayout, index, settings);
        }
    }

    /// <summary>
    /// Updates a badge on a BottomNavigationView.
    /// </summary>
    private static void UpdateBottomNavigationBadge(BottomNavigationView bottomNav, int index, BadgeSettings settings)
    {
        // Placeholder - full implementation in Phase 3
        if (!settings.IsVisible)
        {
            bottomNav.RemoveBadge(bottomNav.Menu.GetItem(index)?.ItemId ?? 0);
            return;
        }

        var menuItem = bottomNav.Menu.GetItem(index);
        if (menuItem == null)
            return;

        var badge = bottomNav.GetOrCreateBadge(menuItem.ItemId);

        if (int.TryParse(settings.Text, out var number))
        {
            badge.Number = number;
        }
        else
        {
            badge.Number = 0;
            // For non-numeric text, we'd need custom rendering
        }

        badge.BackgroundColor = settings.BackgroundColor.ToPlatform();
        badge.BadgeTextColor = settings.TextColor.ToPlatform();
    }

    /// <summary>
    /// Updates a badge on a TabLayout.
    /// </summary>
    private static void UpdateTabLayoutBadge(TabLayout tabLayout, int index, BadgeSettings settings)
    {
        // Placeholder - full implementation in Phase 3
        var tab = tabLayout.GetTabAt(index);
        if (tab == null)
            return;

        if (!settings.IsVisible)
        {
            tab.RemoveBadge();
            return;
        }

        var badge = tab.OrCreateBadge;

        if (int.TryParse(settings.Text, out var number))
        {
            badge.Number = number;
        }
        else
        {
            badge.ClearNumber();
            // For non-numeric text, we'd need custom rendering
        }

        badge.BackgroundColor = settings.BackgroundColor.ToPlatform();
        badge.BadgeTextColor = settings.TextColor.ToPlatform();
    }
}

/// <summary>
/// Custom badge view for advanced styling on Android.
/// Full implementation in Phase 3.
/// </summary>
#pragma warning disable CS0414 // Field is assigned but never used - will be used in Phase 3
public class BadgeView : Android.Views.View
{
    private BadgeSettings? _settings;

    public BadgeView(Android.Content.Context context) : base(context)
    {
    }

    public void UpdateSettings(BadgeSettings settings)
    {
        _settings = settings;
        Invalidate();
    }
}
#pragma warning restore CS0414
