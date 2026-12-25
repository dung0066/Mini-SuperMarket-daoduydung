#nullable enable annotations

namespace MiniSupermarket.WinForms;

partial class FormMainShell
{
    private System.ComponentModel.IContainer? components = null;

    // Ba vùng chính chuẩn kiến trúc Single-Form Shell (Buổi 4)
    private Panel panelSidebar = null!;
    private Panel panelTopHeader = null!;
    private Panel panelMainContent = null!;
    private Panel panelUserFooter = null!;

    private Label lblTitle = null!;
    private Label lblUserInfo = null!;
    private Label lblFooterName = null!;
    private Label lblFooterRole = null!;

    private SidebarButton btnPOS = null!;
    private SidebarButton btnOrders = null!;
    private SidebarButton btnCategory = null!;
    private SidebarButton btnProduct = null!;
    private SidebarButton btnCustomer = null!;
    private SidebarButton btnReports = null!;
    private SidebarButton btnUserManage = null!;
    private Button btnLogout = null!;
    private FlowLayoutPanel flowNav = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        SuspendLayout();
        AutoScaleMode = AutoScaleMode.Dpi;
        AutoScaleDimensions = new SizeF(96F, 96F);
        Font = NgocMaiUi.Body;
        BackColor = NgocMaiUi.Canvas;
        ForeColor = NgocMaiUi.Ink;
        Name = "FormMainShell";
        Text = "Hệ thống Quản lý Bán lẻ & Tồn kho Siêu thị Mini | " + NgocMaiUi.Shop;
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(1280, 720);
        MinimumSize = new Size(1024, 600);

        // ── Khung 1 cột cố định, đơn giản, sáng nhẹ ──────────────────────────
        panelSidebar = BuildSidebar();
        panelSidebar.Dock = DockStyle.Left;
        panelSidebar.Width = 232;

