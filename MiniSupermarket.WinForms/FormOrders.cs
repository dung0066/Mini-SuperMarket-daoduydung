using System.Net.Http.Json;

namespace MiniSupermarket.WinForms;

/// <summary>
/// Màn hình Hóa đơn, Chi tiết đơn hàng & Doanh thu ca bán (Admin & Cashier).
/// Tích hợp hủy đơn hoàn kho (Buổi 5 - SqlTransaction).
/// </summary>
internal sealed class FormOrders : Form
{
    private sealed record OrderRow(int OrderId, string OrderCode, DateTime CreatedDate, string CustomerName,
        string CashierUsername, int TotalItems, decimal FinalAmount);
    private sealed record OrderDetail(string OrderCode, string CustomerName, string CashierUsername,
        int TotalItems, decimal FinalAmount, int RewardPoints, List<Line> Items);
    private sealed record Line(string Barcode, string ProductName, int Quantity, decimal UnitPrice, decimal LineTotal);

    private readonly DataGridView orders = new() { AutoGenerateColumns = false };
    private readonly DataGridView lines = new() { AutoGenerateColumns = false };
    private readonly TextBox filter = new() { PlaceholderText = "Tìm theo mã hóa đơn, khách hàng hoặc thu ngân..." };
    private readonly Button reload = NgocMaiUi.Action("Tải lại");
    private readonly Button view = NgocMaiUi.Action("Xem chi tiết", primary: true);
    private readonly Button btnCancelOrder = new();
    private readonly Label lblTotalOrders = NgocMaiUi.Text("0 đơn", new Font("Segoe UI", 14F, FontStyle.Bold), NgocMaiUi.Accent);
    private readonly Label lblTotalRevenue = NgocMaiUi.Text("0 ₫", new Font("Segoe UI", 14F, FontStyle.Bold), NgocMaiUi.PrimaryGreen);
    private readonly Label status = NgocMaiUi.Text("Đang tải hóa đơn…", NgocMaiUi.Small, NgocMaiUi.Muted);
    private readonly Label detailTitle = NgocMaiUi.Text("Chi tiết đơn hàng", NgocMaiUi.Heading, NgocMaiUi.Ink);
    private readonly Label detailStatus = NgocMaiUi.Text("Chọn một hóa đơn ở trên để xem chi tiết mặt hàng.", NgocMaiUi.Small, NgocMaiUi.Muted);
    private List<OrderRow> rows = [];

