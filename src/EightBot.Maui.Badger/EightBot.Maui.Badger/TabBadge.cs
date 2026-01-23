namespace EightBot.Maui.Badger;

/// <summary>
/// Provides attached properties for adding badges to tab items in TabbedPage and Shell.
/// </summary>
public static class TabBadge
{
    #region BadgeText

    /// <summary>
    /// Attached property for the badge text. Set to null or empty to hide the badge.
    /// </summary>
    public static readonly BindableProperty BadgeTextProperty =
        BindableProperty.CreateAttached(
            "BadgeText",
            typeof(string),
            typeof(TabBadge),
            default(string),
            propertyChanged: OnBadgePropertyChanged);

    /// <summary>
    /// Gets the badge text for the specified element.
    /// </summary>
    public static string? GetBadgeText(BindableObject element) =>
        (string?)element.GetValue(BadgeTextProperty);

    /// <summary>
    /// Sets the badge text for the specified element.
    /// </summary>
    public static void SetBadgeText(BindableObject element, string? value) =>
        element.SetValue(BadgeTextProperty, value);

    #endregion

    #region BadgeColor

    /// <summary>
    /// Attached property for the badge background color.
    /// </summary>
    public static readonly BindableProperty BadgeColorProperty =
        BindableProperty.CreateAttached(
            "BadgeColor",
            typeof(Color),
            typeof(TabBadge),
            Colors.Red,
            propertyChanged: OnBadgePropertyChanged);

    /// <summary>
    /// Gets the badge background color for the specified element.
    /// </summary>
    public static Color GetBadgeColor(BindableObject element) =>
        (Color)element.GetValue(BadgeColorProperty);

    /// <summary>
    /// Sets the badge background color for the specified element.
    /// </summary>
    public static void SetBadgeColor(BindableObject element, Color value) =>
        element.SetValue(BadgeColorProperty, value);

    #endregion

    #region BadgeTextColor

    /// <summary>
    /// Attached property for the badge text color.
    /// </summary>
    public static readonly BindableProperty BadgeTextColorProperty =
        BindableProperty.CreateAttached(
            "BadgeTextColor",
            typeof(Color),
            typeof(TabBadge),
            Colors.White,
            propertyChanged: OnBadgePropertyChanged);

    /// <summary>
    /// Gets the badge text color for the specified element.
    /// </summary>
    public static Color GetBadgeTextColor(BindableObject element) =>
        (Color)element.GetValue(BadgeTextColorProperty);

    /// <summary>
    /// Sets the badge text color for the specified element.
    /// </summary>
    public static void SetBadgeTextColor(BindableObject element, Color value) =>
        element.SetValue(BadgeTextColorProperty, value);

    #endregion

    #region BadgeFont

    /// <summary>
    /// Attached property for the badge font.
    /// </summary>
    public static readonly BindableProperty BadgeFontProperty =
        BindableProperty.CreateAttached(
            "BadgeFont",
            typeof(Microsoft.Maui.Font),
            typeof(TabBadge),
            Microsoft.Maui.Font.Default,
            propertyChanged: OnBadgePropertyChanged);

    /// <summary>
    /// Gets the badge font for the specified element.
    /// </summary>
    public static Microsoft.Maui.Font GetBadgeFont(BindableObject element) =>
        (Microsoft.Maui.Font)element.GetValue(BadgeFontProperty);

    /// <summary>
    /// Sets the badge font for the specified element.
    /// </summary>
    public static void SetBadgeFont(BindableObject element, Microsoft.Maui.Font value) =>
        element.SetValue(BadgeFontProperty, value);

    #endregion

    #region BadgePosition

    /// <summary>
    /// Attached property for the badge position.
    /// </summary>
    public static readonly BindableProperty BadgePositionProperty =
        BindableProperty.CreateAttached(
            "BadgePosition",
            typeof(BadgePosition),
            typeof(TabBadge),
            BadgePosition.TopRight,
            propertyChanged: OnBadgePropertyChanged);

    /// <summary>
    /// Gets the badge position for the specified element.
    /// </summary>
    public static BadgePosition GetBadgePosition(BindableObject element) =>
        (BadgePosition)element.GetValue(BadgePositionProperty);

    /// <summary>
    /// Sets the badge position for the specified element.
    /// </summary>
    public static void SetBadgePosition(BindableObject element, BadgePosition value) =>
        element.SetValue(BadgePositionProperty, value);

