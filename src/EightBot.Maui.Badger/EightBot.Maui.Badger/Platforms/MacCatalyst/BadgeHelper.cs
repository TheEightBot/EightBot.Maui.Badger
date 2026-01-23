using CoreAnimation;
using CoreGraphics;
using Foundation;
using Microsoft.Maui.Handlers;
using UIKit;
namespace EightBot.Maui.Badger;
/// <summary>
/// MacCatalyst-specific helper for rendering tab badges.
/// </summary>
public static class BadgeHelper
{
    private static readonly Dictionary<nint, BadgeSettings> _previousSettings = new();
    /// <summary>
    /// Updates all badges for a TabbedPage.
    /// </summary>
    public static void UpdateBadges(ITabbedViewHandler handler, TabbedPage tabbedPage)
    {
        for (int i = 0; i < tabbedPage.Children.Count; i++)
        {
            UpdateBadgeAtIndex(handler, tabbedPage, i);
        }
    }
    /// <summary>
    /// Updates the badge for a specific page in a TabbedPage.
    /// </summary>
    public static void UpdateBadge(ITabbedViewHandler handler, TabbedPage tabbedPage, Page page)
    {
        var index = tabbedPage.Children.IndexOf(page);
        if (index >= 0)
        {
            UpdateBadgeAtIndex(handler, tabbedPage, index);
        }
    }
    /// <summary>
    /// Updates the badge at a specific tab index.
    /// </summary>
    private static void UpdateBadgeAtIndex(ITabbedViewHandler handler, TabbedPage tabbedPage, int index)
    {
        if (index < 0 || index >= tabbedPage.Children.Count)
            return;
        var page = tabbedPage.Children[index];
        var settings = TabBadge.GetBadgeSettings(page);
        var tabBarController = GetTabBarController(handler);
        if (tabBarController?.TabBar?.Items == null)
            return;
        if (index >= tabBarController.TabBar.Items.Length)
            return;
        var tabBarItem = tabBarController.TabBar.Items[index];
        var itemHandle = tabBarItem.Handle;
        _previousSettings.TryGetValue(itemHandle, out var previousSettings);
        UpdateTabBarItem(tabBarItem, tabBarController.TabBar, settings, previousSettings);
        _previousSettings[itemHandle] = settings.Clone();
    }
    private static UITabBarController? GetTabBarController(ITabbedViewHandler handler)
    {
        if (handler is IPlatformViewHandler platformHandler)
        {
            var viewController = platformHandler.ViewController;
            if (viewController is UITabBarController tabBarController)
            {
                return tabBarController;
            }
        }
        return null;
    }
    private static void UpdateTabBarItem(UITabBarItem tabBarItem, UITabBar tabBar, BadgeSettings settings, BadgeSettings? previousSettings)
    {
        var wasVisible = previousSettings?.IsVisible ?? false;
        var isVisible = settings.IsVisible;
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
        tabBarItem.BadgeValue = settings.Text;
        tabBarItem.BadgeColor = settings.BackgroundColor.ToPlatformColor();
        ApplyBadgeTextAttributes(tabBarItem, settings);
        if (!wasVisible && isVisible)
            AnimateBadgeIn(tabBarItem, tabBar, settings.Animation);
        else if (wasVisible && isVisible && previousSettings?.Text != settings.Text)
            AnimateBadgeUpdate(tabBarItem, tabBar, settings.Animation);
    }
    private static void ApplyBadgeTextAttributes(UITabBarItem tabBarItem, BadgeSettings settings)
    {
        var textAttributes = new UIStringAttributes { ForegroundColor = settings.TextColor.ToPlatformColor() };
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
        foreach (var tabBarButton in tabBar.Subviews)
        {
            var badgeView = FindBadgeViewInHierarchy(tabBarButton);
            if (badgeView != null)
            {
                var tabIndex = Array.IndexOf(tabBar.Items ?? Array.Empty<UITabBarItem>(), tabBarItem);
                var buttonIndex = Array.IndexOf(tabBar.Subviews.Where(v => v.GetType().Name.Contains("UITabBarButton")).ToArray(), tabBarButton);
                if (tabIndex == buttonIndex) return badgeView;
            }
        }
        return null;
    }
    private static UIView? FindBadgeViewInHierarchy(UIView view)
    {
        if (view.GetType().Name.Contains("Badge")) return view;
        foreach (var subview in view.Subviews)
        {
            var found = FindBadgeViewInHierarchy(subview);
            if (found != null) return found;
        }
        return null;
    }
    #region Animations
    private static void AnimateBadgeIn(UITabBarItem tabBarItem, UITabBar tabBar, BadgeAnimation animation)
    {
        if (animation == BadgeAnimation.None) return;
        MainThread.BeginInvokeOnMainThread(async () =>
        {
            await Task.Delay(50);
            var badgeView = FindBadgeView(tabBarItem, tabBar);
            if (badgeView == null) return;
            switch (animation)
            {
                case BadgeAnimation.Scale: AnimateScale(badgeView, 0, 1, 0.3); break;
                case BadgeAnimation.Bounce: AnimateBounce(badgeView, 0.4); break;
                case BadgeAnimation.Fade: AnimateFade(badgeView, 0, 1, 0.3); break;
                case BadgeAnimation.Pulse: AnimateScale(badgeView, 0, 1, 0.3, () => StartPulseAnimation(badgeView)); break;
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
                case BadgeAnimation.Scale: case BadgeAnimation.Pulse: AnimatePop(badgeView, 0.2); break;
                case BadgeAnimation.Bounce: AnimateBounce(badgeView, 0.3); break;
                case BadgeAnimation.Fade: AnimatePulseOnce(badgeView, 0.3); break;
            }
        });
    }
    private static void AnimateBadgeOut(UITabBarItem tabBarItem, UITabBar tabBar, BadgeAnimation animation, Action completion)
    {
        if (animation == BadgeAnimation.None) { completion(); return; }
        var badgeView = FindBadgeView(tabBarItem, tabBar);
        if (badgeView == null) { completion(); return; }
        badgeView.Layer.RemoveAllAnimations();
        switch (animation)
        {
            case BadgeAnimation.Scale: case BadgeAnimation.Bounce: case BadgeAnimation.Pulse:
                AnimateScale(badgeView, 1, 0, 0.2, completion); break;
            case BadgeAnimation.Fade: AnimateFade(badgeView, 1, 0, 0.2, completion); break;
            default: completion(); break;
        }
    }
    private static void AnimateScale(UIView view, nfloat from, nfloat to, double duration, Action? completion = null)
    {
        view.Transform = CGAffineTransform.MakeScale(from, from);
        UIView.Animate(duration, 0, UIViewAnimationOptions.CurveEaseOut, 
            () => view.Transform = CGAffineTransform.MakeScale(to, to),
            () => { if (to > 0) view.Transform = CGAffineTransform.MakeIdentity(); completion?.Invoke(); });
    }
    private static void AnimateFade(UIView view, nfloat from, nfloat to, double duration, Action? completion = null)
    {
        view.Alpha = from;
        UIView.Animate(duration, 0, UIViewAnimationOptions.CurveEaseOut, () => view.Alpha = to, () => completion?.Invoke());
    }
    private static void AnimateBounce(UIView view, double duration)
    {
        var orig = view.Transform;
        UIView.AnimateKeyframes(duration, 0, UIViewKeyframeAnimationOptions.CalculationModeLinear, () =>
        {
            UIView.AddKeyframeWithRelativeStartTime(0, 0.3, () => view.Transform = CGAffineTransform.MakeScale(1.3f, 1.3f));
            UIView.AddKeyframeWithRelativeStartTime(0.3, 0.2, () => view.Transform = CGAffineTransform.MakeScale(0.9f, 0.9f));
            UIView.AddKeyframeWithRelativeStartTime(0.5, 0.2, () => view.Transform = CGAffineTransform.MakeScale(1.1f, 1.1f));
            UIView.AddKeyframeWithRelativeStartTime(0.7, 0.3, () => view.Transform = orig);
        }, null);
    }
    private static void AnimatePop(UIView view, double duration)
    {
        UIView.AnimateKeyframes(duration, 0, UIViewKeyframeAnimationOptions.CalculationModeLinear, () =>
        {
            UIView.AddKeyframeWithRelativeStartTime(0, 0.5, () => view.Transform = CGAffineTransform.MakeScale(1.2f, 1.2f));
            UIView.AddKeyframeWithRelativeStartTime(0.5, 0.5, () => view.Transform = CGAffineTransform.MakeIdentity());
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
    private static void StartPulseAnimation(UIView view)
    {
        var anim = CABasicAnimation.FromKeyPath("transform.scale");
        anim.From = NSNumber.FromFloat(1.0f);
        anim.To = NSNumber.FromFloat(1.15f);
        anim.Duration = 0.8;
        anim.AutoReverses = true;
        anim.RepeatCount = float.MaxValue;
        anim.TimingFunction = CAMediaTimingFunction.FromName(CAMediaTimingFunction.EaseInEaseOut);
        view.Layer.AddAnimation(anim, "pulseAnimation");
    }
    #endregion
}
public static class ColorExtensions
{
    public static UIColor ToPlatformColor(this Color color) =>
        new UIColor((nfloat)color.Red, (nfloat)color.Green, (nfloat)color.Blue, (nfloat)color.Alpha);
}
