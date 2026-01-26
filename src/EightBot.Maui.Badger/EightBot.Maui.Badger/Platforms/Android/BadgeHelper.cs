using Android.Animation;
using Android.Views;
using AndroidX.ViewPager2.Widget;
using Google.Android.Material.Badge;
using Google.Android.Material.BottomNavigation;
using Google.Android.Material.Tabs;
using Microsoft.Maui.Handlers;
using Microsoft.Maui.Platform;
using AView = Android.Views.View;

namespace EightBot.Maui.Badger;

/// <summary>
/// Android-specific helper for rendering tab badges.
/// </summary>
public static class BadgeHelper
{
    private static readonly Dictionary<int, BadgeSettings> _previousSettings = new();
    private static readonly Dictionary<int, ObjectAnimator?> _pulseAnimators = new();

    public static void UpdateBadges(ITabbedViewHandler handler, TabbedPage tabbedPage)
    {
        for (int i = 0; i < tabbedPage.Children.Count; i++)
            UpdateBadgeAtIndex(handler, tabbedPage, i);
    }

    public static void UpdateBadge(ITabbedViewHandler handler, TabbedPage tabbedPage, Page page)
    {
        var index = tabbedPage.Children.IndexOf(page);
        if (index >= 0)
            UpdateBadgeAtIndex(handler, tabbedPage, index);
    }

    private static void UpdateBadgeAtIndex(ITabbedViewHandler handler, TabbedPage tabbedPage, int index)
    {
        if (index < 0 || index >= tabbedPage.Children.Count)
            return;

        var page = tabbedPage.Children[index];
        var settings = TabBadge.GetBadgeSettings(page);

        if (handler is not IPlatformViewHandler platformHandler)
            return;

        var platformView = platformHandler.PlatformView;
        var badgeKey = HashCode.Combine(platformView?.GetHashCode() ?? 0, index);
        _previousSettings.TryGetValue(badgeKey, out var previousSettings);

        if (platformView is BottomNavigationView bottomNav)
            UpdateBottomNavigationBadge(bottomNav, index, settings, previousSettings, badgeKey);
        else if (platformView is TabLayout tabLayout)
            UpdateTabLayoutBadge(tabLayout, index, settings, previousSettings, badgeKey);
        else if (platformView is ViewPager2 viewPager2)
        {
            // ViewPager2's parent hierarchy might not be fully set up yet
            // Try to find TabLayout immediately, otherwise defer until layout is complete
            if (!TryUpdateViewPager2Badge(viewPager2, index, settings, previousSettings, badgeKey))
            {
                // Parent not ready yet - defer the update
                DeferViewPager2BadgeUpdate(viewPager2, index, settings, previousSettings, badgeKey);
            }
        }

        _previousSettings[badgeKey] = settings.Clone();
    }

    private static void UpdateBottomNavigationBadge(
        BottomNavigationView bottomNav, int index, BadgeSettings settings,
        BadgeSettings? previousSettings, int badgeKey)
    {
        var menuItem = bottomNav.Menu?.GetItem(index);
        if (menuItem == null) return;

        var wasVisible = previousSettings?.IsVisible ?? false;
        var isVisible = settings.IsVisible;

        StopPulseAnimation(badgeKey);

        if (wasVisible && !isVisible)
        {
            var badge = bottomNav.GetBadge(menuItem.ItemId);
            if (badge != null)
                AnimateBadgeOut(bottomNav, settings.Animation,
                    () => bottomNav.RemoveBadge(menuItem.ItemId));
            else
                bottomNav.RemoveBadge(menuItem.ItemId);
            return;
        }

        if (!isVisible)
        {
            bottomNav.RemoveBadge(menuItem.ItemId);
            return;
        }

        var badgeDrawable = bottomNav.GetOrCreateBadge(menuItem.ItemId);
        ApplyBadgeSettings(badgeDrawable, settings);

        if (!wasVisible && isVisible)
            AnimateBadgeIn(bottomNav, settings.Animation);
        else if (wasVisible && isVisible && previousSettings?.Text != settings.Text)
            AnimateBadgeUpdate(bottomNav, settings.Animation);

        if (settings.Animation == BadgeAnimation.Pulse)
            StartPulseAnimation(bottomNav, badgeKey);
    }

