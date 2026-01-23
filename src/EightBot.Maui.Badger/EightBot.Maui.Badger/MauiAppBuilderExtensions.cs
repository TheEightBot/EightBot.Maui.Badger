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
    /// Default badge position. Defaults to TopRight.
    /// </summary>
    public BadgePosition DefaultPosition { get; set; } = BadgePosition.TopRight;

    /// <summary>
    /// Default badge shape. Defaults to Circle.
    /// </summary>
    public BadgeShape DefaultShape { get; set; } = BadgeShape.Circle;

    /// <summary>
    /// Default animation type. Defaults to None.
    /// </summary>
    public BadgeAnimation DefaultAnimation { get; set; } = BadgeAnimation.None;

    /// <summary>
    /// Default auto-hide behavior. Defaults to true.
    /// </summary>
    public bool DefaultAutoHide { get; set; } = true;

    /// <summary>
    /// Default font size for badge text. Defaults to 10.
    /// </summary>
    public double DefaultFontSize { get; set; } = 10;

    /// <summary>
    /// Minimum badge size in device-independent units. Defaults to 18.
    /// </summary>
    public double MinimumBadgeSize { get; set; } = 18;

    /// <summary>
    /// Horizontal padding inside the badge. Defaults to 4.
    /// </summary>
    public double BadgePaddingHorizontal { get; set; } = 4;

    /// <summary>
    /// Vertical padding inside the badge. Defaults to 2.
    /// </summary>
    public double BadgePaddingVertical { get; set; } = 2;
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
