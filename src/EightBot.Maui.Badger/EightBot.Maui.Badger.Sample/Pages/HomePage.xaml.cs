namespace EightBot.Maui.Badger.Sample.Pages;

public partial class HomePage : ContentPage
{
    private int _messageCount = 12;

    public HomePage()
    {
        InitializeComponent();
    }

    private void OnIncrementClicked(object sender, EventArgs e)
    {
        _messageCount++;

        // Find the Messages page in the parent TabbedPage
        if (Parent is TabbedPage tabbedPage)
        {
            var messagesPage = tabbedPage.Children
                .FirstOrDefault(p => p.Title == "Messages");

            if (messagesPage != null)
            {
                TabBadge.SetBadgeText(messagesPage, _messageCount.ToString());
            }
        }
    }

    private void OnClearBadgesClicked(object sender, EventArgs e)
    {
        if (Parent is TabbedPage tabbedPage)
        {
            foreach (var page in tabbedPage.Children)
            {
                TabBadge.SetBadgeText(page, null);
            }
        }
    }

    private void OnResetBadgesClicked(object sender, EventArgs e)
    {
        _messageCount = 12;

        if (Parent is TabbedPage tabbedPage)
        {
            var homePage = tabbedPage.Children.FirstOrDefault(p => p.Title == "Home");
            var messagesPage = tabbedPage.Children.FirstOrDefault(p => p.Title == "Messages");
            var alertsPage = tabbedPage.Children.FirstOrDefault(p => p.Title == "Alerts");

            if (homePage != null)
            {
                TabBadge.SetBadgeText(homePage, "5");
                TabBadge.SetBadgeColor(homePage, Colors.Red);
            }

            if (messagesPage != null)
            {
                TabBadge.SetBadgeText(messagesPage, "12");
                TabBadge.SetBadgeColor(messagesPage, Color.FromArgb("#FF5722"));
            }

            if (alertsPage != null)
            {
                TabBadge.SetBadgeText(alertsPage, "99+");
                TabBadge.SetBadgeColor(alertsPage, Color.FromArgb("#4CAF50"));
            }
        }
    }
}
