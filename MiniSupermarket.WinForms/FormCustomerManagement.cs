using System.Net.Http.Json;

namespace MiniSupermarket.WinForms
{
    public partial class FormCustomerManagement : Form
    {

        public FormCustomerManagement()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterParent;
            txtAddress.MaxLength = 200;
            txtCustomerName.MaxLength = 100;
            txtKeyword.PlaceholderText = "Tên hoặc số điện thoại";
            txtAddress.Multiline = true;
            txtAddress.ScrollBars = ScrollBars.Vertical;
            NgocMaiUi.StyleButton(btnNavigate, "Về nhóm hàng");
            Button[] navigation = NgocMaiUi.Embedded ? Array.Empty<Button>() : new[] { btnNavigate };
            NgocMaiUi.Management(this, "Khách hàng", "Danh sách khách hàng", dgvCustomers, txtKeyword,
                lblStatus, btnSearch, btnLoad, btnAdd, btnUpdate, btnDelete, () =>
                {
                    ClearInputs();
                    dgvCustomers.ClearSelection();
                    txtCustomerName.Focus();
                }, navigation,
                ("Mã khách", txtCustomerId), ("Họ và tên", txtCustomerName),
                ("Số điện thoại", txtPhoneNumber), ("Địa chỉ", txtAddress),
                ("Điểm tích lũy", txtRewardPoints), ("Hạng thành viên", cboMembershipRank));
            ConfigureColumns();
            SetBusy(false);
            cboMembershipRank.SelectedIndex = 0;
            txtRewardPoints.Text = "0";
            Load += async (_, _) => await LoadDataAsync();
            btnLoad.Click += async (_, _) => await LoadDataAsync();
            btnAdd.Click += async (_, _) => await AddAsync();
            btnUpdate.Click += async (_, _) => await UpdateAsync();
            btnDelete.Click += async (_, _) => await DeleteAsync();
            btnSearch.Click += async (_, _) => await SearchAsync();
            txtKeyword.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; btnSearch.PerformClick(); } };
            dgvCustomers.CellEnter += Grid_CellClick;
            dgvCustomers.CellClick += Grid_CellClick;
            btnNavigate.Click += (_, _) => Close();
        }

        private Task LoadDataAsync() => FetchAsync("customers");

        private async Task FetchAsync(string route)
        {
            try
            {
                SetBusy(true);
                var rows = await ApiClientService.Client.GetFromJsonAsync<List<CustomerDto>>(route) ?? new List<CustomerDto>();
                dgvCustomers.DataSource = rows;
                dgvCustomers.ClearSelection();
                ClearInputs();
                lblStatus.Text = $"{rows.Count} khách hàng";
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Tải dữ liệu thất bại";
                ShowError($"Không thể kết nối API tại {ApiClientService.Client.BaseAddress}.\n{ex.Message}");
            }
            finally { SetBusy(false); }
        }

        private void ConfigureColumns()
        {
            dgvCustomers.AutoGenerateColumns = false;
            NgocMaiUi.AddColumn(dgvCustomers, nameof(CustomerDto.CustomerId), "Mã", 8, 45);
            NgocMaiUi.AddColumn(dgvCustomers, nameof(CustomerDto.CustomerName), "Họ và tên", 23, 100, wrap: true);
            NgocMaiUi.AddColumn(dgvCustomers, nameof(CustomerDto.PhoneNumber), "SĐT", 17, 96);
            NgocMaiUi.AddColumn(dgvCustomers, nameof(CustomerDto.Address), "Địa chỉ", 26, 100, wrap: true);
            NgocMaiUi.AddColumn(dgvCustomers, nameof(CustomerDto.RewardPoints), "Điểm", 10, 51, "N0", rightAlign: true);
            NgocMaiUi.AddColumn(dgvCustomers, nameof(CustomerDto.MembershipRank), "Hạng", 16, 64, wrap: true);
        }

        private void Grid_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvCustomers.Rows.Count) return;
            if (dgvCustomers.Rows[e.RowIndex].DataBoundItem is not CustomerDto customer) return;
            txtCustomerId.Text = customer.CustomerId.ToString();
            txtCustomerName.Text = customer.CustomerName;
            txtPhoneNumber.Text = customer.PhoneNumber;
            txtAddress.Text = customer.Address ?? "";
            txtRewardPoints.Text = customer.RewardPoints.ToString();
            cboMembershipRank.SelectedItem = customer.MembershipRank;
            if (cboMembershipRank.SelectedIndex == -1) cboMembershipRank.SelectedIndex = 0;
        }

        private bool ReadInput(out int points)
        {
            points = 0;
            if (string.IsNullOrWhiteSpace(txtCustomerName.Text) || string.IsNullOrWhiteSpace(txtPhoneNumber.Text))
            {
                MessageBox.Show("Tên và số điện thoại không được để trống.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (!int.TryParse(txtRewardPoints.Text.Trim(), out points) || points < 0)
            {
                MessageBox.Show("Điểm tích lũy phải là số nguyên không âm.", "Dữ liệu không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private object RequestBody(int id, int points) => new
        {
            CustomerId = id,
            CustomerName = txtCustomerName.Text.Trim(),
            PhoneNumber = txtPhoneNumber.Text.Trim(),
            Address = txtAddress.Text.Trim(),
            RewardPoints = points,
            MembershipRank = cboMembershipRank.Text
        };

        private async Task AddAsync()
        {
            if (!ReadInput(out int points)) return;
            try
            {
                SetBusy(true);
                using var response = await ApiClientService.Client.PostAsJsonAsync("customers", RequestBody(0, points));
                if (!response.IsSuccessStatusCode) { await ShowApiError(response); return; }
                ClearInputs();
                await LoadDataAsync();
                MessageBox.Show("Thêm khách hàng thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { ShowError(ex.Message); }
            finally { SetBusy(false); }
        }

        private async Task UpdateAsync()
        {
            if (!int.TryParse(txtCustomerId.Text, out int id)) { MessageBox.Show("Chọn một khách hàng trong bảng để sửa."); return; }
            if (!ReadInput(out int points)) return;
            try
            {
                SetBusy(true);
                using var response = await ApiClientService.Client.PutAsJsonAsync($"customers/{id}", RequestBody(id, points));
                if (!response.IsSuccessStatusCode) { await ShowApiError(response); return; }
                ClearInputs();
                await LoadDataAsync();
                MessageBox.Show("Cập nhật thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { ShowError(ex.Message); }
            finally { SetBusy(false); }
        }

        private async Task DeleteAsync()
        {
            if (!int.TryParse(txtCustomerId.Text, out int id)) { MessageBox.Show("Chọn một khách hàng trong bảng để xóa."); return; }
            if (MessageBox.Show($"Xóa khách hàng ID = {id}?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                SetBusy(true);
                using var response = await ApiClientService.Client.DeleteAsync($"customers/{id}");
                if (!response.IsSuccessStatusCode) { await ShowApiError(response); return; }
                ClearInputs();
                await LoadDataAsync();
                MessageBox.Show("Đã xóa khách hàng!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { ShowError(ex.Message); }
            finally { SetBusy(false); }
        }

        private async Task SearchAsync()
        {
            var keyword = txtKeyword.Text.Trim();
            if (keyword.Length == 0) { await LoadDataAsync(); return; }
            await FetchAsync("customers/search?keyword=" + Uri.EscapeDataString(keyword));
        }

        private void ClearInputs()
        {
            txtCustomerId.Clear();
            txtCustomerName.Clear();
            txtPhoneNumber.Clear();
            txtAddress.Clear();
            txtRewardPoints.Text = "0";
            cboMembershipRank.SelectedIndex = 0;
        }

        private async Task ShowApiError(HttpResponseMessage response)
        {
            var detail = await response.Content.ReadAsStringAsync();
            ShowError($"API trả về {(int)response.StatusCode} ({response.ReasonPhrase}).\n{detail}");
        }
        private void SetBusy(bool busy)
        {
            btnLoad.Enabled = btnAdd.Enabled = btnUpdate.Enabled = btnSearch.Enabled = !busy;
            btnDelete.Enabled = !busy && SessionManager.CurrentRole == "Admin";
            if (busy) lblStatus.Text = "Đang xử lý...";
        }
        private static void ShowError(string message) => MessageBox.Show(message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }

    public class CustomerDto
    {
        public int CustomerId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string? Address { get; set; }
        public int RewardPoints { get; set; }
        public string MembershipRank { get; set; } = "Chuẩn";
    }
}
