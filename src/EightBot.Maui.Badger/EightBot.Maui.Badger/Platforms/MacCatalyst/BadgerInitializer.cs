using Microsoft.Maui.Handlers;
using UIKit;

namespace EightBot.Maui.Badger;

/// <summary>
/// MacCatalyst-specific initialization for the Badger library.
/// Uses the same approach as iOS since MacCatalyst uses UIKit.
/// </summary>
public static partial class BadgerInitializer
{
    private static bool _isInitialized;

    static partial void InitializePlatform()
    {
        if (_isInitialized)
            return;

        _isInitialized = true;

        // Hook into TabbedPage handler for MacCatalyst
        // This works for both TabbedViewHandler and TabbedRenderer (compatibility handler)
        TabbedViewHandler.Mapper.AppendToMapping(
            "TabBadge",
            OnTabbedViewHandlerMapping);

        // Subscribe to badge changes to update dynamically
        TabBadge.BadgeChanged += OnBadgeChanged;
    }

    private static void OnTabbedViewHandlerMapping(
        ITabbedViewHandler handler,
        Microsoft.Maui.ITabbedView view)
    {
        if (view is TabbedPage tabbedPage)
        {
            var tabBarController = GetTabBarControllerFromHandler(tabbedPage);
            if (tabBarController != null)
            {
                BadgeHelper.UpdateBadges(tabBarController, tabbedPage);
            }
        }
    }

    private static void OnBadgeChanged(object? sender, BadgeChangedEventArgs args)
    {
        if (sender is Page page && page.Parent is TabbedPage tabbedPage)
        {
            var tabBarController = GetTabBarControllerFromHandler(tabbedPage);
            if (tabBarController != null)
            {
                BadgeHelper.UpdateBadge(tabBarController, tabbedPage, page);
            }
        }
    }

    /// <summary>
    /// Gets the UITabBarController from the TabbedPage's handler.
    /// Handles both TabbedViewHandler and TabbedRenderer (compatibility handler).
    /// </summary>
    private static UITabBarController? GetTabBarControllerFromHandler(TabbedPage tabbedPage)
    {
        var handler = tabbedPage.Handler;

        // The handler could be:
        // 1. TabbedRenderer which IS a UITabBarController (compatibility handler)
        // 2. A handler that wraps a UITabBarController

        if (handler is UITabBarController tabBarController)
        {
            return tabBarController;
        }

        if (handler is IPlatformViewHandler platformHandler)
        {
            if (platformHandler.ViewController is UITabBarController vc)
            {
                return vc;
            }
        }

        return null;
    }

    /// <summary>
    /// Unsubscribes from all events. Call this when cleaning up.
    /// </summary>
    static partial void CleanupPlatform()
    {
        if (!_isInitialized)
            return;

        TabBadge.BadgeChanged -= OnBadgeChanged;
        _isInitialized = false;
    }
}
