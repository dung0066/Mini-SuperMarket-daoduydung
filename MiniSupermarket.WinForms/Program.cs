
namespace MiniSupermarket.WinForms
{
    static class Program
    {
        /// <summary>
        /// Điểm khởi chạy chính của ứng dụng WinForms.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Khởi tạo cấu hình ứng dụng Windows Forms
            ApplicationConfiguration.Initialize();

            // Mở giao diện quản lý danh mục
            Application.Run(new FormCategoryManagement());
        }
    }
}
