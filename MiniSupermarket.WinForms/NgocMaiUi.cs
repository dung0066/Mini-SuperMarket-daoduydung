using System.Drawing.Drawing2D;
using System.Globalization;

namespace MiniSupermarket.WinForms;

internal static class NgocMaiUi
{
    internal const string Shop = "Tiệm Tạp hóa Ngọc Mai";
    internal static readonly CultureInfo Vietnamese = CultureInfo.GetCultureInfo("vi-VN");
    internal static readonly Color Canvas = Color.FromArgb(245, 249, 246);
    internal static readonly Color Surface = Color.White;
    internal static readonly Color ShellWhite = Color.FromArgb(250, 255, 251);
    internal static readonly Color Ink = Color.FromArgb(23, 46, 32);
    internal static readonly Color Muted = Color.FromArgb(66, 91, 74);
    internal static readonly Color Accent = Color.FromArgb(14, 112, 53);
    internal static readonly Color Soft = Color.FromArgb(231, 246, 234);
    internal static readonly Color Border = Color.FromArgb(207, 226, 213);
    internal static readonly Color Danger = Color.FromArgb(130, 60, 49);
    internal static readonly Font Body = new("Segoe UI", 10F);
    internal static readonly Font Small = new("Segoe UI", 9F);
    internal static readonly Font Emphasis = new("Segoe UI", 10F, FontStyle.Bold);
    internal static readonly Font Heading = new("Segoe UI", 12F, FontStyle.Bold);
    internal static readonly Font Title = new("Segoe UI", 22F, FontStyle.Bold);
    private static readonly Font BrandName = new("Segoe UI", 14F, FontStyle.Bold);

    // Khi form con được nhúng vào FormMainShell, không vẽ lại thanh thương hiệu và tiêu đề trang
    // vì khung Shell đã có sẵn (sidebar + header).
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

    // Bề mặt xanh gradient bo góc dùng chung cho thanh thương hiệu và sidebar.
    internal static Panel BrandSurface(Padding padding) => new RoundedPanel(gradient: true)
        { Dock = DockStyle.Fill, Padding = padding, Margin = Padding.Empty };

