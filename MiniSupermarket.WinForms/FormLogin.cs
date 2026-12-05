namespace MiniSupermarket.WinForms;

public partial class FormLogin : Form
{
    public FormLogin() => InitializeComponent();

    private async void btnLogin_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtUser.Text) || txtPass.Text.Length == 0)
        {
            MessageBox.Show("Vui lòng nhập đầy đủ tài khoản và mật khẩu.");
            return;
        }

        btnLogin.Enabled = false;
        try
        {
            if (await ApiClientService.LoginAsync(txtUser.Text.Trim(), txtPass.Text))
                DialogResult = DialogResult.OK;
            else
            {
                MessageBox.Show("Sai tài khoản hoặc mật khẩu.");
                txtPass.SelectAll();
                txtPass.Focus();
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Đăng nhập thất bại. Kiểm tra API tại https://localhost:7122.\n" + ex.Message);
        }
        finally { btnLogin.Enabled = true; }
    }
}
