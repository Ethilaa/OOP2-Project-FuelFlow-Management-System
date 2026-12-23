namespace FuelManagementSystem.Forms;

partial class CardPaymentDialog
{
    private System.ComponentModel.IContainer components = null!;

    private System.Windows.Forms.Panel header = null!;
    private System.Windows.Forms.Label lblTitle = null!;
    private System.Windows.Forms.Label lblAmount = null!;
    private System.Windows.Forms.Label lblCard = null!;
    private System.Windows.Forms.TextBox _txtCardNumber = null!;
    private System.Windows.Forms.Label lblPin = null!;
    private System.Windows.Forms.TextBox _txtPin = null!;
    private System.Windows.Forms.Button btnConfirm = null!;
    private System.Windows.Forms.LinkLabel btnCancel = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        this.header = new System.Windows.Forms.Panel();
        this.lblTitle = new System.Windows.Forms.Label();
        this.lblAmount = new System.Windows.Forms.Label();
        this.lblCard = new System.Windows.Forms.Label();
        this._txtCardNumber = new System.Windows.Forms.TextBox();
        this.lblPin = new System.Windows.Forms.Label();
        this._txtPin = new System.Windows.Forms.TextBox();
        this.btnConfirm = new System.Windows.Forms.Button();
        this.btnCancel = new System.Windows.Forms.LinkLabel();
        this.header.SuspendLayout();
        this.SuspendLayout();
        //
        // header
        //
        this.header.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
        this.header.Controls.Add(this.lblTitle);
        this.header.Controls.Add(this.lblAmount);
        this.header.Dock = System.Windows.Forms.DockStyle.Top;
        this.header.Location = new System.Drawing.Point(0, 0);
        this.header.Name = "header";
        this.header.Padding = new System.Windows.Forms.Padding(22, 16, 22, 12);
        this.header.Size = new System.Drawing.Size(384, 92);
        this.header.TabIndex = 0;
        //
        // lblTitle
        //
        this.lblTitle.AutoSize = true;
        this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
        this.lblTitle.ForeColor = System.Drawing.Color.White;
        this.lblTitle.Location = new System.Drawing.Point(22, 16);
        this.lblTitle.Name = "lblTitle";
        this.lblTitle.Size = new System.Drawing.Size(150, 30);
        this.lblTitle.TabIndex = 0;
        this.lblTitle.Text = "Card Payment";
        //
        // lblAmount
        //
        this.lblAmount.AutoSize = true;
        this.lblAmount.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this.lblAmount.ForeColor = System.Drawing.Color.FromArgb(56, 189, 248);
        this.lblAmount.Location = new System.Drawing.Point(24, 54);
        this.lblAmount.Name = "lblAmount";
        this.lblAmount.Size = new System.Drawing.Size(250, 17);
        this.lblAmount.TabIndex = 1;
        this.lblAmount.Text = "Merchant: FuelFlow  |  Amount: 0.00 BDT";
        //
        // lblCard
        //
        this.lblCard.AutoSize = true;
        this.lblCard.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.lblCard.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        this.lblCard.Location = new System.Drawing.Point(40, 118);
        this.lblCard.Name = "lblCard";
        this.lblCard.Size = new System.Drawing.Size(148, 15);
        this.lblCard.TabIndex = 1;
        this.lblCard.Text = "Card Number (16 digits)";
        //
        // _txtCardNumber
        //
        this._txtCardNumber.Font = new System.Drawing.Font("Segoe UI", 11F);
        this._txtCardNumber.Location = new System.Drawing.Point(40, 142);
        this._txtCardNumber.MaxLength = 16;
        this._txtCardNumber.Name = "_txtCardNumber";
        this._txtCardNumber.PlaceholderText = "16-digit card number";
        this._txtCardNumber.Size = new System.Drawing.Size(280, 27);
        this._txtCardNumber.TabIndex = 2;
        this._txtCardNumber.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.DigitsOnly_KeyPress);
        //
        // lblPin
        //
        this.lblPin.AutoSize = true;
        this.lblPin.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.lblPin.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        this.lblPin.Location = new System.Drawing.Point(40, 190);
        this.lblPin.Name = "lblPin";
        this.lblPin.Size = new System.Drawing.Size(140, 15);
        this.lblPin.TabIndex = 3;
        this.lblPin.Text = "Card PIN (4 or 5 digits)";
        //
        // _txtPin
        //
        this._txtPin.Font = new System.Drawing.Font("Segoe UI", 11F);
        this._txtPin.Location = new System.Drawing.Point(40, 214);
        this._txtPin.MaxLength = 5;
        this._txtPin.Name = "_txtPin";
        this._txtPin.PlaceholderText = "4 or 5 digit PIN";
        this._txtPin.Size = new System.Drawing.Size(280, 27);
        this._txtPin.TabIndex = 4;
        this._txtPin.UseSystemPasswordChar = true;
        this._txtPin.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.DigitsOnly_KeyPress);
        //
        // btnConfirm
        //
        this.btnConfirm.BackColor = System.Drawing.Color.FromArgb(2, 132, 199);
        this.btnConfirm.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnConfirm.FlatAppearance.BorderSize = 0;
        this.btnConfirm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnConfirm.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this.btnConfirm.ForeColor = System.Drawing.Color.White;
        this.btnConfirm.Location = new System.Drawing.Point(40, 272);
        this.btnConfirm.Name = "btnConfirm";
        this.btnConfirm.Size = new System.Drawing.Size(280, 42);
        this.btnConfirm.TabIndex = 5;
        this.btnConfirm.Text = "Confirm & Pay 0 BDT";
        this.btnConfirm.UseMnemonic = false;
        this.btnConfirm.UseVisualStyleBackColor = false;
        this.btnConfirm.Click += new System.EventHandler(this.BtnConfirm_Click);
        //
        // btnCancel
        //
        this.btnCancel.AutoSize = true;
        this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 8.5F);
        this.btnCancel.LinkColor = System.Drawing.Color.FromArgb(100, 116, 139);
        this.btnCancel.Location = new System.Drawing.Point(135, 322);
        this.btnCancel.Name = "btnCancel";
        this.btnCancel.Size = new System.Drawing.Size(92, 15);
        this.btnCancel.TabIndex = 6;
        this.btnCancel.TabStop = true;
        this.btnCancel.Text = "Cancel Payment";
        this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
        //
        // CardPaymentDialog
        //
        this.AcceptButton = this.btnConfirm;
        this.BackColor = System.Drawing.Color.White;
        this.Controls.Add(this.header);
        this.Controls.Add(this.lblCard);
        this.Controls.Add(this._txtCardNumber);
        this.Controls.Add(this.lblPin);
        this.Controls.Add(this._txtPin);
        this.Controls.Add(this.btnConfirm);
        this.Controls.Add(this.btnCancel);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Name = "CardPaymentDialog";
        this.Size = new System.Drawing.Size(400, 400);
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "Card Payment Checkout";
        this.header.ResumeLayout(false);
        this.header.PerformLayout();
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion
}

