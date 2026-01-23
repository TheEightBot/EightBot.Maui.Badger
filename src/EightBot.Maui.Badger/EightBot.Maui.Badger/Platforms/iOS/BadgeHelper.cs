using CoreAnimation;
using CoreGraphics;
using Foundation;
using Microsoft.Maui.Platform;
using UIKit;

namespace EightBot.Maui.Badger;

/// <summary>
/// iOS-specific helper for rendering tab badges.
/// </summary>
public static class BadgeHelper
{
    private static readonly Dictionary<nint, BadgeSettings> _previousSettings = new();
    private static readonly Dictionary<nint, bool> _pulseAnimations = new();

    /// <summary>
    /// Updates all badges for a TabbedPage.
    /// </summary>
    public static void UpdateBadges(UITabBarController tabBarController, TabbedPage tabbedPage)
    {
        for (int i = 0; i < tabbedPage.Children.Count; i++)
        {
            UpdateBadgeAtIndex(tabBarController, tabbedPage, i);
        }
    }

    /// <summary>
    /// Updates the badge for a specific page in a TabbedPage.
    /// </summary>
    public static void UpdateBadge(UITabBarController tabBarController, TabbedPage tabbedPage, Page page)
    {
        var index = tabbedPage.Children.IndexOf(page);
        if (index >= 0)
        {
            UpdateBadgeAtIndex(tabBarController, tabbedPage, index);
        }
    }

    /// <summary>
    /// Updates the badge at a specific tab index.
    /// </summary>
    private static void UpdateBadgeAtIndex(UITabBarController tabBarController, TabbedPage tabbedPage, int index)
    {
        if (index < 0 || index >= tabbedPage.Children.Count)
            return;

        var page = tabbedPage.Children[index];
        var settings = TabBadge.GetBadgeSettings(page);

        if (tabBarController.TabBar?.Items == null)
            return;

        if (index >= tabBarController.TabBar.Items.Length)
            return;

        var tabBarItem = tabBarController.TabBar.Items[index];
        var itemHandle = tabBarItem.Handle;

        _previousSettings.TryGetValue(itemHandle, out var previousSettings);

        UpdateTabBarItem(tabBarItem, tabBarController.TabBar, settings, previousSettings);

        _previousSettings[itemHandle] = settings.Clone();
    }

    private static void UpdateTabBarItem(UITabBarItem tabBarItem, UITabBar tabBar, BadgeSettings settings, BadgeSettings? previousSettings)
    {
        var wasVisible = previousSettings?.IsVisible ?? false;
        var isVisible = settings.IsVisible;

        // Stop any existing pulse animation
        StopPulseAnimation(tabBarItem, tabBar);

        if (wasVisible && !isVisible)
        {
            AnimateBadgeOut(tabBarItem, tabBar, settings.Animation, () => tabBarItem.BadgeValue = null);
            return;
        }

        if (!isVisible)
        {
            tabBarItem.BadgeValue = null;
            return;
        }

        // Set badge value first
        tabBarItem.BadgeValue = settings.Text;

        // Apply badge color using MAUI's color conversion
        tabBarItem.BadgeColor = settings.BackgroundColor.ToPlatform();

        // Apply text attributes
        ApplyBadgeTextAttributes(tabBarItem, settings);

        // Handle animations
        if (!wasVisible && isVisible)
        {
            AnimateBadgeIn(tabBarItem, tabBar, settings.Animation);
        }
        else if (wasVisible && isVisible && previousSettings?.Text != settings.Text)
        {
            AnimateBadgeUpdate(tabBarItem, tabBar, settings.Animation);
        }
        else if (isVisible && settings.Animation == BadgeAnimation.Pulse)
        {
            // Restart pulse if already visible
            StartPulseAnimationDelayed(tabBarItem, tabBar);
        }
    }

