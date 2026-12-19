#nullable enable annotations
using System.Drawing.Drawing2D;

namespace MiniSupermarket.WinForms;

partial class FormMainShell
{
    private System.ComponentModel.IContainer? components = null;

    // Ba vùng chính của kiến trúc Single-Form Shell
    private Panel panelSidebar = null!;
    private Panel panelTopHeader = null!;
    private Panel panelMainContent = null!;
    private Panel panelUserFooter = null!;

    private Label lblTitle = null!;
    private Label lblUserInfo = null!;
    private Label lblFooterName = null!;
    private Label lblFooterRole = null!;

    private SidebarButton btnPOS = null!;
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
        // Gán AutoScaleMode trước AutoScaleDimensions để không bị xóa mốc 96 DPI trên màn hình 125%/150%.
        AutoScaleMode = AutoScaleMode.Dpi;
        AutoScaleDimensions = new SizeF(96F, 96F);
        Font = NgocMaiUi.Body;
        BackColor = NgocMaiUi.Canvas;
        ForeColor = NgocMaiUi.Ink;
        Name = "FormMainShell";
        Text = "Hệ thống Quản lý Bán lẻ & Tồn kho Siêu thị Mini | " + NgocMaiUi.Shop;
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(1240, 680);
        MinimumSize = new Size(980, 580);

        // ── Bố cục gốc: [Sidebar co giãn theo DPI] [Vùng làm việc 100%] ─────────────
        var root = NgocMaiUi.Stack(2);
        root.Padding = new Padding(12);
        root.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        root.RowCount = 1;
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        panelSidebar = BuildSidebar();
        panelSidebar.Dock = DockStyle.Left;
        panelSidebar.Width = 248;
        panelSidebar.Margin = new Padding(0, 0, 12, 0);
        root.Controls.Add(panelSidebar, 0, 0);

        var workspace = NgocMaiUi.Stack();
        workspace.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        panelTopHeader = BuildTopHeader();
        panelTopHeader.Dock = DockStyle.Top;
        panelTopHeader.Height = 60;
        panelTopHeader.Margin = new Padding(0, 0, 0, 12);
        NgocMaiUi.AddRow(workspace, panelTopHeader);

        panelMainContent = new Panel
        {
            Name = "panelMainContent",
            Dock = DockStyle.Fill,
            BackColor = NgocMaiUi.Canvas,
            Margin = Padding.Empty
        };
        NgocMaiUi.AddRow(workspace, panelMainContent, SizeType.Percent, 100);
        root.Controls.Add(workspace, 1, 0);

