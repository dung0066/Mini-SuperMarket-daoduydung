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
        lblUser.Text = "Tài khoản";
        lblUser.SetBounds(24, 20, 280, 22);
        txtUser.Name = "txtUser";
        txtUser.SetBounds(24, 44, 280, 26);
        lblPass.Text = "Mật khẩu";
        lblPass.SetBounds(24, 85, 280, 22);
        txtPass.Name = "txtPass";
        txtPass.UseSystemPasswordChar = true;
        txtPass.SetBounds(24, 109, 280, 26);
        btnLogin.Name = "btnLogin";
        btnLogin.Text = "Đăng nhập hệ thống";
        btnLogin.SetBounds(24, 160, 280, 36);
        btnLogin.Click += btnLogin_Click;
        Controls.AddRange(new Control[] { lblUser, txtUser, lblPass, txtPass, btnLogin });
        AcceptButton = btnLogin;
        ClientSize = new Size(328, 220);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        Text = "MiniSupermarket – Đăng nhập";
        ResumeLayout(false);
        PerformLayout();
    }
}
