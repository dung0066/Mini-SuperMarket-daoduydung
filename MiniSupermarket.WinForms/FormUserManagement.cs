using System.Net.Http.Json;

namespace MiniSupermarket.WinForms;

/// <summary>Quản trị tài khoản & phân quyền (dành riêng cho Admin).</summary>
public class FormUserManagement : Form
{
    private const string DefaultPassword = "123456";

    private readonly DataGridView dgvUsers = new() { AutoGenerateColumns = false };
    private readonly TextBox txtKeyword = new() { PlaceholderText = "Tài khoản, họ tên hoặc vai trò" };
    private readonly Button btnSearch = new();
    private readonly Button btnLoad = new();
    private readonly Label lblStatus = new();

    private readonly TextBox txtUsername = new() { MaxLength = 50 };
    private readonly TextBox txtFullName = new() { MaxLength = 100 };
    private readonly TextBox txtPassword = new() { UseSystemPasswordChar = true, MaxLength = 100 };
    private readonly ComboBox cboRole = new() { DropDownStyle = ComboBoxStyle.DropDownList };

    // Ba nút nghiệp vụ theo đề: Thêm tài khoản / Đặt lại mật khẩu / Khóa – Mở khóa
    private readonly Button btnAddUser = new();
    private readonly Button btnResetPassword = new();
    private readonly Button btnToggleLock = new();

    private List<UserDto> users = [];
    private int selectedId;

    public FormUserManagement()
    {
        StartPosition = FormStartPosition.CenterParent;
        cboRole.Items.AddRange(new object[] { "Admin", "Cashier", "Warehouse" });
        cboRole.SelectedIndex = 1;

        NgocMaiUi.Management(this, "Tài khoản", "Danh sách nhân viên", dgvUsers, txtKeyword,
            lblStatus, btnSearch, btnLoad, btnAddUser, btnResetPassword, btnToggleLock, ClearInputs,
            Array.Empty<Button>(), null, ["Thêm", "Đặt lại MK", "Khóa / Mở"],
            ("Tên đăng nhập", txtUsername), ("Họ và tên", txtFullName),
            ("Mật khẩu (để trống khi đặt lại = 123456)", txtPassword), ("Vai trò", cboRole));

        SetupColumns();
        Load += async (_, _) => await LoadUsersAsync();
        btnLoad.Click += async (_, _) => await LoadUsersAsync();
        btnSearch.Click += (_, _) => ApplyFilter();
        txtKeyword.TextChanged += (_, _) => ApplyFilter();
        btnAddUser.Click += async (_, _) => await AddUserAsync();
        btnResetPassword.Click += async (_, _) => await ResetPasswordAsync();
        btnToggleLock.Click += async (_, _) => await ToggleLockAsync();
        dgvUsers.CellClick += (_, e) => FillFromRow(e.RowIndex);
        dgvUsers.SelectionChanged += (_, _) =>
        {
            if (dgvUsers.Focused && dgvUsers.CurrentRow is { Index: >= 0 } row) FillFromRow(row.Index);
        };
        dgvUsers.CellFormatting += (_, e) =>
        {
            if (e.RowIndex < 0 || e.CellStyle is null) return;
            if (dgvUsers.Rows[e.RowIndex].DataBoundItem is UserDto { IsActive: false })
            {
                e.CellStyle.ForeColor = Color.FromArgb(130, 60, 49);
                e.CellStyle.BackColor = Color.FromArgb(250, 238, 235);
            }
        };
    }

    private void SetupColumns()
    {
        dgvUsers.AutoGenerateColumns = false;
        NgocMaiUi.AddColumn(dgvUsers, nameof(UserDto.Id), "Mã", 8, 48);
        NgocMaiUi.AddColumn(dgvUsers, nameof(UserDto.Username), "Tên đăng nhập", 22, 110);
        NgocMaiUi.AddColumn(dgvUsers, nameof(UserDto.FullName), "Họ và tên", 38, 150, wrap: true);
        NgocMaiUi.AddColumn(dgvUsers, nameof(UserDto.RoleLabel), "Vai trò", 14, 80);
        NgocMaiUi.AddColumn(dgvUsers, nameof(UserDto.StatusLabel), "Trạng thái", 18, 100);
    }

