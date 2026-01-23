using Microsoft.Maui.Handlers;
using UIKit;

namespace EightBot.Maui.Badger;

/// <summary>
/// iOS-specific initialization for the Badger library.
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

        // Subscribe to when pages with badges are added to TabbedPage
        // This handles the case where badge properties are set before the page has a parent
        TabBadge.PageAddedToTabbedPage += OnPageAddedToTabbedPage;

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

    private static void OnPageAddedToTabbedPage(object? sender, BadgeChangedEventArgs args)
    {
        if (sender is Page page && page.Parent is TabbedPage tabbedPage)
        {
            // Ensure the TabbedPage is subscribed
            HandleTabbedPageMapping(tabbedPage);

            // Apply badges with retry since TabBar might not be ready yet
            ApplyBadgesWithRetry(tabbedPage);
        }
    }

    private static void HandleTabbedPageMapping(TabbedPage tabbedPage)
    {
        var hash = tabbedPage.GetHashCode();

        // Only subscribe once per TabbedPage instance
        if (!_subscribedPages.Contains(hash))
        {
            _subscribedPages.Add(hash);

            // Subscribe to Loaded - fires when visual tree is ready
            tabbedPage.Loaded += OnTabbedPageLoaded;
            // Subscribe to Appearing to re-apply badges when returning
            tabbedPage.Appearing += OnTabbedPageAppearing;
        }

        // Also try immediately in case TabBar is already set up
        TryApplyBadgesImmediately(tabbedPage);
    }

    private static void OnTabbedPageLoaded(object? sender, EventArgs e)
    {
        if (sender is TabbedPage tabbedPage)
        {
            // Loaded event means visual tree is ready - apply with retry
            ApplyBadgesWithRetry(tabbedPage);
        }
    }

    private static void OnTabbedPageAppearing(object? sender, EventArgs e)
    {
        if (sender is TabbedPage tabbedPage)
        {
            ApplyBadgesWithRetry(tabbedPage);
        }
    }

    private static void TryApplyBadgesImmediately(TabbedPage tabbedPage)
    {
        var tabBarController = GetTabBarControllerFromHandler(tabbedPage);
        if (tabBarController?.TabBar?.Items != null &&
            tabBarController.TabBar.Items.Length >= tabbedPage.Children.Count &&
            tabbedPage.Children.Count > 0)
        {
            BadgeHelper.UpdateBadges(tabBarController, tabbedPage);
        }
    }

    private static void ApplyBadgesWithRetry(TabbedPage tabbedPage)
    {
        // Use a fire-and-forget async method
        _ = ApplyBadgesWithRetryAsync(tabbedPage);
    }

    private static async Task ApplyBadgesWithRetryAsync(TabbedPage tabbedPage)
    {
        // Try up to 10 times with progressive delays
        for (int retry = 0; retry < 10; retry++)
        {
            await Task.Delay(50 * (retry + 1)); // 50, 100, 150, ... 500ms

            var tabBarController = GetTabBarControllerFromHandler(tabbedPage);
            if (tabBarController?.TabBar?.Items != null &&
                tabBarController.TabBar.Items.Length >= tabbedPage.Children.Count &&
                tabbedPage.Children.Count > 0)
            {
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    BadgeHelper.UpdateBadges(tabBarController, tabbedPage);
                });
                return;
            }
        }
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
        TabBadge.PageAddedToTabbedPage -= OnPageAddedToTabbedPage;
        _subscribedPages.Clear();
        _isInitialized = false;
    }
}

