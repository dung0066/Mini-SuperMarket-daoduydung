using System.ComponentModel;
using System.Net;
using System.Net.Http.Json;

namespace MiniSupermarket.WinForms;

/// <summary>Màn hình bán hàng quầy POS (dành cho Cashier, Admin).</summary>
public class FormPOS : Form
{
    private sealed record CheckoutResult(string OrderCode, decimal FinalAmount, int RewardPoints);

    private readonly BindingList<CartItemDto> _cart = new();
    private CustomerDto? _customer;

    private readonly TextBox txtBarcode = new() { PlaceholderText = "Quét hoặc nhập mã vạch rồi nhấn Enter" };
    private readonly DataGridView dgvCart = new() { AutoGenerateColumns = false };
    private readonly Label lblStatus = NgocMaiUi.Text("Giỏ hàng trống. Quét mã vạch để bắt đầu.", NgocMaiUi.Small, NgocMaiUi.Muted);

    private readonly TextBox txtCustomerPhone = new() { PlaceholderText = "SĐT khách thân thiết", MaxLength = 15 };
    private readonly Button btnFindCustomer = NgocMaiUi.Action("Tìm");
    private readonly Label lblCustomerName = NgocMaiUi.Text("Khách vãng lai", NgocMaiUi.Emphasis, NgocMaiUi.Ink);
    private readonly Label lblTotalAmount = NgocMaiUi.Text("0 ₫", new Font("Segoe UI", 26F, FontStyle.Bold), NgocMaiUi.Accent);
    private readonly TextBox txtCashReceived = new() { PlaceholderText = "Tiền khách đưa", TextAlign = HorizontalAlignment.Right };
    private readonly Label lblChange = NgocMaiUi.Text("0 ₫", new Font("Segoe UI", 14F, FontStyle.Bold), NgocMaiUi.Ink);
    private readonly Button btnCheckout = NgocMaiUi.Action("THANH TOÁN (F9)", primary: true);
    private readonly Button btnClearCart = NgocMaiUi.Action("HỦY GIỎ HÀNG");
    private readonly Button btnPlus = NgocMaiUi.Action("+ SL");
    private readonly Button btnMinus = NgocMaiUi.Action("− SL");
    private readonly Button btnRemove = NgocMaiUi.Action("Xóa dòng");

    public FormPOS()
    {
        var page = NgocMaiUi.Page(this, "Bán hàng POS");
        StartPosition = FormStartPosition.CenterParent;
        BuildLayout(page);
        NgocMaiUi.Attach(this, page);
        SetupCartGrid();
        WireEvents();
        UpdateCartDisplay();
        Load += (_, _) => BeginInvoke(new Action(() => txtBarcode.Focus()));
    }

    // ───────────────────────── Giao diện ─────────────────────────

