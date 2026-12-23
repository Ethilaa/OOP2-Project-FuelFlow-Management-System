namespace FuelManagementSystem.Forms;

partial class RegisterForm
{
    private System.ComponentModel.IContainer components = null!;

    private System.Windows.Forms.Label lblTitle = null!;
    private System.Windows.Forms.Label lblFullName = null!;
    private System.Windows.Forms.TextBox _txtFullName = null!;
    private System.Windows.Forms.Label lblUsername = null!;
    private System.Windows.Forms.TextBox _txtUsername = null!;
    private System.Windows.Forms.Label lblEmail = null!;
    private System.Windows.Forms.TextBox _txtEmail = null!;
    private System.Windows.Forms.Label lblPhone = null!;
    private System.Windows.Forms.TextBox _txtPhone = null!;
    private System.Windows.Forms.Label lblPassword = null!;
    private System.Windows.Forms.TextBox _txtPassword = null!;
    private System.Windows.Forms.CheckBox chkShowPass = null!;
    private System.Windows.Forms.Button btnSubmit = null!;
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
        this.lblFullName = new System.Windows.Forms.Label();
        this._txtFullName = new System.Windows.Forms.TextBox();
        this.lblUsername = new System.Windows.Forms.Label();
        this._txtUsername = new System.Windows.Forms.TextBox();
        this.lblEmail = new System.Windows.Forms.Label();
        this._txtEmail = new System.Windows.Forms.TextBox();
        this.lblPhone = new System.Windows.Forms.Label();
        this._txtPhone = new System.Windows.Forms.TextBox();
        this.lblPassword = new System.Windows.Forms.Label();
        this._txtPassword = new System.Windows.Forms.TextBox();
        this.chkShowPass = new System.Windows.Forms.CheckBox();
        this.btnSubmit = new System.Windows.Forms.Button();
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
        this.lblTitle.Size = new System.Drawing.Size(193, 30);
        this.lblTitle.TabIndex = 0;
        this.lblTitle.Text = "Customer Sign Up";
        //
        // lblFullName
        //
        this.lblFullName.AutoSize = true;
        this.lblFullName.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.lblFullName.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
        this.lblFullName.Location = new System.Drawing.Point(45, 70);
        this.lblFullName.Name = "lblFullName";
        this.lblFullName.Size = new System.Drawing.Size(64, 15);
        this.lblFullName.TabIndex = 1;
        this.lblFullName.Text = "Full Name";
        //
        // _txtFullName
        //
        this._txtFullName.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this._txtFullName.Location = new System.Drawing.Point(45, 90);
        this._txtFullName.Name = "_txtFullName";
        this._txtFullName.Size = new System.Drawing.Size(280, 24);
        this._txtFullName.TabIndex = 2;
        //
        // lblUsername
        //
        this.lblUsername.AutoSize = true;
        this.lblUsername.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.lblUsername.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
        this.lblUsername.Location = new System.Drawing.Point(45, 128);
        this.lblUsername.Name = "lblUsername";
        this.lblUsername.Size = new System.Drawing.Size(65, 15);
        this.lblUsername.TabIndex = 3;
        this.lblUsername.Text = "Username";
        //
        // _txtUsername
        //
        this._txtUsername.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this._txtUsername.Location = new System.Drawing.Point(45, 148);
        this._txtUsername.Name = "_txtUsername";
        this._txtUsername.Size = new System.Drawing.Size(280, 24);
        this._txtUsername.TabIndex = 4;
        //
        // lblEmail
        //
        this.lblEmail.AutoSize = true;
        this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
        this.lblEmail.Location = new System.Drawing.Point(45, 186);
        this.lblEmail.Name = "lblEmail";
        this.lblEmail.Size = new System.Drawing.Size(87, 15);
        this.lblEmail.TabIndex = 5;
        this.lblEmail.Text = "Email Address";
        //
        // _txtEmail
        //
        this._txtEmail.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this._txtEmail.Location = new System.Drawing.Point(45, 206);
        this._txtEmail.Name = "_txtEmail";
        this._txtEmail.Size = new System.Drawing.Size(280, 24);
        this._txtEmail.TabIndex = 6;
        //
        // lblPhone
        //
        this.lblPhone.AutoSize = true;
        this.lblPhone.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.lblPhone.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
        this.lblPhone.Location = new System.Drawing.Point(45, 244);
        this.lblPhone.Name = "lblPhone";
        this.lblPhone.Size = new System.Drawing.Size(92, 15);
        this.lblPhone.TabIndex = 7;
        this.lblPhone.Text = "Phone Number";
        //
        // _txtPhone
        //
        this._txtPhone.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this._txtPhone.Location = new System.Drawing.Point(45, 264);
        this._txtPhone.Name = "_txtPhone";
        this._txtPhone.Size = new System.Drawing.Size(280, 24);
        this._txtPhone.TabIndex = 8;
        //
        // lblPassword
        //
        this.lblPassword.AutoSize = true;
        this.lblPassword.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.lblPassword.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
        this.lblPassword.Location = new System.Drawing.Point(45, 302);
        this.lblPassword.Name = "lblPassword";
        this.lblPassword.Size = new System.Drawing.Size(61, 15);
        this.lblPassword.TabIndex = 9;
        this.lblPassword.Text = "Password";
        //
        // _txtPassword
        //
        this._txtPassword.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this._txtPassword.Location = new System.Drawing.Point(45, 322);
        this._txtPassword.Name = "_txtPassword";
        this._txtPassword.Size = new System.Drawing.Size(280, 24);
        this._txtPassword.TabIndex = 10;
        this._txtPassword.UseSystemPasswordChar = true;
        //
        // chkShowPass
        //
        this.chkShowPass.AutoSize = true;
        this.chkShowPass.Font = new System.Drawing.Font("Segoe UI", 8.5F);
        this.chkShowPass.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
        this.chkShowPass.Location = new System.Drawing.Point(45, 354);
        this.chkShowPass.Name = "chkShowPass";
        this.chkShowPass.Size = new System.Drawing.Size(107, 19);
        this.chkShowPass.TabIndex = 11;
        this.chkShowPass.Text = "Show password";
        this.chkShowPass.CheckedChanged += new System.EventHandler(this.chkShowPass_CheckedChanged);
        //
        // btnSubmit
        //
        this.btnSubmit.BackColor = System.Drawing.Color.FromArgb(22, 163, 74);
        this.btnSubmit.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnSubmit.FlatAppearance.BorderSize = 0;
        this.btnSubmit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnSubmit.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this.btnSubmit.ForeColor = System.Drawing.Color.White;
        this.btnSubmit.Location = new System.Drawing.Point(45, 384);
        this.btnSubmit.Name = "btnSubmit";
        this.btnSubmit.Size = new System.Drawing.Size(180, 40);
        this.btnSubmit.TabIndex = 12;
        this.btnSubmit.Text = "Sign Up";
        this.btnSubmit.UseMnemonic = false;
        this.btnSubmit.UseVisualStyleBackColor = false;
        this.btnSubmit.Click += new System.EventHandler(this.BtnSubmit_Click);
        //
        // btnClear
        //
        this.btnClear.BackColor = System.Drawing.Color.FromArgb(100, 116, 139);
        this.btnClear.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnClear.FlatAppearance.BorderSize = 0;
        this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnClear.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this.btnClear.ForeColor = System.Drawing.Color.White;
        this.btnClear.Location = new System.Drawing.Point(235, 384);
        this.btnClear.Name = "btnClear";
        this.btnClear.Size = new System.Drawing.Size(90, 40);
        this.btnClear.TabIndex = 13;
        this.btnClear.Text = "Clear";
        this.btnClear.UseMnemonic = false;
        this.btnClear.UseVisualStyleBackColor = false;
        this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
        //
        // RegisterForm
        //
        this.AcceptButton = this.btnSubmit;
        this.BackColor = System.Drawing.Color.White;
        this.Controls.Add(this.lblTitle);
        this.Controls.Add(this.lblFullName);
        this.Controls.Add(this._txtFullName);
        this.Controls.Add(this.lblUsername);
        this.Controls.Add(this._txtUsername);
        this.Controls.Add(this.lblEmail);
        this.Controls.Add(this._txtEmail);
        this.Controls.Add(this.lblPhone);
        this.Controls.Add(this._txtPhone);
        this.Controls.Add(this.lblPassword);
        this.Controls.Add(this._txtPassword);
        this.Controls.Add(this.chkShowPass);
        this.Controls.Add(this.btnSubmit);
        this.Controls.Add(this.btnClear);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Name = "RegisterForm";
        this.Size = new System.Drawing.Size(400, 495);
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "Sign Up - FuelFlow";
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion
}

