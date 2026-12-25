using System.Net.Http.Json;

namespace MiniSupermarket.WinForms;

/// <summary>Báo cáo doanh thu nhanh theo ngày (chỉ Admin) – có phân quyền hai lớp (Sidebar + Action).</summary>
public class FormQuickReport : Form
{
    private sealed record QuickReport(int TotalOrders, decimal TotalRevenue, string? BestSeller, int BestSellerQuantity);
    private sealed record OrderRow(int OrderId, string OrderCode, DateTime CreatedDate, string CustomerName,
        string CashierUsername, int TotalItems, decimal FinalAmount);

    private readonly DateTimePicker dtpReportDate = new()
        { Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy", Width = 150, Font = NgocMaiUi.Body };
    private readonly Button btnRunReport = NgocMaiUi.Action("Xem báo cáo", primary: true);
    private readonly Button btnOpenOrders = NgocMaiUi.Action("Mở danh sách hóa đơn");
    private readonly Label lblTotalOrders = NgocMaiUi.Text("0", KpiFont, NgocMaiUi.Accent);
    private readonly Label lblTotalRevenue = NgocMaiUi.Text("0 ₫", KpiFont, NgocMaiUi.Accent);
    private readonly Label lblBestSeller = NgocMaiUi.Text("—", new Font("Segoe UI", 16F, FontStyle.Bold), NgocMaiUi.Accent);
    private readonly Label lblBestSellerNote = NgocMaiUi.Text(string.Empty, NgocMaiUi.Small, NgocMaiUi.Muted);
    private readonly DataGridView dgvOrders = new() { AutoGenerateColumns = false };
    private readonly Label lblStatus = NgocMaiUi.Text("Chọn ngày rồi bấm Xem báo cáo.", NgocMaiUi.Small, NgocMaiUi.Muted);

    private static Font KpiFont => new("Segoe UI", 24F, FontStyle.Bold);

    public FormQuickReport()
    {
        StartPosition = FormStartPosition.CenterParent;
        var page = NgocMaiUi.Page(this, "Báo cáo doanh thu");
        BuildLayout(page);
        NgocMaiUi.Attach(this, page);

        NgocMaiUi.StyleGrid(dgvOrders);
        NgocMaiUi.AddColumn(dgvOrders, nameof(OrderRow.OrderCode), "Mã hóa đơn", 22, 130);
        NgocMaiUi.AddColumn(dgvOrders, nameof(OrderRow.CreatedDate), "Giờ lập", 14, 80, "HH:mm");
        NgocMaiUi.AddColumn(dgvOrders, nameof(OrderRow.CustomerName), "Khách hàng", 28, 130, wrap: true);
        NgocMaiUi.AddColumn(dgvOrders, nameof(OrderRow.CashierUsername), "Thu ngân", 14, 90);
        NgocMaiUi.AddColumn(dgvOrders, nameof(OrderRow.TotalItems), "Số món", 9, 64, "N0", rightAlign: true);
        NgocMaiUi.AddColumn(dgvOrders, nameof(OrderRow.FinalAmount), "Tổng tiền (₫)", 18, 110, "N0", rightAlign: true);

        btnRunReport.Click += async (_, _) => await RunReportAsync();
        btnOpenOrders.Click += (_, _) => { using var view = new FormOrders(); view.ShowDialog(this); };
        dtpReportDate.ValueChanged += async (_, _) => await RunReportAsync();
        Load += async (_, _) => await InitialiseAsync();

        if (!Permissions.IsRole(SessionManager.CurrentRole, Permissions.Admin))
        {
            btnRunReport.Enabled = btnOpenOrders.Enabled = dtpReportDate.Enabled = false;
            lblStatus.Text = "Bạn không có quyền xem dữ liệu tài chính của siêu thị!";
        }
    }

    private void BuildLayout(TableLayoutPanel page)
    {
        var content = NgocMaiUi.Stack();
        content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        // Thanh công cụ: chọn ngày + nút xem
        var toolbar = NgocMaiUi.Stack(4);
        toolbar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        toolbar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        toolbar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        toolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        toolbar.RowCount = 1;
        toolbar.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        var caption = NgocMaiUi.Text("Ngày báo cáo", NgocMaiUi.Emphasis, NgocMaiUi.Ink);
        caption.Anchor = AnchorStyles.Left;
        caption.Margin = new Padding(0, 0, 10, 0);
        dtpReportDate.Anchor = AnchorStyles.Left;
        dtpReportDate.Margin = new Padding(0, 0, 10, 0);
        btnRunReport.Anchor = AnchorStyles.Left;
        btnRunReport.Margin = Padding.Empty;
        btnOpenOrders.Anchor = AnchorStyles.Right;
        btnOpenOrders.Margin = Padding.Empty;
        toolbar.Controls.Add(caption, 0, 0);
        toolbar.Controls.Add(dtpReportDate, 1, 0);
        toolbar.Controls.Add(btnRunReport, 2, 0);
        toolbar.Controls.Add(btnOpenOrders, 3, 0);
        NgocMaiUi.AddRow(content, NgocMaiUi.Sized(toolbar, 38, new Padding(0, 0, 0, 12)));

        // 3 thẻ KPI đều nhau theo chuẩn lưới 12px
        var kpis = NgocMaiUi.Stack(3);
        for (int i = 0; i < 3; i++) kpis.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F / 3));
        kpis.RowCount = 1;
        kpis.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        kpis.Controls.Add(KpiCard("TỔNG SỐ HÓA ĐƠN", lblTotalOrders, null, Color.FromArgb(59, 130, 246), new Padding(0, 0, 8, 0)), 0, 0);
        kpis.Controls.Add(KpiCard("TỔNG DOANH THU", lblTotalRevenue, null, Color.FromArgb(16, 185, 129), new Padding(4, 0, 4, 0)), 1, 0);
        kpis.Controls.Add(KpiCard("MẶT HÀNG BÁN CHẠY NHẤT", lblBestSeller, lblBestSellerNote, Color.FromArgb(245, 158, 11), new Padding(8, 0, 0, 0)), 2, 0);
        NgocMaiUi.AddRow(content, NgocMaiUi.Sized(kpis, 114, new Padding(0, 0, 0, 12)));

