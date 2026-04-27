using System.Drawing;
using System.Windows.Forms;
using ZERNYX.CloudControl.Controls;
using ZERNYX.CloudControl.Theme;

namespace ZERNYX.CloudControl.Forms;

public class MainForm : Form
{
    private readonly Panel _sidebar;
    private readonly Panel _content;
    private readonly Label _pageTitle;
    private readonly List<SidebarButton> _buttons = [];

    public MainForm()
    {
        Text = "ZERNYX Cloud Control";
        Width = 1240;
        Height = 760;
        MinimumSize = new Size(1080, 680);

        AppTheme.ApplyForm(this);

        _sidebar = BuildSidebar();
        _content = BuildContent();
        _pageTitle = BuildPageTitle();

        Controls.Add(_content);
        Controls.Add(_sidebar);

        Navigate("dashboard");
    }

    private Panel BuildSidebar()
    {
        Panel sidebar = new()
        {
            Dock = DockStyle.Left,
            Width = 244,
            BackColor = AppColors.Sidebar,
            Padding = new Padding(0)
        };

        Panel brand = new()
        {
            Dock = DockStyle.Top,
            Height = 104,
            BackColor = AppColors.Sidebar,
            Padding = new Padding(18)
        };

        Label logo = new()
        {
            Text = "ZERNYX",
            Dock = DockStyle.Top,
            Height = 30,
            Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold),
            ForeColor = Color.White
        };

        Label subtitle = new()
        {
            Text = "Cloud Control",
            Dock = DockStyle.Top,
            Height = 24,
            Font = AppFonts.Small,
            ForeColor = Color.FromArgb(180, 198, 225)
        };

        brand.Controls.Add(subtitle);
        brand.Controls.Add(logo);

        sidebar.Controls.Add(CreateButton("Configuración", "settings"));
        sidebar.Controls.Add(CreateButton("Reportes", "reports"));
        sidebar.Controls.Add(CreateButton("Auditoría", "audit"));
        sidebar.Controls.Add(CreateButton("Costos", "costs"));
        sidebar.Controls.Add(CreateButton("Recursos Azure", "resources"));
        sidebar.Controls.Add(CreateButton("Dashboard", "dashboard"));
        sidebar.Controls.Add(brand);

        return sidebar;
    }

    private SidebarButton CreateButton(string text, string key)
    {
        SidebarButton button = new(text, key);
        button.Click += (_, _) => Navigate(key);
        _buttons.Add(button);
        return button;
    }

    private Panel BuildContent()
    {
        Panel wrapper = new()
        {
            Dock = DockStyle.Fill,
            BackColor = AppColors.Background,
            Padding = new Padding(22)
        };

        return wrapper;
    }

    private Label BuildPageTitle()
    {
        Label title = new()
        {
            Dock = DockStyle.Top,
            Height = 48,
            Font = AppFonts.Title,
            ForeColor = AppColors.Text
        };

        return title;
    }

    private void Navigate(string pageKey)
    {
        foreach (SidebarButton button in _buttons)
        {
            button.SetActive(button.PageKey == pageKey);
        }

        _content.Controls.Clear();
        _content.Controls.Add(_pageTitle);

        UserControl page = pageKey switch
        {
            "dashboard" => new DashboardForm(),
            "resources" => new ResourcesForm(),
            "costs" => new CostsForm(),
            "audit" => new AuditForm(),
            "reports" => new ReportsForm(),
            "settings" => new SettingsForm(),
            _ => new DashboardForm()
        };

        _pageTitle.Text = pageKey switch
        {
            "dashboard" => "Dashboard ejecutivo",
            "resources" => "Recursos Azure",
            "costs" => "Costos cloud",
            "audit" => "Auditoría y oportunidades",
            "reports" => "Reportes ejecutivos",
            "settings" => "Configuración",
            _ => "Dashboard ejecutivo"
        };

        page.Dock = DockStyle.Fill;
        _content.Controls.Add(page);
        page.BringToFront();
    }
}