using System.Drawing.Drawing2D;
using System.Globalization;

namespace MiniSupermarket.WinForms;

internal static class NgocMaiUi
{
    internal const string Shop = "Tiệm Tạp hóa Ngọc Mai";
    internal static readonly CultureInfo Vietnamese = CultureInfo.GetCultureInfo("vi-VN");

    // ── Bảng màu chuẩn Dân Trí Soft (Xanh dương tươi, bảng header xanh chữ trắng, nút pill sắc nét) ──
    internal static readonly Color Canvas = Color.FromArgb(244, 246, 249);        // Nền xám trắng sáng
    internal static readonly Color Surface = Color.White;
    internal static readonly Color ShellWhite = Color.FromArgb(248, 251, 254);
    internal static readonly Color Ink = Color.FromArgb(38, 50, 66);              // Chữ chính sắc nét
    internal static readonly Color Muted = Color.FromArgb(108, 122, 137);         // Chữ phụ

    internal static readonly Color Accent = Color.FromArgb(29, 154, 214);         // #1D9AD6 Xanh Dân Trí Soft
    internal static readonly Color AccentDark = Color.FromArgb(22, 126, 178);     // Xanh đậm hover
    internal static readonly Color AccentBar = Color.FromArgb(34, 158, 217);      // Header bảng & khối xanh tươi
    internal static readonly Color AmberHighlight = Color.FromArgb(240, 165, 43); // Vàng cam nút POS / Active
    internal static readonly Color PrimaryGreen = Color.FromArgb(82, 179, 86);    // #52B356 Xanh lá nút Lưu
    internal static readonly Color PrimaryGreenHover = Color.FromArgb(68, 157, 72);
    internal static readonly Color Soft = Color.FromArgb(204, 234, 247);          // #CCEAF7 Dòng chọn xanh ngọc nhạt
    internal static readonly Color RowSelected = Color.FromArgb(204, 234, 247);
    internal static readonly Color Border = Color.FromArgb(221, 228, 236);
    internal static readonly Color Danger = Color.FromArgb(217, 83, 79);          // #D9534F Đỏ nút Xóa
    internal static readonly Color DangerSoft = Color.FromArgb(253, 237, 236);

    internal static readonly Font Body = new("Segoe UI", 9.5F);
    internal static readonly Font Small = new("Segoe UI", 8.5F);
    internal static readonly Font Emphasis = new("Segoe UI", 9.5F, FontStyle.Bold);
    internal static readonly Font Heading = new("Segoe UI", 11F, FontStyle.Bold);
    internal static readonly Font Title = new("Segoe UI", 16F, FontStyle.Bold);
    private static readonly Font BrandName = new("Segoe UI", 13F, FontStyle.Bold);

    internal static bool Embedded { get; private set; }

    internal static IDisposable EmbedScope()
    {
        Embedded = true;
        return new EmbedToken();
    }

    private sealed class EmbedToken : IDisposable
    {
        public void Dispose() => Embedded = false;
    }

    // Bề mặt xanh dương KiotViet phẳng tràn viền (dùng cho Sidebar & BrandBar)
    internal static Panel BrandSurface(Padding padding) => new FlatGradientPanel
        { Dock = DockStyle.Fill, Padding = padding, Margin = Padding.Empty };

    internal static Panel Sized(Control child, int height, Padding margin = default)
    {
        child.Dock = DockStyle.Fill;
        var box = new Panel
        {
            Dock = DockStyle.Top,
            Height = height,
            Margin = margin,
            BackColor = Color.Transparent
        };
        box.Controls.Add(child);
        return box;
    }

    internal static Label Text(string text, Font font, Color color) => new()
    {
        Text = text, Font = font, ForeColor = color, AutoSize = true,
        Margin = Padding.Empty, TextAlign = ContentAlignment.MiddleLeft,
        UseMnemonic = false
    };