    private static void ApplyBadgeTextAttributes(UITabBarItem tabBarItem, BadgeSettings settings)
    {
        var textAttributes = new UIStringAttributes { ForegroundColor = settings.TextColor.ToPlatform() };

        var font = settings.Font;
        if (font != Microsoft.Maui.Font.Default)
        {
            var fontSize = font.Size > 0 ? (nfloat)font.Size : (nfloat)BadgerInitializer.Options.DefaultFontSize;
            UIFont uiFont;

            if (!string.IsNullOrEmpty(font.Family))
                uiFont = UIFont.FromName(font.Family, fontSize) ?? UIFont.SystemFontOfSize(fontSize);
            else if (font.Weight != FontWeight.Regular)
                uiFont = UIFont.SystemFontOfSize(fontSize, GetUIFontWeight(font.Weight));
            else
                uiFont = UIFont.SystemFontOfSize(fontSize);

            textAttributes.Font = uiFont;
        }

        tabBarItem.SetBadgeTextAttributes(textAttributes, UIControlState.Normal);
    }

    private static UIFontWeight GetUIFontWeight(FontWeight weight) => weight switch
    {
        FontWeight.Ultralight => UIFontWeight.UltraLight,
        FontWeight.Thin => UIFontWeight.Thin,
        FontWeight.Light => UIFontWeight.Light,
        FontWeight.Regular => UIFontWeight.Regular,
        FontWeight.Medium => UIFontWeight.Medium,
        FontWeight.Semibold => UIFontWeight.Semibold,
        FontWeight.Bold => UIFontWeight.Bold,
        FontWeight.Heavy => UIFontWeight.Heavy,
        FontWeight.Black => UIFontWeight.Black,
        _ => UIFontWeight.Regular
    };

    private static UIView? FindBadgeView(UITabBarItem tabBarItem, UITabBar tabBar)
    {
        // Get the index of this tab bar item
        var items = tabBar.Items;
        if (items == null) return null;

        var tabIndex = Array.IndexOf(items, tabBarItem);
        if (tabIndex < 0) return null;

        // Find all tab button views - try multiple approaches
        var tabBarButtons = FindTabBarButtons(tabBar);

        if (tabIndex >= tabBarButtons.Length) return null;

        var targetButton = tabBarButtons[tabIndex];

        // Search for the badge view within this button
        return FindBadgeViewInHierarchy(targetButton);
    }

    private static UIView[] FindTabBarButtons(UITabBar tabBar)
    {
        // Try to find UITabBarButton or similar control views
        // iOS uses internal class names that can vary by version
        var buttons = tabBar.Subviews
            .Where(v =>
            {
                var typeName = v.GetType().Name;
                // UITabBarButton is the internal name, but also check for Control types
                return typeName.Contains("TabBarButton") ||
                       typeName.Contains("UIControl") ||
                       (v is UIControl && v.Subviews.Length > 0);
            })
            .OrderBy(v => v.Frame.X)
            .ToArray();

        // If we didn't find any, try getting all UIControl subviews
        if (buttons.Length == 0)
        {
            buttons = tabBar.Subviews
                .OfType<UIControl>()
                .OrderBy(v => v.Frame.X)
                .Cast<UIView>()
                .ToArray();
        }

        // Last resort: get all subviews that have subviews (potential buttons)
        if (buttons.Length == 0)
        {
            buttons = tabBar.Subviews
                .Where(v => v.Subviews.Length > 0 && v.Frame.Width > 0)
                .OrderBy(v => v.Frame.X)
                .ToArray();
        }

        return buttons;
    }

    private static UIView? FindBadgeViewInHierarchy(UIView view)
    {
        var typeName = view.GetType().Name;

        // Look for various badge-related view names used by iOS
        // Also check for views that look like badges (small, positioned at top-right)
        if (typeName.Contains("Badge", StringComparison.OrdinalIgnoreCase) ||
            typeName.Contains("_UIBadge", StringComparison.OrdinalIgnoreCase))
        {
            return view;
        }

        // Check if this view looks like a badge (small circular/pill shape at top-right)
        if (IsPotentialBadgeView(view))
        {
            return view;
        }

        foreach (var subview in view.Subviews)
        {
            var found = FindBadgeViewInHierarchy(subview);
            if (found != null) return found;
        }

        return null;
    }