    private static void UpdateTabLayoutBadge(
        TabLayout tabLayout, int index, BadgeSettings settings,
        BadgeSettings? previousSettings, int badgeKey)
    {
        var tab = tabLayout.GetTabAt(index);
        if (tab == null) return;

        StopPulseAnimation(badgeKey);

        if (!settings.IsVisible)
        {
            tab.RemoveBadge();
            return;
        }

        var badgeDrawable = tab.OrCreateBadge;
        ApplyBadgeSettings(badgeDrawable, settings);
    }

    private static void ApplyBadgeSettings(BadgeDrawable badge, BadgeSettings settings)
    {
        if (int.TryParse(settings.Text, out var number))
            badge.Number = number;
        else if (!string.IsNullOrEmpty(settings.Text))
        {
            badge.ClearNumber();
            badge.Text = settings.Text;
        }
        else
            badge.ClearNumber();

        badge.BackgroundColor = settings.BackgroundColor.ToPlatform();
        badge.BadgeTextColor = settings.TextColor.ToPlatform();

        if (!string.IsNullOrEmpty(settings.Text) && settings.Text.Length > 3)
            badge.MaxCharacterCount = 4;
    }

    /// <summary>
    /// Find a TabLayout associated with the given ViewPager2 by searching parent and sibling views.
    /// </summary>
    private static TabLayout? FindAssociatedTabLayout(ViewPager2 viewPager2)
    {
        // First, check if there's a TabLayout as a sibling in the parent container
        var parent = viewPager2.Parent as ViewGroup;
        while (parent != null)
        {
            var tabLayout = FindChildOfType<TabLayout>(parent, viewPager2);
            if (tabLayout != null)
                return tabLayout;

            parent = parent.Parent as ViewGroup;
        }

        return null;
    }

    /// <summary>
    /// Find a BottomNavigationView associated with the given ViewPager2 by searching parent and sibling views.
    /// </summary>
    private static BottomNavigationView? FindAssociatedBottomNavigationView(ViewPager2 viewPager2)
    {
        // Search parent hierarchy for BottomNavigationView
        var parent = viewPager2.Parent as ViewGroup;
        while (parent != null)
        {
            var bottomNav = FindChildOfType<BottomNavigationView>(parent, viewPager2);
            if (bottomNav != null)
                return bottomNav;

            parent = parent.Parent as ViewGroup;
        }

        return null;
    }

    /// <summary>
    /// Try to update the badge for a ViewPager2. Returns true if successful, false if parent hierarchy isn't ready.
    /// </summary>
    private static bool TryUpdateViewPager2Badge(
        ViewPager2 viewPager2, int index, BadgeSettings settings,
        BadgeSettings? previousSettings, int badgeKey)
    {
        // Check if parent hierarchy is available
        if (viewPager2.Parent == null)
            return false;

        var associatedTabLayout = FindAssociatedTabLayout(viewPager2);
        if (associatedTabLayout != null)
        {
            UpdateTabLayoutBadge(associatedTabLayout, index, settings, previousSettings, badgeKey);
            return true;
        }

        var associatedBottomNav = FindAssociatedBottomNavigationView(viewPager2);
        if (associatedBottomNav != null)
        {
            UpdateBottomNavigationBadge(associatedBottomNav, index, settings, previousSettings, badgeKey);
            return true;
        }

        return false;
    }

