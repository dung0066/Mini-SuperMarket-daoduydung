namespace MiniSupermarket.WinForms;

public partial class FormLogin : Form
{
    private CancellationTokenSource? loginAttempt;

    public FormLogin() => InitializeComponent();

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        base.OnFormClosing(e);
        if (!e.Cancel) loginAttempt?.Cancel();
    }

    private void ChooseDemoAccount(string username)
    {
        txtUser.Text = username;
        txtPass.Text = "123456";
        feedback.Text = string.Empty;
        btnLogin.Focus();
    }

    private async void btnLogin_Click(object? sender, EventArgs e)
    {
        var username = txtUser.Text.Trim();
        var password = txtPass.Text;
        if (username.Length == 0 || password.Length == 0)
        {
            feedback.Text = "Bạn nhập tài khoản và mật khẩu nhé.";
            (username.Length == 0 ? txtUser : txtPass).Focus();
            return;
        }

        using var attempt = new CancellationTokenSource();
        loginAttempt = attempt;
        SetBusy(true);
        feedback.Text = "Đang kết nối với cửa hàng…";

        try
        {
            var result = await ApiClientService.LoginAsync(username, password, attempt.Token);
            if (IsDisposed || attempt.IsCancellationRequested) return;
            if (result == LoginStatus.Accepted)
            {
                DialogResult = DialogResult.OK;
                return;
            }

            feedback.Text = result switch
            {
                LoginStatus.Locked => "Tài khoản này đã bị khóa.",
                LoginStatus.WrongServer => "Đang kết nối nhầm API. Hãy chạy solution Ngọc Mai trong Visual Studio.",
                _ => "Tài khoản hoặc mật khẩu chưa đúng."
            };
            if (result == LoginStatus.Rejected)
            {
                SetBusy(false);
                txtPass.SelectAll();
                txtPass.Focus();
            }
        }
        catch (OperationCanceledException) when (attempt.IsCancellationRequested) { }
        catch (OperationCanceledException)
        {
            if (!IsDisposed) feedback.Text = "API phản hồi chậm. Bạn thử lại nhé.";
        }
        catch (HttpRequestException exception)
        {
            if (!IsDisposed)
                feedback.Text = exception.StatusCode.HasValue
                    ? "API lỗi khi xác thực. Xem cửa sổ Output trong Visual Studio để kiểm tra."
                    : "API chưa sẵn sàng. Hãy đợi Swagger mở rồi thử lại.";
        }
        catch (System.Text.Json.JsonException)
        {
            if (!IsDisposed) feedback.Text = "Phản hồi API chưa đúng phiên bản Ngọc Mai.";
        }
        catch (InvalidDataException exception)
        {
            if (!IsDisposed) feedback.Text = exception.Message;
        }
        finally
        {
            loginAttempt = null;
            if (!IsDisposed) SetBusy(false);
        }
    }

    private void SetBusy(bool busy)
    {
        btnLogin.Text = busy ? "Đang đăng nhập…" : "Đăng nhập";
        btnLogin.Enabled = demoAdmin.Enabled = demoCashier.Enabled = demoWarehouse.Enabled = showPassword.Enabled = !busy;
        txtUser.ReadOnly = txtPass.ReadOnly = busy;
    }
}
