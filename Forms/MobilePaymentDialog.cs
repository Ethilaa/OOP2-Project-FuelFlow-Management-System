using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using FuelManagementSystem.Utilities;

namespace FuelManagementSystem.Forms;

public partial class MobilePaymentDialog : Form
{
    private readonly string _provider = "bKash";
    private readonly decimal _amount;

    public string AccountNumber => _txtPhone.Text.Trim();
    public string TransactionId { get; private set; } = string.Empty;

    public MobilePaymentDialog()
    {
        InitializeComponent();
        ApplyRuntimeStyling(Color.FromArgb(226, 19, 110));
    }

    public MobilePaymentDialog(string provider, decimal amount) : this()
    {
        _provider = provider;
        _amount = amount;

        Color brandColor = _provider == "bKash"
            ? Color.FromArgb(226, 19, 110)   // bKash Pink
            : Color.FromArgb(237, 28, 36);   // Nagad Red-Orange

        Text = $"{_provider} Payment Checkout";
        header.BackColor = brandColor;
        lblTitle.Text = $"{_provider} Payment";
        lblAmount.Text = $"Merchant: FuelFlow  |  Amount: {_amount:N2} BDT";
        lblPhone.Text = $"Your {_provider} Account Number (11 digits)";
        lblPin.Text = $"Enter {_provider} PIN";
        btnConfirm.BackColor = brandColor;
        btnConfirm.Text = $"Confirm & Pay {_amount:N0} BDT";
        ApplyRuntimeStyling(brandColor);
    }

    private void ApplyRuntimeStyling(Color brandColor)
    {
        Theme.ApplyRoundedButton(btnConfirm);
        btnConfirm.FlatAppearance.MouseOverBackColor = ControlPaint.Dark(brandColor, 0.08f);
    }

    private void btnCancel_Click(object? sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
    }

    private void BtnConfirm_Click(object? sender, EventArgs e)
    {
        string phone = _txtPhone.Text.Trim();
        string pin = _txtPin.Text.Trim();

        if (!Regex.IsMatch(phone, @"^01[3-9]\d{8}$"))
        {
            MessageBox.Show($"Please enter a valid 11-digit {_provider} number (e.g., 01712345678).", "Invalid Number", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _txtPhone.Focus();
            return;
        }

        if (!Regex.IsMatch(pin, @"^\d{4,5}$"))
        {
            MessageBox.Show($"Please enter your 4 or 5 digit {_provider} PIN.", "Invalid PIN", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _txtPin.Focus();
            return;
        }

        string prefix = _provider == "bKash" ? "BK" : "NG";
        TransactionId = $"TXN-{prefix}-{DateTime.Now:yyyyMMddHHmmss}";
        DialogResult = DialogResult.OK;
    }
}
