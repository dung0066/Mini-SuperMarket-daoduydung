using System.Net.Http.Json;

namespace MiniSupermarket.WinForms
{
    public partial class FormCategoryManagement : Form
    {

        public FormCategoryManagement()
        {
            InitializeComponent();
            txtCategoryName.MaxLength = 100;
            txtDescription.MaxLength = 255;
            txtDescription.Multiline = true;
            txtDescription.ScrollBars = ScrollBars.Vertical;
            txtKeyword.PlaceholderText = "Tên hoặc mô tả nhóm hàng";

            var stock = NgocMaiUi.Action("Tồn kho");
            var invoices = NgocMaiUi.Action("Hóa đơn");
            var account = NgocMaiUi.Action("Đổi tài khoản");
            NgocMaiUi.StyleButton(btnNavigate, "Khách hàng");
            stock.Click += (_, _) => { using var view = new FormStock(); view.ShowDialog(this); };
            invoices.Click += (_, _) => { using var view = new FormOrders(); view.ShowDialog(this); };
            account.Click += (_, _) => { ChangeAccountRequested = true; Close(); };
            Button[] navigation = SessionManager.CurrentRole == "Warehouse"
                ? [stock, account]
                : [btnNavigate, stock, invoices, account];

            NgocMaiUi.Management(this, "Nhóm hàng", "Danh sách nhóm hàng", dgvCategories, txtKeyword,
                lblStatus, btnSearch, btnLoad, btnAdd, btnUpdate, btnDelete, () =>
                {
                    ClearInputs();
                    dgvCategories.ClearSelection();
                    txtCategoryName.Focus();
                }, navigation,
                ("Mã nhóm", txtId), ("Tên nhóm hàng", txtCategoryName), ("Mô tả", txtDescription));

            SetupColumns();
            Load += async (_, _) => await LoadDataAsync();
            btnLoad.Click += async (_, _) => await LoadDataAsync();
            btnAdd.Click += async (_, _) => await AddAsync();
            btnUpdate.Click += async (_, _) => await UpdateAsync();
            btnDelete.Click += async (_, _) => await DeleteAsync();
            btnSearch.Click += async (_, _) => await SearchAsync();
            txtKeyword.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; btnSearch.PerformClick(); } };
            dgvCategories.CellEnter += Grid_CellClick;
            dgvCategories.CellClick += Grid_CellClick;
            btnNavigate.Click += (_, _) =>
            {
                using var form = new FormCustomerManagement();
                form.ShowDialog(this);
            };
        }

        internal bool ChangeAccountRequested { get; private set; }

        private async Task LoadDataAsync()
        {
            await FetchAsync("categories");
        }

        private async Task FetchAsync(string route)
        {
            try
            {
                SetBusy(true);
                var data = await ApiClientService.Client.GetFromJsonAsync<List<CategoryDto>>(route) ?? new List<CategoryDto>();
                dgvCategories.DataSource = data;
                lblStatus.Text = $"{data.Count} danh mục";
                dgvCategories.ClearSelection();
                ClearInputs();
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Tải dữ liệu thất bại";
                ShowError($"Không thể tải dữ liệu từ {ApiClientService.Client.BaseAddress}.\n{ex.Message}");
            }
            finally { SetBusy(false); }
        }

        private void SetupColumns()
        {
            dgvCategories.AutoGenerateColumns = false;
            NgocMaiUi.AddColumn(dgvCategories, nameof(CategoryDto.CategoryId), "Mã", 9, 53);
            NgocMaiUi.AddColumn(dgvCategories, nameof(CategoryDto.CategoryName), "Tên nhóm hàng", 36, 141, wrap: true);
            NgocMaiUi.AddColumn(dgvCategories, nameof(CategoryDto.Description), "Mô tả", 55, 145, wrap: true);
        }

        private void Grid_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvCategories.Rows.Count) return;
            if (dgvCategories.Rows[e.RowIndex].DataBoundItem is not CategoryDto item) return;
            txtId.Text = item.CategoryId.ToString();
            txtCategoryName.Text = item.CategoryName;
            txtDescription.Text = item.Description ?? "";
        }

        private bool CheckName()
        {
            if (!string.IsNullOrWhiteSpace(txtCategoryName.Text)) return true;
            MessageBox.Show("Vui lòng nhập tên danh mục.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtCategoryName.Focus();
            return false;
        }

        private async Task AddAsync()
        {
            if (!CheckName()) return;
            try
            {
                SetBusy(true);
                using var result = await ApiClientService.Client.PostAsJsonAsync("categories", new
                {
                    CategoryName = txtCategoryName.Text.Trim(),
                    Description = txtDescription.Text.Trim()
                });
                if (!result.IsSuccessStatusCode) { await ShowApiError(result); return; }
                ClearInputs();
                await LoadDataAsync();
                MessageBox.Show("Thêm danh mục thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { ShowError(ex.Message); }
            finally { SetBusy(false); }
        }

        private async Task UpdateAsync()
        {
            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show("Hãy chọn một dòng trong bảng để sửa.");
                return;
            }
            if (!CheckName()) return;
            try
            {
                SetBusy(true);
                using var result = await ApiClientService.Client.PutAsJsonAsync($"categories/{id}", new
                {
                    CategoryId = id,
                    CategoryName = txtCategoryName.Text.Trim(),
                    Description = txtDescription.Text.Trim()
                });
                if (!result.IsSuccessStatusCode) { await ShowApiError(result); return; }
                ClearInputs();
                await LoadDataAsync();
                MessageBox.Show("Cập nhật thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { ShowError(ex.Message); }
            finally { SetBusy(false); }
        }

        private async Task DeleteAsync()
        {
            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show("Hãy chọn một dòng trong bảng để xóa.");
                return;
            }
            if (MessageBox.Show($"Xóa danh mục ID = {id}?", "Xác nhận xóa",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                SetBusy(true);
                using var result = await ApiClientService.Client.DeleteAsync($"categories/{id}");
                if (!result.IsSuccessStatusCode) { await ShowApiError(result); return; }
                ClearInputs();
                await LoadDataAsync();
                MessageBox.Show("Xóa thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { ShowError(ex.Message); }
            finally { SetBusy(false); }
        }

        private async Task SearchAsync()
        {
            string keyword = txtKeyword.Text.Trim();
            if (keyword.Length == 0) { await LoadDataAsync(); return; }
            await FetchAsync("categories/search?keyword=" + Uri.EscapeDataString(keyword));
        }

        private void ClearInputs()
        {
            txtId.Clear();
            txtCategoryName.Clear();
            txtDescription.Clear();
        }

        private async Task ShowApiError(HttpResponseMessage response)
        {
            var detail = await response.Content.ReadAsStringAsync();
            ShowError($"API trả về {(int)response.StatusCode} ({response.ReasonPhrase}).\n{detail}");
        }

        private void SetBusy(bool busy)
        {
            btnLoad.Enabled = btnAdd.Enabled = btnUpdate.Enabled = btnDelete.Enabled = btnSearch.Enabled = !busy;
            if (busy) lblStatus.Text = "Đang xử lý...";
        }

        private static void ShowError(string message) =>
            MessageBox.Show(message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }

    public class CategoryDto
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string? Description { get; set; }
    }
}
