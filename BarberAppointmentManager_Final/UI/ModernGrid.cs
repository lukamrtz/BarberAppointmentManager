namespace BarberAppointmentManager.UI;

/// <summary>Clean, borderless table with generous row height.</summary>
public class ModernGrid : DataGridView
{
    public ModernGrid()
    {
        ConfigureGrid();
        ConfigureHeader();
        ConfigureRows();
    }

    private void ConfigureGrid()
    {
        DoubleBuffered = true;
        BorderStyle = BorderStyle.None;
        BackgroundColor = Theme.Surface;
        GridColor = Color.FromArgb(240, 240, 242);
        EnableHeadersVisualStyles = false;
        CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        RowHeadersVisible = false;
        ReadOnly = true;
        AllowUserToAddRows = false;
        AllowUserToDeleteRows = false;
        AllowUserToResizeRows = false;
        SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        MultiSelect = false;
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
    }

    private void ConfigureHeader()
    {
        ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        ColumnHeadersHeight = Theme.S(40);
        ColumnHeadersDefaultCellStyle.BackColor = Theme.Surface;
        ColumnHeadersDefaultCellStyle.ForeColor = Theme.TextMuted;
        ColumnHeadersDefaultCellStyle.SelectionBackColor = Theme.Surface;
        ColumnHeadersDefaultCellStyle.SelectionForeColor = Theme.TextMuted;
        ColumnHeadersDefaultCellStyle.Font = Theme.SmallBold;
        ColumnHeadersDefaultCellStyle.Padding = Theme.P(10, 0, 0, 0);
    }

    private void ConfigureRows()
    {
        DefaultCellStyle.BackColor = Theme.Surface;
        DefaultCellStyle.ForeColor = Theme.Text;
        DefaultCellStyle.SelectionBackColor = Theme.AccentSoft;
        DefaultCellStyle.SelectionForeColor = Theme.Text;
        DefaultCellStyle.Font = Theme.Body;
        DefaultCellStyle.Padding = Theme.P(10, 0, 6, 0);
        RowTemplate.Height = Theme.S(44);
    }

    /// <summary>Binds a list; a column named "Id" is kept but hidden.</summary>
    public void Bind<T>(IList<T> rows)
    {
        DataSource = null;
        DataSource = rows;
        if (Columns.Contains("Id")) Columns["Id"]!.Visible = false;
        ClearSelection();
    }

    public int? SelectedId
    {
        get
        {
            if (SelectedRows.Count == 0 || !Columns.Contains("Id")) return null;
            var v = SelectedRows[0].Cells["Id"].Value;
            return v == null ? null : Convert.ToInt32(v);
        }
    }

    public void SelectById(int id)
    {
        foreach (DataGridViewRow row in Rows)
        {
            if (row.Cells["Id"].Value != null && Convert.ToInt32(row.Cells["Id"].Value) == id)
            {
                row.Selected = true;
                return;
            }
        }
    }

    protected override void OnCellFormatting(DataGridViewCellFormattingEventArgs e)
    {
        base.OnCellFormatting(e);
        if (e.RowIndex < 0 || e.ColumnIndex < 0 || Columns[e.ColumnIndex].Name != "Status") return;
        string status = e.Value?.ToString() ?? "";
        Color color = status switch
        {
            "Pending" => Theme.Warning,
            "Confirmed" => Theme.Info,
            "Completed" => Theme.Success,
            "Cancelled" => Theme.Danger,
            _ => Theme.Text
        };
        e.Value = "\u25CF  " + status;
        e.FormattingApplied = true;
        if (e.CellStyle != null)
        {
            e.CellStyle.ForeColor = color;
            e.CellStyle.SelectionForeColor = color;
            e.CellStyle.Font = Theme.BodyBold;
        }
    }
}
