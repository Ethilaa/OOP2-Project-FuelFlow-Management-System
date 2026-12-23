namespace FuelManagementSystem.Forms;

partial class ForgotPasswordForm
{
    private System.ComponentModel.IContainer components = null!;

    private System.Windows.Forms.Label lblTitle = null!;
    private System.Windows.Forms.Label lblUsername = null!;
    private System.Windows.Forms.TextBox _txtUsername = null!;
    private System.Windows.Forms.Label lblEmailOrPhone = null!;
    private System.Windows.Forms.TextBox _txtEmailOrPhone = null!;
    private System.Windows.Forms.Label lblNewPassword = null!;
    private System.Windows.Forms.TextBox _txtNewPassword = null!;
    private System.Windows.Forms.CheckBox chkShow = null!;
    private System.Windows.Forms.Button btnReset = null!;
    private System.Windows.Forms.Button btnClear = null!;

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
        this.lblTitle = new System.Windows.Forms.Label();
        this.lblUsername = new System.Windows.Forms.Label();
        this._txtUsername = new System.Windows.Forms.TextBox();
        this.lblEmailOrPhone = new System.Windows.Forms.Label();
        this._txtEmailOrPhone = new System.Windows.Forms.TextBox();
        this.lblNewPassword = new System.Windows.Forms.Label();
        this._txtNewPassword = new System.Windows.Forms.TextBox();
        this.chkShow = new System.Windows.Forms.CheckBox();
        this.btnReset = new System.Windows.Forms.Button();
        this.btnClear = new System.Windows.Forms.Button();
        this.SuspendLayout();
        //
        // lblTitle
        //
        this.lblTitle.AutoSize = true;
        this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16.5F, System.Drawing.FontStyle.Bold);
        this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        this.lblTitle.Location = new System.Drawing.Point(45, 22);
        this.lblTitle.Name = "lblTitle";
        this.lblTitle.Size = new System.Drawing.Size(180, 30);
        this.lblTitle.TabIndex = 0;
        this.lblTitle.Text = "Forgot Password";
        //
        // lblUsername
        //
        this.lblUsername.AutoSize = true;
        this.lblUsername.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.lblUsername.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
        this.lblUsername.Location = new System.Drawing.Point(45, 72);
        this.lblUsername.Name = "lblUsername";
        this.lblUsername.Size = new System.Drawing.Size(65, 15);
        this.lblUsername.TabIndex = 1;
        this.lblUsername.Text = "Username";
        //
        // _txtUsername
        //
        this._txtUsername.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this._txtUsername.Location = new System.Drawing.Point(45, 92);
        this._txtUsername.Name = "_txtUsername";
        this._txtUsername.Size = new System.Drawing.Size(280, 24);
        this._txtUsername.TabIndex = 2;
        //
        // lblEmailOrPhone
        //
        this.lblEmailOrPhone.AutoSize = true;
        this.lblEmailOrPhone.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.lblEmailOrPhone.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
        this.lblEmailOrPhone.Location = new System.Drawing.Point(45, 130);
        this.lblEmailOrPhone.Name = "lblEmailOrPhone";
        this.lblEmailOrPhone.Size = new System.Drawing.Size(166, 15);
        this.lblEmailOrPhone.TabIndex = 3;
        this.lblEmailOrPhone.Text = "Registered Email or Phone";
        //
        // _txtEmailOrPhone
        //
        this._txtEmailOrPhone.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this._txtEmailOrPhone.Location = new System.Drawing.Point(45, 150);
        this._txtEmailOrPhone.Name = "_txtEmailOrPhone";
        this._txtEmailOrPhone.Size = new System.Drawing.Size(280, 24);
        this._txtEmailOrPhone.TabIndex = 4;
        //
        // lblNewPassword
        //
        this.lblNewPassword.AutoSize = true;
        this.lblNewPassword.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.lblNewPassword.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
        this.lblNewPassword.Location = new System.Drawing.Point(45, 188);
        this.lblNewPassword.Name = "lblNewPassword";
        this.lblNewPassword.Size = new System.Drawing.Size(92, 15);
        this.lblNewPassword.TabIndex = 5;
        this.lblNewPassword.Text = "New Password";
        //
        // _txtNewPassword
        //
        this._txtNewPassword.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this._txtNewPassword.Location = new System.Drawing.Point(45, 208);
        this._txtNewPassword.Name = "_txtNewPassword";
        this._txtNewPassword.Size = new System.Drawing.Size(280, 24);
        this._txtNewPassword.TabIndex = 6;
        this._txtNewPassword.UseSystemPasswordChar = true;
        //
        // chkShow
        //
        this.chkShow.AutoSize = true;
        this.chkShow.Font = new System.Drawing.Font("Segoe UI", 8.5F);
        this.chkShow.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
        this.chkShow.Location = new System.Drawing.Point(45, 242);
        this.chkShow.Name = "chkShow";
        this.chkShow.Size = new System.Drawing.Size(107, 19);
        this.chkShow.TabIndex = 7;
        this.chkShow.Text = "Show password";
        this.chkShow.CheckedChanged += new System.EventHandler(this.chkShow_CheckedChanged);
        //
        // btnReset
        //
        this.btnReset.BackColor = System.Drawing.Color.FromArgb(2, 132, 199);
        this.btnReset.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnReset.FlatAppearance.BorderSize = 0;
        this.btnReset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnReset.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this.btnReset.ForeColor = System.Drawing.Color.White;
        this.btnReset.Location = new System.Drawing.Point(45, 272);
        this.btnReset.Name = "btnReset";
        this.btnReset.Size = new System.Drawing.Size(180, 40);
        this.btnReset.TabIndex = 8;
        this.btnReset.Text = "Reset Password";
        this.btnReset.UseMnemonic = false;
        this.btnReset.UseVisualStyleBackColor = false;
        this.btnReset.Click += new System.EventHandler(this.BtnReset_Click);
        //
        // btnClear
        //
        this.btnClear.BackColor = System.Drawing.Color.FromArgb(100, 116, 139);
        this.btnClear.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnClear.FlatAppearance.BorderSize = 0;
        this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnClear.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this.btnClear.ForeColor = System.Drawing.Color.White;
        this.btnClear.Location = new System.Drawing.Point(235, 272);
        this.btnClear.Name = "btnClear";
        this.btnClear.Size = new System.Drawing.Size(90, 40);
        this.btnClear.TabIndex = 9;
        this.btnClear.Text = "Clear";
        this.btnClear.UseMnemonic = false;
        this.btnClear.UseVisualStyleBackColor = false;
        this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
        //
        // ForgotPasswordForm
        //
        this.AcceptButton = this.btnReset;
        this.BackColor = System.Drawing.Color.White;
        this.Controls.Add(this.lblTitle);
        this.Controls.Add(this.lblUsername);
        this.Controls.Add(this._txtUsername);
        this.Controls.Add(this.lblEmailOrPhone);
        this.Controls.Add(this._txtEmailOrPhone);
        this.Controls.Add(this.lblNewPassword);
        this.Controls.Add(this._txtNewPassword);
        this.Controls.Add(this.chkShow);
        this.Controls.Add(this.btnReset);
        this.Controls.Add(this.btnClear);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Name = "ForgotPasswordForm";
        this.Size = new System.Drawing.Size(400, 385);
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "Forgot Password - FuelFlow";
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion
}

