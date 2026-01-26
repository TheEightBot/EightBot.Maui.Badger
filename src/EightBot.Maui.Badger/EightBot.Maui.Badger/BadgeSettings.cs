namespace EightBot.Maui.Badger;

/// <summary>
/// Represents the complete settings for a badge.
/// This class provides a convenient way to pass all badge properties together.
/// </summary>
public class BadgeSettings
{
    /// <summary>
    /// The text to display in the badge.
    /// </summary>
    public string? Text { get; set; }

    /// <summary>
    /// The background color of the badge.
    /// </summary>
    public Color BackgroundColor { get; set; } = Colors.Red;

    /// <summary>
    /// The text color of the badge.
    /// </summary>
    public Color TextColor { get; set; } = Colors.White;

    /// <summary>
    /// Whether to automatically hide the badge when text is empty, null, or "0".
    /// </summary>
    public bool AutoHide { get; set; } = true;

    /// <summary>
    /// Determines if the badge should be visible based on Text and AutoHide settings.
    /// </summary>
    public bool IsVisible
    {
        get
        {
            if (string.IsNullOrEmpty(Text))
                return false;

            if (AutoHide && Text == "0")
                return false;

            return true;
        }
    }

    /// <summary>
    /// Creates a copy of this BadgeSettings instance.
    /// </summary>
    public BadgeSettings Clone()
    {
        return new BadgeSettings
        {
            Text = Text,
            BackgroundColor = BackgroundColor,
            TextColor = TextColor,
            AutoHide = AutoHide
        };
    }

    /// <summary>
    /// Determines if the settings differ from another instance in a way that requires a redraw.
    /// </summary>
    public bool RequiresRedraw(BadgeSettings? other)
    {
        if (other == null)
            return true;

        return Text != other.Text ||
               BackgroundColor != other.BackgroundColor ||
               TextColor != other.TextColor;
    }
}