    private static bool IsPotentialBadgeView(UIView view)
    {
        // Badge views are typically small, have a background color, and positioned at top-right
        // Check for typical badge characteristics
        var frame = view.Frame;

        // Badge is usually small (less than 30x30) but visible
        if (frame.Width < 10 || frame.Width > 40) return false;
        if (frame.Height < 10 || frame.Height > 40) return false;

        // Badge usually has a background color (not clear)
        var hasBackgroundColor = view.BackgroundColor != null && !view.BackgroundColor.Equals(UIColor.Clear);
        var layerBgColor = view.Layer.BackgroundColor;
        var hasLayerBackgroundColor = layerBgColor != null;

        if (!hasBackgroundColor && !hasLayerBackgroundColor) return false;

        // Badge is usually at top of parent (Y near 0 or negative)
        if (frame.Y > 20) return false;

        return true;
    }

    #region Animations

    private static void AnimateBadgeIn(UITabBarItem tabBarItem, UITabBar tabBar, BadgeAnimation animation)
    {
        if (animation == BadgeAnimation.None) return;

        MainThread.BeginInvokeOnMainThread(async () =>
        {
            // Wait for the badge view to be created
            await Task.Delay(100);

            var badgeView = FindBadgeView(tabBarItem, tabBar);
            if (badgeView == null)
            {
                // Retry once after additional delay
                await Task.Delay(100);
                badgeView = FindBadgeView(tabBarItem, tabBar);
                if (badgeView == null) return;
            }

            switch (animation)
            {
                case BadgeAnimation.Scale:
                    AnimateScale(badgeView, 0, 1, 0.3);
                    break;
                case BadgeAnimation.Bounce:
                    AnimateBounce(badgeView, 0.4);
                    break;
                case BadgeAnimation.Fade:
                    AnimateFade(badgeView, 0, 1, 0.3);
                    break;
                case BadgeAnimation.Pulse:
                    AnimateScale(badgeView, 0, 1, 0.3, () => StartPulseAnimation(tabBarItem, tabBar, badgeView));
                    break;
            }
        });
    }

    private static void AnimateBadgeUpdate(UITabBarItem tabBarItem, UITabBar tabBar, BadgeAnimation animation)
    {
        if (animation == BadgeAnimation.None) return;

        MainThread.BeginInvokeOnMainThread(async () =>
        {
            await Task.Delay(50);

            var badgeView = FindBadgeView(tabBarItem, tabBar);
            if (badgeView == null) return;

            switch (animation)
            {
                case BadgeAnimation.Scale:
                    AnimatePop(badgeView, 0.2);
                    break;
                case BadgeAnimation.Pulse:
                    AnimatePop(badgeView, 0.2);
                    // Restart pulse after pop
                    MainThread.BeginInvokeOnMainThread(async () =>
                    {
                        await Task.Delay(250);
                        var view = FindBadgeView(tabBarItem, tabBar);
                        if (view != null) StartPulseAnimation(tabBarItem, tabBar, view);
                    });
                    break;
                case BadgeAnimation.Bounce:
                    AnimateBounce(badgeView, 0.3);
                    break;
                case BadgeAnimation.Fade:
                    AnimatePulseOnce(badgeView, 0.3);
                    break;
            }
        });
    }

    private static void AnimateBadgeOut(UITabBarItem tabBarItem, UITabBar tabBar, BadgeAnimation animation, Action completion)
    {
        if (animation == BadgeAnimation.None)
        {
            completion();
            return;
        }

        var badgeView = FindBadgeView(tabBarItem, tabBar);
        if (badgeView == null)
        {
            completion();
            return;
        }

        badgeView.Layer.RemoveAllAnimations();

        switch (animation)
        {
            case BadgeAnimation.Scale:
            case BadgeAnimation.Bounce:
            case BadgeAnimation.Pulse:
                AnimateScale(badgeView, 1, 0, 0.2, completion);
                break;
            case BadgeAnimation.Fade:
                AnimateFade(badgeView, 1, 0, 0.2, completion);
                break;
            default:
                completion();
                break;
        }
    }

    private static void AnimateScale(UIView view, nfloat from, nfloat to, double duration, Action? completion = null)
    {
        view.Transform = CGAffineTransform.MakeScale(from, from);
        UIView.Animate(duration, 0, UIViewAnimationOptions.CurveEaseOut,
            () => view.Transform = CGAffineTransform.MakeScale(to, to),
            () =>
            {
                if (to > 0) view.Transform = CGAffineTransform.MakeIdentity();
                completion?.Invoke();
            });
    }

