using BarberAppointmentManager.Data;
using BarberAppointmentManager.Logic;
using BarberAppointmentManager.Domain.Entities;
using BarberAppointmentManager.Domain.Enums;
using BarberAppointmentManager.UI;

namespace BarberAppointmentManager.Pages;

public class ServicesPage : PageBase
{
    private readonly InputBox nameBox = new() { PlaceholderText = "e.g. Haircut + beard" };
    private readonly InputBox priceBox = new() { PlaceholderText = "e.g. 150" };
    private readonly ModernGrid grid = new() { Dock = DockStyle.Fill };
    private Label countLabel = null!;

    public ServicesPage(AppServices services, IAppHost host) : base(services, host)
    {
        EnableScroll(820, 520);
        var root = Ui.Table(1, Ui.Row(190), Ui.FillRow());
        root.Dock = DockStyle.Fill;
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        root.Controls.Add(BuildServiceForm(), 0, 0);
        root.Controls.Add(BuildServiceList(), 0, 1);
        Controls.Add(root);
        BindGrid();
    }

    private Control BuildServiceForm()
    {
        var add = Ui.Button("Add service");
        add.Click += (_, _) => AddService();
        nameBox.EnterPressed += (_, _) => AddService();
        priceBox.EnterPressed += (_, _) => AddService();
        return CreateServiceForm(add);
    }

    private Control CreateServiceForm(RoundedButton add)
    {
        var formCard = new Card { Dock = DockStyle.Fill, Margin = new Padding(0, 0, 0, Theme.S(16)) };
        var row = Ui.Table(3, Ui.FillRow());
        row.Dock = DockStyle.Fill;
        row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60));
        row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));
        row.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, Theme.S(160)));
        row.Controls.Add(Ui.Field("Service name", nameBox), 0, 0);
        row.Controls.Add(Ui.Field("Price (C$)", priceBox), 1, 0);
        var addField = Ui.Field("", add);
        addField.Margin = Padding.Empty;
        row.Controls.Add(addField, 2, 0);
        formCard.Controls.Add(row);
        formCard.Controls.Add(Ui.CardHeader("New service", out _));
        return formCard;
    }

    private Control BuildServiceList()
    {
        var listCard = new Card { Dock = DockStyle.Fill };
        listCard.Controls.Add(grid);
        var remove = Ui.Button("Delete selected", ButtonKind.Danger, 150);
        remove.Click += (_, _) => DeleteSelected();
        listCard.Controls.Add(Ui.CardHeader("Services", out countLabel, remove));
        return listCard;
    }

    private void BindGrid()
    {
        grid.Bind(Services.Catalog.GetAll().Select(s => new { s.Id, s.Name, Price = Fmt.Money(s.Price) }).ToList());
        countLabel.Text = $"Services ({Data.Services.Count})";
    }

    private void AddService()
    {
        var result = Services.Catalog.Add(nameBox.Text, priceBox.Text);
        if (!result.Success) { Host.Toast(result.Message, true); return; }

        nameBox.Clear();
        priceBox.Clear();
        nameBox.Focus();
        BindGrid();
        Host.Toast(result.Message);
    }

    private void DeleteSelected()
    {
        if (grid.SelectedId is not int id) { Host.Toast("Select a service in the table first.", true); return; }
        var check = Services.Catalog.CanDelete(id);
        if (!check.Success) { Host.Toast(check.Message, true); return; }

        string name = Data.Services.First(s => s.Id == id).Name;
        if (MessageBox.Show($"Delete {name}?", "Delete service", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

        var result = Services.Catalog.Delete(id);
        BindGrid();
        Host.Toast(result.Message, !result.Success);
    }
}
