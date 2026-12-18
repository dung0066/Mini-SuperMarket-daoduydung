#nullable enable annotations
namespace MiniSupermarket.WinForms;

partial class FormLogin
{
    private TextBox txtUser = null!;
    private TextBox txtPass = null!;
    private Button btnLogin = null!;
    private Button showPassword = null!;
    private Button demoAdmin = null!;
    private Button demoCashier = null!;
    private Label feedback = null!;

    private void InitializeComponent()
    {
        SuspendLayout();
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Font = NgocMaiUi.Body;
        BackColor = NgocMaiUi.Canvas;
        ForeColor = NgocMaiUi.Ink;
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ClientSize = new Size(455, 480);
        Text = "Đăng nhập | Tiệm Tạp hóa Ngọc Mai";

        var root = NgocMaiUi.Stack();
        root.Padding = new Padding(14, 12, 14, 14);
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        NgocMaiUi.AddRow(root, NgocMaiUi.BrandBar(), SizeType.Absolute, 62);
        NgocMaiUi.AddRow(root, NgocMaiUi.Card(CreateCredentialsPanel(), 18), SizeType.Percent, 100);

        AcceptButton = btnLogin;
        NgocMaiUi.Attach(this, root);
        ActiveControl = txtUser;
    }

    private Control CreateCredentialsPanel()
    {
        var form = NgocMaiUi.Stack();
        form.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        NgocMaiUi.AddRow(form, NgocMaiUi.Text("Đăng nhập", NgocMaiUi.Title, NgocMaiUi.Ink), SizeType.Absolute, 44);

        txtUser = new TextBox { Name = "txtUser", AccessibleName = "Tài khoản", MaxLength = 50 };
        txtPass = new TextBox { Name = "txtPass", AccessibleName = "Mật khẩu", UseSystemPasswordChar = true };
        showPassword = NgocMaiUi.Action("Hiện");
        showPassword.AccessibleName = "Hiện mật khẩu";
        showPassword.Click += (_, _) =>
        {
            txtPass.UseSystemPasswordChar = !txtPass.UseSystemPasswordChar;
            showPassword.Text = txtPass.UseSystemPasswordChar ? "Hiện" : "Ẩn";
            showPassword.AccessibleName = txtPass.UseSystemPasswordChar ? "Hiện mật khẩu" : "Ẩn mật khẩu";
        };

        NgocMaiUi.AddRow(form, NgocMaiUi.Text("Tài khoản", NgocMaiUi.Emphasis, NgocMaiUi.Ink), SizeType.Absolute, 25);
        NgocMaiUi.AddRow(form, NgocMaiUi.InputField(txtUser), SizeType.Absolute, 39);
        NgocMaiUi.AddRow(form, new Panel { Margin = Padding.Empty }, SizeType.Absolute, 9);
        NgocMaiUi.AddRow(form, NgocMaiUi.Text("Mật khẩu", NgocMaiUi.Emphasis, NgocMaiUi.Ink), SizeType.Absolute, 25);
        NgocMaiUi.AddRow(form, NgocMaiUi.InputField(txtPass, showPassword), SizeType.Absolute, 39);
        NgocMaiUi.AddRow(form, new Panel { Margin = Padding.Empty }, SizeType.Absolute, 12);

        btnLogin = NgocMaiUi.Action("Đăng nhập", primary: true);
        btnLogin.Name = "btnLogin";
        btnLogin.AutoSize = false;
        btnLogin.Dock = DockStyle.Fill;
        btnLogin.Margin = Padding.Empty;
        btnLogin.Click += btnLogin_Click;
        NgocMaiUi.AddRow(form, btnLogin, SizeType.Absolute, 39);

        feedback = NgocMaiUi.Text(string.Empty, NgocMaiUi.Small, NgocMaiUi.Muted);
        feedback.AutoSize = false;
        feedback.Dock = DockStyle.Fill;
        NgocMaiUi.AddRow(form, feedback, SizeType.Absolute, 38);

        NgocMaiUi.AddRow(form, NgocMaiUi.Text("Tài khoản thực hành", NgocMaiUi.Small, NgocMaiUi.Muted),
            SizeType.Absolute, 22);
        demoAdmin = NgocMaiUi.Action("Quản trị · admin");
        demoCashier = NgocMaiUi.Action("Thu ngân · cashier");
        demoAdmin.Click += (_, _) => ChooseDemoAccount("admin");
        demoCashier.Click += (_, _) => ChooseDemoAccount("cashier");
        NgocMaiUi.AddRow(form, NgocMaiUi.Buttons(demoAdmin, demoCashier), SizeType.Absolute, 35);
        NgocMaiUi.AddRow(form, new Panel { Margin = Padding.Empty }, SizeType.Percent, 100);
        return form;
    }
}
