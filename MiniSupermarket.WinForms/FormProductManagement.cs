using System.Net.Http.Json;

namespace MiniSupermarket.WinForms;

/// <summary>Quản lý sản phẩm & kho hàng (dành cho Warehouse, Admin).</summary>
public class FormProductManagement : Form
{
    private const string AllCategories = "Tất cả nhóm hàng";

    private readonly DataGridView dgvProducts = new() { AutoGenerateColumns = false };
    private readonly TextBox txtSearchBarcode = new() { PlaceholderText = "Mã vạch hoặc tên sản phẩm" };
    private readonly ComboBox cboFilterCategory = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly Button btnSearch = new();
    private readonly Button btnLoad = new();
    private readonly Button btnAdd = new();
    private readonly Button btnUpdate = new();
    private readonly Button btnDelete = new();
    private readonly Label lblStatus = new();

    private readonly TextBox txtId = new() { ReadOnly = true };
    private readonly TextBox txtBarcode = new() { MaxLength = 50 };
    private readonly TextBox txtProductName = new() { MaxLength = 150 };
    private readonly NumericUpDown nudPrice = new()
        { Maximum = 1_000_000_000, DecimalPlaces = 0, Increment = 1000, ThousandsSeparator = true };
    private readonly NumericUpDown nudStock = new() { Maximum = 1_000_000, ThousandsSeparator = true };
    private readonly ComboBox cboCategory = new() { DropDownStyle = ComboBoxStyle.DropDownList };

    private List<ProductDto> products = [];
    private bool loadingCategories;

