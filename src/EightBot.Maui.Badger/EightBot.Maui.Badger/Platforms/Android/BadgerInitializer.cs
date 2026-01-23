using Microsoft.Maui.Handlers;

namespace EightBot.Maui.Badger;

/// <summary>
/// Android-specific initialization for the Badger library.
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
        TabBadge.PageAddedToTabbedPage += OnPageAddedToTabbedPage;

        // Use ModifyMapping to intercept the handler setup
        TabbedViewHandler.Mapper.ModifyMapping(
            "CurrentPage",
            (handler, view, action) =>
            {
                action?.Invoke(handler, view);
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
            HandleTabbedPageMapping(tabbedPage);
            ApplyBadgesWithRetry(tabbedPage);
        }
    }

    private static void HandleTabbedPageMapping(TabbedPage tabbedPage)
    {
        var hash = tabbedPage.GetHashCode();
        if (!_subscribedPages.Contains(hash))
        {
            _subscribedPages.Add(hash);
            tabbedPage.Loaded += OnTabbedPageLoaded;
            tabbedPage.Appearing += OnTabbedPageAppearing;
        }
        TryApplyBadgesImmediately(tabbedPage);
    }

    private static void OnTabbedPageLoaded(object? sender, EventArgs e)
    {
        if (sender is TabbedPage tabbedPage)
            ApplyBadgesWithRetry(tabbedPage);
    }

    private static void OnTabbedPageAppearing(object? sender, EventArgs e)
    {
        if (sender is TabbedPage tabbedPage)
            ApplyBadgesWithRetry(tabbedPage);
    }

    private static void TryApplyBadgesImmediately(TabbedPage tabbedPage)
    {
        if (tabbedPage.Handler is ITabbedViewHandler handler &&
            handler is IPlatformViewHandler platformHandler &&
            platformHandler.PlatformView != null)
        {
            BadgeHelper.UpdateBadges(handler, tabbedPage);
        }
    }

    private static void ApplyBadgesWithRetry(TabbedPage tabbedPage)
    {
        _ = ApplyBadgesWithRetryAsync(tabbedPage);
    }

    private static async Task ApplyBadgesWithRetryAsync(TabbedPage tabbedPage)
    {
        for (int retry = 0; retry < 10; retry++)
        {
            await Task.Delay(50 * (retry + 1));
            if (tabbedPage.Handler is ITabbedViewHandler handler &&
                handler is IPlatformViewHandler platformHandler &&
                platformHandler.PlatformView != null)
            {
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    BadgeHelper.UpdateBadges(handler, tabbedPage);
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
                if (tabbedPage.Handler is ITabbedViewHandler handler)
                {
                    BadgeHelper.UpdateBadge(handler, tabbedPage, page);
                }
            });
        }
    }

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
