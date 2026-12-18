using System.Net.Http.Json;

namespace MiniSupermarket.WinForms;

internal sealed class FormStock : Form
{
    private sealed record Item(string Barcode, string ProductName, string GroupName, decimal Price, int StockQuantity, bool IsLowStock)
    {
        public string Status => IsLowStock ? "Sắp hết" : "Đủ hàng";
    }

    private List<Item> items = [];
    private readonly TextBox filter = new() { PlaceholderText = "Tên hàng, mã hoặc nhóm hàng" };
    private readonly CheckBox lowOnly = new() { Text = "Chỉ hàng sắp hết", AutoSize = true, Font = NgocMaiUi.Small };
    private readonly Label summary = NgocMaiUi.Text("Đang tải tồn kho…", NgocMaiUi.Small, NgocMaiUi.Muted);
    private readonly DataGridView grid = new() { AutoGenerateColumns = false };
    private readonly Button reload = NgocMaiUi.Action("Tải lại");

    public FormStock()
    {
        StartPosition = FormStartPosition.CenterParent;
        var close = NgocMaiUi.Action("Đóng");
        close.Click += (_, _) => Close();
        var page = NgocMaiUi.Page(this, "Tồn kho", close);

        NgocMaiUi.StyleGrid(grid);
        NgocMaiUi.AddColumn(grid, nameof(Item.Barcode), "Mã hàng", 12, 90);
        NgocMaiUi.AddColumn(grid, nameof(Item.ProductName), "Sản phẩm", 32, 165, wrap: true);
        NgocMaiUi.AddColumn(grid, nameof(Item.GroupName), "Nhóm hàng", 22, 125, wrap: true);
        NgocMaiUi.AddColumn(grid, nameof(Item.Price), "Giá bán (₫)", 14, 100, "N0", rightAlign: true);
        NgocMaiUi.AddColumn(grid, nameof(Item.StockQuantity), "Tồn kho", 10, 78, "N0", rightAlign: true);
        NgocMaiUi.AddColumn(grid, nameof(Item.Status), "Trạng thái", 10, 90);
        grid.CellFormatting += (_, e) =>
        {
            if (e.RowIndex >= 0 && grid.Columns[e.ColumnIndex].Name == nameof(Item.Status)
                && grid.Rows[e.RowIndex].DataBoundItem is Item { IsLowStock: true } && e.CellStyle is not null)
            {
                e.CellStyle.ForeColor = Color.FromArgb(120, 72, 22);
                e.CellStyle.BackColor = Color.FromArgb(250, 242, 224);
            }
        };

        var content = NgocMaiUi.Stack();
        content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        NgocMaiUi.AddRow(content, NgocMaiUi.SearchBar(filter, null, reload), SizeType.Absolute, 44);
        lowOnly.Margin = new Padding(0, 2, 0, 0);
        NgocMaiUi.AddRow(content, lowOnly, SizeType.Absolute, 31);
        NgocMaiUi.AddRow(content, grid, SizeType.Percent, 100);
        summary.Anchor = AnchorStyles.Left;
        NgocMaiUi.AddRow(content, summary, SizeType.Absolute, 34);
        NgocMaiUi.AddRow(page, NgocMaiUi.Card(content), SizeType.Percent, 100);
        NgocMaiUi.Attach(this, page);

        filter.TextChanged += (_, _) => ShowItems();
        lowOnly.CheckedChanged += (_, _) => ShowItems();
        reload.Click += async (_, _) => await LoadItemsAsync();
        Shown += async (_, _) => await LoadItemsAsync();
    }

    private async Task LoadItemsAsync()
    {
        reload.Enabled = false;
        summary.Text = "Đang tải tồn kho…";
        try
        {
            items = await ApiClientService.Client.GetFromJsonAsync<List<Item>>("products") ?? [];
            if (!IsDisposed) ShowItems();
        }
        catch (Exception)
        {
            if (!IsDisposed) summary.Text = "Không tải được tồn kho. Kiểm tra API rồi bấm Tải lại.";
        }
        finally
        {
            if (!IsDisposed) reload.Enabled = true;
        }
    }

    private void ShowItems()
    {
        string query = filter.Text.Trim();
        var results = items.Where(item => (!lowOnly.Checked || item.IsLowStock)
            && $"{item.Barcode} {item.ProductName} {item.GroupName}"
                .Contains(query, StringComparison.CurrentCultureIgnoreCase)).ToList();
        grid.DataSource = results;
        grid.ClearSelection();
        summary.Text = results.Count == 0
            ? "Không có mặt hàng phù hợp."
            : $"{results.Count} mặt hàng   ·   {results.Count(item => item.IsLowStock)} sắp hết (tồn ≤ 20)";
    }
}
