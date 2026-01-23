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
    /// The font used for the badge text.
    /// </summary>
    public Microsoft.Maui.Font Font { get; set; } = Microsoft.Maui.Font.Default;

    /// <summary>
    /// The position of the badge relative to the tab item.
    /// </summary>
    public BadgePosition Position { get; set; } = BadgePosition.TopRight;

    /// <summary>
    /// The margin (offset) applied to the badge from its position.
    /// </summary>
    public Thickness Margin { get; set; }

    /// <summary>
    /// The shape of the badge.
    /// </summary>
    public BadgeShape Shape { get; set; } = BadgeShape.Circle;

    /// <summary>
    /// The animation type for badge updates.
    /// </summary>
    public BadgeAnimation Animation { get; set; } = BadgeAnimation.None;

    /// <summary>
    /// The border color of the badge. Null means no border.
    /// </summary>
    public Color? BorderColor { get; set; }

    /// <summary>
    /// The border width of the badge.
    /// </summary>
    public double BorderWidth { get; set; }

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
    /// Gets the effective shape based on the text length.
    /// Single character text uses Circle, longer text uses Rounded by default.
    /// </summary>
    public BadgeShape EffectiveShape
    {
        get
        {
            if (Shape != BadgeShape.Circle)
                return Shape;

            // Auto-switch to rounded for longer text
            if (!string.IsNullOrEmpty(Text) && Text.Length > 2)
                return BadgeShape.Rounded;

            return Shape;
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
            Font = Font,
            Position = Position,
            Margin = Margin,
            Shape = Shape,
            Animation = Animation,
            BorderColor = BorderColor,
            BorderWidth = BorderWidth,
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
               TextColor != other.TextColor ||
               !Font.Equals(other.Font) ||
               Position != other.Position ||
               Margin != other.Margin ||
               Shape != other.Shape ||
               BorderColor != other.BorderColor ||
               BorderWidth != other.BorderWidth;
    }
}