    internal static void StyleButton(Button button, string text, bool primary = false, bool danger = false, bool secondaryBlue = false)
    {
        button.Text = text;
        button.Font = Emphasis;
        button.AutoSize = true;
        button.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        button.MinimumSize = new Size(0, 36);
        button.Padding = new Padding(14, 0, 14, 0);
        button.Margin = new Padding(0, 0, 6, 0);
        button.Anchor = AnchorStyles.Left;
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderSize = (primary || secondaryBlue || danger) ? 0 : 1;
        button.FlatAppearance.BorderColor = Border;

        if (primary)
        {
            button.BackColor = Accent;
            button.ForeColor = Color.White;
            button.FlatAppearance.MouseOverBackColor = AccentDark;
        }
        else if (secondaryBlue)
        {
            button.BackColor = PrimaryGreen;
            button.ForeColor = Color.White;
            button.FlatAppearance.MouseOverBackColor = PrimaryGreenHover;
        }
        else if (danger)
        {
            button.BackColor = Danger;
            button.ForeColor = Color.White;
            button.FlatAppearance.MouseOverBackColor = Color.FromArgb(196, 65, 61);
        }
        else
        {
            button.BackColor = Surface;
            button.ForeColor = Ink;
            button.FlatAppearance.MouseOverBackColor = Color.FromArgb(238, 244, 249);
        }

        button.UseVisualStyleBackColor = false;
        button.Cursor = Cursors.Hand;
    }

    internal static Button Action(string text, bool primary = false, bool secondaryBlue = false)
    {
        var button = new Button();
        StyleButton(button, text, primary, false, secondaryBlue);
        return button;
    }

