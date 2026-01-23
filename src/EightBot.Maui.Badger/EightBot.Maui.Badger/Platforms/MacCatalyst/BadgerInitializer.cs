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
    private static readonly Dictionary<int, TabbedPageSubscription> _subscriptions = new();

    static partial void InitializePlatform()
    {
        if (_isInitialized)
            return;

        _isInitialized = true;

        // Subscribe to badge changes
        TabBadge.BadgeChanged += OnBadgeChanged;

        // Hook into TabbedViewHandler mapper - this works for both TabbedViewHandler and TabbedRenderer
        // The "CurrentPage" property is mapped and called when tabs are set up
        TabbedViewHandler.Mapper.AppendToMapping(
            nameof(TabbedPage.CurrentPage),
            OnCurrentPageMapping);

        // Also hook into when children are changed
        TabbedViewHandler.Mapper.AppendToMapping(
            nameof(TabbedPage.Children),
            OnChildrenMapping);
    }

    private static void OnCurrentPageMapping(ITabbedViewHandler handler, ITabbedView view)
    {
        if (view is TabbedPage tabbedPage)
        {
            SubscribeToTabbedPage(tabbedPage);
            UpdateBadgesDelayed(tabbedPage);
        }
    }

    private static void OnChildrenMapping(ITabbedViewHandler handler, ITabbedView view)
    {
        if (view is TabbedPage tabbedPage)
        {
            UpdateBadgesDelayed(tabbedPage);
        }
    }

    private static void SubscribeToTabbedPage(TabbedPage tabbedPage)
    {
        var hash = tabbedPage.GetHashCode();

        if (_subscriptions.ContainsKey(hash))
            return;

        var subscription = new TabbedPageSubscription(tabbedPage, OnTabbedPageAppearing);
        _subscriptions[hash] = subscription;
    }

    private static void OnTabbedPageAppearing(object? sender, EventArgs e)
    {
        if (sender is TabbedPage tabbedPage)
        {
            UpdateBadgesDelayed(tabbedPage);
        }
    }

    private static void UpdateBadgesDelayed(TabbedPage tabbedPage)
    {
        MainThread.BeginInvokeOnMainThread(async () =>
        {
            // Wait for TabBar to be fully set up
            await Task.Delay(150);

            var tabBarController = GetTabBarControllerFromHandler(tabbedPage);
            if (tabBarController != null)
            {
                BadgeHelper.UpdateBadges(tabBarController, tabbedPage);
            }
            else
            {
                // Retry after more delay if handler not ready
                await Task.Delay(300);
                tabBarController = GetTabBarControllerFromHandler(tabbedPage);
                if (tabBarController != null)
                {
                    BadgeHelper.UpdateBadges(tabBarController, tabbedPage);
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

        foreach (var subscription in _subscriptions.Values)
        {
            subscription.Dispose();
        }
        _subscriptions.Clear();

        _isInitialized = false;
    }

    private class TabbedPageSubscription : IDisposable
    {
        private readonly WeakReference<TabbedPage> _tabbedPageRef;
        private readonly EventHandler _appearingHandler;

        public TabbedPageSubscription(TabbedPage tabbedPage, EventHandler appearingHandler)
        {
            _tabbedPageRef = new WeakReference<TabbedPage>(tabbedPage);
            _appearingHandler = appearingHandler;
            tabbedPage.Appearing += _appearingHandler;
        }

        public void Dispose()
        {
            if (_tabbedPageRef.TryGetTarget(out var tabbedPage))
            {
                tabbedPage.Appearing -= _appearingHandler;
            }
        }
    }
}
