using BarberAppointmentManager.Data;
using BarberAppointmentManager.Logic;
using BarberAppointmentManager.Domain.Entities;
using BarberAppointmentManager.Domain.Enums;
using BarberAppointmentManager.UI;

namespace BarberAppointmentManager.Pages;

/// <summary>Local demo of what a customer would see when requesting an appointment.</summary>
public class BookingPage : PageBase
{
    private readonly ModernCombo clientBox = new() { Placeholder = "Choose your name" };
    private readonly ModernCombo serviceBox = new() { Placeholder = "Choose a service" };
    private readonly DateField dateField = new();
    private readonly SlotPicker slots = new() { Dock = DockStyle.Fill };

    public BookingPage(AppServices services, IAppHost host) : base(services, host)
    {
        EnableScroll(700, 620);
        clientBox.SetItems(Data.Clients.OrderBy(c => c.Name));
        serviceBox.SetItems(Data.Services.OrderBy(s => s.Name));
        dateField.ValueChanged += (_, _) => RefreshSlots();
        Controls.Add(BuildBookingContent());
        RefreshSlots();
    }

    private Control BuildBookingContent()
    {
        var root = Ui.Table(3, Ui.FillRow());
        root.Dock = DockStyle.Fill;
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, Theme.S(600)));
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        var card = new Card { Dock = DockStyle.Fill };
        card.Controls.Add(BuildRequestForm());
        card.Controls.Add(Ui.CardHeader("Book your appointment", out _));
        root.Controls.Add(card, 1, 0);
        return root;
    }

    private Control BuildRequestForm()
    {
        var form = Ui.Table(1, Ui.Row(48), Ui.Row(72), Ui.Row(72), Ui.Row(72), Ui.Row(28), Ui.FillRow(), Ui.Row(50));
        form.Dock = DockStyle.Fill;
        form.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        AddRequestFields(form);
        foreach (Control control in form.Controls) control.Margin = new Padding(0, 0, 0, Theme.S(6));
        return form;
    }

    private void AddRequestFields(TableLayoutPanel form)
    {
        var intro = new Label
        {
            Text = "Pick your name, a service and a time. The request is sent as Pending and the barber confirms it.",
            Dock = DockStyle.Fill, Font = Theme.Body, ForeColor = Theme.TextMuted
        };
        var timesLabel = Ui.Muted("Available times", true);
        timesLabel.Dock = DockStyle.Fill;
        timesLabel.Padding = new Padding(Theme.S(2), 0, 0, Theme.S(4));
        var request = Ui.Button("Request appointment", ButtonKind.Primary, 200, 44);
        request.Dock = DockStyle.Fill;
        request.Click += (_, _) => Request();

        form.Controls.Add(intro, 0, 0);
        form.Controls.Add(Ui.Field("Client", clientBox), 0, 1);
        form.Controls.Add(Ui.Field("Service", serviceBox), 0, 2);
        form.Controls.Add(Ui.Field("Date", dateField), 0, 3);
        form.Controls.Add(timesLabel, 0, 4);
        form.Controls.Add(slots, 0, 5);
        form.Controls.Add(request, 0, 6);
    }

    private void RefreshSlots()
    {
        bool closed = ScheduleManager.GetWorkWindows(dateField.Value, Data).Count == 0;
        slots.SetSlots(ScheduleManager.GetSlots(dateField.Value, Data),
            closed ? "The barber is closed this day." : "No times left for this day.");
    }

    private void Request()
    {
        if (clientBox.SelectedItem is not Client client || serviceBox.SelectedItem is not Service service)
        {
            Host.Toast("Register a client and a service first.", true);
            return;
        }
        if (slots.SelectedStart is not DateTime start) { Host.Toast("Pick a time from the list.", true); return; }

        var result = Services.Appointments.Book(client.Id, service.Id, start, AppointmentStatus.Pending, "Customer booking request");
        if (!result.Success) { Host.Toast(result.Message, true); RefreshSlots(); return; }

        RefreshSlots();
        Host.Toast("Request sent. The barber will confirm it.");
    }
}