    private async Task LoadUsersAsync()
    {
        try
        {
            SetBusy(true);
            users = await ApiClientService.Client.GetFromJsonAsync<List<UserDto>>("users") ?? [];
            ApplyFilter();
            ClearInputs();
        }
        catch (Exception ex)
        {
            lblStatus.Text = "Tải dữ liệu thất bại";
            MessageBox.Show("Lỗi lấy danh sách tài khoản: " + ex.Message, "Lỗi",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally { SetBusy(false); }
    }

    private void ApplyFilter()
    {
        string keyword = txtKeyword.Text.Trim();
        var visible = users.Where(u => keyword.Length == 0
            || u.Username.Contains(keyword, StringComparison.CurrentCultureIgnoreCase)
            || u.FullName.Contains(keyword, StringComparison.CurrentCultureIgnoreCase)
            || u.Role.Contains(keyword, StringComparison.CurrentCultureIgnoreCase)
            || u.RoleLabel.Contains(keyword, StringComparison.CurrentCultureIgnoreCase)).ToList();
        dgvUsers.DataSource = visible;
        dgvUsers.ClearSelection();
        lblStatus.Text = $"{visible.Count} tài khoản   ·   {visible.Count(u => !u.IsActive)} đã khóa";
    }

    private void FillFromRow(int rowIndex)
    {
        if (rowIndex < 0 || rowIndex >= dgvUsers.Rows.Count) return;
        if (dgvUsers.Rows[rowIndex].DataBoundItem is not UserDto user) return;
        selectedId = user.Id;
        txtUsername.Text = user.Username;
        txtFullName.Text = user.FullName;
        txtPassword.Clear();
        cboRole.SelectedItem = user.Role;
    }

    private async Task AddUserAsync()
    {
        string username = txtUsername.Text.Trim();
        string password = txtPassword.Text;
        if (username.Length == 0 || password.Trim().Length == 0)
        {
            MessageBox.Show("Tên đăng nhập và mật khẩu không được trống!", "Cảnh báo",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            (username.Length == 0 ? txtUsername : txtPassword).Focus();
            return;
        }
        if (password.Length < 6)
        {
            MessageBox.Show("Mật khẩu cần ít nhất 6 ký tự.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtPassword.Focus();
            return;
        }
        if (txtFullName.Text.Trim().Length == 0)
        {
            MessageBox.Show("Vui lòng nhập họ và tên nhân viên.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtFullName.Focus();
            return;
        }

        var payload = new
        {
            Username = username,
            Password = password,
            FullName = txtFullName.Text.Trim(),
            Role = cboRole.SelectedItem?.ToString() ?? "Cashier"
        };
        await SendAsync(() => ApiClientService.Client.PostAsJsonAsync("users", payload),
            "Tạo tài khoản mới thành công!", "Tên đăng nhập đã tồn tại hoặc dữ liệu không hợp lệ!");
    }

    private async Task ResetPasswordAsync()
    {
        if (selectedId == 0)
        {
            MessageBox.Show("Hãy chọn một nhân viên trong bảng.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        string newPassword = txtPassword.Text.Length > 0 ? txtPassword.Text : DefaultPassword;
        if (newPassword.Length < 6)
        {
            MessageBox.Show("Mật khẩu mới cần ít nhất 6 ký tự.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (MessageBox.Show($"Đặt lại mật khẩu của “{txtUsername.Text}” thành {(txtPassword.Text.Length > 0 ? "mật khẩu vừa nhập" : DefaultPassword)}?",
                "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

        int id = selectedId;
        await SendAsync(() => ApiClientService.Client.PutAsJsonAsync($"users/{id}/reset-password", new { NewPassword = newPassword }),
            "Đã đặt lại mật khẩu!", "Không đặt lại được mật khẩu.");
    }

    private async Task ToggleLockAsync()
    {
        var user = users.FirstOrDefault(u => u.Id == selectedId);
        if (user is null)
        {
            MessageBox.Show("Hãy chọn một nhân viên trong bảng.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        string action = user.IsActive ? "KHÓA" : "MỞ KHÓA";
        if (MessageBox.Show($"Bạn muốn {action} tài khoản “{user.Username}”?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

        int id = user.Id;
        await SendAsync(() => ApiClientService.Client.PutAsync($"users/{id}/toggle-lock", null),
            user.IsActive ? "Đã khóa tài khoản." : "Đã mở khóa tài khoản.", "Không đổi được trạng thái tài khoản.");
    }

    private async Task SendAsync(Func<Task<HttpResponseMessage>> request, string successMessage, string failureMessage)
    {
        try
        {
            SetBusy(true);
            using var response = await request();
            if (!response.IsSuccessStatusCode)
            {
                string detail = await response.Content.ReadAsStringAsync();
                MessageBox.Show($"{failureMessage}\n({(int)response.StatusCode}) {detail}", "Thất bại",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            await LoadUsersAsync();
            MessageBox.Show(successMessage, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally { SetBusy(false); }
    }

    private void ClearInputs()
    {
        selectedId = 0;
        txtUsername.Clear();
        txtFullName.Clear();
        txtPassword.Clear();
        cboRole.SelectedIndex = 1;
        dgvUsers.ClearSelection();
        txtUsername.Focus();
    }

    private void SetBusy(bool busy)
    {
        btnLoad.Enabled = btnSearch.Enabled = btnAddUser.Enabled = btnResetPassword.Enabled = btnToggleLock.Enabled = !busy;
        if (busy) lblStatus.Text = "Đang xử lý...";
    }
}