    #endregion

    #region BadgeMargin

    /// <summary>
    /// Attached property for the badge margin (offset from its position).
    /// </summary>
    public static readonly BindableProperty BadgeMarginProperty =
        BindableProperty.CreateAttached(
            "BadgeMargin",
            typeof(Thickness),
            typeof(TabBadge),
            default(Thickness),
            propertyChanged: OnBadgePropertyChanged);

    /// <summary>
    /// Gets the badge margin for the specified element.
    /// </summary>
    public static Thickness GetBadgeMargin(BindableObject element) =>
        (Thickness)element.GetValue(BadgeMarginProperty);

    /// <summary>
    /// Sets the badge margin for the specified element.
    /// </summary>
    public static void SetBadgeMargin(BindableObject element, Thickness value) =>
        element.SetValue(BadgeMarginProperty, value);

    #endregion

    #region BadgeShape

    /// <summary>
    /// Attached property for the badge shape.
    /// </summary>
    public static readonly BindableProperty BadgeShapeProperty =
        BindableProperty.CreateAttached(
            "BadgeShape",
            typeof(BadgeShape),
            typeof(TabBadge),
            BadgeShape.Circle,
            propertyChanged: OnBadgePropertyChanged);

    /// <summary>
    /// Gets the badge shape for the specified element.
    /// </summary>
    public static BadgeShape GetBadgeShape(BindableObject element) =>
        (BadgeShape)element.GetValue(BadgeShapeProperty);

    /// <summary>
    /// Sets the badge shape for the specified element.
    /// </summary>
    public static void SetBadgeShape(BindableObject element, BadgeShape value) =>
        element.SetValue(BadgeShapeProperty, value);

    #endregion

    #region BadgeAnimation

    /// <summary>
    /// Attached property for the badge animation type.
    /// </summary>
    public static readonly BindableProperty BadgeAnimationProperty =
        BindableProperty.CreateAttached(
            "BadgeAnimation",
            typeof(BadgeAnimation),
            typeof(TabBadge),
            BadgeAnimation.None,
            propertyChanged: OnBadgePropertyChanged);

    /// <summary>
    /// Gets the badge animation for the specified element.
    /// </summary>
    public static BadgeAnimation GetBadgeAnimation(BindableObject element) =>
        (BadgeAnimation)element.GetValue(BadgeAnimationProperty);

    /// <summary>
    /// Sets the badge animation for the specified element.
    /// </summary>
    public static void SetBadgeAnimation(BindableObject element, BadgeAnimation value) =>
        element.SetValue(BadgeAnimationProperty, value);

    #endregion

    #region BadgeBorderColor

    /// <summary>
    /// Attached property for the badge border color.
    /// </summary>
    public static readonly BindableProperty BadgeBorderColorProperty =
        BindableProperty.CreateAttached(
            "BadgeBorderColor",
            typeof(Color),
            typeof(TabBadge),
            default(Color),
            propertyChanged: OnBadgePropertyChanged);

    /// <summary>
    /// Gets the badge border color for the specified element.
    /// </summary>
    public static Color? GetBadgeBorderColor(BindableObject element) =>
        (Color?)element.GetValue(BadgeBorderColorProperty);

    /// <summary>
    /// Sets the badge border color for the specified element.
    /// </summary>
    public static void SetBadgeBorderColor(BindableObject element, Color? value) =>
        element.SetValue(BadgeBorderColorProperty, value);

    #endregion

    #region BadgeBorderWidth

    /// <summary>
    /// Attached property for the badge border width.
    /// </summary>
    public static readonly BindableProperty BadgeBorderWidthProperty =
        BindableProperty.CreateAttached(
            "BadgeBorderWidth",
            typeof(double),
            typeof(TabBadge),
            0.0,
            propertyChanged: OnBadgePropertyChanged);

    /// <summary>
    /// Gets the badge border width for the specified element.
    /// </summary>
    public static double GetBadgeBorderWidth(BindableObject element) =>
        (double)element.GetValue(BadgeBorderWidthProperty);

    /// <summary>
    /// Sets the badge border width for the specified element.
    /// </summary>
    public static void SetBadgeBorderWidth(BindableObject element, double value) =>
        element.SetValue(BadgeBorderWidthProperty, value);

    #endregion

    #region AutoHide

