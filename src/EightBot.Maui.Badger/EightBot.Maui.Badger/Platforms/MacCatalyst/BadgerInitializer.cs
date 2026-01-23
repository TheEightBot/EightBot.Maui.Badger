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
    private static readonly HashSet<int> _subscribedPages = new();

    static partial void InitializePlatform()
    {
        if (_isInitialized)
            return;

        _isInitialized = true;

        // Subscribe to badge changes for dynamic updates
        TabBadge.BadgeChanged += OnBadgeChanged;

        // Use ModifyMapping to intercept the handler setup
        // "CurrentPage" is the property name used in TabbedPage handler mappings
        TabbedViewHandler.Mapper.ModifyMapping(
            "CurrentPage",
            (handler, view, action) =>
            {
                // Call the original mapping first
                action?.Invoke(handler, view);

                // Then apply our badge logic
                if (view is TabbedPage tabbedPage)
                {
                    HandleTabbedPageMapping(tabbedPage);
                }
            });
    }

    private static void HandleTabbedPageMapping(TabbedPage tabbedPage)
    {
        var hash = tabbedPage.GetHashCode();

        // Only subscribe once per TabbedPage instance
        if (!_subscribedPages.Contains(hash))
        {
            _subscribedPages.Add(hash);

            // Subscribe to Appearing to re-apply badges when returning
            tabbedPage.Appearing += OnTabbedPageAppearing;
        }

        // Always try to apply badges when CurrentPage mapping occurs
        ApplyBadgesWithRetry(tabbedPage);
    }

    private static void OnTabbedPageAppearing(object? sender, EventArgs e)
    {
        if (sender is TabbedPage tabbedPage)
        {
            ApplyBadgesWithRetry(tabbedPage);
        }
    }

    private static void ApplyBadgesWithRetry(TabbedPage tabbedPage)
    {
        MainThread.BeginInvokeOnMainThread(async () =>
        {
            // Try immediately first
            var tabBarController = GetTabBarControllerFromHandler(tabbedPage);
            if (tabBarController?.TabBar?.Items != null &&
                tabBarController.TabBar.Items.Length >= tabbedPage.Children.Count)
            {
                BadgeHelper.UpdateBadges(tabBarController, tabbedPage);
                return;
            }

            // Wait for TabBar items to be created
            for (int retry = 0; retry < 5; retry++)
            {
                await Task.Delay(100 * (retry + 1)); // 100, 200, 300, 400, 500ms

                tabBarController = GetTabBarControllerFromHandler(tabbedPage);
                if (tabBarController?.TabBar?.Items != null &&
                    tabBarController.TabBar.Items.Length >= tabbedPage.Children.Count)
                {
                    BadgeHelper.UpdateBadges(tabBarController, tabbedPage);
                    return;
                }
            }
        });
    }

    private static void OnBadgeChanged(object? sender, BadgeChangedEventArgs args)
    {
        if (sender is not Page page)
            return;

        if (page.Parent is TabbedPage tabbedPage)
        {
            MainThread.BeginInvokeOnMainThread(() =>
            {
                var tabBarController = GetTabBarControllerFromHandler(tabbedPage);
                if (tabBarController != null)
                {
                    BadgeHelper.UpdateBadge(tabBarController, tabbedPage, page);
                }
            });
        }
    }

    /// <summary>
    /// Gets the UITabBarController from the TabbedPage's handler.
    /// Handles both TabbedViewHandler and TabbedRenderer (compatibility handler).
    /// </summary>
    private static UITabBarController? GetTabBarControllerFromHandler(TabbedPage tabbedPage)
    {
        var handler = tabbedPage.Handler;
        if (handler == null)
            return null;

        // TabbedRenderer IS a UITabBarController
        if (handler is UITabBarController tabBarController)
        {
            return tabBarController;
        }

        // TabbedViewHandler wraps a UITabBarController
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
        _subscribedPages.Clear();
        _isInitialized = false;
    }
}