    /// <summary>
    /// Defer the badge update for a ViewPager2 until the view hierarchy is ready.
    /// </summary>
    private static void DeferViewPager2BadgeUpdate(
        ViewPager2 viewPager2, int index, BadgeSettings settings,
        BadgeSettings? previousSettings, int badgeKey)
    {
        // Use ViewTreeObserver to wait for layout
        var observer = viewPager2.ViewTreeObserver;
        if (observer == null || !observer.IsAlive)
        {
            // Fall back to posting on main thread with delay
            MainThread.BeginInvokeOnMainThread(async () =>
            {
                await Task.Delay(100);
                TryUpdateViewPager2Badge(viewPager2, index, settings, previousSettings, badgeKey);
            });
            return;
        }

        // Create a listener that will be called when the global layout changes
        ViewTreeObserverListener? listener = null;
        listener = new ViewTreeObserverListener(() =>
        {
            // Remove listener to avoid repeated calls
            if (observer.IsAlive && listener != null)
            {
                observer.RemoveOnGlobalLayoutListener(listener);
            }

            // Now try to update the badge
            if (!TryUpdateViewPager2Badge(viewPager2, index, settings, previousSettings, badgeKey))
            {
                // Still not ready, try again after a short delay
                MainThread.BeginInvokeOnMainThread(async () =>
                {
                    await Task.Delay(50);
                    TryUpdateViewPager2Badge(viewPager2, index, settings, previousSettings, badgeKey);
                });
            }
        });

        observer.AddOnGlobalLayoutListener(listener);
    }

    /// <summary>
    /// Helper class to implement ViewTreeObserver.IOnGlobalLayoutListener
    /// </summary>
    private class ViewTreeObserverListener : Java.Lang.Object, ViewTreeObserver.IOnGlobalLayoutListener
    {
        private readonly Action _onGlobalLayout;

        public ViewTreeObserverListener(Action onGlobalLayout)
        {
            _onGlobalLayout = onGlobalLayout;
        }

        public void OnGlobalLayout()
        {
            _onGlobalLayout?.Invoke();
        }
    }

    /// <summary>
    /// Find a child view of a specific type within a ViewGroup, excluding the specified view.
    /// </summary>
    private static T? FindChildOfType<T>(ViewGroup parent, AView? exclude = null) where T : AView
    {
        for (int i = 0; i < parent.ChildCount; i++)
        {
            var child = parent.GetChildAt(i);
            if (child == null || child == exclude)
                continue;

            if (child is T typedChild)
                return typedChild;

            if (child is ViewGroup childGroup)
            {
                var found = FindChildOfType<T>(childGroup, exclude);
                if (found != null)
                    return found;
            }
        }
        return null;
    }

    #region Animations

    private static void AnimateBadgeIn(ViewGroup container, BadgeAnimation animation)
    {
        var badgeView = FindBadgeView(container);
        if (badgeView == null) return;

        switch (animation)
        {
            case BadgeAnimation.Scale:
                AnimateScale(badgeView, 0f, 1f, 300);
                break;
            case BadgeAnimation.Bounce:
                AnimateBounce(badgeView, 400);
                break;
            case BadgeAnimation.Fade:
                AnimateFade(badgeView, 0f, 1f, 300);
                break;
        }
    }

    private static void AnimateBadgeOut(ViewGroup container, BadgeAnimation animation, Action onComplete)
    {
        var badgeView = FindBadgeView(container);
        if (badgeView == null) { onComplete(); return; }

        switch (animation)
        {
            case BadgeAnimation.Scale:
            case BadgeAnimation.Bounce:
                AnimateScaleWithCallback(badgeView, 1f, 0f, 200, onComplete);
                break;
            case BadgeAnimation.Fade:
                AnimateFadeWithCallback(badgeView, 1f, 0f, 200, onComplete);
                break;
            default:
                onComplete();
                break;
        }
    }

    private static void AnimateBadgeUpdate(ViewGroup container, BadgeAnimation animation)
    {
        var badgeView = FindBadgeView(container);
        if (badgeView == null) return;

        switch (animation)
        {
            case BadgeAnimation.Scale:
            case BadgeAnimation.Bounce:
                AnimatePop(badgeView, 200);
                break;
            case BadgeAnimation.Fade:
                AnimatePulseOnce(badgeView, 300);
                break;
        }
    }

