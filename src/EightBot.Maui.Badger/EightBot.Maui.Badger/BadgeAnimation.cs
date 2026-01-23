namespace EightBot.Maui.Badger;

/// <summary>
/// Defines the animation type for badge updates.
/// </summary>
public enum BadgeAnimation
{
    /// <summary>
    /// No animation (default).
    /// </summary>
    None,

    /// <summary>
    /// Pulse animation that makes the badge grow and shrink.
    /// </summary>
    Pulse,

    /// <summary>
    /// Scale animation that makes the badge pop in/out.
    /// </summary>
    Scale,

    /// <summary>
    /// Bounce animation effect.
    /// </summary>
    Bounce,

    /// <summary>
    /// Fade animation for showing/hiding the badge.
    /// </summary>
    Fade
}