        var listTitle = NgocMaiUi.Text("Hóa đơn trong ngày", NgocMaiUi.Heading, NgocMaiUi.Ink);
        listTitle.Margin = new Padding(0, 0, 0, 8);
        NgocMaiUi.AddRow(content, listTitle);
        NgocMaiUi.AddRow(content, dgvOrders, SizeType.Percent, 100);

        lblStatus.AutoSize = false;
        lblStatus.AutoEllipsis = true;
        lblStatus.Dock = DockStyle.Top;
        lblStatus.Height = 22;
        lblStatus.Margin = new Padding(0, 6, 0, 0);
        NgocMaiUi.AddRow(content, lblStatus);

        NgocMaiUi.AddRow(page, NgocMaiUi.Card(content, 14), SizeType.Percent, 100);
    }

    private static Control KpiCard(string caption, Label value, Label? note, Color accentColor, Padding margin)
    {
        var inner = NgocMaiUi.Stack();
        inner.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        inner.Padding = new Padding(6, 2, 6, 2);

        var stripe = new Panel { Dock = DockStyle.Top, Height = 4, BackColor = accentColor, Margin = new Padding(0, 0, 0, 6) };
        NgocMaiUi.AddRow(inner, stripe);

        var title = NgocMaiUi.Text(caption, new Font("Segoe UI", 9F, FontStyle.Bold), NgocMaiUi.Muted);
        title.AutoSize = false;
        title.AutoEllipsis = true;
        title.Dock = DockStyle.Top;
        title.Height = 22;
        NgocMaiUi.AddRow(inner, title);

        value.ForeColor = accentColor;
        value.AutoSize = false;
        value.AutoEllipsis = true;
        value.Dock = DockStyle.Fill;
        NgocMaiUi.AddRow(inner, value, SizeType.Percent, 100);

        if (note is not null)
        {
            note.AutoSize = false;
            note.AutoEllipsis = true;
            note.Dock = DockStyle.Top;
            note.Height = 20;
            NgocMaiUi.AddRow(inner, note);
        }
        var card = NgocMaiUi.Card(inner, 10);
        card.Margin = margin;
        return card;
    }

    private async Task InitialiseAsync()
    {
        // Nếu hôm nay chưa có hóa đơn nào, tự nhảy tới ngày có hóa đơn gần nhất để báo cáo không bị trống.
        try
        {
            var all = await ApiClientService.Client.GetFromJsonAsync<List<OrderRow>>("orders") ?? [];
            if (all.Count > 0 && !all.Any(o => o.CreatedDate.Date == DateTime.Today))
                dtpReportDate.Value = all.Max(o => o.CreatedDate).Date;   // kích hoạt ValueChanged → RunReportAsync
            else
                await RunReportAsync();
        }
        catch (Exception ex)
        {
            lblStatus.Text = "Không tải được dữ liệu: " + ex.Message;
        }
    }

    private async Task RunReportAsync()
    {
        // Lớp bảo vệ cấp Action ngay trong sự kiện bấm nút
        if (!Permissions.IsRole(SessionManager.CurrentRole, Permissions.Admin))
        {
            MessageBox.Show("Bạn không có quyền xem dữ liệu tài chính của siêu thị!", "Từ chối",
                MessageBoxButtons.OK, MessageBoxIcon.Stop);
            return;
        }

        string date = dtpReportDate.Value.ToString("yyyy-MM-dd");
        try
        {
            btnRunReport.Enabled = false;
            lblStatus.Text = "Đang tính báo cáo…";
            var report = await ApiClientService.Client.GetFromJsonAsync<QuickReport>($"reports/quick?date={date}");
            var orders = await ApiClientService.Client.GetFromJsonAsync<List<OrderRow>>("orders") ?? [];
            var ofDay = orders.Where(o => o.CreatedDate.Date == dtpReportDate.Value.Date)
                .OrderBy(o => o.CreatedDate).ToList();

            lblTotalOrders.Text = (report?.TotalOrders ?? 0).ToString("N0", NgocMaiUi.Vietnamese);
            lblTotalRevenue.Text = NgocMaiUi.Money(report?.TotalRevenue ?? 0);
            bool hasBest = !string.IsNullOrWhiteSpace(report?.BestSeller);
            lblBestSeller.Text = hasBest ? report!.BestSeller! : "—";
            lblBestSellerNote.Text = hasBest ? $"Đã bán {report!.BestSellerQuantity:N0} sản phẩm" : "Chưa có giao dịch";

            dgvOrders.DataSource = ofDay;
            dgvOrders.ClearSelection();
            lblStatus.Text = ofDay.Count == 0
                ? $"Không có hóa đơn nào trong ngày {dtpReportDate.Value:dd/MM/yyyy}."
                : $"{ofDay.Count} hóa đơn ngày {dtpReportDate.Value:dd/MM/yyyy}";
        }
        catch (Exception ex)
        {
            lblStatus.Text = "Không tải được báo cáo.";
            MessageBox.Show("Lỗi tải báo cáo: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            if (!IsDisposed) btnRunReport.Enabled = true;
        }
    }
}
