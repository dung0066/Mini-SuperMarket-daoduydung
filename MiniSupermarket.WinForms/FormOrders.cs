using System.Net.Http.Json;

namespace MiniSupermarket.WinForms;

internal sealed class FormOrders : Form
{
    private sealed record OrderRow(int OrderId, string OrderCode, DateTime CreatedDate, string CustomerName,
        string CashierUsername, int TotalItems, decimal FinalAmount);
    private sealed record OrderDetail(string OrderCode, string CustomerName, string CashierUsername,
        int TotalItems, decimal FinalAmount, int RewardPoints, List<Line> Items);
    private sealed record Line(string Barcode, string ProductName, int Quantity, decimal UnitPrice, decimal LineTotal);

    private readonly DataGridView orders = new() { AutoGenerateColumns = false };
    private readonly DataGridView lines = new() { AutoGenerateColumns = false };
    private readonly TextBox filter = new() { PlaceholderText = "Mã hóa đơn hoặc tên khách" };
    private readonly Button reload = NgocMaiUi.Action("Tải lại");
    private readonly Button view = NgocMaiUi.Action("Xem chi tiết", primary: true);
    private readonly Label status = NgocMaiUi.Text("Đang tải hóa đơn…", NgocMaiUi.Small, NgocMaiUi.Muted);
    private readonly Label detailTitle = NgocMaiUi.Text("Chi tiết hóa đơn", NgocMaiUi.Heading, NgocMaiUi.Ink);
    private readonly Label detailStatus = NgocMaiUi.Text("Chọn hóa đơn trong danh sách.", NgocMaiUi.Small, NgocMaiUi.Muted);
    private List<OrderRow> rows = [];

    public FormOrders()
    {
        StartPosition = FormStartPosition.CenterParent;
        var close = NgocMaiUi.Action("Đóng");
        close.Click += (_, _) => Close();
        var page = NgocMaiUi.Page(this, "Hóa đơn", close);
        ConfigureGrids();

        var content = NgocMaiUi.Stack();
        content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        NgocMaiUi.AddRow(content, NgocMaiUi.SearchBar(filter, view, reload), SizeType.Absolute, 44);
        NgocMaiUi.AddRow(content, orders, SizeType.Percent, 56);
        status.Anchor = AnchorStyles.Left;
        NgocMaiUi.AddRow(content, status, SizeType.Absolute, 29);
        NgocMaiUi.AddRow(content, detailTitle, SizeType.Absolute, 34);
        NgocMaiUi.AddRow(content, lines, SizeType.Percent, 44);
        detailStatus.Anchor = AnchorStyles.Left;
        NgocMaiUi.AddRow(content, detailStatus, SizeType.Absolute, 30);
        NgocMaiUi.AddRow(page, NgocMaiUi.Card(content), SizeType.Percent, 100);
        NgocMaiUi.Attach(this, page);

        view.Enabled = false;
        filter.TextChanged += (_, _) => ApplyFilter();
        orders.SelectionChanged += (_, _) => SelectionUpdated();
        orders.CellDoubleClick += async (_, e) => { if (e.RowIndex >= 0 && view.Enabled) await LoadDetailsAsync(); };
        view.Click += async (_, _) => await LoadDetailsAsync();
        reload.Click += async (_, _) => await LoadOrdersAsync();
        Shown += async (_, _) => await LoadOrdersAsync();
    }

    private void ConfigureGrids()
    {
        NgocMaiUi.StyleGrid(orders);
        NgocMaiUi.AddColumn(orders, nameof(OrderRow.OrderCode), "Mã hóa đơn", 21, 136);
        NgocMaiUi.AddColumn(orders, nameof(OrderRow.CreatedDate), "Ngày lập", 24, 141, "dd/MM/yyyy HH:mm");
        NgocMaiUi.AddColumn(orders, nameof(OrderRow.CustomerName), "Khách hàng", 28, 126, wrap: true);
        NgocMaiUi.AddColumn(orders, nameof(OrderRow.TotalItems), "Số món", 9, 76, "N0", rightAlign: true);
        NgocMaiUi.AddColumn(orders, nameof(OrderRow.FinalAmount), "Tổng tiền (₫)", 18, 113, "N0", rightAlign: true);

        NgocMaiUi.StyleGrid(lines);
        NgocMaiUi.AddColumn(lines, nameof(Line.Barcode), "Mã hàng", 12, 90);
        NgocMaiUi.AddColumn(lines, nameof(Line.ProductName), "Sản phẩm", 42, 160, wrap: true);
        NgocMaiUi.AddColumn(lines, nameof(Line.Quantity), "Số lượng", 12, 82, "N0", rightAlign: true);
        NgocMaiUi.AddColumn(lines, nameof(Line.UnitPrice), "Đơn giá (₫)", 16, 105, "N0", rightAlign: true);
        NgocMaiUi.AddColumn(lines, nameof(Line.LineTotal), "Thành tiền (₫)", 18, 117, "N0", rightAlign: true);
    }

    private async Task LoadOrdersAsync()
    {
        SetBusy(true);
        status.Text = "Đang tải hóa đơn…";
        try
        {
            rows = await ApiClientService.Client.GetFromJsonAsync<List<OrderRow>>("orders") ?? [];
            if (!IsDisposed) ApplyFilter();
        }
        catch (Exception)
        {
            if (!IsDisposed) status.Text = "Không tải được hóa đơn. Kiểm tra API rồi bấm Tải lại.";
        }
        finally
        {
            if (!IsDisposed) SetBusy(false);
        }
    }

    private void ApplyFilter()
    {
        string query = filter.Text.Trim();
        var visible = rows.Where(order => order.OrderCode.Contains(query, StringComparison.CurrentCultureIgnoreCase)
            || order.CustomerName.Contains(query, StringComparison.CurrentCultureIgnoreCase)).ToList();
        orders.DataSource = visible;
        orders.ClearSelection();
        status.Text = visible.Count == 0 ? "Không có hóa đơn phù hợp." : $"{visible.Count} hóa đơn";
        SelectionUpdated();
    }

    private void SelectionUpdated()
    {
        view.Enabled = orders.Enabled && orders.SelectedRows.Count > 0;
        lines.DataSource = null;
        detailTitle.Text = "Chi tiết hóa đơn";
        detailStatus.Text = "Chọn một hóa đơn để xem mặt hàng.";
    }

    private async Task LoadDetailsAsync()
    {
        if (orders.SelectedRows.Count == 0 || orders.SelectedRows[0].DataBoundItem is not OrderRow order)
            return;
        SetBusy(true);
        detailStatus.Text = "Đang tải chi tiết…";
        try
        {
            var detail = await ApiClientService.Client.GetFromJsonAsync<OrderDetail>($"orders/{order.OrderId}");
            if (IsDisposed || detail is null) return;
            detailTitle.Text = detail.OrderCode;
            lines.DataSource = detail.Items;
            lines.ClearSelection();
            detailStatus.Text = $"Thu ngân {detail.CashierUsername}   ·   {detail.TotalItems} món   ·   {NgocMaiUi.Money(detail.FinalAmount)}   ·   +{detail.RewardPoints} điểm";
        }
        catch (Exception)
        {
            if (!IsDisposed) detailStatus.Text = "Không tải được chi tiết hóa đơn.";
        }
        finally
        {
            if (!IsDisposed) SetBusy(false);
        }
    }

    private void SetBusy(bool busy)
    {
        orders.Enabled = filter.Enabled = reload.Enabled = !busy;
        view.Enabled = !busy && orders.SelectedRows.Count > 0;
    }
}
