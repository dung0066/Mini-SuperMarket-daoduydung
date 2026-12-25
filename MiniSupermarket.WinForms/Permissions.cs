namespace MiniSupermarket.WinForms;

/// <summary>Các màn hình nghiệp vụ được nhúng vào FormMainShell.</summary>
internal enum AppScreen { Pos, Orders, Category, Product, Customer, Report, UserManage }

/// <summary>
/// Bảng phân quyền RBAC phía Client (Admin / Cashier / Warehouse).
/// Dùng chung cho hai lớp bảo vệ: ẩn nút trên Sidebar và chặn ngay trong sự kiện bấm nút.
/// </summary>
internal static class Permissions
{
    internal const string Admin = "Admin";
    internal const string Cashier = "Cashier";
    internal const string Warehouse = "Warehouse";

    internal static bool IsRole(string? role, string expected) =>
        string.Equals(role?.Trim(), expected, StringComparison.OrdinalIgnoreCase);

    internal static bool IsKnownRole(string? role) =>
        IsRole(role, Admin) || IsRole(role, Cashier) || IsRole(role, Warehouse);

    internal static bool CanOpen(string? role, AppScreen screen)
    {
        if (IsRole(role, Admin)) return true;
        if (IsRole(role, Cashier)) return screen is AppScreen.Pos or AppScreen.Orders or AppScreen.Customer;
        if (IsRole(role, Warehouse)) return screen is AppScreen.Category or AppScreen.Product;
        return false;
    }

    /// <summary>Màn hình mở sẵn ngay sau khi đăng nhập, theo từng vai trò.</summary>
    internal static AppScreen? DefaultScreen(string? role)
    {
        if (IsRole(role, Admin)) return AppScreen.Category;
        if (IsRole(role, Warehouse)) return AppScreen.Product;
        if (IsRole(role, Cashier)) return AppScreen.Pos;
        return null;
    }

    internal static string DeniedMessage(AppScreen screen) => screen switch
    {
        AppScreen.Report => "Bạn không có quyền xem dữ liệu tài chính của siêu thị!",
        AppScreen.UserManage => "Chỉ Quản trị viên mới được quản trị tài khoản và phân quyền!",
        AppScreen.Pos => "Chỉ Thu ngân hoặc Quản trị viên mới được dùng màn hình bán hàng!",
        AppScreen.Orders => "Chỉ Thu ngân hoặc Quản trị viên mới được xem hóa đơn và chi tiết đơn hàng!",
        AppScreen.Customer => "Chỉ Thu ngân hoặc Quản trị viên mới được quản lý khách hàng!",
        _ => "Chỉ Thủ kho hoặc Quản trị viên mới được quản lý nhóm hàng và sản phẩm!"
    };
}