    private void BuildLayout(TableLayoutPanel page)
    {
        var columns = NgocMaiUi.Stack(2);
        columns.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 64));
        columns.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36));
        columns.RowCount = 1;
        columns.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        // ── Trái 64%: giỏ hàng kiểu KiotViet ──
        var left = NgocMaiUi.Stack();
        left.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        var scan = NgocMaiUi.InputField(txtBarcode);
        scan.Margin = new Padding(0, 0, 0, 10);
        NgocMaiUi.AddRow(left, scan);

        NgocMaiUi.StyleGrid(dgvCart);
        NgocMaiUi.AddRow(left, dgvCart, SizeType.Percent, 100);

        NgocMaiUi.StyleButton(btnPlus, "+ SL", secondaryBlue: true);
        NgocMaiUi.StyleButton(btnMinus, "− SL");
        NgocMaiUi.StyleButton(btnRemove, "Xóa dòng", danger: true);
        var tools = NgocMaiUi.Buttons(btnPlus, btnMinus, btnRemove);
        tools.Anchor = AnchorStyles.Left;

        var bottom = NgocMaiUi.Stack(2);
        bottom.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        bottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        bottom.RowCount = 1;
        bottom.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        bottom.Controls.Add(tools, 0, 0);

        lblStatus.AutoSize = false;
        lblStatus.AutoEllipsis = true;
        lblStatus.Dock = DockStyle.Fill;
        lblStatus.Margin = new Padding(12, 0, 0, 0);
        bottom.Controls.Add(lblStatus, 1, 0);
        NgocMaiUi.AddRow(left, NgocMaiUi.Sized(bottom, 34, new Padding(0, 8, 0, 0)));

        var leftCard = NgocMaiUi.SectionBox("Giỏ hàng thanh toán", left, 12);
        leftCard.Margin = new Padding(0, 0, 12, 0);
        columns.Controls.Add(leftCard, 0, 0);

        // ── Phải 36%: khách hàng & thanh toán kiểu KiotViet ──
        var right = NgocMaiUi.Stack();
        right.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        var lblLoyalty = NgocMaiUi.Text("Khách hàng thân thiết", NgocMaiUi.Small, NgocMaiUi.Muted);
        lblLoyalty.Margin = new Padding(0, 0, 0, 4);
        NgocMaiUi.AddRow(right, lblLoyalty);

        NgocMaiUi.StyleButton(btnFindCustomer, "Tìm", secondaryBlue: true);
        NgocMaiUi.AddRow(right, NgocMaiUi.InputField(txtCustomerPhone, btnFindCustomer));

        lblCustomerName.AutoSize = false;
        lblCustomerName.AutoEllipsis = true;
        lblCustomerName.Dock = DockStyle.Top;
        lblCustomerName.Height = 26;
        lblCustomerName.Margin = new Padding(0, 4, 0, 10);
        NgocMaiUi.AddRow(right, lblCustomerName);

        var totalBox = new Panel
        {
            Dock = DockStyle.Top,
            Height = 76,
            BackColor = Color.FromArgb(240, 253, 244),
            Padding = new Padding(12, 8, 12, 8),
            Margin = new Padding(0, 0, 0, 12)
        };
        var lblTotalCaption = NgocMaiUi.Text("TỔNG TIỀN CẦN THANH TOÁN", new Font("Segoe UI", 8.5F, FontStyle.Bold), Color.FromArgb(5, 150, 105));
        lblTotalCaption.Dock = DockStyle.Top;
        lblTotalCaption.Height = 18;
        lblTotalAmount.ForeColor = Color.FromArgb(4, 120, 87);
        lblTotalAmount.AutoSize = false;
        lblTotalAmount.AutoEllipsis = true;
        lblTotalAmount.Dock = DockStyle.Fill;
        lblTotalAmount.TextAlign = ContentAlignment.MiddleRight;
        totalBox.Controls.Add(lblTotalAmount);
        totalBox.Controls.Add(lblTotalCaption);
        NgocMaiUi.AddRow(right, totalBox);

        var lblCashCaption = NgocMaiUi.Text("Tiền khách đưa (₫)", NgocMaiUi.Small, NgocMaiUi.Muted);
        lblCashCaption.Margin = new Padding(0, 0, 0, 4);
        NgocMaiUi.AddRow(right, lblCashCaption);

        var cashField = NgocMaiUi.InputField(txtCashReceived);
        cashField.Margin = new Padding(0, 0, 0, 10);
        NgocMaiUi.AddRow(right, cashField);

        var lblChangeCaption = NgocMaiUi.Text("Tiền thừa trả lại khách", NgocMaiUi.Small, NgocMaiUi.Muted);
        lblChangeCaption.Margin = new Padding(0, 0, 0, 2);
        NgocMaiUi.AddRow(right, lblChangeCaption);

        lblChange.AutoSize = false;
        lblChange.AutoEllipsis = true;
        lblChange.Dock = DockStyle.Top;
        lblChange.Height = 32;
        NgocMaiUi.AddRow(right, lblChange);

        NgocMaiUi.AddRow(right, new Panel { Margin = Padding.Empty }, SizeType.Percent, 100);

        NgocMaiUi.StyleButton(btnCheckout, "THANH TOÁN (F9)", primary: true);
        btnCheckout.AutoSize = false;
        btnCheckout.MinimumSize = Size.Empty;
        btnCheckout.Dock = DockStyle.Top;
        btnCheckout.Height = 46;
        btnCheckout.Margin = new Padding(0, 8, 0, 8);
        btnCheckout.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        NgocMaiUi.AddRow(right, btnCheckout);

        NgocMaiUi.StyleButton(btnClearCart, "HỦY GIỎ HÀNG", danger: true);
        btnClearCart.AutoSize = false;
        btnClearCart.MinimumSize = Size.Empty;
        btnClearCart.Dock = DockStyle.Top;
        btnClearCart.Height = 40;
        btnClearCart.Margin = Padding.Empty;
        NgocMaiUi.AddRow(right, btnClearCart);

        columns.Controls.Add(NgocMaiUi.SectionBox("Khách hàng & Thanh toán", right, 12), 1, 0);
        NgocMaiUi.AddRow(page, columns, SizeType.Percent, 100);
    }

    private void SetupCartGrid()
    {
        dgvCart.AutoGenerateColumns = false;
        dgvCart.Columns.Clear();
        NgocMaiUi.AddColumn(dgvCart, nameof(CartItemDto.ProductId), "Mã SP", 9, 62);
        NgocMaiUi.AddColumn(dgvCart, nameof(CartItemDto.ProductName), "Tên Sản Phẩm", 41, 160, wrap: true);
        NgocMaiUi.AddColumn(dgvCart, nameof(CartItemDto.UnitPrice), "Đơn Giá (₫)", 17, 100, "N0", rightAlign: true);
        NgocMaiUi.AddColumn(dgvCart, nameof(CartItemDto.Quantity), "SL", 10, 56, "N0", rightAlign: true);
        NgocMaiUi.AddColumn(dgvCart, nameof(CartItemDto.TotalPrice), "Thành Tiền (₫)", 23, 120, "N0", rightAlign: true);
        dgvCart.DataSource = _cart;
    }

    private void WireEvents()
    {
        KeyPreview = true;
        txtBarcode.KeyDown += async (_, e) =>
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            string barcode = txtBarcode.Text.Trim();
            if (barcode.Length == 0) return;
            txtBarcode.Clear();
            await AddProductToCartByBarcodeAsync(barcode);
        };
        txtCustomerPhone.KeyDown += async (_, e) =>
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            await FindCustomerAsync();
        };
        btnFindCustomer.Click += async (_, _) => await FindCustomerAsync();
        txtCustomerPhone.TextChanged += (_, _) =>
        {
            if (_customer is not null && txtCustomerPhone.Text.Trim() != _customer.PhoneNumber) ResetCustomer();
        };
        txtCashReceived.TextChanged += (_, _) => CalculateChange();
        btnPlus.Click += (_, _) => ChangeSelectedQuantity(+1);
        btnMinus.Click += (_, _) => ChangeSelectedQuantity(-1);
        btnRemove.Click += (_, _) => RemoveSelected();
        btnClearCart.Click += (_, _) => ClearCart(askConfirm: true);
        btnCheckout.Click += async (_, _) => await CheckoutAsync();
        dgvCart.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Delete) { e.Handled = true; RemoveSelected(); }
        };
    }

    // Phím tắt F9 = Thanh toán (form con nằm trong Shell vẫn nhận được nhờ ProcessCmdKey đi theo chuỗi cha)
    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData == Keys.F9)
        {
            btnCheckout.PerformClick();
            return true;
        }
        return base.ProcessCmdKey(ref msg, keyData);
    }

    // ───────────────────────── Giỏ hàng ─────────────────────────

    private async Task AddProductToCartByBarcodeAsync(string barcode)
    {
        try
        {
            using var response = await ApiClientService.Client.GetAsync($"products/barcode/{Uri.EscapeDataString(barcode)}");
            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                Notify($"Không tìm thấy sản phẩm có mã vạch “{barcode}”.");
                MessageBox.Show("Không tìm thấy sản phẩm có mã vạch này!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!response.IsSuccessStatusCode)
            {
                MessageBox.Show($"API trả về {(int)response.StatusCode} ({response.ReasonPhrase}).", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var product = await response.Content.ReadFromJsonAsync<ProductDto>();
            if (product is null) return;

            var existing = _cart.FirstOrDefault(c => c.ProductId == product.ProductId);
            int wanted = (existing?.Quantity ?? 0) + 1;
            if (wanted > product.StockQuantity)
            {
                MessageBox.Show($"“{product.ProductName}” chỉ còn {product.StockQuantity} trong kho.", "Không đủ tồn kho",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (existing is not null) existing.Quantity = wanted;
            else
                _cart.Add(new CartItemDto
                {
                    ProductId = product.ProductId,
                    Barcode = product.Barcode,
                    ProductName = product.ProductName,
                    UnitPrice = product.Price,
                    StockQuantity = product.StockQuantity,
                    Quantity = 1
                });

            SelectLast(product.ProductId);
            Notify($"Đã thêm: {product.ProductName}");
            UpdateCartDisplay();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Lỗi kết nối máy chủ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            if (!IsDisposed) txtBarcode.Focus();
        }
    }

    private void SelectLast(int productId)
    {
        int index = _cart.ToList().FindIndex(c => c.ProductId == productId);
        if (index < 0 || index >= dgvCart.Rows.Count) return;
        dgvCart.ClearSelection();
        dgvCart.Rows[index].Selected = true;
        dgvCart.CurrentCell = dgvCart.Rows[index].Cells[1];
    }

    private CartItemDto? SelectedItem() =>
        dgvCart.CurrentRow?.DataBoundItem as CartItemDto
        ?? (dgvCart.SelectedRows.Count > 0 ? dgvCart.SelectedRows[0].DataBoundItem as CartItemDto : null);

    private void ChangeSelectedQuantity(int delta)
    {
        var item = SelectedItem();
        if (item is null) return;
        int next = item.Quantity + delta;
        if (next <= 0) { _cart.Remove(item); }
        else if (next > item.StockQuantity)
        {
            MessageBox.Show($"“{item.ProductName}” chỉ còn {item.StockQuantity} trong kho.", "Không đủ tồn kho",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        else item.Quantity = next;
        UpdateCartDisplay();
    }

    private void RemoveSelected()
    {
        var item = SelectedItem();
        if (item is null) return;
        _cart.Remove(item);
        UpdateCartDisplay();
        txtBarcode.Focus();
    }

    private void ClearCart(bool askConfirm)
    {
        if (_cart.Count > 0 && askConfirm
            && MessageBox.Show("Hủy toàn bộ giỏ hàng hiện tại?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;
        _cart.Clear();
        txtCashReceived.Clear();
        txtCustomerPhone.Clear();
        ResetCustomer();
        UpdateCartDisplay();
        Notify("Giỏ hàng trống. Quét mã vạch để bắt đầu.");
        txtBarcode.Focus();
    }

    private decimal Total => _cart.Sum(x => x.TotalPrice);

    private void UpdateCartDisplay()
    {
        lblTotalAmount.Text = NgocMaiUi.Money(Total);
        bool has = _cart.Count > 0;
        btnCheckout.Enabled = btnClearCart.Enabled = btnPlus.Enabled = btnMinus.Enabled = btnRemove.Enabled = has;
        if (has) Notify($"{_cart.Count} mặt hàng · {_cart.Sum(c => c.Quantity)} sản phẩm");
        CalculateChange();
    }

    private bool TryGetCash(out decimal cash)
    {
        string raw = new string(txtCashReceived.Text.Where(char.IsDigit).ToArray());
        return decimal.TryParse(raw, out cash);
    }

    private void CalculateChange()
    {
        if (TryGetCash(out decimal cash) && _cart.Count > 0)
        {
            decimal change = cash - Total;
            lblChange.Text = change >= 0 ? NgocMaiUi.Money(change) : "Chưa đủ tiền!";
            lblChange.ForeColor = change >= 0 ? NgocMaiUi.Ink : Color.Firebrick;
        }
        else
        {
            lblChange.Text = NgocMaiUi.Money(0);
            lblChange.ForeColor = NgocMaiUi.Ink;
        }
    }

    // ───────────────────────── Khách hàng ─────────────────────────

    private async Task FindCustomerAsync()
    {
        string phone = txtCustomerPhone.Text.Trim();
        if (phone.Length == 0) { ResetCustomer(); return; }
        try
        {
            var found = await ApiClientService.Client.GetFromJsonAsync<List<CustomerDto>>(
                "customers/search?keyword=" + Uri.EscapeDataString(phone)) ?? [];
            _customer = found.FirstOrDefault(c => c.PhoneNumber == phone);
            if (_customer is null)
            {
                lblCustomerName.Text = "Không tìm thấy khách này";
                lblCustomerName.ForeColor = Color.Firebrick;
                return;
            }
            lblCustomerName.Text = $"{_customer.CustomerName} · {_customer.MembershipRank} · {_customer.RewardPoints:N0} điểm";
            lblCustomerName.ForeColor = NgocMaiUi.Accent;
        }
        catch (Exception ex)
        {
            MessageBox.Show("Không tra cứu được khách hàng: " + ex.Message, "Lỗi",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ResetCustomer()
    {
        _customer = null;
        lblCustomerName.Text = "Khách vãng lai";
        lblCustomerName.ForeColor = NgocMaiUi.Ink;
    }

    // ───────────────────────── Thanh toán ─────────────────────────

    private async Task CheckoutAsync()
    {
        if (_cart.Count == 0)
        {
            MessageBox.Show("Giỏ hàng đang trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        string phone = txtCustomerPhone.Text.Trim();
        if (phone.Length > 0 && _customer is null)
        {
            await FindCustomerAsync();
            if (_customer is null)
            {
                MessageBox.Show("Số điện thoại này chưa là khách thân thiết. Xóa SĐT để bán cho khách vãng lai.",
                    "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
        }

        decimal? cash = null;
        if (txtCashReceived.Text.Trim().Length > 0)
        {
            if (!TryGetCash(out var typed) || typed < Total)
            {
                MessageBox.Show("Tiền khách đưa chưa đủ để thanh toán!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCashReceived.Focus();
                return;
            }
            cash = typed;
        }

        var request = new
        {
            CustomerPhone = _customer?.PhoneNumber,
            CashReceived = cash,
            Items = _cart.Select(i => new { i.ProductId, i.Quantity }).ToList()
        };

        btnCheckout.Enabled = false;
        try
        {
            using var response = await ApiClientService.Client.PostAsJsonAsync("orders/checkout", request);
            if (!response.IsSuccessStatusCode)
            {
                string detail = await response.Content.ReadAsStringAsync();
                MessageBox.Show($"Thanh toán thất bại từ máy chủ ({(int)response.StatusCode}).\n{detail}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var result = await response.Content.ReadFromJsonAsync<CheckoutResult>();
            decimal change = cash is null ? 0 : cash.Value - (result?.FinalAmount ?? Total);
            MessageBox.Show(
                $"Thanh toán thành công!\n\nHóa đơn: {result?.OrderCode}\nTổng tiền: {NgocMaiUi.Money(result?.FinalAmount ?? 0)}\n"
                + (cash is null ? string.Empty : $"Tiền thừa: {NgocMaiUi.Money(change)}\n")
                + $"Điểm thưởng: +{result?.RewardPoints ?? 0}",
                "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ClearCart(askConfirm: false);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Lỗi kết nối máy chủ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            if (!IsDisposed) btnCheckout.Enabled = _cart.Count > 0;
        }
    }

    private void Notify(string text) => lblStatus.Text = text;
}