    public FormOrders()
    {
        StartPosition = FormStartPosition.CenterParent;
        var close = NgocMaiUi.Action("Đóng");
        close.Click += (_, _) => Close();
        var page = NgocMaiUi.Page(this, "Hóa đơn & Chi tiết đơn hàng", close);
        ConfigureGrids();

        NgocMaiUi.StyleButton(btnCancelOrder, "✕ Hủy đơn (Hoàn kho)", danger: true);

        bool isCashierOnly = Permissions.IsRole(SessionManager.CurrentRole, Permissions.Cashier);

        // Thanh tóm tắt Doanh thu & Số đơn ở trên cùng
        var kpiRow = NgocMaiUi.Stack(2);
        kpiRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        kpiRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        kpiRow.RowCount = 1;
        kpiRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        kpiRow.Controls.Add(MiniKpi(isCashierOnly ? "ĐƠN HÀNG BẠN ĐÃ BÁN" : "TỔNG SỐ HÓA ĐƠN", lblTotalOrders, new Padding(0, 0, 8, 0)), 0, 0);
        kpiRow.Controls.Add(MiniKpi(isCashierOnly ? "DOANH THU BẠN ĐÃ BÁN" : "TỔNG DOANH THU HÓA ĐƠN", lblTotalRevenue, new Padding(4, 0, 0, 0)), 1, 0);
        NgocMaiUi.AddRow(page, NgocMaiUi.Sized(kpiRow, 66, new Padding(0, 0, 0, 10)));

        // Khu vực chính: Danh sách hóa đơn (trên) + Chi tiết đơn hàng (dưới)
        var content = NgocMaiUi.Stack();
        content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        // Thanh tìm kiếm + nút thao tác
        var bar = NgocMaiUi.Stack(4);
        bar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        bar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        bar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        bar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        bar.RowCount = 1;
        bar.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var filterFrame = NgocMaiUi.InputField(filter);
        filterFrame.Dock = DockStyle.Fill;
        filterFrame.Margin = new Padding(0, 0, 8, 0);
        bar.Controls.Add(filterFrame, 0, 0);

        view.Dock = DockStyle.Fill;
        view.Margin = new Padding(0, 0, 6, 0);
        bar.Controls.Add(view, 1, 0);

        btnCancelOrder.Dock = DockStyle.Fill;
        btnCancelOrder.Margin = new Padding(0, 0, 6, 0);
        bar.Controls.Add(btnCancelOrder, 2, 0);

        reload.Dock = DockStyle.Fill;
        reload.Margin = Padding.Empty;
        bar.Controls.Add(reload, 3, 0);

        NgocMaiUi.AddRow(content, NgocMaiUi.Sized(bar, 36, new Padding(0, 0, 0, 10)));
        NgocMaiUi.AddRow(content, orders, SizeType.Percent, 55);

        status.Margin = new Padding(0, 6, 0, 8);
        NgocMaiUi.AddRow(content, status);

        detailTitle.Margin = new Padding(0, 2, 0, 6);
        NgocMaiUi.AddRow(content, detailTitle);
        NgocMaiUi.AddRow(content, lines, SizeType.Percent, 45);

        detailStatus.Margin = new Padding(0, 6, 0, 0);
        NgocMaiUi.AddRow(content, detailStatus);

        NgocMaiUi.AddRow(page, NgocMaiUi.Card(content, 12), SizeType.Percent, 100);
        NgocMaiUi.Attach(this, page);

        view.Enabled = false;
        btnCancelOrder.Enabled = false;
        filter.TextChanged += (_, _) => ApplyFilter();
        orders.SelectionChanged += (_, _) => SelectionUpdated();
        orders.CellClick += async (_, e) => { if (e.RowIndex >= 0) await LoadDetailsAsync(); };
        view.Click += async (_, _) => await LoadDetailsAsync();
        btnCancelOrder.Click += async (_, _) => await CancelSelectedOrderAsync();
        reload.Click += async (_, _) => await LoadOrdersAsync();
        Load += async (_, _) => await LoadOrdersAsync();
    }

    private static Control MiniKpi(string caption, Label value, Padding margin)
    {
        var box = NgocMaiUi.Stack();
        box.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        var title = NgocMaiUi.Text(caption, new Font("Segoe UI", 8F, FontStyle.Bold), NgocMaiUi.Muted);
        title.Margin = new Padding(0, 0, 0, 2);
        NgocMaiUi.AddRow(box, title);
        NgocMaiUi.AddRow(box, value, SizeType.Percent, 100);
        var card = NgocMaiUi.Card(box, 10);
        card.Margin = margin;
        return card;
    }

    private void ConfigureGrids()
    {
        NgocMaiUi.StyleGrid(orders);
        NgocMaiUi.AddColumn(orders, nameof(OrderRow.OrderCode), "Mã hóa đơn", 20, 130);
        NgocMaiUi.AddColumn(orders, nameof(OrderRow.CreatedDate), "Ngày lập", 20, 130, "dd/MM/yyyy HH:mm");
        NgocMaiUi.AddColumn(orders, nameof(OrderRow.CustomerName), "Khách hàng", 25, 120, wrap: true);
        NgocMaiUi.AddColumn(orders, nameof(OrderRow.CashierUsername), "Thu ngân", 13, 85);
        NgocMaiUi.AddColumn(orders, nameof(OrderRow.TotalItems), "Số món", 8, 64, "N0", rightAlign: true);
        NgocMaiUi.AddColumn(orders, nameof(OrderRow.FinalAmount), "Tổng tiền (₫)", 14, 105, "N0", rightAlign: true);

        NgocMaiUi.StyleGrid(lines);
        NgocMaiUi.AddColumn(lines, nameof(Line.Barcode), "Mã hàng", 14, 90);
        NgocMaiUi.AddColumn(lines, nameof(Line.ProductName), "Tên sản phẩm", 40, 160, wrap: true);
        NgocMaiUi.AddColumn(lines, nameof(Line.Quantity), "Số lượng", 12, 80, "N0", rightAlign: true);
        NgocMaiUi.AddColumn(lines, nameof(Line.UnitPrice), "Đơn giá (₫)", 16, 105, "N0", rightAlign: true);
        NgocMaiUi.AddColumn(lines, nameof(Line.LineTotal), "Thành tiền (₫)", 18, 115, "N0", rightAlign: true);
    }

