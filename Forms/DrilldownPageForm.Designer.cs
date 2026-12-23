namespace FuelManagementSystem.Forms;

partial class DrilldownPageForm
{
    private System.ComponentModel.IContainer components = null!;

    private System.Windows.Forms.Panel topBar = null!;
    private System.Windows.Forms.Label lblTitle = null!;
    private System.Windows.Forms.Button btnBack = null!;
    private System.Windows.Forms.Panel body = null!;
    private System.Windows.Forms.Panel card = null!;
    private System.Windows.Forms.DataGridView grid = null!;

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
        this.topBar = new System.Windows.Forms.Panel();
        this.lblTitle = new System.Windows.Forms.Label();
        this.btnBack = new System.Windows.Forms.Button();
        this.body = new System.Windows.Forms.Panel();
        this.card = new System.Windows.Forms.Panel();
        this.grid = new System.Windows.Forms.DataGridView();
        this.topBar.SuspendLayout();
        this.body.SuspendLayout();
        this.card.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
        this.SuspendLayout();
        //
        // topBar
        //
        this.topBar.BackColor = System.Drawing.Color.White;
        this.topBar.Controls.Add(this.lblTitle);
        this.topBar.Controls.Add(this.btnBack);
        this.topBar.Dock = System.Windows.Forms.DockStyle.Top;
        this.topBar.Location = new System.Drawing.Point(0, 0);
        this.topBar.Name = "topBar";
        this.topBar.Padding = new System.Windows.Forms.Padding(22, 14, 22, 10);
        this.topBar.Size = new System.Drawing.Size(1084, 66);
        this.topBar.TabIndex = 1;
        //
        // lblTitle
        //
        this.lblTitle.AutoSize = true;
        this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16.5F, System.Drawing.FontStyle.Bold);
        this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        this.lblTitle.Location = new System.Drawing.Point(22, 17);
        this.lblTitle.Name = "lblTitle";
        this.lblTitle.Size = new System.Drawing.Size(156, 30);
        this.lblTitle.TabIndex = 0;
        this.lblTitle.Text = "Detail Overview";
        this.lblTitle.UseMnemonic = false;
        //
        // btnBack
        //
        this.btnBack.BackColor = System.Drawing.Color.FromArgb(2, 132, 199);
        this.btnBack.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnBack.Dock = System.Windows.Forms.DockStyle.Right;
        this.btnBack.FlatAppearance.BorderSize = 0;
        this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnBack.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this.btnBack.ForeColor = System.Drawing.Color.White;
        this.btnBack.Location = new System.Drawing.Point(877, 14);
        this.btnBack.Name = "btnBack";
        this.btnBack.Size = new System.Drawing.Size(185, 42);
        this.btnBack.TabIndex = 1;
        this.btnBack.Text = "Back to Dashboard";
        this.btnBack.UseMnemonic = false;
        this.btnBack.UseVisualStyleBackColor = false;
        this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
        //
        // body
        //
        this.body.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
        this.body.Controls.Add(this.card);
        this.body.Dock = System.Windows.Forms.DockStyle.Fill;
        this.body.Location = new System.Drawing.Point(0, 66);
        this.body.Name = "body";
        this.body.Padding = new System.Windows.Forms.Padding(24);
        this.body.Size = new System.Drawing.Size(1084, 595);
        this.body.TabIndex = 0;
        //
        // card
        //
        this.card.BackColor = System.Drawing.Color.White;
        this.card.Controls.Add(this.grid);
        this.card.Dock = System.Windows.Forms.DockStyle.Fill;
        this.card.Location = new System.Drawing.Point(24, 24);
        this.card.Name = "card";
        this.card.Padding = new System.Windows.Forms.Padding(18);
        this.card.Size = new System.Drawing.Size(1036, 547);
        this.card.TabIndex = 0;
        //
        // grid
        //
        this.grid.Dock = System.Windows.Forms.DockStyle.Fill;
        this.grid.Location = new System.Drawing.Point(18, 18);
        this.grid.Name = "grid";
        this.grid.Size = new System.Drawing.Size(1000, 511);
        this.grid.TabIndex = 0;
        //
        // DrilldownPageForm
        //
        this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
        this.Controls.Add(this.body);
        this.Controls.Add(this.topBar);
        this.MinimumSize = new System.Drawing.Size(900, 500);
        this.Name = "DrilldownPageForm";
        this.Size = new System.Drawing.Size(1100, 700);
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "FuelFlow - Detail View";
        this.topBar.ResumeLayout(false);
        this.topBar.PerformLayout();
        this.body.ResumeLayout(false);
        this.card.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
        this.ResumeLayout(false);
    }

    #endregion
}


