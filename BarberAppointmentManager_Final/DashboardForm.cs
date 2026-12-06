using BarberAppointmentManager.Data;
using BarberAppointmentManager.Logic;
using BarberAppointmentManager.Pages;
using BarberAppointmentManager.UI;
using BarberAppointmentManager.Infrastructure.Persistence;

namespace BarberAppointmentManager;

/// <summary>Main window: sidebar navigation + the page being shown.</summary>
public class DashboardForm : Form, IAppHost
{
    private static readonly (string Key, string Glyph, string Title, string Subtitle)[] PageInfo =
    {
        ("Dashboard", "\uE80F", "Dashboard", "Your day at a glance."),
        ("Appointments", "\uE787", "Appointments", "Book, confirm and manage appointments."),
        ("Clients", "\uE716", "Clients", "Everyone you cut hair for."),
        ("Services", "\uE8EC", "Services", "What you offer and what it costs."),
        ("Availability", "\uE121", "Availability", "Set your weekly hours once, then adjust single days when something comes up."),
        ("Customer Booking", "\uE8FA", "Customer Booking", "Preview of how a customer would request an appointment.")
    };

    private readonly AppServices services = new(
        new AppData(DataStoreFactory.CreateDefault()));
    private readonly Panel body = new();
    private readonly Label title = new();
    private readonly Label subtitle = new();
    private readonly Dictionary<string, NavButton> navButtons = new();
    private readonly ToastBanner toast = new();

    public DashboardForm()
    {
        AutoScaleMode = AutoScaleMode.None;
        Text = "Barber Appointment Manager";
        Font = Theme.Body;
        BackColor = Theme.Background;
        DoubleBuffered = true;
        StartPosition = FormStartPosition.CenterScreen;

        var area = Screen.FromPoint(Cursor.Position).WorkingArea;
        ClientSize = new Size(Math.Min(Theme.S(1280), area.Width - Theme.S(40)),
                              Math.Min(Theme.S(800), area.Height - Theme.S(90)));
        MinimumSize = new Size(Math.Min(Theme.S(1100), area.Width), Math.Min(Theme.S(700), area.Height));

        BuildShell();
        Controls.Add(toast);
        ShowPage("Dashboard");
    }

    private void BuildShell()
    {
        Controls.Add(BuildMainArea());
        Controls.Add(BuildSidebar());
    }

    private Panel BuildMainArea()
    {
        ConfigureHeaderLabels();
        body.Dock = DockStyle.Fill;
        body.BackColor = Theme.Background;
        var main = new Panel { Dock = DockStyle.Fill, BackColor = Theme.Background, Padding = Theme.P(32, 26, 32, 24) };
        main.Controls.Add(body);
        main.Controls.Add(BuildHeader());
        return main;
    }

    private void ConfigureHeaderLabels()
    {
        title.AutoSize = subtitle.AutoSize = true;
        title.Font = Theme.Title;
        title.ForeColor = Theme.Text;
        title.Margin = Padding.Empty;
        subtitle.Font = Theme.Body;
        subtitle.ForeColor = Theme.TextMuted;
        subtitle.Margin = new Padding(Theme.S(2), Theme.S(2), 0, Theme.S(18));
    }

    private Control BuildHeader()
    {
        var header = new FlowLayoutPanel
        {
            Dock = DockStyle.Top, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
            FlowDirection = FlowDirection.TopDown, WrapContents = false, BackColor = Theme.Background
        };
        header.Controls.Add(title);
        header.Controls.Add(subtitle);
        return header;
    }

    private Panel BuildSidebar()
    {
        var sidebar = new Panel { Dock = DockStyle.Left, Width = Theme.S(240), BackColor = Theme.Sidebar, Padding = Theme.P(16, 0, 16, 16) };
        sidebar.Controls.Add(BuildNavigation());
        sidebar.Controls.Add(BuildFooter());
        sidebar.Controls.Add(BuildBrand());
        return sidebar;
    }

    private Control BuildNavigation()
    {
        var nav = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false,
            BackColor = Theme.Sidebar, Padding = Theme.P(0, 8, 0, 0)
        };
        foreach (var info in PageInfo) AddNavigationButton(nav, info);
        return nav;
    }

    private void AddNavigationButton(FlowLayoutPanel nav, (string Key, string Glyph, string Title, string Subtitle) info)
    {
        var button = new NavButton { Text = info.Key, Glyph = info.Glyph };
        button.Click += (_, _) => NavigateTo(info.Key);
        navButtons[info.Key] = button;
        nav.Controls.Add(button);
    }

    private static Control BuildFooter() => new Label
    {
        Text = "Barber Appointment Manager  v2.0", Dock = DockStyle.Bottom, Height = Theme.S(28),
        Font = Theme.Small, ForeColor = Color.FromArgb(113, 113, 122), TextAlign = ContentAlignment.MiddleLeft
    };

    private static Control BuildBrand()
    {
        var brand = new Panel { Dock = DockStyle.Top, Height = Theme.S(96), BackColor = Theme.Sidebar };
        brand.Controls.Add(new Label
        {
            Text = "Barber", Dock = DockStyle.Fill, Font = new Font("Segoe UI Semibold", 22f),
            ForeColor = Color.White, TextAlign = ContentAlignment.BottomLeft
        });
        brand.Controls.Add(new Label
        {
            Text = "APPOINTMENT MANAGER", Dock = DockStyle.Bottom, Height = Theme.S(28),
            Font = Theme.SmallBold, ForeColor = Color.FromArgb(113, 113, 122), TextAlign = ContentAlignment.TopLeft
        });
        return brand;
    }

    public void Toast(string message, bool isError = false) => toast.Flash(message, isError);

    /// <summary>Deferred so a page can safely ask to navigate from inside its own click handler.</summary>
    public void NavigateTo(string page)
    {
        if (IsHandleCreated) BeginInvoke(new Action(() => ShowPage(page)));
        else ShowPage(page);
    }

    private void ShowPage(string key)
    {
        var info = PageInfo.FirstOrDefault(p => p.Key == key);
        if (info.Key == null) info = PageInfo[0];

        foreach (var pair in navButtons) pair.Value.Active = pair.Key == info.Key;
        title.Text = info.Title;
        subtitle.Text = info.Subtitle;

        body.SuspendLayout();
        var old = body.Controls.Cast<Control>().ToList();
        body.Controls.Clear();
        foreach (var c in old) c.Dispose();

        PageBase page = info.Key switch
        {
            "Appointments" => new AppointmentsPage(services, this),
            "Clients" => new ClientsPage(services, this),
            "Services" => new ServicesPage(services, this),
            "Availability" => new AvailabilityPage(services, this),
            "Customer Booking" => new BookingPage(services, this),
            _ => new DashboardPage(services, this)
        };
        body.Controls.Add(page);
        body.ResumeLayout(true);
    }
}
