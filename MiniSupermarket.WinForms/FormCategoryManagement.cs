using System.Net.Http.Json;

namespace MiniSupermarket.WinForms
{
    public partial class FormCategoryManagement : Form
    {
        private static readonly HttpClient _client = new()
        {
            BaseAddress = new Uri("https://localhost:7122/api/"),
            Timeout = TimeSpan.FromSeconds(15)
        };

        public FormCategoryManagement()
        {
            InitializeComponent();
            Load += async (_, _) => await LoadDataAsync();
            btnLoad.Click += async (_, _) => await LoadDataAsync();
            btnAdd.Click += async (_, _) => await AddAsync();
            btnUpdate.Click += async (_, _) => await UpdateAsync();
            btnDelete.Click += async (_, _) => await DeleteAsync();
            btnSearch.Click += async (_, _) => await SearchAsync();
            txtKeyword.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; btnSearch.PerformClick(); } };
            dgvCategories.CellClick += Grid_CellClick;
            btnNavigate.Click += (_, _) =>
            {
                Hide();
                using var form = new FormCustomerManagement();
                form.ShowDialog();
                Show();
            };
        }

        private async Task LoadDataAsync()
        {
            await FetchAsync("categories");
        }

        private async Task FetchAsync(string route)
        {
            try
            {
                SetBusy(true);
                var data = await _client.GetFromJsonAsync<List<CategoryDto>>(route) ?? new List<CategoryDto>();
                dgvCategories.DataSource = data;
                SetupColumns();
                lblStatus.Text = $"{data.Count} danh mục";
                dgvCategories.ClearSelection();
            }
            catch (Exception ex)
            {
                ShowError("Không thể tải dữ liệu. Kiểm tra API đã chạy tại https://localhost:7122 hay chưa.\n" + ex.Message);
            }
            finally { SetBusy(false); }
        }

        private void SetupColumns()
        {
            if (dgvCategories.Columns.Contains("CategoryId"))
            {
                dgvCategories.Columns["CategoryId"]!.HeaderText = "Mã danh mục";
                dgvCategories.Columns["CategoryId"]!.FillWeight = 18;
            }
            if (dgvCategories.Columns.Contains("CategoryName"))
            {
                dgvCategories.Columns["CategoryName"]!.HeaderText = "Tên danh mục";
                dgvCategories.Columns["CategoryName"]!.FillWeight = 44;
            }
            if (dgvCategories.Columns.Contains("Description"))
            {
                dgvCategories.Columns["Description"]!.HeaderText = "Mô tả";
                dgvCategories.Columns["Description"]!.FillWeight = 55;
            }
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
                var result = await _client.PostAsJsonAsync("categories", new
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
                var result = await _client.PutAsJsonAsync($"categories/{id}", new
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
                var result = await _client.DeleteAsync($"categories/{id}");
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
