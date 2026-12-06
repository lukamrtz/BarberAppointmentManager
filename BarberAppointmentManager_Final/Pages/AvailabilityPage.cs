using BarberAppointmentManager.Data;
using BarberAppointmentManager.Logic;
using BarberAppointmentManager.Domain.Entities;
using BarberAppointmentManager.Domain.Enums;
using BarberAppointmentManager.UI;

namespace BarberAppointmentManager.Pages;

public record SlotOption(int Minutes)
{
    public override string ToString() => Minutes == 60 ? "1 hour" : $"{Minutes} minutes";
}

public record ChangeOption(ExceptionKind Kind, string Label)
{
    public override string ToString() => Label;
}

/// <summary>
/// Left: the fixed weekly schedule, set once.
/// Right: quick one-off changes for a specific date (day off, different hours, blocked time).
/// </summary>
public class AvailabilityPage : PageBase
{
    private sealed class DayRow
    {
        public DayOfWeek Day;
        public ToggleSwitch Toggle = new();
        public TimeCombo Start = new();
        public TimeCombo End = new();
    }

    private static readonly DayOfWeek[] WeekOrder =
    {
        DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday,
        DayOfWeek.Friday, DayOfWeek.Saturday, DayOfWeek.Sunday
    };

    private readonly List<DayRow> dayRows = new();
    private readonly ToggleSwitch breakToggle = new();
    private readonly TimeCombo breakStart = new();
    private readonly TimeCombo breakEnd = new();
    private readonly ModernCombo slotBox = new();

    private readonly DateField changeDate = new();
    private readonly ModernCombo changeKind = new();
    private readonly TimeCombo changeFrom = new();
    private readonly TimeCombo changeTo = new();
    private readonly InputBox changeNote = new() { PlaceholderText = "e.g. Dentist" };
    private readonly Label changeHint = new();
    private readonly ModernGrid changesGrid = new() { Dock = DockStyle.Fill };

