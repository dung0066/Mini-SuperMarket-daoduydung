using System.Net.Http.Json;

namespace MiniSupermarket.WinForms;

internal sealed class FormStock : Form
{
    private record Item(string Barcode, string ProductName, string GroupName, decimal Price, int StockQuantity);
    private List<Item> items = [];
    private readonly TextBox filter = new() { PlaceholderText = "Tên hàng, mã hoặc nhóm hàng" };
    private readonly Label summary = new() { AutoSize = true };
    private readonly DataGridView grid = new()
    {
        ReadOnly = true, RowHeadersVisible = false, AllowUserToAddRows = false,
        AllowUserToDeleteRows = false, AutoGenerateColumns = false, BackgroundColor = Color.White,
        BorderStyle = BorderStyle.None, SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        EnableHeadersVisualStyles = false, ColumnHeadersHeight = 40, MultiSelect = false
    };

    public FormStock()
    {
        Text = "Tạp hóa Ngọc Mai • Tra cứu kho";
        ClientSize = new Size(970, 680);
        StartPosition = FormStartPosition.CenterParent;
        Font = new Font("Segoe UI", 10);
        BackColor = Color.FromArgb(241, 248, 245);
        ForeColor = Color.FromArgb(12, 68, 61);
        var title = new Label { Text = "NGỌC MAI    /    TỒN KHO", Font = new Font("Segoe UI", 16, FontStyle.Bold) };
        title.SetBounds(24, 18, 390, 38);
        filter.SetBounds(24, 66, 340, 32);
        summary.Location = new Point(385, 69);
        grid.SetBounds(24, 114, 922, 544);
        grid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        grid.ColumnHeadersDefaultCellStyle.BackColor = ForeColor;
        grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        grid.DefaultCellStyle.SelectionBackColor = Color.Teal;
        grid.AlternatingRowsDefaultCellStyle.BackColor = BackColor;
        grid.RowTemplate.Height = 33;
        foreach (var (key, label, width) in new[] {
            ("Barcode","Mã hàng",100), ("ProductName","Sản phẩm",280),
            ("GroupName","Nhóm hàng",230), ("Price","Giá bán (đ)",140), ("StockQuantity","Tồn kho",110) })
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = key, HeaderText = label,
                Width = width, SortMode = DataGridViewColumnSortMode.NotSortable });
        grid.Columns[3].DefaultCellStyle.Format = "N0";
        grid.Columns[4].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        Controls.AddRange(new Control[] { title, filter, summary, grid });
        filter.TextChanged += (_, _) => ShowItems();
        Shown += async (_, _) =>
        {
            try
            {
                items = await ApiClientService.Client.GetFromJsonAsync<List<Item>>("products") ?? [];
                if (!IsDisposed) ShowItems();
            }
            catch (Exception ex) { MessageBox.Show("Không thể tải kho. " + ex.Message); }
        };
    }

    private void ShowItems()
    {
        var results = items.Where(i => $"{i.Barcode} {i.ProductName} {i.GroupName}"
            .Contains(filter.Text.Trim(), StringComparison.CurrentCultureIgnoreCase)).ToList();
        grid.DataSource = results;
        summary.Text = $"{results.Count} mặt hàng    •    Tổng tồn {results.Sum(i => i.StockQuantity)}    •    Dưới 10 đơn vị được tô vàng";
        foreach (DataGridViewRow row in grid.Rows)
            if (row.DataBoundItem is Item { StockQuantity: < 10 })
                row.DefaultCellStyle.BackColor = Color.FromArgb(255, 239, 194);
    }
}
