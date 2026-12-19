using System.Drawing.Drawing2D;

namespace MiniSupermarket.WinForms;

/// <summary>
/// Nút điều hướng trên Sidebar xanh: nền trong suốt, hover sáng nhẹ,
/// nút đang chọn là mảng trắng bo góc với chữ xanh (giống tông của form đăng nhập).
/// </summary>
internal sealed class SidebarButton : Button
{
    private bool hover;
    private bool active;

    internal SidebarButton()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
            | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        BackColor = Color.Transparent;
        ForeColor = NgocMaiUi.ShellWhite;
        Font = NgocMaiUi.Emphasis;
        Height = 44;
        Margin = new Padding(0, 0, 0, 4);
        TextAlign = ContentAlignment.MiddleLeft;
        Cursor = Cursors.Hand;
        TabStop = true;
    }

    internal bool Active
    {
        get => active;
        set { active = value; Invalidate(); }
    }

    protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { hover = false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnGotFocus(EventArgs e) { Invalidate(); base.OnGotFocus(e); }
    protected override void OnLostFocus(EventArgs e) { Invalidate(); base.OnLostFocus(e); }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaintBackground(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        var rect = new Rectangle(0, 0, Width - 1, Height - 1);
        int radius = Math.Max(8, (int)(10 * DeviceDpi / 96F));
        using var path = RoundedRect(rect, radius);

        if (active)
        {
            using var fill = new SolidBrush(NgocMaiUi.ShellWhite);
            g.FillPath(fill, path);
        }
        else if (hover || Focused)
        {
            using var fill = new SolidBrush(Color.FromArgb(Focused && !hover ? 34 : 52, 255, 255, 255));
            g.FillPath(fill, path);
        }

        // Vạch nhấn bên trái cho nút đang chọn.
        if (active)
        {
            using var bar = new SolidBrush(NgocMaiUi.Accent);
            int h = Height * 5 / 10;
            g.FillRectangle(bar, 0, (Height - h) / 2, Math.Max(3, (int)(4 * DeviceDpi / 96F)), h);
        }

        var color = !Enabled ? Color.FromArgb(150, NgocMaiUi.ShellWhite) : active ? NgocMaiUi.Accent : NgocMaiUi.ShellWhite;
        int pad = (int)(18 * DeviceDpi / 96F);
        var textRect = new Rectangle(pad, 0, Width - pad - 8, Height);
        TextRenderer.DrawText(g, Text, Font, textRect, color,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
    }

    private static GraphicsPath RoundedRect(Rectangle r, int radius)
    {
        int d = radius * 2;
        var path = new GraphicsPath();
        path.AddArc(r.X, r.Y, d, d, 180, 90);
        path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }
}
