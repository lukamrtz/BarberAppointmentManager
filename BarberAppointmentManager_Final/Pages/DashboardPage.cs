using BarberAppointmentManager.Data;
using BarberAppointmentManager.Logic;
using BarberAppointmentManager.Models;
using BarberAppointmentManager.UI;

namespace BarberAppointmentManager.Pages;

public class DashboardPage : PageBase
{
    public DashboardPage(AppServices services, IAppHost host) : base(services, host)
    {
        EnableScroll(820, 560);

        var stats0 = Services.Appointments.GetDashboardStats();

        var root = Ui.Table(1, Ui.Row(116), Ui.Row(124), Ui.FillRow());
        root.Dock = DockStyle.Fill;
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        // Row 1: numbers
        var stats = Ui.Table(4, Ui.FillRow());
        stats.Dock = DockStyle.Fill;
        stats.Margin = new Padding(0, 0, 0, Theme.S(16));
        for (int i = 0; i < 4; i++) stats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
        stats.Controls.Add(StatCard("Today's appointments", stats0.TodayCount.ToString(), Theme.Text, true), 0, 0);
        stats.Controls.Add(StatCard("Pending approval", stats0.Pending.ToString(), stats0.Pending > 0 ? Theme.Warning : Theme.Text, true), 1, 0);
        stats.Controls.Add(StatCard("Completed today", stats0.CompletedToday.ToString(), Theme.Success, true), 2, 0);
        stats.Controls.Add(StatCard("Today's revenue", Fmt.Money(stats0.RevenueToday), Theme.Text, false), 3, 0);
        root.Controls.Add(stats, 0, 0);

        // Row 2: today's hours + shortcut to change them
        var hoursCard = new Card { Dock = DockStyle.Fill, Margin = new Padding(0, 0, 0, Theme.S(16)) };
        var change = Ui.Button("Change today", ButtonKind.Secondary, 160);
        change.Dock = DockStyle.Fill;
        var changeHolder = new Panel { Dock = DockStyle.Right, Width = Theme.S(172), Padding = Theme.P(12, 10, 0, 10) };
        changeHolder.Controls.Add(change);
        change.Click += (_, _) => Host.NavigateTo("Availability");
        var value = new Label
        {
            Text = Fmt.LongDate(DateTime.Today) + "  |  " + ScheduleManager.DescribeDay(DateTime.Today, Data),
            Dock = DockStyle.Fill,
            Font = Theme.Heading,
            ForeColor = Theme.Text,
            TextAlign = ContentAlignment.MiddleLeft
        };
        var caption = Ui.Muted("YOUR HOURS TODAY", true);
        caption.Dock = DockStyle.Top;
        caption.Height = Theme.S(22);
        hoursCard.Controls.Add(value);
        hoursCard.Controls.Add(caption);
        hoursCard.Controls.Add(changeHolder);
        root.Controls.Add(hoursCard, 0, 1);

        // Row 3: upcoming appointments
        var listCard = new Card { Dock = DockStyle.Fill };
        var grid = new ModernGrid { Dock = DockStyle.Fill };
        var header = Ui.CardHeader("Upcoming appointments", out _);
        listCard.Controls.Add(grid);
        listCard.Controls.Add(header);
        root.Controls.Add(listCard, 0, 2);
        Controls.Add(root);

        grid.Bind(Services.Appointments.Query(AppointmentFilter.Upcoming).Take(50)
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
