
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

            using var login = new FormLogin();
            if (login.ShowDialog() == DialogResult.OK)
                Application.Run(new FormCategoryManagement());
        }
    }
}
