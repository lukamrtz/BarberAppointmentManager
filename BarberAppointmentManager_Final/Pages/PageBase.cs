using BarberAppointmentManager.Data;
using BarberAppointmentManager.Logic;
using BarberAppointmentManager.UI;

namespace BarberAppointmentManager.Pages;

public interface IAppHost
{
    void Toast(string message, bool isError = false);
    void NavigateTo(string page);
}

public abstract class PageBase : Panel
{
    protected AppServices Services { get; }
    protected AppData Data => Services.Data;
    protected IAppHost Host { get; }

    protected PageBase(AppServices services, IAppHost host)
    {
        Services = services;
        Host = host;
        Dock = DockStyle.Fill;
        BackColor = Theme.Background;
        DoubleBuffered = true;
    }

    /// <summary>Lets the page scroll instead of clipping when the window is small.</summary>
    protected void EnableScroll(int minWidth, int minHeight)
    {
        AutoScroll = true;
        AutoScrollMinSize = Theme.Sz(minWidth, minHeight);
    }
}
