using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using FuelManagementSystem.Services;
using FuelManagementSystem.Utilities;

namespace FuelManagementSystem.Forms;

public partial class LoginForm : Form
{
    public LoginForm()
    {
        InitializeComponent();
        ApplyRuntimeStyling();
    }

    private void ApplyRuntimeStyling()
    {
        Theme.ApplyCardBorderPaint(userBox, 8);
        Theme.ApplyCardBorderPaint(passBox, 8);
        Theme.ApplyRoundedButton(btnLogin);
        btnLogin.FlatAppearance.MouseOverBackColor = ControlPaint.Dark(Theme.Primary, 0.08f);
    }

    private void leftPanel_Paint(object? sender, PaintEventArgs e)
    {
        if (leftPanel.ClientRectangle.Width <= 0 || leftPanel.ClientRectangle.Height <= 0) return;

        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using var brush = new LinearGradientBrush(
            leftPanel.ClientRectangle,
            Color.FromArgb(15, 23, 42),
            Color.FromArgb(12, 74, 110),
            LinearGradientMode.ForwardDiagonal);
        e.Graphics.FillRectangle(brush, leftPanel.ClientRectangle);

        // Subtle decorative ambient glow circles
        using (var glow1 = new SolidBrush(Color.FromArgb(14, 56, 189, 248)))
            e.Graphics.FillEllipse(glow1, -60, 140, 260, 260);
        using (var glow2 = new SolidBrush(Color.FromArgb(12, 14, 165, 233)))
            e.Graphics.FillEllipse(glow2, 200, 260, 220, 220);

        // Stylized Fuel Emblem (centered vertically)
        var emblemRect = new Rectangle(36, 212, 52, 52);
        using var emblemPath = Theme.CreateRoundedPath(emblemRect, 14);
        using var emblemBg = new SolidBrush(Color.FromArgb(40, 56, 189, 248));
        e.Graphics.FillPath(emblemBg, emblemPath);
        using var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        using var iconBrush = new SolidBrush(Theme.SidebarActive);
        e.Graphics.DrawString("⛽", new Font("Segoe UI Emoji", 22F), iconBrush, emblemRect, sf);
    }

    private void chkShowPass_CheckedChanged(object? sender, EventArgs e)
    {
        _txtPassword.UseSystemPasswordChar = !_chkShowPass.Checked;
    }

    private void btnRegister_Click(object? sender, EventArgs e)
    {
        using var reg = new RegisterForm();
        reg.ShowDialog(this);
    }

    private void btnForgot_Click(object? sender, EventArgs e)
    {
        using var fp = new ForgotPasswordForm();
        fp.ShowDialog(this);
    }

    private void BtnLogin_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(_txtUsername.Text) || string.IsNullOrWhiteSpace(_txtPassword.Text))
        {
            MessageBox.Show("Please enter both username and password.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            var user = AuthService.Authenticate(_txtUsername.Text, _txtPassword.Text, out string error);
            if (user == null)
            {
                MessageBox.Show(error, "Sign In Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            AppSession.Login(user);
            Hide();

            Form dashboard = user.Role switch
            {
                "SuperAdmin" => new SuperAdminDashboardForm(),
                "Admin" => new AdminDashboardForm(),
                _ => new CustomerDashboardForm()
            };

            dashboard.FormClosed += (_, _) =>
            {
                AppSession.Logout();
                _txtPassword.Clear();
                Show();
            };
            dashboard.Show();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Database error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