    /// <summary>
    /// Attached property to automatically hide the badge when text is empty, null, or "0".
    /// </summary>
    public static readonly BindableProperty AutoHideProperty =
        BindableProperty.CreateAttached(
            "AutoHide",
            typeof(bool),
            typeof(TabBadge),
            true,
            propertyChanged: OnBadgePropertyChanged);

    /// <summary>
    /// Gets whether auto-hide is enabled for the specified element.
    /// </summary>
    public static bool GetAutoHide(BindableObject element) =>
        (bool)element.GetValue(AutoHideProperty);

    /// <summary>
    /// Sets whether auto-hide is enabled for the specified element.
    /// </summary>
    public static void SetAutoHide(BindableObject element, bool value) =>
        element.SetValue(AutoHideProperty, value);

    #endregion

    #region Property Changed Handler

    /// <summary>
    /// Event raised when any badge property changes.
    /// </summary>
    public static event EventHandler<BadgeChangedEventArgs>? BadgeChanged;

    /// <summary>
    /// Event raised when a page with badge properties is added to a TabbedPage.
    /// This is needed because badge properties are often set before the page has a parent.
    /// </summary>
    public static event EventHandler<BadgeChangedEventArgs>? PageAddedToTabbedPage;

    private static readonly HashSet<int> _subscribedToParentChanged = new();

    private static void OnBadgePropertyChanged(BindableObject bindable, object oldValue, object newValue)
    {
        // If the element is a Page, check if we need to subscribe to ParentChanged
        if (bindable is Page page)
        {
            var hash = page.GetHashCode();

            // If Parent is null and we haven't subscribed yet, subscribe to ParentChanged
            if (page.Parent == null && !_subscribedToParentChanged.Contains(hash))
            {
                _subscribedToParentChanged.Add(hash);
                page.ParentChanged += OnPageParentChanged;
            }
        }

        BadgeChanged?.Invoke(bindable, new BadgeChangedEventArgs(bindable));
    }

    private static void OnPageParentChanged(object? sender, EventArgs e)
    {
        if (sender is Page page)
        {
            // Unsubscribe - we only need to handle this once
            var hash = page.GetHashCode();
            if (_subscribedToParentChanged.Contains(hash))
            {
                _subscribedToParentChanged.Remove(hash);
                page.ParentChanged -= OnPageParentChanged;
            }

            // If the page was added to a TabbedPage, raise the event
            if (page.Parent is TabbedPage)
            {
                PageAddedToTabbedPage?.Invoke(page, new BadgeChangedEventArgs(page));
            }
        }
    }

    #endregion

    #region Helper Methods

    /// <summary>
    /// Determines if a badge should be visible based on its text and AutoHide setting.
    /// </summary>
    public static bool ShouldShowBadge(BindableObject element)
    {
        var text = GetBadgeText(element);
        var autoHide = GetAutoHide(element);

        if (string.IsNullOrEmpty(text))
            return false;

        if (autoHide && text == "0")
            return false;

        return true;
    }

    /// <summary>
    /// Gets all badge properties for an element as a BadgeSettings object.
    /// </summary>
    public static BadgeSettings GetBadgeSettings(BindableObject element)
    {
        return new BadgeSettings
        {
            Text = GetBadgeText(element),
            BackgroundColor = GetBadgeColor(element),
            TextColor = GetBadgeTextColor(element),
            Font = GetBadgeFont(element),
            Position = GetBadgePosition(element),
            Margin = GetBadgeMargin(element),
            Shape = GetBadgeShape(element),
            Animation = GetBadgeAnimation(element),
            BorderColor = GetBadgeBorderColor(element),
            BorderWidth = GetBadgeBorderWidth(element),
            AutoHide = GetAutoHide(element)
        };
    }

    #endregion
}

/// <summary>
/// Event arguments for badge property changes.
/// </summary>
public class BadgeChangedEventArgs : EventArgs
{
    /// <summary>
    /// The element whose badge properties changed.
    /// </summary>
    public BindableObject Element { get; }

    /// <summary>
    /// The current badge settings for the element.
    /// </summary>
    public BadgeSettings Settings { get; }

    /// <summary>
    /// Creates a new instance of BadgeChangedEventArgs.
    /// </summary>
    public BadgeChangedEventArgs(BindableObject element)
    {
        Element = element;
        Settings = TabBadge.GetBadgeSettings(element);
    }
}