    // Hộp giữ chiều cao thiết kế chuẩn 96-DPI để tự co giãn đồng bộ theo AutoScaleMode.Dpi.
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
        Margin = Padding.Empty, TextAlign = ContentAlignment.MiddleLeft
    };

    internal static void StyleButton(Button button, string text, bool primary = false, bool danger = false)
    {
        button.Text = text;
        button.Font = Emphasis;
        button.AutoSize = true;
        button.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        button.MinimumSize = new Size(0, 34);
        button.Padding = new Padding(12, 0, 12, 0);
        button.Margin = new Padding(0, 0, 7, 0);
        button.Anchor = AnchorStyles.Left;
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderSize = primary ? 0 : 1;
        button.FlatAppearance.BorderColor = Border;
        button.FlatAppearance.MouseOverBackColor = primary ? Color.FromArgb(10, 91, 43) : Soft;
        button.BackColor = primary ? Accent : Surface;
        button.ForeColor = primary ? Color.White : danger ? Danger : Ink;
        button.UseVisualStyleBackColor = false;
        button.Cursor = Cursors.Hand;
    }

    internal static Button Action(string text, bool primary = false)
    {
        var button = new Button();
        StyleButton(button, text, primary);
        return button;
    }

    internal static void StyleGrid(DataGridView grid)
    {
        grid.Dock = DockStyle.Fill;
        grid.Margin = Padding.Empty;
        grid.BackgroundColor = Surface;
        grid.BorderStyle = BorderStyle.None;
        grid.GridColor = Border;
        grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        grid.EnableHeadersVisualStyles = false;
        grid.ColumnHeadersHeight = 38;
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        grid.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Soft, ForeColor = Ink, Font = Emphasis,
            SelectionBackColor = Soft, SelectionForeColor = Ink,
            Padding = new Padding(8, 7, 8, 7), WrapMode = DataGridViewTriState.True
        };
        grid.DefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Surface, ForeColor = Ink, Font = Body,
            SelectionBackColor = Soft, SelectionForeColor = Ink,
            Padding = new Padding(8, 6, 8, 6), FormatProvider = Vietnamese
        };
        grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 252, 250);
        grid.RowTemplate.Height = 36;
        grid.RowTemplate.MinimumHeight = 32;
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
            buttons[i].Margin = new Padding(0, 0, i == buttons.Length - 1 ? 0 : 7, 0);

        var bar = new FlowLayoutPanel
        {
            AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, WrapContents = false,
            Margin = Padding.Empty, Dock = DockStyle.Fill
        };
        bar.Controls.AddRange(buttons);
        return bar;
    }

    internal static Panel Card(Control child, int padding = 14)
    {
        var card = new RoundedPanel(gradient: false)
            { Dock = DockStyle.Fill, Padding = new Padding(padding), Margin = Padding.Empty };
        child.BackColor = Surface;
        card.Controls.Add(child);
        return card;
    }

    private sealed class RoundedPanel : Panel
    {
        private readonly bool gradient;

        internal RoundedPanel(bool gradient)
        {
            this.gradient = gradient;
            SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.ResizeRedraw
                | ControlStyles.OptimizedDoubleBuffer, true);
            BackColor = Color.Transparent;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (Width < 3 || Height < 3) return;
            float size = Math.Min(18F * DeviceDpi / 96F, Math.Min(Width - 1F, Height - 1F));
            float right = Width - 1F;
            float bottom = Height - 1F;
            using var path = new GraphicsPath();
            path.AddArc(0, 0, size, size, 180, 90);
            path.AddArc(right - size, 0, size, size, 270, 90);
            path.AddArc(right - size, bottom - size, size, size, 0, 90);
            path.AddArc(0, bottom - size, size, size, 90, 90);
            path.CloseFigure();
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using Brush fill = gradient
                ? new LinearGradientBrush(ClientRectangle, Color.FromArgb(24, 146, 70), Color.FromArgb(13, 103, 48),
                    LinearGradientMode.Vertical)
                : new SolidBrush(Surface);
            e.Graphics.FillPath(fill, path);
            if (!gradient)
            {
                using var outline = new Pen(Border);
                e.Graphics.DrawPath(outline, path);
            }
        }
    }

    internal static Panel BrandBar(params Button[] navigation)
    {
        var panel = new RoundedPanel(gradient: true)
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

        var brand = Text(Shop, BrandName, ShellWhite);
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
        // Bắt buộc gán AutoScaleMode trước AutoScaleDimensions để không bị xóa mốc 96 DPI.
        form.AutoScaleMode = AutoScaleMode.Dpi;
        form.AutoScaleDimensions = new SizeF(96F, 96F);
        form.Font = Body;
        form.ForeColor = Ink;
        form.BackColor = Canvas;

        var page = Stack();
        page.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        if (Embedded)
        {
            // Form con nhúng vào panelMainContent: xóa bỏ MinimumSize cũ để không bị tràn/cắt đáy.
            form.MinimumSize = Size.Empty;
            form.MaximumSize = Size.Empty;
            page.Padding = Padding.Empty;
            return page;
        }

        form.Text = $"{title} | {Shop}";
        form.MinimumSize = new Size(840, 530);
        form.ClientSize = new Size(1040, 610);
        page.Padding = new Padding(12);
        AddRow(page, Sized(BrandBar(navigation), 56, new Padding(0, 0, 0, 8)));

        var heading = Stack(2);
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
            role.Margin = new Padding(0, 0, 5, 0);
            heading.Controls.Add(role, 1, 0);
        }
        AddRow(page, Sized(heading, 48, new Padding(0, 0, 0, 6)));
        return page;
    }

    internal static Control InputField(TextBox input, Button? trailing = null)
    {
        input.Font = Body;
        input.ForeColor = Ink;
        input.BackColor = input.ReadOnly ? Canvas : Surface;
        input.BorderStyle = BorderStyle.None;
        input.Margin = Padding.Empty;
        input.Width = 80;
        input.Anchor = AnchorStyles.Left | AnchorStyles.Right;

        var frame = new Panel
        {
            Dock = DockStyle.Top,
            Height = input.Multiline ? 58 : 36,
            Padding = new Padding(1),
            Margin = Padding.Empty,
            BackColor = Border
        };
        var inner = Stack(2);
        inner.BackColor = input.BackColor;
        inner.Padding = input.Multiline ? new Padding(8, 6, 4, 6) : new Padding(8, 0, 4, 0);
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
            trailing.MinimumSize = new Size(52, 0);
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
            PrepareBarButton(find, new Padding(0, 0, 7, 0));
            bar.Controls.Add(find, col++, 0);
        }

        PrepareBarButton(reload, Padding.Empty);
        bar.Controls.Add(reload, col, 0);

        return Sized(bar, 36, new Padding(0, 0, 0, 10));
    }

    private static void PrepareBarButton(Button button, Padding margin)
    {
        button.Size = Size.Empty;
        button.MinimumSize = new Size(68, 0);
        button.AutoSize = true;
        button.AutoSizeMode = AutoSizeMode.GrowOnly;
        button.Dock = DockStyle.Fill;
        button.Margin = margin;
    }

    internal static void Management(Form form, string title, string collection, DataGridView grid, TextBox search,
        Label status, Button find, Button reload, Button add, Button update, Button delete, Action clear,
        Button[] navigation, params (string Caption, Control Input)[] fields) =>
        Management(form, title, collection, grid, search, status, find, reload, add, update, delete, clear,
            navigation, null, null, fields);

    internal static void Management(Form form, string title, string collection, DataGridView grid, TextBox search,
        Label status, Button find, Button reload, Button add, Button update, Button delete, Action clear,
        Button[] navigation, Control? extraFilter, string[]? actionLabels,
        params (string Caption, Control Input)[] fields)
    {
        var before = form.Controls.Cast<Control>().ToArray();
        var page = Page(form, title, navigation);
        var columns = Stack(2);
        columns.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        columns.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        columns.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        columns.RowCount = 1;
        AddRow(page, columns, SizeType.Percent, 100);

        StyleButton(find, "Tìm");
        StyleButton(reload, "Tải lại");
        StyleGrid(grid);

        var list = Stack();
        list.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        var listTitle = Text(collection, Heading, Ink);
        listTitle.Margin = new Padding(0, 0, 0, 10);
        AddRow(list, listTitle);
        AddRow(list, SearchBar(search, find, reload, extraFilter));
        AddRow(list, grid, SizeType.Percent, 100);

        status.Font = Small;
        status.ForeColor = Muted;
        status.BackColor = Color.Transparent;
        status.AutoSize = false;
        status.AutoEllipsis = true;
        status.Dock = DockStyle.Top;
        status.Height = 22;
        status.Margin = new Padding(0, 6, 0, 0);
        status.TextAlign = ContentAlignment.MiddleLeft;
        AddRow(list, status);

        var listCard = Card(list, 14);
        listCard.Margin = new Padding(0, 0, 12, 0);
        columns.Controls.Add(listCard, 0, 0);

        var editor = Stack();
        editor.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        var editorTitle = Text("Chi tiết", Heading, Ink);
        editorTitle.Margin = new Padding(0, 0, 0, 10);
        AddRow(editor, editorTitle);

        var scroll = new Panel { Dock = DockStyle.Fill, AutoScroll = true, Margin = Padding.Empty };
        var editorFields = Stack();
        editorFields.AutoSize = true;
        editorFields.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        editorFields.Dock = DockStyle.Top;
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
                field.Height = textbox.Multiline ? 58 : 34;
                field.Margin = new Padding(0, 0, 0, 8);
                AddRow(editorFields, field);
            }
            else
            {
                input.Font = Body;
                input.Dock = DockStyle.Top;
                input.Margin = new Padding(0, 0, 0, 8);
                AddRow(editorFields, input);
            }
        }
        scroll.Controls.Add(editorFields);
        AddRow(editor, scroll, SizeType.Percent, 100);
        AddRow(editor, EditorActions(add, update, delete, clear, actionLabels));

        var editorCard = Card(editor, 14);
        editorCard.Dock = DockStyle.Right;
        editorCard.Width = 286;
        columns.Controls.Add(editorCard, 1, 0);
        Attach(form, page, before);
    }

    private static Panel EditorActions(Button add, Button update, Button delete, Action clear,
        string[]? labels = null)
    {
        StyleButton(add, labels?[0] ?? "Thêm", primary: true);
        StyleButton(update, labels?[1] ?? "Lưu sửa");
        StyleButton(delete, labels?[2] ?? "Xóa", danger: true);
        var reset = Action("Nhập mới");
        reset.Click += (_, _) => clear();

        var actions = Stack(2);
        actions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        actions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        actions.RowCount = 2;
        actions.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        actions.RowStyles.Add(new RowStyle(SizeType.Percent, 50));

        Button[] buttons = [add, update, reset, delete];
        for (int i = 0; i < buttons.Length; i++)
        {
            int col = i % 2;
            int row = i / 2;
            var button = buttons[i];
            button.AutoSize = false;
            button.MinimumSize = Size.Empty;
            button.Dock = DockStyle.Fill;
            button.Padding = new Padding(4, 0, 4, 0);
            button.Margin = new Padding(col == 0 ? 0 : 4, row == 0 ? 0 : 4, col == 0 ? 4 : 0, row == 0 ? 4 : 0);
            actions.Controls.Add(button, col, row);
        }

        return Sized(actions, 84, new Padding(0, 8, 0, 0));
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
