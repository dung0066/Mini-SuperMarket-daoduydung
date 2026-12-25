namespace MiniSupermarket.WinForms;

/// <summary>
/// Buổi 4 – Khung Single-Form Shell: Sidebar (trái) + Header (trên) + panelMainContent (nhúng form con).
/// Phân quyền RBAC 3 vai trò Admin / Cashier / Warehouse theo hai lớp:
///   1) Ẩn nút trên Sidebar (ApplyRolePermissions);
///   2) Chặn logic ngay trong sự kiện bấm nút (Permissions.CanOpen trong NavigateTo).
/// </summary>
public partial class FormMainShell : Form
{
    // Form con đang được kích hoạt hiển thị
    private Form? _activeForm = null;
    private AppScreen? _activeScreen = null;

    // Cho Program.cs biết cần quay lại màn hình đăng nhập (true) hay thoát hẳn ứng dụng (false)
    internal bool ChangeAccountRequested { get; private set; }

    public FormMainShell()
    {
        InitializeComponent();
    }

    private void FormMainShell_Load(object? sender, EventArgs e)
    {
        FitWindowToWorkingArea();
        string roleName = NgocMaiUi.Role.Length > 0 ? NgocMaiUi.Role : SessionManager.CurrentRole;

        // 1. Hiển thị thông tin phiên người dùng đăng nhập
        string display = SessionManager.CurrentUsername.Length > 0 ? SessionManager.CurrentUsername : SessionManager.CurrentName;
        lblUserInfo.Text = $"Nhân viên: {display} | Vai trò: [{roleName}]";
        lblFooterName.Text = SessionManager.CurrentName.Length > 0 ? SessionManager.CurrentName : display;
        lblFooterRole.Text = $"{roleName} · {display}";

        // 2. Kích hoạt phân quyền giao diện theo vai trò (Role-Based Access)
        if (!ApplyRolePermissions(SessionManager.CurrentRole)) return;

        // 3. Mở màn hình mặc định tương ứng với vai trò
        OpenDefaultScreenByRole(SessionManager.CurrentRole);
    }

    // ───────────────────────── Nhúng form con ─────────────────────────

    /// <summary>Tạo form con ở chế độ nhúng (không vẽ lại thanh thương hiệu).</summary>
    private static T Embed<T>() where T : Form, new()
    {
        using (NgocMaiUi.EmbedScope())
            return new T();
    }

    /// <summary>Hàm nhúng động một Form con vào vùng panelMainContent.</summary>
    private void OpenChildForm(Form childForm, string screenTitle, Button senderButton)
    {
        panelMainContent.SuspendLayout();

        // Đóng form con cũ nếu đang mở để giải phóng bộ nhớ
        _activeForm?.Close();
        _activeForm?.Dispose();

        HighlightActiveButton(senderButton);

        _activeForm = childForm;
        childForm.TopLevel = false;                        // Bỏ thuộc tính cửa sổ độc lập cấp cao nhất
        childForm.FormBorderStyle = FormBorderStyle.None;  // Bỏ viền và thanh điều khiển Windows
        childForm.MinimumSize = Size.Empty;                // Không cho MinimumSize cũ làm tràn/cắt đáy vùng nhúng
        childForm.MaximumSize = Size.Empty;
        childForm.Dock = DockStyle.Fill;                   // Tràn toàn bộ vùng panelMainContent
        panelMainContent.Controls.Clear();                 // Dọn dẹp màn hình cũ
        panelMainContent.Controls.Add(childForm);          // Thêm form mới vào vùng chứa
        panelMainContent.Tag = childForm;

        lblTitle.Text = screenTitle;                       // Đồng bộ tên màn hình trên Header
        childForm.BringToFront();
        childForm.Show();
        panelMainContent.ResumeLayout(true);
    }

    /// <summary>Làm nổi bật nút menu bên Sidebar đang được chọn.</summary>
    private void HighlightActiveButton(Button activeButton)
    {
        foreach (Control ctrl in flowNav.Controls)
            if (ctrl is SidebarButton nav)
                nav.Active = ReferenceEquals(nav, activeButton);
    }

    // ───────────────────────── Phân quyền ─────────────────────────

