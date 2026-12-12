namespace MiniSupermarket.WinForms;

partial class FormLogin
{
    private TextBox txtUser = null!;
    private TextBox txtPass = null!;
    private Button btnLogin = null!;

    private void InitializeComponent()
    {
        var lblUser = new Label();
        var lblPass = new Label();
        txtUser = new TextBox();
        txtPass = new TextBox();
        btnLogin = new Button();
        SuspendLayout();
        Font = new Font("Segoe UI", 10);
        BackColor = Color.White;
        ForeColor = Color.FromArgb(12, 68, 61);
        var banner = new Label { Text = "TIỆM TẠP HÓA NGỌC MAI", BackColor = ForeColor, ForeColor = Color.White, TextAlign = ContentAlignment.MiddleCenter, Font = new Font("Segoe UI", 15, FontStyle.Bold), Dock = DockStyle.Top, Height = 84 };
        Controls.Add(banner);
        btnLogin.FlatStyle = FlatStyle.Flat;
        btnLogin.BackColor = Color.FromArgb(15, 118, 94);
        btnLogin.ForeColor = Color.White;
        lblUser.Text = "Tài khoản";
        lblUser.SetBounds(32, 104, 320, 22);
        txtUser.Name = "txtUser";
        txtUser.SetBounds(32, 128, 320, 26);
        lblPass.Text = "Mật khẩu";
        lblPass.SetBounds(32, 169, 320, 22);
        txtPass.Name = "txtPass";
        txtPass.UseSystemPasswordChar = true;
        txtPass.SetBounds(32, 193, 320, 26);
        btnLogin.Name = "btnLogin";
        btnLogin.Text = "Đăng nhập hệ thống";
        btnLogin.SetBounds(32, 246, 320, 44);
        btnLogin.Click += btnLogin_Click;
        Controls.AddRange(new Control[] { lblUser, txtUser, lblPass, txtPass, btnLogin });
        AcceptButton = btnLogin;
        ClientSize = new Size(384, 324);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Tạp hóa Ngọc Mai – Đăng nhập";
        ResumeLayout(false);
        PerformLayout();
    }
}