    private async Task LoadOrdersAsync()
    {
        SetBusy(true);
        status.Text = "Đang tải hóa đơn…";
        try
        {
            var allOrders = await ApiClientService.Client.GetFromJsonAsync<List<OrderRow>>("orders") ?? [];
            if (Permissions.IsRole(SessionManager.CurrentRole, Permissions.Cashier))
            {
                string me = SessionManager.CurrentUsername.Trim();
                rows = allOrders
                    .Where(o => string.Equals(o.CashierUsername?.Trim(), me, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }
            else
            {
                rows = allOrders;
            }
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
        var visible = rows.Where(order =>
            order.OrderCode.Contains(query, StringComparison.CurrentCultureIgnoreCase)
            || order.CustomerName.Contains(query, StringComparison.CurrentCultureIgnoreCase)
            || order.CashierUsername.Contains(query, StringComparison.CurrentCultureIgnoreCase)).ToList();

        orders.DataSource = visible;
        orders.ClearSelection();

        lblTotalOrders.Text = $"{visible.Count} hóa đơn";
        lblTotalRevenue.Text = NgocMaiUi.Money(visible.Sum(x => x.FinalAmount));
        bool isCashierOnly = Permissions.IsRole(SessionManager.CurrentRole, Permissions.Cashier);
        status.Text = visible.Count == 0
            ? (isCashierOnly ? $"Tài khoản '{SessionManager.CurrentUsername}' chưa lập hóa đơn nào." : "Không có hóa đơn phù hợp.")
            : $"Hiển thị {visible.Count} hóa đơn{(isCashierOnly ? $" của thu ngân {SessionManager.CurrentUsername}" : "")} · Nhấp vào hóa đơn để xem chi tiết mặt hàng.";
        SelectionUpdated();
    }

    private void SelectionUpdated()
    {
        bool hasSelection = orders.Enabled && orders.SelectedRows.Count > 0;
        view.Enabled = hasSelection;
        btnCancelOrder.Enabled = hasSelection;
        lines.DataSource = null;
        detailTitle.Text = "Chi tiết đơn hàng";
        detailStatus.Text = "Chọn một hóa đơn ở trên để xem chi tiết mặt hàng.";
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
            detailTitle.Text = $"Chi tiết đơn hàng: {detail.OrderCode}";
            lines.DataSource = detail.Items;
            detailStatus.Text = $"{detail.CustomerName} · Thu ngân: {detail.CashierUsername} · " +
                $"{detail.TotalItems} món · Tổng tiền: {NgocMaiUi.Money(detail.FinalAmount)} · +{detail.RewardPoints} điểm thưởng";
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

    private async Task CancelSelectedOrderAsync()
    {
        if (orders.SelectedRows.Count == 0 || orders.SelectedRows[0].DataBoundItem is not OrderRow order)
            return;

        var confirm = MessageBox.Show(
            $"Xác nhận hủy hóa đơn {order.OrderCode} ({NgocMaiUi.Money(order.FinalAmount)}) và hoàn trả tồn kho?",
            "Xác nhận hủy đơn", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (confirm != DialogResult.Yes) return;

        SetBusy(true);
        try
        {
            var response = await ApiClientService.Client.DeleteAsync($"checkout/cancel/{order.OrderId}");
            if (response.IsSuccessStatusCode)
            {
                MessageBox.Show($"Đã hủy hóa đơn {order.OrderCode} và hoàn trả tồn kho thành công!",
                    "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadOrdersAsync();
            }
            else
            {
                string body = await response.Content.ReadAsStringAsync();
                MessageBox.Show("Hủy đơn thất bại: " + body, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Không thể kết nối máy chủ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            if (!IsDisposed) SetBusy(false);
        }
    }

    private void SetBusy(bool busy)
    {
        filter.Enabled = reload.Enabled = orders.Enabled = !busy;
        view.Enabled = !busy && orders.SelectedRows.Count > 0;
        btnCancelOrder.Enabled = !busy && orders.SelectedRows.Count > 0;
    }
}
