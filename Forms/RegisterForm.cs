using System.Windows.Forms;
using FuelManagementSystem.Services;
using FuelManagementSystem.Utilities;

namespace FuelManagementSystem.Forms;

public partial class RegisterForm : Form
{
    public RegisterForm()
    {
        InitializeComponent();
        ApplyRuntimeStyling();
    }

    private void ApplyRuntimeStyling()
    {
        Theme.ApplyRoundedButton(btnSubmit);
        btnSubmit.FlatAppearance.MouseOverBackColor = ControlPaint.Dark(Theme.Success, 0.08f);
        Theme.ApplyRoundedButton(btnClear);
        btnClear.FlatAppearance.MouseOverBackColor = ControlPaint.Dark(Theme.TextMuted, 0.08f);
    }

    private void chkShowPass_CheckedChanged(object? sender, EventArgs e)
    {
        _txtPassword.UseSystemPasswordChar = !chkShowPass.Checked;
    }

    private void btnClear_Click(object? sender, EventArgs e)
    {
        _txtFullName.Clear();
        _txtUsername.Clear();
        _txtEmail.Clear();
        _txtPhone.Clear();
        _txtPassword.Clear();
    }

    private void BtnSubmit_Click(object? sender, EventArgs e)
    {
        try
        {
            if (AuthService.RegisterCustomer(_txtFullName.Text, _txtUsername.Text, _txtEmail.Text, _txtPhone.Text, _txtPassword.Text, out string error))
            {
                MessageBox.Show("Account created successfully! You can now sign in.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Close();
            }
            else
            {
                MessageBox.Show(error, "Registration Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
