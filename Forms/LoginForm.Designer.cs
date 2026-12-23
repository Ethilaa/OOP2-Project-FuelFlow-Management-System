namespace FuelManagementSystem.Forms;

partial class LoginForm
{
    private System.ComponentModel.IContainer components = null!;

    private System.Windows.Forms.Panel leftPanel = null!;
    private System.Windows.Forms.Label lblBrand = null!;
    private System.Windows.Forms.Label lblTag = null!;
    private System.Windows.Forms.Panel rightPanel = null!;
    private System.Windows.Forms.Label lblWelcome = null!;
    private System.Windows.Forms.Label lblSub = null!;
    private System.Windows.Forms.Label lblUser = null!;
    private System.Windows.Forms.Panel userBox = null!;
    private System.Windows.Forms.TextBox _txtUsername = null!;
    private System.Windows.Forms.Label lblPass = null!;
    private System.Windows.Forms.Panel passBox = null!;
    private System.Windows.Forms.TextBox _txtPassword = null!;
    private System.Windows.Forms.CheckBox _chkShowPass = null!;
    private System.Windows.Forms.Button btnLogin = null!;
    private System.Windows.Forms.LinkLabel btnRegister = null!;
    private System.Windows.Forms.LinkLabel btnForgot = null!;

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
        leftPanel = new Panel();
        lblBrand = new Label();
        lblTag = new Label();
        rightPanel = new Panel();
        lblWelcome = new Label();
        lblSub = new Label();
        lblUser = new Label();
        userBox = new Panel();
        _txtUsername = new TextBox();
        lblPass = new Label();
        passBox = new Panel();
        _txtPassword = new TextBox();
        _chkShowPass = new CheckBox();
        btnLogin = new Button();
        btnRegister = new LinkLabel();
        btnForgot = new LinkLabel();
        leftPanel.SuspendLayout();
        rightPanel.SuspendLayout();
        userBox.SuspendLayout();
        passBox.SuspendLayout();
        SuspendLayout();
        // 
        // leftPanel
        // 
        leftPanel.BackColor = Color.FromArgb(15, 23, 42);
        leftPanel.Controls.Add(lblBrand);
        leftPanel.Controls.Add(lblTag);
        leftPanel.Dock = DockStyle.Left;
        leftPanel.Location = new Point(0, 0);
        leftPanel.Name = "leftPanel";
        leftPanel.Padding = new Padding(32, 36, 30, 30);
        leftPanel.Size = new Size(375, 511);
        leftPanel.TabIndex = 1;
        leftPanel.Paint += leftPanel_Paint;
        // 
        // lblBrand
        // 
        lblBrand.AutoSize = true;
        lblBrand.BackColor = Color.Transparent;
        lblBrand.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
        lblBrand.ForeColor = Color.White;
        lblBrand.Location = new Point(100, 212);
        lblBrand.Name = "lblBrand";
        lblBrand.Size = new Size(181, 45);
        lblBrand.TabIndex = 0;
        lblBrand.Text = "FUELFLOW";
        // 
        // lblTag
        // 
        lblTag.AutoSize = true;
        lblTag.BackColor = Color.Transparent;
        lblTag.Font = new Font("Segoe UI", 10F);
        lblTag.ForeColor = Color.FromArgb(56, 189, 248);
        lblTag.Location = new Point(102, 254);
        lblTag.Name = "lblTag";
        lblTag.Size = new Size(222, 19);
        lblTag.TabIndex = 1;
        lblTag.Text = "Smart Fuel & Station Management";
        lblTag.UseMnemonic = false;
        // 
        // rightPanel
        // 
        rightPanel.BackColor = Color.White;
        rightPanel.Controls.Add(lblWelcome);
        rightPanel.Controls.Add(lblSub);
        rightPanel.Controls.Add(lblUser);
        rightPanel.Controls.Add(userBox);
        rightPanel.Controls.Add(lblPass);
        rightPanel.Controls.Add(passBox);
        rightPanel.Controls.Add(_chkShowPass);
        rightPanel.Controls.Add(btnLogin);
        rightPanel.Controls.Add(btnRegister);
        rightPanel.Controls.Add(btnForgot);
        rightPanel.Dock = DockStyle.Fill;
        rightPanel.Location = new Point(375, 0);
        rightPanel.Name = "rightPanel";
        rightPanel.Padding = new Padding(56, 50, 56, 30);
        rightPanel.Size = new Size(509, 511);
        rightPanel.TabIndex = 0;
        // 
        // lblWelcome
        // 
        lblWelcome.AutoSize = true;
        lblWelcome.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
        lblWelcome.ForeColor = Color.FromArgb(15, 23, 42);
        lblWelcome.Location = new Point(70, 62);
        lblWelcome.Name = "lblWelcome";
        lblWelcome.Size = new Size(221, 41);
        lblWelcome.TabIndex = 0;
        lblWelcome.Text = "Welcome Back";
        // 
        // lblSub
        // 
        lblSub.AutoSize = true;
        lblSub.Font = new Font("Segoe UI", 9.5F);
        lblSub.ForeColor = Color.FromArgb(100, 116, 139);
        lblSub.Location = new Point(73, 106);
        lblSub.Name = "lblSub";
        lblSub.Size = new Size(224, 17);
        lblSub.TabIndex = 1;
        lblSub.Text = "Log in to access your FuelFlow portal";
        // 
        // lblUser
        // 
        lblUser.AutoSize = true;
        lblUser.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblUser.ForeColor = Color.FromArgb(15, 23, 42);
        lblUser.Location = new Point(72, 155);
        lblUser.Name = "lblUser";
        lblUser.Size = new Size(64, 15);
        lblUser.TabIndex = 2;
        lblUser.Text = "Username";
        // 
        // userBox
        // 
        userBox.BackColor = Color.FromArgb(248, 250, 252);
        userBox.Controls.Add(_txtUsername);
        userBox.Location = new Point(72, 178);
        userBox.Name = "userBox";
        userBox.Size = new Size(300, 38);
        userBox.TabIndex = 3;
        // 
        // _txtUsername
        // 
        _txtUsername.BackColor = Color.FromArgb(248, 250, 252);
        _txtUsername.BorderStyle = BorderStyle.None;
        _txtUsername.Font = new Font("Segoe UI", 10.5F);
        _txtUsername.Location = new Point(12, 9);
        _txtUsername.Name = "_txtUsername";
        _txtUsername.Size = new Size(270, 19);
        _txtUsername.TabIndex = 0;
        // 
        // lblPass
        // 
        lblPass.AutoSize = true;
        lblPass.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblPass.ForeColor = Color.FromArgb(15, 23, 42);
        lblPass.Location = new Point(72, 232);
        lblPass.Name = "lblPass";
        lblPass.Size = new Size(59, 15);
        lblPass.TabIndex = 4;
        lblPass.Text = "Password";
        // 
        // passBox
        // 
        passBox.BackColor = Color.FromArgb(248, 250, 252);
        passBox.Controls.Add(_txtPassword);
        passBox.Location = new Point(72, 255);
        passBox.Name = "passBox";
        passBox.Size = new Size(300, 38);
        passBox.TabIndex = 5;
        // 
        // _txtPassword
        // 
        _txtPassword.BackColor = Color.FromArgb(248, 250, 252);
        _txtPassword.BorderStyle = BorderStyle.None;
        _txtPassword.Font = new Font("Segoe UI", 10.5F);
        _txtPassword.Location = new Point(12, 9);
        _txtPassword.Name = "_txtPassword";
        _txtPassword.Size = new Size(270, 19);
        _txtPassword.TabIndex = 0;
        _txtPassword.UseSystemPasswordChar = true;
        // 
        // _chkShowPass
        // 
        _chkShowPass.AutoSize = true;
        _chkShowPass.Font = new Font("Segoe UI", 8.5F);
        _chkShowPass.ForeColor = Color.FromArgb(100, 116, 139);
        _chkShowPass.Location = new Point(72, 302);
        _chkShowPass.Name = "_chkShowPass";
        _chkShowPass.Size = new Size(108, 19);
        _chkShowPass.TabIndex = 6;
        _chkShowPass.Text = "Show password";
        _chkShowPass.CheckedChanged += chkShowPass_CheckedChanged;
        // 
        // btnLogin
        // 
        btnLogin.BackColor = Color.FromArgb(2, 132, 199);
        btnLogin.Cursor = Cursors.Hand;
        btnLogin.FlatAppearance.BorderSize = 0;
        btnLogin.FlatStyle = FlatStyle.Flat;
        btnLogin.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnLogin.ForeColor = Color.White;
        btnLogin.Location = new Point(72, 340);
        btnLogin.Name = "btnLogin";
        btnLogin.Size = new Size(300, 44);
        btnLogin.TabIndex = 7;
        btnLogin.Text = "Log In  →";
        btnLogin.UseMnemonic = false;
        btnLogin.UseVisualStyleBackColor = false;
        btnLogin.Click += BtnLogin_Click;
        // 
        // btnRegister
        // 
        btnRegister.AutoSize = true;
        btnRegister.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnRegister.LinkColor = Color.FromArgb(2, 132, 199);
        btnRegister.Location = new Point(72, 400);
        btnRegister.Name = "btnRegister";
        btnRegister.Size = new Size(156, 17);
        btnRegister.TabIndex = 8;
        btnRegister.TabStop = true;
        btnRegister.Text = "New Customer? Sign Up";
        btnRegister.Click += btnRegister_Click;
        // 
        // btnForgot
        // 
        btnForgot.AutoSize = true;
        btnForgot.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnForgot.LinkColor = Color.FromArgb(220, 38, 38);
        btnForgot.Location = new Point(260, 400);
        btnForgot.Name = "btnForgot";
        btnForgot.Size = new Size(117, 17);
        btnForgot.TabIndex = 9;
        btnForgot.TabStop = true;
        btnForgot.Text = "Forgot Password?";
        btnForgot.Click += btnForgot_Click;
        // 
        // LoginForm
        // 
        AcceptButton = btnLogin;
        BackColor = Color.White;
        ClientSize = new Size(884, 511);
        Controls.Add(rightPanel);
        Controls.Add(leftPanel);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "LoginForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = " ";
        leftPanel.ResumeLayout(false);
        leftPanel.PerformLayout();
        rightPanel.ResumeLayout(false);
        rightPanel.PerformLayout();
        userBox.ResumeLayout(false);
        userBox.PerformLayout();
        passBox.ResumeLayout(false);
        passBox.PerformLayout();
        ResumeLayout(false);
    }

    #endregion
}

