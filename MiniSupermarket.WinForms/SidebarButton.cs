using System.Drawing.Drawing2D;

namespace MiniSupermarket.WinForms;

/// <summary>
/// Nút điều hướng Sidebar chuẩn Dân Trí Soft:
/// nền xanh dương tươi trong suốt, hover sáng nhẹ, mục đang chọn nổi bật màu vàng cam ấm.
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
        ForeColor = Color.White;
        Font = NgocMaiUi.Body;
        Height = 44;
        Margin = new Padding(10, 3, 10, 3);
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

        var rect = new Rectangle(0, 1, Width - 1, Height - 3);
        int radius = Math.Max(6, (int)(6 * DeviceDpi / 96F));
        using var path = RoundedRect(rect, radius);

        if (active)
        {
            using var fill = new SolidBrush(NgocMaiUi.AmberHighlight);
            g.FillPath(fill, path);
        }
        else if (hover || Focused)
        {
            using var fill = new SolidBrush(Color.FromArgb(42, 255, 255, 255));
            g.FillPath(fill, path);
        }

        var color = !Enabled ? Color.FromArgb(160, 255, 255, 255) : Color.White;
        int pad = (int)(14 * DeviceDpi / 96F);
        var textRect = new Rectangle(pad, 0, Width - pad - 8, Height);
        TextRenderer.DrawText(g, Text, active ? NgocMaiUi.Emphasis : NgocMaiUi.Body, textRect, color,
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
