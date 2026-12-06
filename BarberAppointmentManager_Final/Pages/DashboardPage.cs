using BarberAppointmentManager.Data;
using BarberAppointmentManager.Logic;
using BarberAppointmentManager.Domain.Entities;
using BarberAppointmentManager.Domain.Enums;
using BarberAppointmentManager.UI;

namespace BarberAppointmentManager.Pages;

public class DashboardPage : PageBase
{
    private readonly ModernGrid upcomingGrid = new() { Dock = DockStyle.Fill };

    public DashboardPage(AppServices services, IAppHost host) : base(services, host)
    {
        EnableScroll(820, 560);
        var root = CreateDashboardLayout();
        root.Controls.Add(BuildStats(), 0, 0);
        root.Controls.Add(BuildHoursCard(), 0, 1);
        root.Controls.Add(BuildUpcomingCard(), 0, 2);
        Controls.Add(root);
        BindUpcoming();
    }

    private static TableLayoutPanel CreateDashboardLayout()
    {
        var root = Ui.Table(1, Ui.Row(116), Ui.Row(124), Ui.FillRow());
        root.Dock = DockStyle.Fill;
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        return root;
    }

    private Control BuildStats()
    {
        var snapshot = Services.Appointments.GetDashboardStats();
        var stats = Ui.Table(4, Ui.FillRow());
        stats.Dock = DockStyle.Fill;
        stats.Margin = new Padding(0, 0, 0, Theme.S(16));
        for (int i = 0; i < 4; i++) stats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
        stats.Controls.Add(StatCard("Today's appointments", snapshot.TodayCount.ToString(), Theme.Text, true), 0, 0);
        stats.Controls.Add(StatCard("Pending approval", snapshot.Pending.ToString(), snapshot.Pending > 0 ? Theme.Warning : Theme.Text, true), 1, 0);
        stats.Controls.Add(StatCard("Completed today", snapshot.CompletedToday.ToString(), Theme.Success, true), 2, 0);
        stats.Controls.Add(StatCard("Today's revenue", Fmt.Money(snapshot.RevenueToday), Theme.Text, false), 3, 0);
        return stats;
    }

    private Control BuildHoursCard()
    {
        var card = new Card { Dock = DockStyle.Fill, Margin = new Padding(0, 0, 0, Theme.S(16)) };
        card.Controls.Add(BuildHoursLabel());
        card.Controls.Add(Ui.Muted("YOUR HOURS TODAY", true));
        card.Controls.Add(BuildChangeHoursButton());
        return card;
    }

    private Control BuildHoursLabel() => new Label
    {
        Text = Fmt.LongDate(DateTime.Today) + "  |  " + ScheduleManager.DescribeDay(DateTime.Today, Data),
        Dock = DockStyle.Fill, Font = Theme.Heading, ForeColor = Theme.Text,
        TextAlign = ContentAlignment.MiddleLeft
    };

    private Control BuildChangeHoursButton()
    {
        var holder = new Panel { Dock = DockStyle.Right, Width = Theme.S(172), Padding = Theme.P(12, 10, 0, 10) };
        var button = Ui.Button("Change today", ButtonKind.Secondary, 160);
        button.Dock = DockStyle.Fill;
        button.Click += (_, _) => Host.NavigateTo("Availability");
        holder.Controls.Add(button);
        return holder;
    }

    private Control BuildUpcomingCard()
    {
        var card = new Card { Dock = DockStyle.Fill };
        card.Controls.Add(upcomingGrid);
        card.Controls.Add(Ui.CardHeader("Upcoming appointments", out _));
        return card;
    }

    private void BindUpcoming()
    {
        upcomingGrid.Bind(Services.Appointments.Query(AppointmentFilter.Upcoming).Take(50)
            .Select(a => new
            {
                Date = Fmt.RelativeDate(a.Start),
                Time = Fmt.Time(a.Start),
                a.Client,
                a.Service,
                a.Status
            }).ToList());
    }

    private static Card StatCard(string title, string value, Color valueColor, bool gap)
    {
        var card = new Card
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 0, gap ? Theme.S(16) : 0, 0),
            Padding = Theme.P(20, 16, 20, 12)
        };
        var number = new Label
        {
            Text = value,
            Dock = DockStyle.Fill,
            Font = Theme.Display,
            ForeColor = valueColor,
            TextAlign = ContentAlignment.MiddleLeft
        };
        var caption = Ui.Muted(title);
        caption.Dock = DockStyle.Top;
        caption.Height = Theme.S(24);
        caption.TextAlign = ContentAlignment.MiddleLeft;
        card.Controls.Add(number);
        card.Controls.Add(caption);
        return card;
    }
}