        Controls.Add(root);
        Load += FormMainShell_Load;
        ResumeLayout(true);
    }

    // ── Sidebar xanh gradient (cùng tông thanh thương hiệu của form đăng nhập) ───────
    private Panel BuildSidebar()
    {
        var sidebar = NgocMaiUi.BrandSurface(new Padding(12, 14, 12, 14));
        sidebar.Name = "panelSidebar";

        var layout = NgocMaiUi.Stack();
        layout.BackColor = Color.Transparent;
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        // Logo + tên cửa hàng
        NgocMaiUi.AddRow(layout, BuildLogo());

        // Danh sách nút chức năng (ẩn nút nào thì các nút còn lại tự dồn lên)
        flowNav = new FlowLayoutPanel
        {
            Name = "flowNav",
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoScroll = true,
            BackColor = Color.Transparent,
            Margin = new Padding(0, 6, 0, 8),
            Padding = Padding.Empty
        };
        btnPOS = NewNavButton("btnPOS", "Bán hàng (POS)");
        btnCategory = NewNavButton("btnCategory", "Quản lý Danh mục");
        btnProduct = NewNavButton("btnProduct", "Quản lý Sản phẩm");
        btnCustomer = NewNavButton("btnCustomer", "Quản lý Khách hàng");
        btnReports = NewNavButton("btnReports", "Báo cáo Doanh thu");
        btnUserManage = NewNavButton("btnUserManage", "Quản trị Tài khoản");
        flowNav.Controls.AddRange([btnPOS, btnCategory, btnProduct, btnCustomer, btnReports, btnUserManage]);
        flowNav.SizeChanged += (_, _) => FitNavButtons();
        NgocMaiUi.AddRow(layout, flowNav, SizeType.Percent, 100);

        panelUserFooter = BuildUserFooter();
        NgocMaiUi.AddRow(layout, panelUserFooter);

        sidebar.Controls.Add(layout);

        btnPOS.Click += btnPOS_Click;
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
            Height = 56,
            BackColor = Color.Transparent,
            Margin = new Padding(0, 0, 0, 4),
            Padding = new Padding(2, 6, 2, 6)
        };

        var mark = new Label
        {
            Text = "N",
            Font = new Font("Segoe UI", 17F, FontStyle.Bold),
            ForeColor = NgocMaiUi.Accent,
            BackColor = NgocMaiUi.ShellWhite,
            TextAlign = ContentAlignment.MiddleCenter,
            Dock = DockStyle.Left,
            Width = 44,
            Margin = Padding.Empty
        };
        mark.SizeChanged += (_, _) => RoundCorners(mark, Math.Max(10, mark.Height * 28 / 100));

        var names = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.Transparent,
            Padding = new Padding(10, 0, 0, 0)
        };
        var shop = NgocMaiUi.Text("Ngọc Mai", new Font("Segoe UI", 14F, FontStyle.Bold), NgocMaiUi.ShellWhite);
        shop.AutoSize = false;
        shop.AutoEllipsis = true;
        shop.BackColor = Color.Transparent;
        shop.Dock = DockStyle.Top;
        shop.Height = 26;

        var tag = NgocMaiUi.Text("Tiệm Tạp hóa · POS", NgocMaiUi.Small, Color.FromArgb(200, 236, 211));
        tag.AutoSize = false;
        tag.AutoEllipsis = true;
        tag.BackColor = Color.Transparent;
        tag.Dock = DockStyle.Fill;
        tag.TextAlign = ContentAlignment.TopLeft;

        // DockStyle.Fill đứng đầu mảng để được neo sau DockStyle.Top / DockStyle.Left
        names.Controls.AddRange([tag, shop]);
        holder.Controls.AddRange([names, mark]);
        RoundCorners(mark, 12);
        return holder;
    }

    private Panel BuildUserFooter()
    {
        var footer = new Panel
        {
            Name = "panelUserFooter",
            Dock = DockStyle.Top,
            Height = 112,
            BackColor = Color.Transparent,
            Margin = Padding.Empty,
            Padding = new Padding(2, 12, 2, 0)
        };
        footer.Paint += (_, e) =>
        {
            using var line = new Pen(Color.FromArgb(70, 255, 255, 255));
            e.Graphics.DrawLine(line, 0, 0, footer.Width, 0);
        };

        lblFooterName = NgocMaiUi.Text(string.Empty, NgocMaiUi.Emphasis, NgocMaiUi.ShellWhite);
        lblFooterName.Name = "lblFooterName";
        lblFooterName.AutoSize = false;
        lblFooterName.AutoEllipsis = true;
        lblFooterName.BackColor = Color.Transparent;
        lblFooterName.Dock = DockStyle.Top;
        lblFooterName.Height = 24;

        lblFooterRole = NgocMaiUi.Text(string.Empty, NgocMaiUi.Small, Color.FromArgb(200, 236, 211));
        lblFooterRole.Name = "lblFooterRole";
        lblFooterRole.AutoSize = false;
        lblFooterRole.AutoEllipsis = true;
        lblFooterRole.BackColor = Color.Transparent;
        lblFooterRole.Dock = DockStyle.Fill;
        lblFooterRole.TextAlign = ContentAlignment.TopLeft;
        lblFooterRole.Padding = new Padding(0, 2, 0, 0);

        btnLogout = new Button
        {
            Name = "btnLogout",
            Text = "Đăng xuất",
            Font = NgocMaiUi.Emphasis,
            ForeColor = NgocMaiUi.ShellWhite,
            BackColor = Color.FromArgb(18, 118, 56),
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand,
            UseVisualStyleBackColor = false,
            Dock = DockStyle.Bottom,
            Height = 40
        };
        btnLogout.FlatAppearance.BorderSize = 1;
        btnLogout.FlatAppearance.BorderColor = Color.FromArgb(150, 255, 255, 255);
        btnLogout.FlatAppearance.MouseOverBackColor = Color.FromArgb(10, 84, 40);
        btnLogout.Click += btnLogout_Click;

        // DockStyle.Fill ở vị trí 0 để luôn nằm gọn giữa lblFooterName (Top) và btnLogout (Bottom)
        footer.Controls.AddRange([lblFooterRole, lblFooterName, btnLogout]);
        return footer;
    }

    // ── Thanh tiêu đề trên: tên màn hình + thông tin phiên đăng nhập ─────────────────
    private Panel BuildTopHeader()
    {
        var inner = NgocMaiUi.Stack(2);
        inner.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        inner.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        inner.RowCount = 1;
        inner.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        lblTitle = NgocMaiUi.Text("BÀN LÀM VIỆC HỆ THỐNG", new Font("Segoe UI", 15F, FontStyle.Bold), NgocMaiUi.Ink);
        lblTitle.Name = "lblTitle";
        lblTitle.AutoSize = false;
        lblTitle.AutoEllipsis = true;
        lblTitle.Dock = DockStyle.Fill;
        inner.Controls.Add(lblTitle, 0, 0);

        lblUserInfo = NgocMaiUi.Text("Xin chào: ...", NgocMaiUi.Body, NgocMaiUi.Muted);
        lblUserInfo.Name = "lblUserInfo";
        lblUserInfo.Anchor = AnchorStyles.Right;
        lblUserInfo.Margin = new Padding(12, 0, 4, 0);
        inner.Controls.Add(lblUserInfo, 1, 0);

        var header = NgocMaiUi.Card(inner, 14);
        header.Name = "panelTopHeader";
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

    private static void RoundCorners(Control control, int radius)
    {
        if (control.Width < 2 || control.Height < 2) return;
        int d = Math.Min(radius * 2, Math.Min(control.Width, control.Height));
        using var path = new GraphicsPath();
        path.AddArc(0, 0, d, d, 180, 90);
        path.AddArc(control.Width - d, 0, d, d, 270, 90);
        path.AddArc(control.Width - d, control.Height - d, d, d, 0, 90);
        path.AddArc(0, control.Height - d, d, d, 90, 90);
        path.CloseFigure();
        control.Region = new Region(path);
    }
}
