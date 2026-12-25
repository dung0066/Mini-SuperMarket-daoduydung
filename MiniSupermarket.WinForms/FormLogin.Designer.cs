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
    private Button demoWarehouse = null!;
    private Label feedback = null!;

    private void InitializeComponent()
    {
        SuspendLayout();
        AutoScaleMode = AutoScaleMode.Dpi;
        AutoScaleDimensions = new SizeF(96F, 96F);
        Font = NgocMaiUi.Body;
        BackColor = NgocMaiUi.Canvas;
        ForeColor = NgocMaiUi.Ink;
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ClientSize = new Size(420, 445);
        Text = "Đăng nhập | Tiệm Tạp hóa Ngọc Mai";

        var root = NgocMaiUi.Stack();
        root.Padding = Padding.Empty;
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        NgocMaiUi.AddRow(root, NgocMaiUi.Sized(NgocMaiUi.BrandBar(), 54, Padding.Empty));

        var bodyWrap = new Panel { Dock = DockStyle.Fill, Padding = new Padding(22, 16, 22, 18), BackColor = NgocMaiUi.Surface };
        bodyWrap.Controls.Add(CreateCredentialsPanel());
        NgocMaiUi.AddRow(root, bodyWrap, SizeType.Percent, 100);

        AcceptButton = btnLogin;
        NgocMaiUi.Attach(this, root);
        ActiveControl = txtUser;
    }

    private Control CreateCredentialsPanel()
    {
        var form = NgocMaiUi.Stack();
        form.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        var heading = NgocMaiUi.Text("Đăng nhập", NgocMaiUi.Title, NgocMaiUi.Ink);
        heading.Margin = new Padding(0, 0, 0, 10);
        NgocMaiUi.AddRow(form, heading);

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

        var lblUser = NgocMaiUi.Text("Tài khoản", NgocMaiUi.Emphasis, NgocMaiUi.Ink);
        lblUser.Margin = new Padding(0, 0, 0, 4);
        NgocMaiUi.AddRow(form, lblUser);

        var userField = NgocMaiUi.InputField(txtUser);
        userField.Margin = new Padding(0, 0, 0, 10);
        NgocMaiUi.AddRow(form, userField);

        var lblPass = NgocMaiUi.Text("Mật khẩu", NgocMaiUi.Emphasis, NgocMaiUi.Ink);
        lblPass.Margin = new Padding(0, 0, 0, 4);
        NgocMaiUi.AddRow(form, lblPass);

        var passField = NgocMaiUi.InputField(txtPass, showPassword);
        passField.Margin = new Padding(0, 0, 0, 14);
        NgocMaiUi.AddRow(form, passField);

        btnLogin = NgocMaiUi.Action("Đăng nhập", primary: true);
        btnLogin.Name = "btnLogin";
        btnLogin.AutoSize = false;
        btnLogin.MinimumSize = Size.Empty;
        btnLogin.Dock = DockStyle.Top;
        btnLogin.Height = 40;
        btnLogin.Margin = new Padding(0, 0, 0, 6);
        btnLogin.Click += btnLogin_Click;
        NgocMaiUi.AddRow(form, btnLogin);

        feedback = NgocMaiUi.Text(string.Empty, NgocMaiUi.Small, NgocMaiUi.Muted);
        feedback.AutoSize = false;
        feedback.Dock = DockStyle.Top;
        feedback.Height = 34;
        NgocMaiUi.AddRow(form, feedback);

        NgocMaiUi.AddRow(form, new Panel { Margin = Padding.Empty }, SizeType.Percent, 100);

        var lblDemo = NgocMaiUi.Text("Tài khoản thực hành", NgocMaiUi.Small, NgocMaiUi.Muted);
        lblDemo.Margin = new Padding(0, 0, 0, 6);
        NgocMaiUi.AddRow(form, lblDemo);

        demoAdmin = NgocMaiUi.Action("Admin");
        demoCashier = NgocMaiUi.Action("Cashier");
        demoWarehouse = NgocMaiUi.Action("Warehouse");
        demoAdmin.Click += (_, _) => ChooseDemoAccount("admin");
        demoCashier.Click += (_, _) => ChooseDemoAccount("cashier");
        demoWarehouse.Click += (_, _) => ChooseDemoAccount("warehouse01");

        var demos = NgocMaiUi.Stack(3);
        for (int i = 0; i < 3; i++) demos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F / 3));
        demos.RowCount = 1;
        demos.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        Button[] demoButtons = [demoAdmin, demoCashier, demoWarehouse];
        for (int i = 0; i < demoButtons.Length; i++)
        {
            var btn = demoButtons[i];
            btn.AutoSize = false;
            btn.MinimumSize = Size.Empty;
            btn.Dock = DockStyle.Fill;
            btn.Padding = Padding.Empty;
            btn.Margin = new Padding(i == 0 ? 0 : 4, 0, i == 2 ? 0 : 4, 0);
            demos.Controls.Add(btn, i, 0);
        }
        NgocMaiUi.AddRow(form, NgocMaiUi.Sized(demos, 36));
        return form;
    }
}
