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
        Microsoft.Maui.Handlers.TabbedViewHandler.Mapper.AppendToMapping(
            "TabBadge",
            OnTabbedViewHandlerMapping);

        // Subscribe to badge changes to update dynamically
        TabBadge.BadgeChanged += OnBadgeChanged;
    }

    private static void OnTabbedViewHandlerMapping(
        Microsoft.Maui.Handlers.ITabbedViewHandler handler,
        Microsoft.Maui.ITabbedView view)
    {
        if (view is TabbedPage tabbedPage)
        {
            BadgeHelper.UpdateBadges(handler, tabbedPage);
        }
    }

    private static void OnBadgeChanged(object? sender, BadgeChangedEventArgs args)
    {
        if (sender is Page page && page.Parent is TabbedPage tabbedPage)
        {
            if (tabbedPage.Handler is Microsoft.Maui.Handlers.ITabbedViewHandler handler)
            {
                BadgeHelper.UpdateBadge(handler, tabbedPage, page);
            }
        }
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
