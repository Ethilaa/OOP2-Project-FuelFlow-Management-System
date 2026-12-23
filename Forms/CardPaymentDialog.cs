using System.Text.RegularExpressions;
using System.Windows.Forms;
using FuelManagementSystem.Utilities;

namespace FuelManagementSystem.Forms;

public partial class CardPaymentDialog : Form
{
    private readonly decimal _amount;

    public string CardMasked => _txtCardNumber.Text.Trim().Length > 4
        ? "****" + _txtCardNumber.Text.Trim()[^4..]
        : _txtCardNumber.Text.Trim();
    public string TransactionId { get; private set; } = string.Empty;

    public CardPaymentDialog()
    {
        InitializeComponent();
        ApplyRuntimeStyling();
    }

    public CardPaymentDialog(decimal amount) : this()
    {
        _amount = amount;
        lblAmount.Text = $"Merchant: FuelFlow  |  Amount: {_amount:N2} BDT";
        btnConfirm.Text = $"Confirm & Pay {_amount:N0} BDT";
    }

    private void ApplyRuntimeStyling()
    {
        Theme.ApplyRoundedButton(btnConfirm);
        btnConfirm.FlatAppearance.MouseOverBackColor = ControlPaint.Dark(Theme.Primary, 0.08f);
    }

    private void DigitsOnly_KeyPress(object? sender, KeyPressEventArgs e)
    {
        if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            e.Handled = true;
    }

    private void btnCancel_Click(object? sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
    }

    private void BtnConfirm_Click(object? sender, EventArgs e)
    {
        string card = _txtCardNumber.Text.Trim();
        string pin = _txtPin.Text.Trim();

        if (!Regex.IsMatch(card, @"^\d{16}$"))
        {
            MessageBox.Show("Please enter a 16-digit card number.", "Invalid Card Number", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _txtCardNumber.Focus();
            return;
        }

        if (!Regex.IsMatch(pin, @"^\d{4,5}$"))
        {
            MessageBox.Show("Please enter a 4 or 5 digit PIN.", "Invalid PIN", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _txtPin.Focus();
            return;
        }

        TransactionId = $"TXN-CARD-{DateTime.Now:yyyyMMddHHmmss}";
        DialogResult = DialogResult.OK;
    }
}