    private static void AnimateFade(UIView view, nfloat from, nfloat to, double duration, Action? completion = null)
    {
        view.Alpha = from;
        UIView.Animate(duration, 0, UIViewAnimationOptions.CurveEaseOut,
            () => view.Alpha = to,
            () => completion?.Invoke());
    }

    private static void AnimateBounce(UIView view, double duration)
    {
        UIView.AnimateKeyframes(duration, 0, UIViewKeyframeAnimationOptions.CalculationModeLinear, () =>
        {
            UIView.AddKeyframeWithRelativeStartTime(0, 0.3, () =>
                view.Transform = CGAffineTransform.MakeScale(1.4f, 1.4f));
            UIView.AddKeyframeWithRelativeStartTime(0.3, 0.2, () =>
                view.Transform = CGAffineTransform.MakeScale(0.85f, 0.85f));
            UIView.AddKeyframeWithRelativeStartTime(0.5, 0.2, () =>
                view.Transform = CGAffineTransform.MakeScale(1.15f, 1.15f));
            UIView.AddKeyframeWithRelativeStartTime(0.7, 0.3, () =>
                view.Transform = CGAffineTransform.MakeIdentity());
        }, null);
    }

    private static void AnimatePop(UIView view, double duration)
    {
        UIView.AnimateKeyframes(duration, 0, UIViewKeyframeAnimationOptions.CalculationModeLinear, () =>
        {
            UIView.AddKeyframeWithRelativeStartTime(0, 0.5, () =>
                view.Transform = CGAffineTransform.MakeScale(1.3f, 1.3f));
            UIView.AddKeyframeWithRelativeStartTime(0.5, 0.5, () =>
                view.Transform = CGAffineTransform.MakeIdentity());
        }, null);
    }

    private static void AnimatePulseOnce(UIView view, double duration)
    {
        UIView.AnimateKeyframes(duration, 0, UIViewKeyframeAnimationOptions.CalculationModeLinear, () =>
        {
            UIView.AddKeyframeWithRelativeStartTime(0, 0.5, () => view.Alpha = 0.5f);
            UIView.AddKeyframeWithRelativeStartTime(0.5, 0.5, () => view.Alpha = 1f);
        }, null);
    }

    private static void StartPulseAnimationDelayed(UITabBarItem tabBarItem, UITabBar tabBar)
    {
        MainThread.BeginInvokeOnMainThread(async () =>
        {
            await Task.Delay(100);
            var badgeView = FindBadgeView(tabBarItem, tabBar);
            if (badgeView != null)
            {
                StartPulseAnimation(tabBarItem, tabBar, badgeView);
            }
        });
    }

    private static void StartPulseAnimation(UITabBarItem tabBarItem, UITabBar tabBar, UIView badgeView)
    {
        var itemHandle = tabBarItem.Handle;

        // Remove any existing pulse animation
        StopPulseAnimation(tabBarItem, tabBar);

        var anim = CABasicAnimation.FromKeyPath("transform.scale");
        anim.From = NSNumber.FromFloat(1.0f);
        anim.To = NSNumber.FromFloat(1.2f);
        anim.Duration = 0.6;
        anim.AutoReverses = true;
        anim.RepeatCount = float.MaxValue;
        anim.TimingFunction = CAMediaTimingFunction.FromName(CAMediaTimingFunction.EaseInEaseOut);

        badgeView.Layer.AddAnimation(anim, "pulseAnimation");
        _pulseAnimations[itemHandle] = true;
    }

    private static void StopPulseAnimation(UITabBarItem tabBarItem, UITabBar tabBar)
    {
        var itemHandle = tabBarItem.Handle;

        if (_pulseAnimations.ContainsKey(itemHandle))
        {
            var badgeView = FindBadgeView(tabBarItem, tabBar);
            badgeView?.Layer.RemoveAnimation("pulseAnimation");
            _pulseAnimations.Remove(itemHandle);
        }
    }

    #endregion
}

