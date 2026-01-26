using Microsoft.Maui.Handlers;

namespace EightBot.Maui.Badger;

/// <summary>
/// Extension methods for MauiAppBuilder to configure the Badger library.
/// </summary>
public static class MauiAppBuilderExtensions
{
    /// <summary>
    /// Registers the Badger tab badge handlers for TabbedPage and Shell.
    /// </summary>
    /// <param name="builder">The MauiAppBuilder instance.</param>
    /// <returns>The MauiAppBuilder instance for chaining.</returns>
    public static MauiAppBuilder UseBadger(this MauiAppBuilder builder)
    {
        builder.ConfigureMauiHandlers(handlers =>
        {
#if MACCATALYST
            // Workaround for MacCatalyst TabbedRenderer crash in iOS 18+
            // The compatibility TabbedRenderer has a bug where it accesses Element
            // before it's set during constructor initialization.
            // Force use of modern TabbedViewHandler instead.
            handlers.AddHandler<TabbedPage, TabbedViewHandler>();
#endif
            // Register platform-specific badge handlers
            BadgerInitializer.Initialize();
        });

        return builder;
    }

    /// <summary>
    /// Registers the Badger tab badge handlers with custom options.
    /// </summary>
    /// <param name="builder">The MauiAppBuilder instance.</param>
    /// <param name="configure">Action to configure badge options.</param>
    /// <returns>The MauiAppBuilder instance for chaining.</returns>
    public static MauiAppBuilder UseBadger(this MauiAppBuilder builder, Action<BadgerOptions> configure)
    {
        var options = new BadgerOptions();
        configure(options);

        builder.ConfigureMauiHandlers(handlers =>
        {
#if MACCATALYST
            // Workaround for MacCatalyst TabbedRenderer crash in iOS 18+
            handlers.AddHandler<TabbedPage, TabbedViewHandler>();
#endif
            // Apply options and register platform-specific badge handlers
            BadgerInitializer.Initialize(options);
        });

        return builder;
    }
}

/// <summary>
/// Configuration options for the Badger library.
/// </summary>
public class BadgerOptions
{
    /// <summary>
    /// Default background color for all badges. Defaults to Red.
    /// </summary>
    public Color DefaultBackgroundColor { get; set; } = Colors.Red;

    /// <summary>
    /// Default text color for all badges. Defaults to White.
    /// </summary>
    public Color DefaultTextColor { get; set; } = Colors.White;

    /// <summary>
    /// Default auto-hide behavior. Defaults to true.
    /// </summary>
    public bool DefaultAutoHide { get; set; } = true;
}

/// <summary>
/// Platform-specific initialization for badge handlers.
/// This is a partial class with platform-specific implementations.
/// </summary>
public static partial class BadgerInitializer
{
    /// <summary>
    /// Global options for the Badger library.
    /// </summary>
    public static BadgerOptions Options { get; private set; } = new();

    /// <summary>
    /// Initializes the Badger library with default options.
    /// </summary>
    public static void Initialize()
    {
        Initialize(new BadgerOptions());
    }

    /// <summary>
    /// Initializes the Badger library with custom options.
    /// </summary>
    public static void Initialize(BadgerOptions options)
    {
        Options = options;
        InitializePlatform();
    }

    /// <summary>
    /// Cleans up event subscriptions and resources.
    /// Call this when the application is shutting down or when badges are no longer needed.
    /// </summary>
    public static void Cleanup()
    {
        CleanupPlatform();
    }

    /// <summary>
    /// Platform-specific initialization. Implemented in platform folders.
    /// </summary>
    static partial void InitializePlatform();

    /// <summary>
    /// Platform-specific cleanup. Implemented in platform folders.
    /// </summary>
    static partial void CleanupPlatform();
}
