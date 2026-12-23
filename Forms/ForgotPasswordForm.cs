using System.Windows.Forms;
using FuelManagementSystem.Services;
using FuelManagementSystem.Utilities;

namespace FuelManagementSystem.Forms;

public partial class ForgotPasswordForm : Form
{
    public ForgotPasswordForm()
    {
        InitializeComponent();
        ApplyRuntimeStyling();
    }

    private void ApplyRuntimeStyling()
    {
        Theme.ApplyRoundedButton(btnReset);
        btnReset.FlatAppearance.MouseOverBackColor = ControlPaint.Dark(Theme.Primary, 0.08f);
        Theme.ApplyRoundedButton(btnClear);
        btnClear.FlatAppearance.MouseOverBackColor = ControlPaint.Dark(Theme.TextMuted, 0.08f);
    }

    private void chkShow_CheckedChanged(object? sender, EventArgs e)
    {
        _txtNewPassword.UseSystemPasswordChar = !chkShow.Checked;
    }

    private void btnClear_Click(object? sender, EventArgs e)
    {
        _txtUsername.Clear();
        _txtEmailOrPhone.Clear();
        _txtNewPassword.Clear();
    }

    private void BtnReset_Click(object? sender, EventArgs e)
    {
        try
        {
            if (AuthService.ResetPassword(_txtUsername.Text, _txtEmailOrPhone.Text, _txtNewPassword.Text, out string error))
            {
                MessageBox.Show("Password reset successfully! You can now log in with your new password.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Close();
            }
            else
            {
                MessageBox.Show(error, "Reset Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