    public FormProductManagement()
    {
        StartPosition = FormStartPosition.CenterParent;
        NgocMaiUi.Management(this, "Sản phẩm", "Danh sách sản phẩm & tồn kho", dgvProducts, txtSearchBarcode,
            lblStatus, btnSearch, btnLoad, btnAdd, btnUpdate, btnDelete, ClearForm,
            Array.Empty<Button>(),
            cboFilterCategory, null,
            ("Mã sản phẩm", txtId), ("Mã vạch", txtBarcode), ("Tên sản phẩm", txtProductName),
            ("Đơn giá (₫)", nudPrice), ("Tồn kho", nudStock), ("Nhóm hàng", cboCategory));

        SetupColumns();
        Load += async (_, _) => await ReloadAsync();
        btnLoad.Click += async (_, _) => await ReloadAsync();
        btnSearch.Click += (_, _) => ApplyFilter();
        txtSearchBarcode.TextChanged += (_, _) => ApplyFilter();
        txtSearchBarcode.KeyDown += (_, e) =>
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            ApplyFilter();
        };
        cboFilterCategory.SelectedIndexChanged += (_, _) => { if (!loadingCategories) ApplyFilter(); };
        btnAdd.Click += async (_, _) => await AddAsync();
        btnUpdate.Click += async (_, _) => await UpdateAsync();
        btnDelete.Click += async (_, _) => await DeleteAsync();
        dgvProducts.CellClick += (_, e) => FillFromRow(e.RowIndex);
        dgvProducts.SelectionChanged += (_, _) =>
        {
            if (dgvProducts.Focused && dgvProducts.CurrentRow is { Index: >= 0 } row) FillFromRow(row.Index);
        };
        dgvProducts.CellFormatting += (_, e) =>
        {
            if (e.RowIndex < 0 || e.CellStyle is null) return;
            if (dgvProducts.Columns[e.ColumnIndex].Name == nameof(ProductDto.StockStatus)
                && dgvProducts.Rows[e.RowIndex].DataBoundItem is ProductDto { IsLowStock: true })
            {
                e.CellStyle.ForeColor = Color.FromArgb(120, 72, 22);
                e.CellStyle.BackColor = Color.FromArgb(250, 242, 224);
            }
        };
    }

    private void SetupColumns()
    {
        dgvProducts.AutoGenerateColumns = false;
        NgocMaiUi.AddColumn(dgvProducts, nameof(ProductDto.ProductId), "Mã SP", 8, 52);
        NgocMaiUi.AddColumn(dgvProducts, nameof(ProductDto.Barcode), "Mã vạch", 13, 80);
        NgocMaiUi.AddColumn(dgvProducts, nameof(ProductDto.ProductName), "Tên sản phẩm", 29, 140, wrap: true);
        NgocMaiUi.AddColumn(dgvProducts, nameof(ProductDto.Price), "Đơn giá (₫)", 13, 90, "N0", rightAlign: true);
        NgocMaiUi.AddColumn(dgvProducts, nameof(ProductDto.StockQuantity), "Tồn kho", 9, 64, "N0", rightAlign: true);
        NgocMaiUi.AddColumn(dgvProducts, nameof(ProductDto.CategoryName), "Nhóm hàng", 17, 100, wrap: true);
        NgocMaiUi.AddColumn(dgvProducts, nameof(ProductDto.StockStatus), "Trạng thái", 11, 80);
    }

    // ───────────────────────── Tải dữ liệu ─────────────────────────

    private async Task ReloadAsync()
    {
        try
        {
            SetBusy(true);
            await LoadCategoriesAsync();
            products = await ApiClientService.Client.GetFromJsonAsync<List<ProductDto>>("products/with-category") ?? [];
            ApplyFilter();
            ClearForm();
        }
        catch (Exception ex)
        {
            lblStatus.Text = "Tải dữ liệu thất bại";
            ShowError($"Không thể tải sản phẩm từ {ApiClientService.Client.BaseAddress}.\n{ex.Message}");
        }
        finally { SetBusy(false); }
    }

    private async Task LoadCategoriesAsync()
    {
        var categories = await ApiClientService.Client.GetFromJsonAsync<List<CategoryDto>>("categories") ?? [];

        loadingCategories = true;
        int filterId = cboFilterCategory.SelectedValue is int id ? id : 0;
        cboFilterCategory.DisplayMember = nameof(CategoryDto.CategoryName);
        cboFilterCategory.ValueMember = nameof(CategoryDto.CategoryId);
        cboFilterCategory.DataSource = new List<CategoryDto>
            { new() { CategoryId = 0, CategoryName = AllCategories } }.Concat(categories).ToList();
        cboFilterCategory.SelectedValue = filterId;

        cboCategory.DisplayMember = nameof(CategoryDto.CategoryName);
        cboCategory.ValueMember = nameof(CategoryDto.CategoryId);
        cboCategory.DataSource = categories.ToList();
        loadingCategories = false;
    }

    private void ApplyFilter()
    {
        string keyword = txtSearchBarcode.Text.Trim();
        int categoryId = cboFilterCategory.SelectedValue is int id ? id : 0;
        var visible = products.Where(p =>
            (categoryId == 0 || p.CategoryId == categoryId)
            && (keyword.Length == 0
                || p.Barcode.Contains(keyword, StringComparison.CurrentCultureIgnoreCase)
                || p.ProductName.Contains(keyword, StringComparison.CurrentCultureIgnoreCase))).ToList();
        dgvProducts.DataSource = visible;
        dgvProducts.ClearSelection();
        lblStatus.Text = visible.Count == 0
            ? "Không có sản phẩm phù hợp."
            : $"{visible.Count} sản phẩm   ·   {visible.Count(p => p.IsLowStock)} sắp hết (tồn ≤ 20)";
    }

    private void FillFromRow(int rowIndex)
    {
        if (rowIndex < 0 || rowIndex >= dgvProducts.Rows.Count) return;
        if (dgvProducts.Rows[rowIndex].DataBoundItem is not ProductDto item) return;
        txtId.Text = item.ProductId.ToString();
        txtBarcode.Text = item.Barcode;
        txtProductName.Text = item.ProductName;
        nudPrice.Value = Math.Clamp(item.Price, nudPrice.Minimum, nudPrice.Maximum);
        nudStock.Value = Math.Clamp(item.StockQuantity, (int)nudStock.Minimum, (int)nudStock.Maximum);
        cboCategory.SelectedValue = item.CategoryId;
    }

    // ───────────────────────── Thêm / Sửa / Xóa ─────────────────────────

    private bool TryBuildPayload(out object payload)
    {
        payload = new { };
        if (string.IsNullOrWhiteSpace(txtBarcode.Text) || string.IsNullOrWhiteSpace(txtProductName.Text))
        {
            MessageBox.Show("Mã vạch và tên sản phẩm không được để trống!", "Thiếu thông tin",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            (string.IsNullOrWhiteSpace(txtBarcode.Text) ? txtBarcode : txtProductName).Focus();
            return false;
        }
        if (cboCategory.SelectedValue is not int categoryId)
        {
            MessageBox.Show("Hãy chọn nhóm hàng cho sản phẩm.", "Thiếu thông tin",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }
        payload = new
        {
            Barcode = txtBarcode.Text.Trim(),
            ProductName = txtProductName.Text.Trim(),
            Price = nudPrice.Value,
            StockQuantity = (int)nudStock.Value,
            CategoryId = categoryId
        };
        return true;
    }

    private async Task AddAsync()
    {
        if (!TryBuildPayload(out var payload)) return;
        await SendAsync(() => ApiClientService.Client.PostAsJsonAsync("products", payload), "Thêm mới sản phẩm thành công!");
    }

    private async Task UpdateAsync()
    {
        if (!int.TryParse(txtId.Text, out int id))
        {
            MessageBox.Show("Hãy chọn một dòng trong bảng để sửa.", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        if (!TryBuildPayload(out var payload)) return;
        await SendAsync(() => ApiClientService.Client.PutAsJsonAsync($"products/{id}", payload), "Cập nhật thành công!");
    }

    private async Task DeleteAsync()
    {
        if (!int.TryParse(txtId.Text, out int id))
        {
            MessageBox.Show("Hãy chọn một dòng trong bảng để xóa.", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        if (MessageBox.Show($"Xác nhận xóa sản phẩm “{txtProductName.Text}” (ID = {id})?", "Xác nhận xóa",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        await SendAsync(() => ApiClientService.Client.DeleteAsync($"products/{id}"), "Đã xóa sản phẩm!");
    }

    private async Task SendAsync(Func<Task<HttpResponseMessage>> request, string successMessage)
    {
        try
        {
            SetBusy(true);
            using var response = await request();
            if (!response.IsSuccessStatusCode)
            {
                string detail = await response.Content.ReadAsStringAsync();
                ShowError($"API trả về {(int)response.StatusCode} ({response.ReasonPhrase}).\n{detail}");
                return;
            }
            await ReloadAsync();
            MessageBox.Show(successMessage, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex) { ShowError(ex.Message); }
        finally { SetBusy(false); }
    }

    private void ClearForm()
    {
        txtId.Clear();
        txtBarcode.Clear();
        txtProductName.Clear();
        nudPrice.Value = 0;
        nudStock.Value = 0;
        if (cboCategory.Items.Count > 0) cboCategory.SelectedIndex = 0;
        dgvProducts.ClearSelection();
        txtBarcode.Focus();
    }

    private void SetBusy(bool busy)
    {
        btnLoad.Enabled = btnAdd.Enabled = btnUpdate.Enabled = btnDelete.Enabled = btnSearch.Enabled = !busy;
        if (busy) lblStatus.Text = "Đang xử lý...";
    }

    private static void ShowError(string message) =>
        MessageBox.Show(message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
}
