using System.Drawing;
using System.Windows.Forms;
using ZERNYX.CloudControl.Theme;

namespace ZERNYX.CloudControl.Controls;

public class SidebarButton : Button
{
    public string PageKey { get; }

    public SidebarButton(string text, string pageKey)
    {
        PageKey = pageKey;

        Text = text;
        Height = 42;
        Dock = DockStyle.Top;
        TextAlign = ContentAlignment.MiddleLeft;
        FlatStyle = FlatStyle.Flat;
        Cursor = Cursors.Hand;
        Font = AppFonts.BodyBold;
        BackColor = AppColors.Sidebar;
        ForeColor = Color.White;
        Padding = new Padding(16, 0, 0, 0);

        FlatAppearance.BorderSize = 0;
        FlatAppearance.MouseOverBackColor = AppColors.SidebarHover;
        FlatAppearance.MouseDownBackColor = AppColors.SidebarActive;
    }

    public void SetActive(bool active)
    {
        BackColor = active ? AppColors.SidebarActive : AppColors.Sidebar;
    }
}