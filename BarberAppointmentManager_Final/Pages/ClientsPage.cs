using BarberAppointmentManager.Data;
using BarberAppointmentManager.Logic;
using BarberAppointmentManager.Domain.Entities;
using BarberAppointmentManager.Domain.Enums;
using BarberAppointmentManager.UI;

namespace BarberAppointmentManager.Pages;

public class ClientsPage : PageBase
{
    private readonly InputBox nameBox = new() { PlaceholderText = "e.g. Carlos Mendoza" };
    private readonly InputBox phoneBox = new() { PlaceholderText = "e.g. 8888 1234" };
    private readonly ModernGrid grid = new() { Dock = DockStyle.Fill };
    private readonly InputBox searchBox = new() { PlaceholderText = "Search name or phone", Size = Theme.Sz(250, 38) };
    private Label countLabel = null!;

    public ClientsPage(AppServices services, IAppHost host) : base(services, host)
    {
        EnableScroll(820, 520);
        var root = Ui.Table(1, Ui.Row(190), Ui.FillRow());
        root.Dock = DockStyle.Fill;
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        root.Controls.Add(BuildClientForm(), 0, 0);
        root.Controls.Add(BuildClientList(), 0, 1);
        Controls.Add(root);
        BindGrid();
    }

    private Control BuildClientForm()
    {
        var add = Ui.Button("Add client");
        add.Click += (_, _) => AddClient();
        nameBox.EnterPressed += (_, _) => AddClient();
        phoneBox.EnterPressed += (_, _) => AddClient();
        return CreateClientForm(add);
    }

    private Control CreateClientForm(RoundedButton add)
    {
        var formCard = new Card { Dock = DockStyle.Fill, Margin = new Padding(0, 0, 0, Theme.S(16)) };
        var row = Ui.Table(3, Ui.FillRow());
        row.Dock = DockStyle.Fill;
        row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55));
        row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45));
        row.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, Theme.S(160)));
        row.Controls.Add(Ui.Field("Full name", nameBox), 0, 0);
        row.Controls.Add(Ui.Field("Phone number", phoneBox), 1, 0);
        var addField = Ui.Field("", add);
        addField.Margin = Padding.Empty;
        row.Controls.Add(addField, 2, 0);
        formCard.Controls.Add(row);
        formCard.Controls.Add(Ui.CardHeader("New client", out _));
        return formCard;
    }

    private Control BuildClientList()
    {
        var listCard = new Card { Dock = DockStyle.Fill };
        listCard.Controls.Add(grid);
        searchBox.TextChanged += (_, _) => BindGrid();
        var remove = Ui.Button("Delete selected", ButtonKind.Danger, 150);
        remove.Click += (_, _) => DeleteSelected();
        listCard.Controls.Add(Ui.CardHeader("Clients", out countLabel, searchBox, remove));
        return listCard;
    }

    private void BindGrid()
    {
        var clients = Services.Clients.Search(searchBox.Text);
        grid.Bind(clients.Select(c => new { c.Id, c.Name, c.Phone, Registered = Fmt.Date(c.CreatedAt) }).ToList());
        countLabel.Text = $"Clients ({Data.Clients.Count})";
    }

    private void AddClient()
    {
        var result = Services.Clients.Add(nameBox.Text, phoneBox.Text);
        if (!result.Success) { Host.Toast(result.Message, true); return; }

        nameBox.Clear();
        phoneBox.Clear();
        nameBox.Focus();
        BindGrid();
        Host.Toast(result.Message);
    }

    private void DeleteSelected()
    {
        if (grid.SelectedId is not int id) { Host.Toast("Select a client in the table first.", true); return; }
        var check = Services.Clients.CanDelete(id);
        if (!check.Success) { Host.Toast(check.Message, true); return; }

        string name = Data.Clients.First(c => c.Id == id).Name;
        if (MessageBox.Show($"Delete {name}?", "Delete client", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

        var result = Services.Clients.Delete(id);
        BindGrid();
        Host.Toast(result.Message, !result.Success);
    }
}