    private static void StartPulseAnimation(ViewGroup container, int badgeKey)
    {
        MainThread.BeginInvokeOnMainThread(async () =>
        {
            await Task.Delay(100);
            var badgeView = FindBadgeView(container);
            if (badgeView == null) return;

            var pulseAnimator = ObjectAnimator.OfFloat(badgeView, "alpha", 1f, 0.5f, 1f);
            if (pulseAnimator != null)
            {
                pulseAnimator.SetDuration(1500);
                pulseAnimator.RepeatCount = ValueAnimator.Infinite;
                pulseAnimator.RepeatMode = ValueAnimatorRepeatMode.Restart;
                pulseAnimator.Start();
                _pulseAnimators[badgeKey] = pulseAnimator;
            }
        });
    }

    private static void StopPulseAnimation(int badgeKey)
    {
        if (_pulseAnimators.TryGetValue(badgeKey, out var animator) && animator != null)
        {
            animator.Cancel();
            _pulseAnimators.Remove(badgeKey);
        }
    }

    private static AView? FindBadgeView(ViewGroup viewGroup)
    {
        for (int i = 0; i < viewGroup.ChildCount; i++)
        {
            var child = viewGroup.GetChildAt(i);
            if (child == null) continue;

            var typeName = child.GetType().Name;
            if (typeName.Contains("Badge", StringComparison.OrdinalIgnoreCase))
                return child;

            if (child is ViewGroup childGroup)
            {
                var found = FindBadgeView(childGroup);
                if (found != null) return found;
            }
        }
        return null;
    }

    private static void AnimateScale(AView view, float from, float to, long duration)
    {
        view.ScaleX = from;
        view.ScaleY = from;
        view.Animate()?.ScaleX(to).ScaleY(to).SetDuration(duration)
            .SetInterpolator(new Android.Views.Animations.OvershootInterpolator()).Start();
    }

    private static void AnimateScaleWithCallback(AView view, float from, float to, long duration, Action onComplete)
    {
        view.ScaleX = from;
        view.ScaleY = from;
        var animator = view.Animate()?.ScaleX(to).ScaleY(to).SetDuration(duration);
        if (animator != null)
        {
            animator.WithEndAction(new Java.Lang.Runnable(onComplete));
            animator.Start();
        }
        else onComplete();
    }

    private static void AnimateBounce(AView view, long duration)
    {
        view.ScaleX = 0f;
        view.ScaleY = 0f;
        var scaleX = ObjectAnimator.OfFloat(view, "scaleX", 0f, 1.3f, 0.9f, 1.1f, 1f);
        var scaleY = ObjectAnimator.OfFloat(view, "scaleY", 0f, 1.3f, 0.9f, 1.1f, 1f);
        var animatorSet = new AnimatorSet();
        animatorSet.PlayTogether(scaleX, scaleY);
        animatorSet.SetDuration(duration);
        animatorSet.Start();
    }

    private static void AnimateFade(AView view, float from, float to, long duration)
    {
        view.Alpha = from;
        view.Animate()?.Alpha(to).SetDuration(duration).Start();
    }

    private static void AnimateFadeWithCallback(AView view, float from, float to, long duration, Action onComplete)
    {
        view.Alpha = from;
        var animator = view.Animate()?.Alpha(to).SetDuration(duration);
        if (animator != null)
        {
            animator.WithEndAction(new Java.Lang.Runnable(onComplete));
            animator.Start();
        }
        else onComplete();
    }

    private static void AnimatePop(AView view, long duration)
    {
        view.Animate()?.ScaleX(1.2f).ScaleY(1.2f).SetDuration(duration / 2)
            .WithEndAction(new Java.Lang.Runnable(() =>
            {
                view.Animate()?.ScaleX(1f).ScaleY(1f).SetDuration(duration / 2).Start();
            })).Start();
    }

    private static void AnimatePulseOnce(AView view, long duration)
    {
        view.Animate()?.Alpha(0.5f).SetDuration(duration / 2)
            .WithEndAction(new Java.Lang.Runnable(() =>
            {
                view.Animate()?.Alpha(1f).SetDuration(duration / 2).Start();
            })).Start();
    }

    #endregion
}