        var rightHost = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = NgocMaiUi.Canvas
        };

        panelTopHeader = BuildTopHeader();
        panelTopHeader.Dock = DockStyle.Top;
        panelTopHeader.Height = 56;

        panelMainContent = new Panel
        {
            Name = "panelMainContent",
            Dock = DockStyle.Fill,
            BackColor = NgocMaiUi.Canvas
        };

        rightHost.Controls.Add(panelMainContent);
        rightHost.Controls.Add(panelTopHeader);

        Controls.Add(rightHost);
        Controls.Add(panelSidebar);

        Load += FormMainShell_Load;
        ResumeLayout(true);
    }

    // ── Sidebar xanh dương tươi chuẩn Dân Trí Soft + Logo tròn trắng ─────────
    private Panel BuildSidebar()
    {
        var sidebar = NgocMaiUi.BrandSurface(Padding.Empty);
        sidebar.Name = "panelSidebar";

        var layout = NgocMaiUi.Stack();
        layout.BackColor = Color.Transparent;
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        NgocMaiUi.AddRow(layout, BuildLogo());

        flowNav = new FlowLayoutPanel
        {
            Name = "flowNav",
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoScroll = true,
            BackColor = Color.Transparent,
            Margin = new Padding(0, 8, 0, 8),
            Padding = Padding.Empty
        };

        btnPOS = NewNavButton("btnPOS", "🛒  Bán hàng (POS)");
        btnOrders = NewNavButton("btnOrders", "🧾  Hóa đơn & Chi tiết");
        btnCategory = NewNavButton("btnCategory", "📁  Danh mục hàng");
        btnProduct = NewNavButton("btnProduct", "📦  Sản phẩm & Kho");
        btnCustomer = NewNavButton("btnCustomer", "👥  Khách hàng");
        btnReports = NewNavButton("btnReports", "📊  Báo cáo Doanh thu");
        btnUserManage = NewNavButton("btnUserManage", "🛡  Quản trị Tài khoản");

        flowNav.Controls.AddRange([btnPOS, btnOrders, btnCategory, btnProduct, btnCustomer, btnReports, btnUserManage]);
        flowNav.SizeChanged += (_, _) => FitNavButtons();
        NgocMaiUi.AddRow(layout, flowNav, SizeType.Percent, 100);

        panelUserFooter = BuildUserFooter();
        NgocMaiUi.AddRow(layout, panelUserFooter);

        sidebar.Controls.Add(layout);

        btnPOS.Click += btnPOS_Click;
        btnOrders.Click += btnOrders_Click;
        btnCategory.Click += btnCategory_Click;
        btnProduct.Click += btnProduct_Click;
        btnCustomer.Click += btnCustomer_Click;
        btnReports.Click += btnReports_Click;
        btnUserManage.Click += btnUserManage_Click;
        return sidebar;
    }

    private static Control BuildLogo()
    {
        var holder = new Panel
        {
            Dock = DockStyle.Top,
            Height = 92,
            BackColor = Color.Transparent,
            Padding = new Padding(12, 12, 12, 8),
            Margin = Padding.Empty
        };
        holder.Paint += (_, e) =>
        {
            using var pen = new Pen(Color.FromArgb(65, 255, 255, 255));
            e.Graphics.DrawLine(pen, 14, holder.Height - 1, holder.Width - 14, holder.Height - 1);
        };

        var circle = new Panel
        {
            Dock = DockStyle.Top,
            Height = 48,
            BackColor = Color.Transparent
        };
        circle.Paint += (_, e) =>
        {
            var g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            int d = Math.Min(circle.Width, circle.Height) - 4;
            int x = (circle.Width - d) / 2;
            int y = 2;
            using var fill = new SolidBrush(Color.White);
            g.FillEllipse(fill, x, y, d, d);
            using var font = new Font("Segoe UI", 12F, FontStyle.Bold);
            TextRenderer.DrawText(g, "NM", font, new Rectangle(x, y, d, d), NgocMaiUi.Accent,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        };

        var shop = new Label
        {
            Text = "NGỌC MAI POS",
            Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
            ForeColor = Color.White,
            BackColor = Color.Transparent,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter
        };

        holder.Controls.Add(shop);
        holder.Controls.Add(circle);
        return holder;
    }

    private Panel BuildUserFooter()
    {
        var footer = new Panel
        {
            Name = "panelUserFooter",
            Dock = DockStyle.Top,
            Height = 104,
            BackColor = Color.FromArgb(20, 122, 174),
            Margin = Padding.Empty,
            Padding = new Padding(14, 10, 14, 12)
        };

        lblFooterName = NgocMaiUi.Text(string.Empty, NgocMaiUi.Emphasis, Color.White);
        lblFooterName.Name = "lblFooterName";
        lblFooterName.AutoSize = false;
        lblFooterName.AutoEllipsis = true;
        lblFooterName.BackColor = Color.Transparent;
        lblFooterName.Dock = DockStyle.Top;
        lblFooterName.Height = 20;

        lblFooterRole = NgocMaiUi.Text(string.Empty, NgocMaiUi.Small, Color.FromArgb(215, 240, 252));
        lblFooterRole.Name = "lblFooterRole";
        lblFooterRole.AutoSize = false;
        lblFooterRole.AutoEllipsis = true;
        lblFooterRole.BackColor = Color.Transparent;
        lblFooterRole.Dock = DockStyle.Fill;
        lblFooterRole.TextAlign = ContentAlignment.TopLeft;

        btnLogout = new Button
        {
            Name = "btnLogout",
            Text = "Đăng xuất",
            Font = NgocMaiUi.Emphasis,
            ForeColor = Color.White,
            BackColor = NgocMaiUi.Danger,
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand,
            UseVisualStyleBackColor = false,
            Dock = DockStyle.Bottom,
            Height = 34
        };
        btnLogout.FlatAppearance.BorderSize = 0;
        btnLogout.FlatAppearance.MouseOverBackColor = Color.FromArgb(196, 65, 61);
        btnLogout.Click += btnLogout_Click;

        footer.Controls.AddRange([lblFooterRole, lblFooterName, btnLogout]);
        return footer;
    }

    // ── Thanh tiêu đề trắng phẳng tràn ngang ─────────────────────────────────
    private Panel BuildTopHeader()
    {
        var header = new Panel
        {
            Name = "panelTopHeader",
            BackColor = Color.White,
            Padding = new Padding(18, 0, 18, 0)
        };
        header.Paint += (_, e) =>
        {
            using var pen = new Pen(NgocMaiUi.Border);
            e.Graphics.DrawLine(pen, 0, header.Height - 1, header.Width, header.Height - 1);
        };

        var inner = NgocMaiUi.Stack(2);
        inner.BackColor = Color.White;
        inner.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        inner.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        inner.RowCount = 1;
        inner.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        lblTitle = NgocMaiUi.Text("BÀN LÀM VIỆC HỆ THỐNG", new Font("Segoe UI", 12F, FontStyle.Bold), NgocMaiUi.Ink);
        lblTitle.Name = "lblTitle";
        lblTitle.AutoSize = false;
        lblTitle.AutoEllipsis = true;
        lblTitle.Dock = DockStyle.Fill;
        inner.Controls.Add(lblTitle, 0, 0);

        lblUserInfo = NgocMaiUi.Text("Xin chào: ...", NgocMaiUi.Small, NgocMaiUi.AccentDark);
        lblUserInfo.Name = "lblUserInfo";
        lblUserInfo.BackColor = NgocMaiUi.Soft;
        lblUserInfo.Padding = new Padding(10, 5, 10, 5);
        lblUserInfo.Anchor = AnchorStyles.Right;
        lblUserInfo.Margin = new Padding(12, 0, 0, 0);
        inner.Controls.Add(lblUserInfo, 1, 0);

        header.Controls.Add(inner);
        return header;
    }

    private static SidebarButton NewNavButton(string name, string text) =>
        new() { Name = name, Text = text };

    private void FitNavButtons()
    {
        int width = flowNav.ClientSize.Width;
        foreach (Control control in flowNav.Controls)
            control.Width = Math.Max(0, width - control.Margin.Horizontal);
    }
}