    public AvailabilityPage(AppServices services, IAppHost host) : base(services, host)
    {
        EnableScroll(940, 640);

        var root = Ui.Table(2, Ui.FillRow());
        root.Dock = DockStyle.Fill;
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, Theme.S(520)));
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        root.Controls.Add(BuildWeeklyCard(), 0, 0);
        root.Controls.Add(BuildChangesCard(), 1, 0);
        Controls.Add(root);

        LoadWeekly();
        PrefillChangeTimes();
        UpdateChangeUi();
        BindChanges();
    }

    // ---------- Weekly schedule ----------

    private Card BuildWeeklyCard()
    {
        var card = new Card { Dock = DockStyle.Fill, Margin = new Padding(0, 0, Theme.S(16), 0) };
        var layout = CreateWeeklyLayout();
        AddDayRows(layout);
        AddBreakRow(layout);
        AddSlotLength(layout);
        AddSaveWeeklyButton(layout);
        card.Controls.Add(layout);
        card.Controls.Add(Ui.CardHeader("Weekly hours", out _));
        return card;
    }

    private static TableLayoutPanel CreateWeeklyLayout()
    {
        var layout = Ui.Table(1,
            Ui.Row(46), Ui.Row(46), Ui.Row(46), Ui.Row(46), Ui.Row(46), Ui.Row(46), Ui.Row(46),
            Ui.Row(54), Ui.Row(76), Ui.Row(50));
        layout.Dock = DockStyle.Top;
        layout.Height = Theme.S(46 * 7 + 54 + 76 + 50);
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        return layout;
    }

    private void AddDayRows(TableLayoutPanel layout)
    {
        for (int i = 0; i < WeekOrder.Length; i++)
        {
            var row = new DayRow { Day = WeekOrder[i] };
            row.Toggle.CheckedChanged += (_, _) => row.Start.Enabled = row.End.Enabled = row.Toggle.Checked;
            dayRows.Add(row);
            layout.Controls.Add(BuildTimeRow(row.Toggle, WeekOrder[i].ToString(), row.Start, row.End), 0, i);
        }
    }

    private void AddBreakRow(TableLayoutPanel layout)
    {
        breakToggle.CheckedChanged += (_, _) => breakStart.Enabled = breakEnd.Enabled = breakToggle.Checked;
        layout.Controls.Add(BuildTimeRow(breakToggle, "Daily break", breakStart, breakEnd), 0, 7);
    }

    private void AddSlotLength(TableLayoutPanel layout)
    {
        slotBox.SetItems(new object[] { new SlotOption(15), new SlotOption(20), new SlotOption(30), new SlotOption(45), new SlotOption(60) }, 2);
        var slotField = Ui.Field("Time reserved for each appointment", slotBox);
        slotField.Margin = new Padding(0, Theme.S(8), 0, 0);
        layout.Controls.Add(slotField, 0, 8);
    }

    private void AddSaveWeeklyButton(TableLayoutPanel layout)
    {
        var save = Ui.Button("Save weekly hours", ButtonKind.Primary, 190, 42);
        save.Anchor = AnchorStyles.Left;
        save.Click += (_, _) => SaveWeekly();
        layout.Controls.Add(save, 0, 9);
    }

    private static Control BuildTimeRow(ToggleSwitch toggle, string title, TimeCombo start, TimeCombo end)
    {
        var row = Ui.Table(5, Ui.FillRow());
        row.Dock = DockStyle.Fill;
        row.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, Theme.S(60)));
        row.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, Theme.S(110)));
        row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        row.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, Theme.S(30)));
        row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));

        toggle.Anchor = AnchorStyles.Left;
        var name = TimeRowLabel(title, Theme.Body, Theme.Text, ContentAlignment.MiddleLeft);
        var to = TimeRowLabel("to", Theme.Small, Theme.TextMuted, ContentAlignment.MiddleCenter);
        start.Dock = DockStyle.Fill;
        end.Dock = DockStyle.Fill;
        start.Margin = new Padding(0, Theme.S(3), 0, Theme.S(3));
        end.Margin = new Padding(0, Theme.S(3), 0, Theme.S(3));

        row.Controls.Add(toggle, 0, 0);
        row.Controls.Add(name, 1, 0);
        row.Controls.Add(start, 2, 0);
        row.Controls.Add(to, 3, 0);
        row.Controls.Add(end, 4, 0);
        return row;
    }

    private static Label TimeRowLabel(string text, Font font, Color color, ContentAlignment alignment) => new()
    {
        Text = text, Dock = DockStyle.Fill, Font = font, ForeColor = color, TextAlign = alignment
    };

    private void LoadWeekly()
    {
        var schedule = Data.Schedule;
        foreach (var row in dayRows)
        {
            var day = schedule.Days.FirstOrDefault(d => d.Day == row.Day) ?? new DaySchedule { Day = row.Day };
            row.Toggle.Checked = day.IsOpen;
            row.Start.Value = day.Start;
            row.End.Value = day.End;
            row.Start.Enabled = row.End.Enabled = day.IsOpen;
        }
        breakToggle.Checked = schedule.BreakEnabled;
        breakStart.Value = schedule.BreakStart;
        breakEnd.Value = schedule.BreakEnd;
        breakStart.Enabled = breakEnd.Enabled = schedule.BreakEnabled;
        for (int i = 0; i < slotBox.Items.Count; i++)
            if (slotBox.Items[i] is SlotOption o && o.Minutes == schedule.SlotMinutes) slotBox.SelectedIndex = i;
    }

    private void SaveWeekly()
    {
        var days = dayRows.Select(r => new DaySchedule
        {
            Day = r.Day,
            IsOpen = r.Toggle.Checked,
            Start = r.Start.Value,
            End = r.End.Value
        }).ToList();
        int minutes = slotBox.SelectedItem is SlotOption option ? option.Minutes : Data.Schedule.SlotMinutes;

        var result = Services.Schedule.SaveWeekly(days, breakToggle.Checked, breakStart.Value, breakEnd.Value, minutes);
        Host.Toast(result.Message, !result.Success);
    }

    // ---------- Changes for a specific day ----------

    private Card BuildChangesCard()
    {
        var card = new Card { Dock = DockStyle.Fill };
        ConfigureChangeInputs();
        card.Controls.Add(changesGrid);
        card.Controls.Add(Ui.CardHeader("Upcoming changes", out _, BuildRemoveButton()));
        card.Controls.Add(BuildChangeForm());
        card.Controls.Add(changeHint);
        card.Controls.Add(Ui.CardHeader("Change a specific day", out _));
        return card;
    }

    private void ConfigureChangeInputs()
    {
        changeKind.SetItems(new object[]
        {
            new ChangeOption(ExceptionKind.DayOff, "Day off"),
            new ChangeOption(ExceptionKind.CustomHours, "Different hours"),
            new ChangeOption(ExceptionKind.BlockRange, "Block some time")
        });
        changeKind.SelectedIndexChanged += (_, _) => { PrefillChangeTimes(); UpdateChangeUi(); };
        changeDate.ValueChanged += (_, _) => PrefillChangeTimes();
        changeHint.Dock = DockStyle.Top;
        changeHint.Height = Theme.S(46);
        changeHint.Font = Theme.Small;
        changeHint.ForeColor = Theme.TextMuted;
    }

    private Control BuildRemoveButton()
    {
        var remove = Ui.Button("Remove selected", ButtonKind.Danger, 150, 38);
        remove.Click += (_, _) => RemoveChange();
        return remove;
    }

    private Control BuildChangeForm()
    {
        var form = Ui.Table(2, Ui.Row(72), Ui.Row(72), Ui.Row(72));
        form.Dock = DockStyle.Top;
        form.Height = Theme.S(72 * 3);
        form.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        form.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        AddChangeFields(form);
        return form;
    }

    private void AddChangeFields(TableLayoutPanel form)
    {
        var save = Ui.Button("Save change", ButtonKind.Primary, 140);
        save.Click += (_, _) => SaveChange();
        form.Controls.Add(Ui.Field("Date", changeDate), 0, 0);
        form.Controls.Add(Ui.Field("What changes?", changeKind), 1, 0);
        form.Controls.Add(Ui.Field("From", changeFrom), 0, 1);
        form.Controls.Add(Ui.Field("To", changeTo), 1, 1);
        form.Controls.Add(Ui.Field("Note", changeNote), 0, 2);
        form.Controls.Add(Ui.Field("", save), 1, 2);
    }

    private ExceptionKind CurrentKind => changeKind.SelectedItem is ChangeOption o ? o.Kind : ExceptionKind.DayOff;

    private void UpdateChangeUi()
    {
        bool needsTimes = CurrentKind != ExceptionKind.DayOff;
        changeFrom.Enabled = changeTo.Enabled = needsTimes;
        changeHint.Text = CurrentKind switch
        {
            ExceptionKind.DayOff => "Closed all day. Nobody can book that date.",
            ExceptionKind.CustomHours => "Replaces your normal hours for that date, e.g. start late or leave early.",
            _ => "Keeps your normal hours but makes this range unavailable, e.g. an errand."
        };
    }

    private void PrefillChangeTimes()
    {
        if (CurrentKind == ExceptionKind.CustomHours)
        {
            var day = Data.Schedule.Days.FirstOrDefault(d => d.Day == changeDate.Value.DayOfWeek);
            changeFrom.Value = day?.Start ?? TimeSpan.FromHours(9);
            changeTo.Value = day?.End ?? TimeSpan.FromHours(18);
        }
        else if (CurrentKind == ExceptionKind.BlockRange)
        {
            changeFrom.Value = TimeSpan.FromHours(12);
            changeTo.Value = TimeSpan.FromHours(13);
        }
    }

    private void SaveChange()
    {
        var kind = CurrentKind;
        var exception = new ScheduleException
        {
            Date = changeDate.Value.Date,
            Kind = kind,
            Start = changeFrom.Value,
            End = changeTo.Value,
            Note = changeNote.Text.Trim()
        };

        var check = Services.Schedule.ValidateException(exception);
        if (!check.Success) { Host.Toast(check.Message, true); return; }

        int affected = Services.Schedule.CountAffected(exception);
        if (affected > 0 && MessageBox.Show(
                $"{affected} active appointment(s) fall outside the new hours. They will not be cancelled automatically " +
                "- you will need to reschedule or cancel them.\n\nSave this change anyway?",
                "Appointments affected", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;

        var result = Services.Schedule.AddException(exception);
        if (!result.Success) { Host.Toast(result.Message, true); return; }

        changeNote.Clear();
        BindChanges();
        Host.Toast(result.Message);
    }

    private void RemoveChange()
    {
        if (changesGrid.SelectedId is not int id) { Host.Toast("Select a change in the table first.", true); return; }
        var result = Services.Schedule.RemoveException(id);
        BindChanges();
        Host.Toast(result.Message, !result.Success);
    }

    private void BindChanges()
    {
        changesGrid.Bind(Services.Schedule.GetUpcomingExceptions()
            .Select(x => new
            {
                x.Id,
                Date = Fmt.ShortDate(x.Date),
                Change = x.Kind switch
                {
                    ExceptionKind.DayOff => "Day off",
                    ExceptionKind.CustomHours => "Different hours",
                    _ => "Blocked"
                },
                Hours = x.Kind == ExceptionKind.DayOff ? "All day" : $"{Fmt.Time(x.Start)} - {Fmt.Time(x.End)}",
                x.Note
            }).ToList());
    }
}