    /// <summary>Phân định quyền truy cập hiển thị theo vai trò người dùng.</summary>
    private bool ApplyRolePermissions(string role)
    {
        if (!Permissions.IsKnownRole(role))
        {
            // Vai trò không xác định: khóa toàn bộ và quay về đăng nhập
            MessageBox.Show("Tài khoản chưa được cấp quyền hạn hợp lệ!", "Cảnh báo",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            ChangeAccountRequested = true;
            BeginInvoke(new Action(Close));
            return false;
        }

        // Admin: toàn quyền | Cashier: POS + Hóa đơn & Chi tiết + Khách hàng | Warehouse: Danh mục + Sản phẩm
        btnPOS.Visible = Permissions.CanOpen(role, AppScreen.Pos);
        btnOrders.Visible = Permissions.CanOpen(role, AppScreen.Orders);
        btnCategory.Visible = Permissions.CanOpen(role, AppScreen.Category);
        btnProduct.Visible = Permissions.CanOpen(role, AppScreen.Product);
        btnCustomer.Visible = Permissions.CanOpen(role, AppScreen.Customer);
        btnReports.Visible = Permissions.CanOpen(role, AppScreen.Report);
        btnUserManage.Visible = Permissions.CanOpen(role, AppScreen.UserManage);
        FitNavButtons();
        return true;
    }

    /// <summary>Điều hướng ngay vào màn hình đúng chuyên môn của từng vai trò.</summary>
    private void OpenDefaultScreenByRole(string role)
    {
        switch (Permissions.DefaultScreen(role))
        {
            case AppScreen.Category: NavigateTo(AppScreen.Category); break;   // Admin
            case AppScreen.Product: NavigateTo(AppScreen.Product); break;     // Warehouse
            case AppScreen.Pos: NavigateTo(AppScreen.Pos); break;             // Cashier
        }
    }

    /// <summary>
    /// Cửa duy nhất mở màn hình nghiệp vụ. Lớp bảo vệ cấp Action: dù nút bị hiện nhầm
    /// hoặc được gọi bằng code, vai trò không đủ quyền vẫn bị từ chối tại đây.
    /// </summary>
    private void NavigateTo(AppScreen screen)
    {
        if (!Permissions.CanOpen(SessionManager.CurrentRole, screen))
        {
            MessageBox.Show(Permissions.DeniedMessage(screen), "Từ chối",
                MessageBoxButtons.OK, MessageBoxIcon.Stop);
            return;
        }

        // Đang ở đúng màn hình đó thì giữ nguyên, tránh mất dữ liệu đang nhập
        if (_activeScreen == screen && _activeForm is { IsDisposed: false }) return;

        switch (screen)
        {
            case AppScreen.Category:
                OpenChildForm(Embed<FormCategoryManagement>(), "QUẢN LÝ DANH MỤC NHÓM HÀNG", btnCategory);
                break;
            case AppScreen.Pos:
                OpenChildForm(Embed<FormPOS>(), "HỆ THỐNG QUẦY BÁN HÀNG & THU NGÂN (POS)", btnPOS);
                break;
            case AppScreen.Orders:
                OpenChildForm(Embed<FormOrders>(), "HÓA ĐƠN, CHI TIẾT ĐƠN HÀNG & DOANH THU CA", btnOrders);
                break;
            case AppScreen.Product:
                OpenChildForm(Embed<FormProductManagement>(), "QUẢN LÝ THÔNG TIN SẢN PHẨM & KHO HÀNG", btnProduct);
                break;
            case AppScreen.Customer:
                OpenChildForm(Embed<FormCustomerManagement>(), "QUẢN LÝ KHÁCH HÀNG & TÍCH ĐIỂM", btnCustomer);
                break;
            case AppScreen.Report:
                OpenChildForm(Embed<FormQuickReport>(), "BÁO CÁO DOANH THU & HIỆU SUẤT CA BÁN", btnReports);
                break;
            case AppScreen.UserManage:
                OpenChildForm(Embed<FormUserManagement>(), "QUẢN TRỊ TÀI KHOẢN VÀ PHÂN QUYỀN HỆ THỐNG", btnUserManage);
                break;
        }
        _activeScreen = screen;
    }

    // ───────────────────────── Sự kiện các nút Sidebar ─────────────────────────

    // 1. Bán hàng POS (Admin & Cashier)
    private void btnPOS_Click(object? sender, EventArgs e) => NavigateTo(AppScreen.Pos);

    // 1b. Hóa đơn & Chi tiết đơn hàng (Admin & Cashier)
    private void btnOrders_Click(object? sender, EventArgs e) => NavigateTo(AppScreen.Orders);

    // 2. Quản lý Danh mục (Admin & Warehouse)
    private void btnCategory_Click(object? sender, EventArgs e) => NavigateTo(AppScreen.Category);

    // 3. Quản lý Sản phẩm (Admin & Warehouse)
    private void btnProduct_Click(object? sender, EventArgs e) => NavigateTo(AppScreen.Product);

    // 4. Quản lý Khách hàng (Admin & Cashier)
    private void btnCustomer_Click(object? sender, EventArgs e) => NavigateTo(AppScreen.Customer);

    // 5. Báo cáo Doanh thu (chỉ Admin) – có thêm lớp kiểm tra bảo vệ cấp Action
    private void btnReports_Click(object? sender, EventArgs e)
    {
        if (!Permissions.IsRole(SessionManager.CurrentRole, Permissions.Admin))
        {
            MessageBox.Show("Bạn không có quyền xem dữ liệu tài chính của siêu thị!", "Từ chối",
                MessageBoxButtons.OK, MessageBoxIcon.Stop);
            return;
        }
        NavigateTo(AppScreen.Report);
    }

    // 6. Quản trị Tài khoản Người dùng (chỉ Admin)
    private void btnUserManage_Click(object? sender, EventArgs e) => NavigateTo(AppScreen.UserManage);

    // Đăng xuất phiên làm việc: xóa sạch SessionManager rồi quay về FormLogin
    private void btnLogout_Click(object? sender, EventArgs e)
    {
        var confirm = MessageBox.Show("Bạn có chắc chắn muốn đăng xuất phiên làm việc?", "Xác nhận",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (confirm != DialogResult.Yes) return;

        ApiClientService.Logout();   // JwtToken, CurrentRole, CurrentName, CurrentUsername = rỗng
        ChangeAccountRequested = true;
        Close();                     // Program.cs mở lại FormLogin
    }

    private void FitWindowToWorkingArea()
    {
        if (WindowState != FormWindowState.Normal) return;
        var area = Screen.FromControl(this).WorkingArea;
        if (MinimumSize.Width > area.Width || MinimumSize.Height > area.Height)
            MinimumSize = new Size(Math.Min(MinimumSize.Width, area.Width), Math.Min(MinimumSize.Height, area.Height));

        int w = Math.Min(Width, area.Width);
        int h = Math.Min(Height, area.Height);
        int x = area.Left + Math.Max(0, (area.Width - w) / 2);
        int y = area.Top + Math.Max(0, (area.Height - h) / 2);
        SetBounds(x, y, w, h);
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _activeForm?.Dispose();
        base.OnFormClosed(e);
    }
}
