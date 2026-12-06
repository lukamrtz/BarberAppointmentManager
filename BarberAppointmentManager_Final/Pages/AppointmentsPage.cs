using BarberAppointmentManager.Data;
using BarberAppointmentManager.Logic;
using BarberAppointmentManager.Domain.Entities;
using BarberAppointmentManager.Domain.Enums;
using BarberAppointmentManager.UI;

namespace BarberAppointmentManager.Pages;

public class AppointmentsPage : PageBase
{
    private readonly ModernCombo clientBox = new();
    private readonly ModernCombo serviceBox = new();
    private readonly DateField dateField = new();
    private readonly SlotPicker slots = new() { Dock = DockStyle.Fill };
    private readonly InputBox notesBox = new() { PlaceholderText = "Optional" };
    private readonly ModernGrid grid = new() { Dock = DockStyle.Fill };
    private readonly Dictionary<AppointmentFilter, RoundedButton> filterButtons = new();
    private AppointmentFilter filter = AppointmentFilter.Upcoming;

    public AppointmentsPage(AppServices services, IAppHost host) : base(services, host)
    {
        EnableScroll(900, 620);

        clientBox.Placeholder = "Choose a client";
        serviceBox.Placeholder = "Choose a service";
        clientBox.SetItems(Data.Clients.OrderBy(c => c.Name));
        serviceBox.SetItems(Data.Services.OrderBy(s => s.Name));
        dateField.ValueChanged += (_, _) => RefreshSlots();

        var root = Ui.Table(2, Ui.FillRow());
        root.Dock = DockStyle.Fill;
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, Theme.S(400)));
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        root.Controls.Add(BuildFormCard(), 0, 0);
        root.Controls.Add(BuildListCard(), 1, 0);
        Controls.Add(root);

        RefreshSlots();
        BindGrid();
    }

    private Card BuildFormCard()
    {
        var card = new Card { Dock = DockStyle.Fill, Margin = new Padding(0, 0, Theme.S(16), 0) };
        var form = Ui.Table(1, Ui.Row(72), Ui.Row(72), Ui.Row(72), Ui.Row(28), Ui.FillRow(), Ui.Row(72), Ui.Row(50));
        form.Dock = DockStyle.Fill;
        form.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        var timesLabel = Ui.Muted("Available times (greyed out = already booked)", true);
        timesLabel.Dock = DockStyle.Fill;
        timesLabel.Padding = new Padding(Theme.S(2), 0, 0, Theme.S(4));

        var create = Ui.Button("Book appointment", ButtonKind.Primary, 200, 44);
        create.Dock = DockStyle.Fill;
        create.Click += (_, _) => CreateAppointment();

        form.Controls.Add(Ui.Field("Client", clientBox), 0, 0);
        form.Controls.Add(Ui.Field("Service", serviceBox), 0, 1);
        form.Controls.Add(Ui.Field("Date", dateField), 0, 2);
        form.Controls.Add(timesLabel, 0, 3);
        form.Controls.Add(slots, 0, 4);
        form.Controls.Add(Ui.Field("Notes", notesBox), 0, 5);
        form.Controls.Add(create, 0, 6);

        foreach (Control c in form.Controls) c.Margin = new Padding(0, 0, 0, Theme.S(6));
        card.Controls.Add(form);
        card.Controls.Add(Ui.CardHeader("New appointment", out _));
        return card;
    }

    private Card BuildListCard()
    {
        var card = new Card { Dock = DockStyle.Fill };
        var filters = BuildFilterControls();
        card.Controls.Add(grid);
        card.Controls.Add(Ui.CardHeader("Appointments", out _, filters.ToArray()));
        card.Controls.Add(BuildStatusActions());
        return card;
    }

    private List<Control> BuildFilterControls()
    {
        var controls = new List<Control>();
        foreach (var option in Enum.GetValues<AppointmentFilter>())
            controls.Add(CreateFilterButton(option));
        UpdateFilterButtons();
        return controls;
    }

    private Control CreateFilterButton(AppointmentFilter option)
    {
        var button = Ui.Button(option.ToString(), ButtonKind.Secondary,
            option == AppointmentFilter.Upcoming ? 100 : 74, 38);
        button.Click += (_, _) => { filter = option; UpdateFilterButtons(); BindGrid(); };
        filterButtons[option] = button;
        return button;
    }

    private Control BuildStatusActions()
    {
        var actions = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom, Height = Theme.S(58),
            Padding = new Padding(0, Theme.S(14), 0, 0), WrapContents = false
        };
        AddStatusButton(actions, "Confirm", ButtonKind.Secondary, 110, AppointmentStatus.Confirmed);
        AddStatusButton(actions, "Mark completed", ButtonKind.Primary, 150, AppointmentStatus.Completed);
        AddStatusButton(actions, "Cancel appointment", ButtonKind.Danger, 170, AppointmentStatus.Cancelled);
        return actions;
    }

    private void AddStatusButton(FlowLayoutPanel actions, string text, ButtonKind kind, int width, string status)
    {
        var button = Ui.Button(text, kind, width);
        button.Margin = new Padding(0, 0, Theme.S(8), 0);
        button.Click += (_, _) => SetStatus(status);
        actions.Controls.Add(button);
    }

    private void UpdateFilterButtons()
    {
        foreach (var pair in filterButtons)
            pair.Value.Kind = pair.Key == filter ? ButtonKind.Primary : ButtonKind.Secondary;
    }

    private void RefreshSlots()
    {
        bool closed = ScheduleManager.GetWorkWindows(dateField.Value, Data).Count == 0;
        slots.SetSlots(ScheduleManager.GetSlots(dateField.Value, Data),
            closed ? "Closed this day. Change it in Availability." : "No times left for this day.");
    }

    private void BindGrid()
    {
        grid.Bind(Services.Appointments.Query(filter).Select(a => new
        {
            a.Id,
            Date = Fmt.RelativeDate(a.Start),
            Time = Fmt.Time(a.Start),
            a.Client,
            a.Service,
            a.Status,
            a.Notes
        }).ToList());
    }

    private void CreateAppointment()
    {
        if (clientBox.SelectedItem is not Client client) { Host.Toast("Add a client first (Clients page).", true); return; }
        if (serviceBox.SelectedItem is not Service service) { Host.Toast("Add a service first (Services page).", true); return; }
        if (slots.SelectedStart is not DateTime start) { Host.Toast("Pick a time from the list.", true); return; }

        var result = Services.Appointments.Book(client.Id, service.Id, start, AppointmentStatus.Confirmed, notesBox.Text);
        if (!result.Success) { Host.Toast(result.Message, true); RefreshSlots(); return; }

        notesBox.Clear();
        RefreshSlots();
        BindGrid();
        Host.Toast(result.Message);
    }

    private void SetStatus(string status)
    {
        if (grid.SelectedId is not int id) { Host.Toast("Select an appointment in the table first.", true); return; }
        if (status == AppointmentStatus.Cancelled &&
            MessageBox.Show("Cancel this appointment? The time will become available again.", "Cancel appointment",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

        var result = Services.Appointments.SetStatus(id, status);
        if (!result.Success) { Host.Toast(result.Message, true); return; }

        BindGrid();
        grid.SelectById(id);
        RefreshSlots();
        Host.Toast(result.Message);
    }
}