    internal static void StyleGrid(DataGridView grid)
    {
        grid.Dock = DockStyle.Fill;
        grid.Margin = Padding.Empty;
        grid.BackgroundColor = Surface;
        grid.BorderStyle = BorderStyle.None;
        grid.GridColor = Color.FromArgb(234, 239, 245);
        grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
        grid.EnableHeadersVisualStyles = false;
        grid.ColumnHeadersHeight = 38;
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        grid.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = AccentBar,
            ForeColor = Color.White,
            Font = Emphasis,
            SelectionBackColor = AccentBar,
            SelectionForeColor = Color.White,
            Padding = new Padding(8, 7, 8, 7),
            WrapMode = DataGridViewTriState.True
        };
        grid.DefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Surface,
            ForeColor = Ink,
            Font = Body,
            SelectionBackColor = RowSelected,
            SelectionForeColor = Ink,
            Padding = new Padding(8, 6, 8, 6),
            FormatProvider = Vietnamese
        };
        grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(247, 250, 252);
        grid.RowTemplate.Height = 34;
        grid.RowTemplate.MinimumHeight = 30;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.RowHeadersVisible = false;
        grid.ReadOnly = true;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AllowUserToResizeRows = false;
        grid.MultiSelect = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
    }

    internal static void AddColumn(DataGridView grid, string property, string title, float weight,
        int minimum, string? format = null, bool rightAlign = false, bool wrap = false)
    {
        var column = new DataGridViewTextBoxColumn
        {
            Name = property, DataPropertyName = property, HeaderText = title,
            MinimumWidth = minimum, FillWeight = weight, SortMode = DataGridViewColumnSortMode.NotSortable
        };
        if (format is not null) column.DefaultCellStyle.Format = format;
        if (rightAlign) column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        if (wrap)
        {
            column.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCellsExceptHeaders;
        }
        grid.Columns.Add(column);
    }

    internal static TableLayoutPanel Stack(int columns = 1) => new()
    {
        ColumnCount = columns, AutoScroll = false, Dock = DockStyle.Fill,
        Margin = Padding.Empty, GrowStyle = TableLayoutPanelGrowStyle.AddRows
    };

    internal static void AddRow(TableLayoutPanel table, Control control, SizeType type = SizeType.AutoSize, float height = 0)
    {
        var row = table.RowCount++;
        table.RowStyles.Add(new RowStyle(type, height));
        table.Controls.Add(control, 0, row);
    }

    internal static FlowLayoutPanel Buttons(params Button[] buttons)
    {
        for (int i = 0; i < buttons.Length; i++)
            buttons[i].Margin = new Padding(0, 0, i == buttons.Length - 1 ? 0 : 6, 0);

        var bar = new FlowLayoutPanel
        {
            AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, WrapContents = false,
            Margin = Padding.Empty, Dock = DockStyle.Fill
        };
        bar.Controls.AddRange(buttons);
        return bar;
    }

    // Thẻ phẳng sắc nét kiểu KiotViet (viền 1px mảnh, không bo tròn dày cục mịch)
    internal static Panel Card(Control child, int padding = 12)
    {
        var card = new CrispCardPanel
            { Dock = DockStyle.Fill, Padding = new Padding(padding), Margin = Padding.Empty };
        child.BackColor = Surface;
        card.Controls.Add(child);
        return card;
    }

    // Khối có thanh tiêu đề xanh dương kiểu KiotViet ("Tìm kiếm", "Thông tin chi tiết"...)
    internal static Panel SectionBox(string title, Control body, int bodyPadding = 10)
    {
        var wrapper = new CrispCardPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(1),
            Margin = Padding.Empty
        };

        var header = new Panel
        {
            Dock = DockStyle.Top,
            Height = 36,
            BackColor = AccentBar,
            Padding = new Padding(12, 0, 12, 0)
        };
        var lbl = new Label
        {
            Text = title,
            Font = Emphasis,
            ForeColor = Color.White,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            UseMnemonic = false
        };
        header.Controls.Add(lbl);

        var contentHolder = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Surface,
            Padding = new Padding(bodyPadding)
        };
        body.BackColor = Surface;
        contentHolder.Controls.Add(body);

        // Fill add trước Top để WinForms Dock tính đúng vùng
        wrapper.Controls.Add(contentHolder);
        wrapper.Controls.Add(header);
        return wrapper;
    }

    private sealed class FlatGradientPanel : Panel
    {
        internal FlatGradientPanel()
        {
            SetStyle(ControlStyles.ResizeRedraw | ControlStyles.OptimizedDoubleBuffer, true);
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            if (Width < 2 || Height < 2) return;
            using var brush = new LinearGradientBrush(ClientRectangle,
                Color.FromArgb(34, 158, 217), Color.FromArgb(24, 136, 192), LinearGradientMode.Vertical);
            e.Graphics.FillRectangle(brush, ClientRectangle);
        }
    }

    private sealed class CrispCardPanel : Panel
    {
        internal CrispCardPanel()
        {
            SetStyle(ControlStyles.ResizeRedraw | ControlStyles.OptimizedDoubleBuffer, true);
            BackColor = Surface;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (Width < 2 || Height < 2) return;
            using var pen = new Pen(Border);
            e.Graphics.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
        }
    }

    internal static Panel BrandBar(params Button[] navigation)
    {
        var panel = new FlatGradientPanel
        {
            Dock = DockStyle.Fill, Padding = new Padding(14, 6, 10, 6),
            Margin = Padding.Empty
        };
        var header = Stack(2);
        header.BackColor = Color.Transparent;
        header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        header.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        header.RowCount = 1;
        header.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var brand = Text(Shop, BrandName, Color.White);
        brand.BackColor = Color.Transparent;
        brand.AutoSize = false;
        brand.AutoEllipsis = true;
        brand.Dock = DockStyle.Fill;
        header.Controls.Add(brand, 0, 0);
        if (navigation.Length > 0)
        {
            var links = Buttons(navigation);
            links.Dock = DockStyle.None;
            links.Anchor = AnchorStyles.Right;
            links.BackColor = Color.Transparent;
            header.Controls.Add(links, 1, 0);
        }

        panel.Controls.Add(header);
        return panel;
    }

    internal static string Role => SessionManager.CurrentRole switch
    {
        "Admin" => "Quản trị",
        "Cashier" => "Thu ngân",
        "Warehouse" => "Thủ kho",
        _ => string.Empty
    };

    internal static TableLayoutPanel Page(Form form, string title, params Button[] navigation)
    {
        form.SuspendLayout();
        form.AutoScaleMode = AutoScaleMode.Dpi;
        form.AutoScaleDimensions = new SizeF(96F, 96F);
        form.Font = Body;
        form.ForeColor = Ink;
        form.BackColor = Canvas;

        var page = Stack();
        page.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        if (Embedded)
        {
            form.MinimumSize = Size.Empty;
            form.MaximumSize = Size.Empty;
            page.Padding = new Padding(14, 12, 14, 12);
            return page;
        }

        form.Text = $"{title} | {Shop}";
        form.MinimumSize = new Size(860, 540);
        form.ClientSize = new Size(1060, 620);
        page.Padding = Padding.Empty;
        AddRow(page, Sized(BrandBar(navigation), 50, new Padding(0, 0, 0, 10)));

        var heading = Stack(2);
        heading.Padding = new Padding(14, 0, 14, 0);
        heading.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        heading.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        heading.RowCount = 1;
        heading.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        var label = Text(title, Title, Ink);
        label.Anchor = AnchorStyles.Left;
        heading.Controls.Add(label, 0, 0);
        if (Role.Length > 0)
        {
            var role = Text(Role, Small, Muted);
            role.Anchor = AnchorStyles.Right;
            heading.Controls.Add(role, 1, 0);
        }
        AddRow(page, Sized(heading, 38, new Padding(0, 0, 0, 6)));
        return page;
    }

    internal static Control InputField(TextBox input, Button? trailing = null)
    {
        input.Font = Body;
        input.ForeColor = Ink;
        input.BackColor = input.ReadOnly ? Color.FromArgb(245, 247, 250) : Surface;
        input.BorderStyle = BorderStyle.None;
        input.Margin = Padding.Empty;
        input.Width = 80;
        input.Anchor = AnchorStyles.Left | AnchorStyles.Right;

        if (input.Multiline) input.ScrollBars = ScrollBars.None;
        var frame = new Panel
        {
            Dock = DockStyle.Top,
            Height = input.Multiline ? 68 : 34,
            Padding = new Padding(1),
            Margin = Padding.Empty,
            BackColor = Border
        };
        var inner = Stack(2);
        inner.BackColor = input.BackColor;
        inner.Padding = input.Multiline ? new Padding(8, 5, 4, 5) : new Padding(8, 0, 4, 0);
        inner.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        inner.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        inner.RowCount = 1;
        inner.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        if (input.Multiline) input.Dock = DockStyle.Fill;
        inner.Controls.Add(input, 0, 0);
        if (trailing is not null)
        {
            trailing.Font = Small;
            trailing.Size = Size.Empty;
            trailing.MinimumSize = new Size(48, 0);
            trailing.AutoSize = true;
            trailing.AutoSizeMode = AutoSizeMode.GrowOnly;
            trailing.Dock = DockStyle.Fill;
            trailing.FlatAppearance.BorderSize = 0;
            trailing.Margin = Padding.Empty;
            inner.Controls.Add(trailing, 1, 0);
        }
        inner.Enter += (_, _) => frame.BackColor = Accent;
        inner.Leave += (_, _) => frame.BackColor = Border;
        frame.Controls.Add(inner);
        return frame;
    }

    internal static Control SearchBar(TextBox search, Button? find, Button reload, Control? extraFilter = null)
    {
        search.AccessibleName = "Tìm kiếm";
        int cols = 2 + (extraFilter is not null ? 1 : 0) + (find is not null ? 1 : 0);
        var bar = Stack(cols);
        bar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        if (extraFilter is not null) bar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        if (find is not null) bar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        bar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        bar.RowCount = 1;
        bar.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var frame = InputField(search);
        frame.Dock = DockStyle.Fill;
        frame.Margin = new Padding(0, 0, 8, 0);
        bar.Controls.Add(frame, 0, 0);

        int col = 1;
        if (extraFilter is not null)
        {
            var filterHolder = new Panel
            {
                Dock = DockStyle.Left,
                Width = 196,
                Margin = new Padding(0, 0, 8, 0),
                BackColor = Color.Transparent
            };
            var filterLayout = Stack();
            filterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            filterLayout.RowCount = 1;
            filterLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            extraFilter.Font = Body;
            extraFilter.Dock = DockStyle.None;
            extraFilter.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            extraFilter.Margin = Padding.Empty;
            filterLayout.Controls.Add(extraFilter, 0, 0);
            filterHolder.Controls.Add(filterLayout);
            bar.Controls.Add(filterHolder, col++, 0);
        }

        if (find is not null)
        {
            PrepareBarButton(find, new Padding(0, 0, 6, 0));
            bar.Controls.Add(find, col++, 0);
        }

        PrepareBarButton(reload, Padding.Empty);
        bar.Controls.Add(reload, col, 0);

        return Sized(bar, 34, new Padding(0, 0, 0, 8));
    }

    private static void PrepareBarButton(Button button, Padding margin)
    {
        button.Size = Size.Empty;
        button.MinimumSize = new Size(64, 0);
        button.AutoSize = true;
        button.AutoSizeMode = AutoSizeMode.GrowOnly;
        button.Dock = DockStyle.Fill;
        button.Margin = margin;
    }

    // ── Bố cục chuẩn KiotViet cho tất cả màn hình Quản lý (Sản phẩm, Danh mục, Khách hàng, Tài khoản) ──
    internal static void Management(Form form, string title, string collection, DataGridView grid, TextBox search,
        Label status, Button find, Button reload, Button add, Button update, Button delete, Action clear,
        Button[] navigation, params (string Caption, Control Input)[] fields) =>
        Management(form, title, collection, grid, search, status, find, reload, add, update, delete, clear,
            navigation, null, null, fields);

    internal static void Management(Form form, string title, string collection, DataGridView grid, TextBox search,
        Label status, Button find, Button reload, Button add, Button update, Button delete, Action clear,
        Button[] navigation, Control? extraFilter, string[]? actionLabels,
        params (string Caption, Control Input)[] fields) =>
        Management(form, title, collection, grid, search, status, find, reload, add, update, delete, clear,
            navigation, extraFilter, actionLabels, null, fields);

    internal static void Management(Form form, string title, string collection, DataGridView grid, TextBox search,
        Label status, Button find, Button reload, Button add, Button update, Button delete, Action clear,
        Button[] navigation, Control? extraFilter, string[]? actionLabels, Control? gridFooter,
        params (string Caption, Control Input)[] fields)
    {
        var before = form.Controls.Cast<Control>().ToArray();
        var page = Page(form, title, navigation);

        // ── 1. Thanh công cụ trên cùng chuẩn Dân Trí Soft: [Tên phân hệ] bên trái | [Nút Pill: + Thêm mới · Lưu sửa · Nhập mới · Tải lại · Xóa] bên phải ──
        var topBar = Stack(2);
        topBar.BackColor = Color.Transparent;
        topBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        topBar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        topBar.RowCount = 1;
        topBar.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var listTitle = Text(collection, Heading, Ink);
        listTitle.Anchor = AnchorStyles.Left;
        topBar.Controls.Add(listTitle, 0, 0);

        StyleButton(add, "+ " + (actionLabels?[0] ?? "Thêm mới"), primary: true);
        StyleButton(update, actionLabels?[1] ?? "Lưu sửa", secondaryBlue: true);
        var reset = Action("Nhập mới");
        reset.Click += (_, _) => clear();
        StyleButton(reload, "Tải lại");
        StyleButton(delete, "✕ " + (actionLabels?[2] ?? "Xóa"), danger: true);

        var pillBar = Buttons(add, update, reset, reload, delete);
        pillBar.Dock = DockStyle.None;
        pillBar.Anchor = AnchorStyles.Right;
        pillBar.BackColor = Color.Transparent;
        topBar.Controls.Add(pillBar, 1, 0);
        AddRow(page, Sized(topBar, 38, new Padding(0, 0, 0, 10)));

        // ── 2. Khu vực 2 cột: [Trái 100%: Thanh tìm kiếm + Bảng Header xanh chữ trắng] | [Phải 272px: Form Chi tiết gọn] ──
        var columns = Stack(2);
        columns.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        columns.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 272));
        columns.RowCount = 1;
        columns.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        AddRow(page, columns, SizeType.Percent, 100);

        // ── Cột Trái: Thanh tìm kiếm + Bảng dữ liệu ──
        var leftStack = Stack();
        leftStack.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        StyleButton(find, "Tìm kiếm", primary: true);
        int searchCols = extraFilter is not null ? 3 : 2;
        var searchRow = Stack(searchCols);
        searchRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        if (extraFilter is not null) searchRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 175));
        searchRow.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        searchRow.RowCount = 1;
        searchRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        search.AccessibleName = "Tìm kiếm";
        var searchField = InputField(search);
        searchField.Dock = DockStyle.Fill;
        searchField.Margin = new Padding(0, 0, 8, 0);
        searchRow.Controls.Add(searchField, 0, 0);

        int colIdx = 1;
        if (extraFilter is not null)
        {
            var filterHolder = new Panel { Dock = DockStyle.Fill, Margin = new Padding(0, 2, 8, 0), BackColor = Color.Transparent };
            extraFilter.Font = Body;
            extraFilter.Dock = DockStyle.Fill;
            filterHolder.Controls.Add(extraFilter);
            searchRow.Controls.Add(filterHolder, colIdx++, 0);
        }

        PrepareBarButton(find, Padding.Empty);
        searchRow.Controls.Add(find, colIdx, 0);

        AddRow(leftStack, Sized(searchRow, 36, new Padding(0, 0, 0, 10)));

        StyleGrid(grid);
        AddRow(leftStack, grid, SizeType.Percent, 100);

        if (gridFooter is not null)
        {
            gridFooter.Margin = new Padding(0, 8, 0, 0);
            AddRow(leftStack, gridFooter);
        }

        status.Font = Small;
        status.ForeColor = Muted;
        status.BackColor = Color.FromArgb(248, 250, 252);
        status.AutoSize = false;
        status.AutoEllipsis = true;
        status.Dock = DockStyle.Top;
        status.Height = 28;
        status.Padding = new Padding(8, 0, 8, 0);
        status.Margin = new Padding(0, 6, 0, 0);
        status.TextAlign = ContentAlignment.MiddleLeft;
        AddRow(leftStack, status);

        var leftCard = Card(leftStack, 12);
        leftCard.Margin = new Padding(0, 0, 12, 0);
        columns.Controls.Add(leftCard, 0, 0);

        // ── Cột Phải: Form Thông tin chi tiết (gọn gàng, không thừa khoảng trống nút) ──
        var scroll = new Panel { Dock = DockStyle.Fill, AutoScroll = true, Margin = Padding.Empty, BackColor = Surface };
        var editorFields = Stack();
        editorFields.AutoSize = true;
        editorFields.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        editorFields.Dock = DockStyle.Top;
        editorFields.BackColor = Surface;
        editorFields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        scroll.ClientSizeChanged += (_, _) =>
            editorFields.MaximumSize = new Size(Math.Max(10, scroll.ClientSize.Width), 0);

        foreach (var (caption, input) in fields)
        {
            input.AccessibleName = caption;
            var lbl = Text(caption, Small, Muted);
            lbl.Dock = DockStyle.Fill;
            lbl.Margin = new Padding(0, 0, 0, 4);
            AddRow(editorFields, lbl);

            if (input is TextBox textbox)
            {
                var field = InputField(textbox);
                field.Height = textbox.Multiline ? 68 : 34;
                field.Margin = new Padding(0, 0, 0, 10);
                AddRow(editorFields, field);
            }
            else
            {
                input.Font = Body;
                input.Dock = DockStyle.Top;
                input.Margin = new Padding(0, 0, 0, 10);
                AddRow(editorFields, input);
            }
        }
        scroll.Controls.Add(editorFields);

        var detailBox = SectionBox("Thông tin chi tiết", scroll, 12);
        columns.Controls.Add(detailBox, 1, 0);

        Attach(form, page, before);
    }

    internal static void Attach(Form form, Control page, IEnumerable<Control>? previous = null)
    {
        if (previous is not null)
            foreach (var control in previous)
                if (control.Parent == form) control.Dispose();
        form.Controls.Add(page);
        form.ResumeLayout(true);
    }

    internal static string Money(decimal amount) => $"{amount.ToString("N0", Vietnamese)} ₫";
}
