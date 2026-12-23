#nullable enable
using System.Drawing;
using System.Windows.Forms;

namespace FuelManagementSystem.Forms;

partial class AdminDashboardForm
{
    private System.ComponentModel.IContainer? components = null;

    private Panel sidebar = null!; private Panel brandPanel = null!; private Label lblBrand = null!; private Label lblRole = null!;
    private Button btnOverview = null!; private Button btnInventory = null!; private Button btnOrders = null!;
    private Button btnPumps = null!; private Button btnRefills = null!; private Button btnReviews = null!; private Button btnLogout = null!;
    private Panel mainContainer = null!; private Panel topBar = null!; private Label _lblHeader = null!;
    private FlowLayoutPanel rightTop = null!; private Label lblOwner = null!; private ComboBox _cmbStation = null!;
    private Panel _contentPanel = null!;
    private TabControl tabControl = null!;

    // Tab 1: Overview
    private TabPage tabOverview = null!;
    private FlowLayoutPanel kpiFlow = null!;
    private Panel cardRev = null!; private Label lblRevTitle = null!; private Label lblRev = null!; private Panel barRev = null!;
    private Panel cardPend = null!; private Label lblPendTitle = null!; private Label lblPend = null!; private Panel barPend = null!;
    private Panel cardPump = null!; private Label lblPumpTitle = null!; private Label lblPump = null!; private Panel barPump = null!;
    private FlowLayoutPanel gaugeFlow = null!;
    private Panel cardOverviewGrid = null!; private Label lblSubOverview = null!; private DataGridView gridOverview = null!;

    // Tab 2: Fuel Tanks
    private TabPage tabInventory = null!;
    private Panel actionsInv = null!;
    private Button btnRefill = null!; private Button btnPrice = null!; private Button btnAddTank = null!; private Button btnDelTank = null!;
    private Panel cardInv = null!; private DataGridView gridInventory = null!;

    // Tab 3: Orders & Sales
    private TabPage tabOrders = null!;
    private Panel actionsOrders = null!;
    private Button btnDispense = null!; private Button btnCancelOrder = null!; private Button btnDelOrder = null!; private Button btnPos = null!;
    private Panel cardOrders = null!; private DataGridView gridOrders = null!;

    // Tab 4: Fuel Pumps
    private TabPage tabPumps = null!;
    private Panel actionsPumps = null!;
    private Button btnUpdatePumps = null!;
    private Panel cardPumps = null!; private DataGridView gridPumps = null!;

    // Tab 5: Refill History
    private TabPage tabRefills = null!;
    private Panel cardRefills = null!; private DataGridView gridRefills = null!;

    // Tab 6: Customer Reviews
    private TabPage tabReviews = null!;
    private FlowLayoutPanel kpiReviews = null!;
    private Panel cardAvg = null!; private Label lblAvgTitle = null!; private Label lblAvg = null!; private Panel barAvg = null!;
    private Panel cardCnt = null!; private Label lblCntTitle = null!; private Label lblCnt = null!; private Panel barCnt = null!;
    private Panel cardReviews = null!; private DataGridView gridReviews = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        sidebar = new Panel();
        btnReviews = new Button();
        btnRefills = new Button();
        btnPumps = new Button();
        btnOrders = new Button();
        btnInventory = new Button();
        btnOverview = new Button();
        brandPanel = new Panel();
        lblBrand = new Label();
        lblRole = new Label();
        btnLogout = new Button();
        mainContainer = new Panel();
        _contentPanel = new Panel();
        tabControl = new TabControl();
        tabOverview = new TabPage();
        cardOverviewGrid = new Panel();
        gridOverview = new DataGridView();
        lblSubOverview = new Label();
        gaugeFlow = new FlowLayoutPanel();
        kpiFlow = new FlowLayoutPanel();
        cardRev = new Panel();
        lblRevTitle = new Label();
        lblRev = new Label();
        barRev = new Panel();
        cardPend = new Panel();
        lblPendTitle = new Label();
        lblPend = new Label();
        barPend = new Panel();
        cardPump = new Panel();
        lblPumpTitle = new Label();
        lblPump = new Label();
        barPump = new Panel();
        tabInventory = new TabPage();
        cardInv = new Panel();
        gridInventory = new DataGridView();
        actionsInv = new Panel();
        btnRefill = new Button();
        btnPrice = new Button();
        btnAddTank = new Button();
        btnDelTank = new Button();
        tabOrders = new TabPage();
        cardOrders = new Panel();
        gridOrders = new DataGridView();
        actionsOrders = new Panel();
        btnDispense = new Button();
        btnCancelOrder = new Button();
        btnDelOrder = new Button();
        btnPos = new Button();
        tabPumps = new TabPage();
        cardPumps = new Panel();
        gridPumps = new DataGridView();
        actionsPumps = new Panel();
        btnUpdatePumps = new Button();
        tabRefills = new TabPage();
        cardRefills = new Panel();
        gridRefills = new DataGridView();
        tabReviews = new TabPage();
        cardReviews = new Panel();
        gridReviews = new DataGridView();
        kpiReviews = new FlowLayoutPanel();
        cardAvg = new Panel();
        lblAvgTitle = new Label();
        lblAvg = new Label();
        barAvg = new Panel();
        cardCnt = new Panel();
        lblCntTitle = new Label();
        lblCnt = new Label();
        barCnt = new Panel();
        topBar = new Panel();
        _lblHeader = new Label();
        rightTop = new FlowLayoutPanel();
        lblOwner = new Label();
        _cmbStation = new ComboBox();
        sidebar.SuspendLayout();
        brandPanel.SuspendLayout();
        mainContainer.SuspendLayout();
        _contentPanel.SuspendLayout();
        tabControl.SuspendLayout();
        tabOverview.SuspendLayout();
        cardOverviewGrid.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridOverview).BeginInit();
        kpiFlow.SuspendLayout();
        cardRev.SuspendLayout();
        cardPend.SuspendLayout();
        cardPump.SuspendLayout();
        tabInventory.SuspendLayout();
        cardInv.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridInventory).BeginInit();
        actionsInv.SuspendLayout();
        tabOrders.SuspendLayout();
        cardOrders.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridOrders).BeginInit();
        actionsOrders.SuspendLayout();
        tabPumps.SuspendLayout();
        cardPumps.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridPumps).BeginInit();
        actionsPumps.SuspendLayout();
        tabRefills.SuspendLayout();
        cardRefills.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridRefills).BeginInit();
        tabReviews.SuspendLayout();
        cardReviews.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridReviews).BeginInit();
        kpiReviews.SuspendLayout();
        cardAvg.SuspendLayout();
        cardCnt.SuspendLayout();
        topBar.SuspendLayout();
        rightTop.SuspendLayout();
        SuspendLayout();
        // 
        // sidebar
        // 
        sidebar.BackColor = Color.FromArgb(15, 23, 42);
        sidebar.Controls.Add(btnReviews);
        sidebar.Controls.Add(btnRefills);
        sidebar.Controls.Add(btnPumps);
        sidebar.Controls.Add(btnOrders);
        sidebar.Controls.Add(btnInventory);
        sidebar.Controls.Add(btnOverview);
        sidebar.Controls.Add(brandPanel);
        sidebar.Controls.Add(btnLogout);
        sidebar.Dock = DockStyle.Left;
        sidebar.Location = new Point(0, 0);
        sidebar.Name = "sidebar";
        sidebar.Size = new Size(215, 590);
        sidebar.TabIndex = 1;
        // 
        // btnReviews
        // 
        btnReviews.BackColor = Color.FromArgb(15, 23, 42);
        btnReviews.Cursor = Cursors.Hand;
        btnReviews.Dock = DockStyle.Top;
        btnReviews.FlatAppearance.BorderSize = 0;
        btnReviews.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 41, 59);
        btnReviews.FlatStyle = FlatStyle.Flat;
        btnReviews.Font = new Font("Segoe UI", 10F);
        btnReviews.ForeColor = Color.FromArgb(203, 213, 225);
        btnReviews.Location = new Point(0, 315);
        btnReviews.Name = "btnReviews";
        btnReviews.Padding = new Padding(20, 0, 0, 0);
        btnReviews.Size = new Size(235, 46);
        btnReviews.TabIndex = 0;
        btnReviews.Text = "  ★   Customer Reviews";
        btnReviews.TextAlign = ContentAlignment.MiddleLeft;
        btnReviews.UseVisualStyleBackColor = false;
        btnReviews.Click += btnReviews_Click;
        // 
        // btnRefills
        // 
        btnRefills.BackColor = Color.FromArgb(15, 23, 42);
        btnRefills.Cursor = Cursors.Hand;
        btnRefills.Dock = DockStyle.Top;
        btnRefills.FlatAppearance.BorderSize = 0;
        btnRefills.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 41, 59);
        btnRefills.FlatStyle = FlatStyle.Flat;
        btnRefills.Font = new Font("Segoe UI", 10F);
        btnRefills.ForeColor = Color.FromArgb(203, 213, 225);
        btnRefills.Location = new Point(0, 269);
        btnRefills.Name = "btnRefills";
        btnRefills.Padding = new Padding(20, 0, 0, 0);
        btnRefills.Size = new Size(235, 46);
        btnRefills.TabIndex = 1;
        btnRefills.Text = "  ▤   Refill History";
        btnRefills.TextAlign = ContentAlignment.MiddleLeft;
        btnRefills.UseVisualStyleBackColor = false;
        btnRefills.Click += btnRefills_Click;
        // 
        // btnPumps
        // 
        btnPumps.BackColor = Color.FromArgb(15, 23, 42);
        btnPumps.Cursor = Cursors.Hand;
        btnPumps.Dock = DockStyle.Top;
        btnPumps.FlatAppearance.BorderSize = 0;
        btnPumps.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 41, 59);
        btnPumps.FlatStyle = FlatStyle.Flat;
        btnPumps.Font = new Font("Segoe UI", 10F);
        btnPumps.ForeColor = Color.FromArgb(203, 213, 225);
        btnPumps.Location = new Point(0, 223);
        btnPumps.Name = "btnPumps";
        btnPumps.Padding = new Padding(20, 0, 0, 0);
        btnPumps.Size = new Size(235, 46);
        btnPumps.TabIndex = 2;
        btnPumps.Text = "  ⛽   Fuel Pumps";
        btnPumps.TextAlign = ContentAlignment.MiddleLeft;
        btnPumps.UseVisualStyleBackColor = false;
        btnPumps.Click += btnPumps_Click;
        // 
        // btnOrders
        // 
        btnOrders.BackColor = Color.FromArgb(15, 23, 42);
        btnOrders.Cursor = Cursors.Hand;
        btnOrders.Dock = DockStyle.Top;
        btnOrders.FlatAppearance.BorderSize = 0;
        btnOrders.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 41, 59);
        btnOrders.FlatStyle = FlatStyle.Flat;
        btnOrders.Font = new Font("Segoe UI", 10F);
        btnOrders.ForeColor = Color.FromArgb(203, 213, 225);
        btnOrders.Location = new Point(0, 177);
        btnOrders.Name = "btnOrders";
        btnOrders.Padding = new Padding(20, 0, 0, 0);
        btnOrders.Size = new Size(235, 46);
        btnOrders.TabIndex = 3;
        btnOrders.Text = "  ⚡   Orders & Sales";
        btnOrders.TextAlign = ContentAlignment.MiddleLeft;
        btnOrders.UseMnemonic = false;
        btnOrders.UseVisualStyleBackColor = false;
        btnOrders.Click += btnOrders_Click;
        // 
        // btnInventory
        // 
        btnInventory.BackColor = Color.FromArgb(15, 23, 42);
        btnInventory.Cursor = Cursors.Hand;
        btnInventory.Dock = DockStyle.Top;
        btnInventory.FlatAppearance.BorderSize = 0;
        btnInventory.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 41, 59);
        btnInventory.FlatStyle = FlatStyle.Flat;
        btnInventory.Font = new Font("Segoe UI", 10F);
        btnInventory.ForeColor = Color.FromArgb(203, 213, 225);
        btnInventory.Location = new Point(0, 131);
        btnInventory.Name = "btnInventory";
        btnInventory.Padding = new Padding(20, 0, 0, 0);
        btnInventory.Size = new Size(235, 46);
        btnInventory.TabIndex = 4;
        btnInventory.Text = "  ◈   Fuel Tanks & Stock";
        btnInventory.TextAlign = ContentAlignment.MiddleLeft;
        btnInventory.UseMnemonic = false;
        btnInventory.UseVisualStyleBackColor = false;
        btnInventory.Click += btnInventory_Click;
        // 
        // btnOverview
        // 
        btnOverview.BackColor = Color.FromArgb(15, 23, 42);
        btnOverview.Cursor = Cursors.Hand;
        btnOverview.Dock = DockStyle.Top;
        btnOverview.FlatAppearance.BorderSize = 0;
        btnOverview.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 41, 59);
        btnOverview.FlatStyle = FlatStyle.Flat;
        btnOverview.Font = new Font("Segoe UI", 10F);
        btnOverview.ForeColor = Color.FromArgb(203, 213, 225);
        btnOverview.Location = new Point(0, 85);
        btnOverview.Name = "btnOverview";
        btnOverview.Padding = new Padding(20, 0, 0, 0);
        btnOverview.Size = new Size(235, 46);
        btnOverview.TabIndex = 5;
        btnOverview.Text = "  ❖   Station Overview";
        btnOverview.TextAlign = ContentAlignment.MiddleLeft;
        btnOverview.UseVisualStyleBackColor = false;
        btnOverview.Click += btnOverview_Click;
        // 
        // brandPanel
        // 
        brandPanel.Controls.Add(lblBrand);
        brandPanel.Controls.Add(lblRole);
        brandPanel.Dock = DockStyle.Top;
        brandPanel.Location = new Point(0, 0);
        brandPanel.Name = "brandPanel";
        brandPanel.Padding = new Padding(18, 16, 10, 10);
        brandPanel.Size = new Size(235, 85);
        brandPanel.TabIndex = 6;
        // 
        // lblBrand
        // 
        lblBrand.AutoSize = true;
        lblBrand.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        lblBrand.ForeColor = Color.FromArgb(56, 189, 248);
        lblBrand.Location = new Point(18, 16);
        lblBrand.Name = "lblBrand";
        lblBrand.Size = new Size(123, 30);
        lblBrand.TabIndex = 0;
        lblBrand.Text = "FUELFLOW";
        // 
        // lblRole
        // 
        lblRole.AutoSize = true;
        lblRole.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        lblRole.ForeColor = Color.FromArgb(148, 163, 184);
        lblRole.Location = new Point(20, 48);
        lblRole.Name = "lblRole";
        lblRole.Size = new Size(100, 15);
        lblRole.TabIndex = 1;
        lblRole.Text = "STATION ADMIN";
        // 
        // btnLogout
        // 
        btnLogout.BackColor = Color.FromArgb(220, 38, 38);
        btnLogout.Cursor = Cursors.Hand;
        btnLogout.Dock = DockStyle.Bottom;
        btnLogout.FlatAppearance.BorderSize = 0;
        btnLogout.FlatStyle = FlatStyle.Flat;
        btnLogout.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnLogout.ForeColor = Color.White;
        btnLogout.Location = new Point(0, 703);
        btnLogout.Name = "btnLogout";
        btnLogout.Size = new Size(235, 38);
        btnLogout.TabIndex = 7;
        btnLogout.Text = "Sign Out";
        btnLogout.UseVisualStyleBackColor = false;
        btnLogout.Click += btnLogout_Click;
        // 
        // mainContainer
        // 
        mainContainer.Controls.Add(_contentPanel);
        mainContainer.Controls.Add(topBar);
        mainContainer.Dock = DockStyle.Fill;
        mainContainer.Location = new Point(235, 0);
        mainContainer.Name = "mainContainer";
        mainContainer.Size = new Size(1029, 741);
        mainContainer.TabIndex = 0;
        // 
        // _contentPanel
        // 
        _contentPanel.BackColor = Color.FromArgb(241, 245, 249);
        _contentPanel.Controls.Add(tabControl);
        _contentPanel.Dock = DockStyle.Fill;
        _contentPanel.Location = new Point(0, 64);
        _contentPanel.Name = "_contentPanel";
        _contentPanel.Padding = new Padding(12);
        _contentPanel.Size = new Size(1029, 677);
        _contentPanel.TabIndex = 0;
        // 
        // tabControl
        // 
        tabControl.Controls.Add(tabOverview);
        tabControl.Controls.Add(tabInventory);
        tabControl.Controls.Add(tabOrders);
        tabControl.Controls.Add(tabPumps);
        tabControl.Controls.Add(tabRefills);
        tabControl.Controls.Add(tabReviews);
        tabControl.Dock = DockStyle.Fill;
        tabControl.Location = new Point(18, 18);
        tabControl.Name = "tabControl";
        tabControl.SelectedIndex = 0;
        tabControl.Size = new Size(993, 641);
        tabControl.TabIndex = 0;
        // 
        // tabOverview
        // 
        tabOverview.BackColor = Color.FromArgb(241, 245, 249);
        tabOverview.Controls.Add(cardOverviewGrid);
        tabOverview.Controls.Add(gaugeFlow);
        tabOverview.Controls.Add(kpiFlow);
        tabOverview.Location = new Point(4, 24);
        tabOverview.Name = "tabOverview";
        tabOverview.Padding = new Padding(4);
        tabOverview.Size = new Size(985, 613);
        tabOverview.TabIndex = 0;
        tabOverview.Text = "Station Overview";
        // 
        // cardOverviewGrid
        // 
        cardOverviewGrid.BackColor = Color.White;
        cardOverviewGrid.Controls.Add(gridOverview);
        cardOverviewGrid.Controls.Add(lblSubOverview);
        cardOverviewGrid.Dock = DockStyle.Fill;
        cardOverviewGrid.Location = new Point(4, 240);
        cardOverviewGrid.Name = "cardOverviewGrid";
        cardOverviewGrid.Padding = new Padding(16);
        cardOverviewGrid.Size = new Size(977, 369);
        cardOverviewGrid.TabIndex = 0;
        // 
        // gridOverview
        // 
        gridOverview.Dock = DockStyle.Fill;
        gridOverview.Location = new Point(16, 48);
        gridOverview.Name = "gridOverview";
        gridOverview.Size = new Size(945, 305);
        gridOverview.TabIndex = 0;
        // 
        // lblSubOverview
        // 
        lblSubOverview.Dock = DockStyle.Top;
        lblSubOverview.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblSubOverview.ForeColor = Color.FromArgb(15, 23, 42);
        lblSubOverview.Location = new Point(16, 16);
        lblSubOverview.Name = "lblSubOverview";
        lblSubOverview.Size = new Size(945, 32);
        lblSubOverview.TabIndex = 1;
        lblSubOverview.Text = "Fuel Tank Inventory & Pricing Table";
        lblSubOverview.UseMnemonic = false;
        // 
        // gaugeFlow
        // 
        gaugeFlow.AutoScroll = true;
        gaugeFlow.Dock = DockStyle.Top;
        gaugeFlow.Location = new Point(4, 126);
        gaugeFlow.Name = "gaugeFlow";
        gaugeFlow.Size = new Size(977, 114);
        gaugeFlow.TabIndex = 1;
        // 
        // kpiFlow
        // 
        kpiFlow.Controls.Add(cardRev);
        kpiFlow.Controls.Add(cardPend);
        kpiFlow.Controls.Add(cardPump);
        kpiFlow.Dock = DockStyle.Top;
        kpiFlow.Location = new Point(4, 4);
        kpiFlow.Name = "kpiFlow";
        kpiFlow.Size = new Size(977, 122);
        kpiFlow.TabIndex = 2;
        // 
        // cardRev
        // 
        cardRev.BackColor = Color.White;
        cardRev.Controls.Add(lblRevTitle);
        cardRev.Controls.Add(lblRev);
        cardRev.Controls.Add(barRev);
        cardRev.Location = new Point(0, 0);
        cardRev.Margin = new Padding(0, 0, 16, 12);
        cardRev.Name = "cardRev";
        cardRev.Padding = new Padding(18, 14, 18, 14);
        cardRev.Size = new Size(216, 96);
        cardRev.TabIndex = 0;
        // 
        // lblRevTitle
        // 
        lblRevTitle.AutoSize = true;
        lblRevTitle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        lblRevTitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblRevTitle.Location = new Point(16, 16);
        lblRevTitle.Name = "lblRevTitle";
        lblRevTitle.Size = new Size(146, 15);
        lblRevTitle.TabIndex = 0;
        lblRevTitle.Text = "STATION REVENUE (BDT)";
        // 
        // lblRev
        // 
        lblRev.AutoSize = true;
        lblRev.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        lblRev.ForeColor = Color.FromArgb(15, 23, 42);
        lblRev.Location = new Point(14, 46);
        lblRev.Name = "lblRev";
        lblRev.Size = new Size(33, 37);
        lblRev.TabIndex = 1;
        lblRev.Text = "0";
        // 
        // barRev
        // 
        barRev.BackColor = Color.FromArgb(22, 163, 74); barRev.Visible = false;
        barRev.Location = new Point(16, 86);
        barRev.Name = "barRev";
        barRev.Size = new Size(44, 3); barRev.Visible = false; barRev.Size = new Size(44, 3); barRev.Visible = false;
        barRev.TabIndex = 2;
        // 
        // cardPend
        // 
        cardPend.BackColor = Color.White;
        cardPend.Controls.Add(lblPendTitle);
        cardPend.Controls.Add(lblPend);
        cardPend.Controls.Add(barPend);
        cardPend.Cursor = Cursors.Hand;
        cardPend.Location = new Point(232, 0);
        cardPend.Margin = new Padding(0, 0, 16, 12);
        cardPend.Name = "cardPend";
        cardPend.Padding = new Padding(18, 14, 18, 14);
        cardPend.Size = new Size(216, 96);
        cardPend.TabIndex = 1;
        cardPend.Click += cardPend_Click;
        // 
        // lblPendTitle
        // 
        lblPendTitle.AutoSize = true;
        lblPendTitle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        lblPendTitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblPendTitle.Location = new Point(16, 16);
        lblPendTitle.Name = "lblPendTitle";
        lblPendTitle.Size = new Size(110, 15);
        lblPendTitle.TabIndex = 0;
        lblPendTitle.Text = "PENDING ORDERS";
        lblPendTitle.Click += cardPend_Click;
        // 
        // lblPend
        // 
        lblPend.AutoSize = true;
        lblPend.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        lblPend.ForeColor = Color.FromArgb(15, 23, 42);
        lblPend.Location = new Point(14, 46);
        lblPend.Name = "lblPend";
        lblPend.Size = new Size(33, 37);
        lblPend.TabIndex = 1;
        lblPend.Text = "0";
        lblPend.Click += cardPend_Click;
        // 
        // barPend
        // 
        barPend.BackColor = Color.FromArgb(217, 119, 6); barPend.Visible = false;
        barPend.Location = new Point(16, 86);
        barPend.Name = "barPend";
        barPend.Size = new Size(44, 3); barPend.Visible = false; barPend.Size = new Size(44, 3); barPend.Visible = false;
        barPend.TabIndex = 2;
        // 
        // cardPump
        // 
        cardPump.BackColor = Color.White;
        cardPump.Controls.Add(lblPumpTitle);
        cardPump.Controls.Add(lblPump);
        cardPump.Controls.Add(barPump);
        cardPump.Cursor = Cursors.Hand;
        cardPump.Location = new Point(464, 0);
        cardPump.Margin = new Padding(0, 0, 16, 12);
        cardPump.Name = "cardPump";
        cardPump.Padding = new Padding(18, 14, 18, 14);
        cardPump.Size = new Size(216, 96);
        cardPump.TabIndex = 2;
        cardPump.Click += cardPump_Click;
        // 
        // lblPumpTitle
        // 
        lblPumpTitle.AutoSize = true;
        lblPumpTitle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        lblPumpTitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblPumpTitle.Location = new Point(16, 16);
        lblPumpTitle.Name = "lblPumpTitle";
        lblPumpTitle.Size = new Size(91, 15);
        lblPumpTitle.TabIndex = 0;
        lblPumpTitle.Text = "ACTIVE PUMPS";
        lblPumpTitle.Click += cardPump_Click;
        // 
        // lblPump
        // 
        lblPump.AutoSize = true;
        lblPump.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        lblPump.ForeColor = Color.FromArgb(15, 23, 42);
        lblPump.Location = new Point(14, 46);
        lblPump.Name = "lblPump";
        lblPump.Size = new Size(33, 37);
        lblPump.TabIndex = 1;
        lblPump.Text = "0";
        lblPump.Click += cardPump_Click;
        // 
        // barPump
        // 
        barPump.BackColor = Color.FromArgb(2, 132, 199); barPump.Visible = false;
        barPump.Location = new Point(16, 86);
        barPump.Name = "barPump";
        barPump.Size = new Size(44, 3); barPump.Visible = false; barPump.Size = new Size(44, 3); barPump.Visible = false;
        barPump.TabIndex = 2;
        // 
        // tabInventory
        // 
        tabInventory.BackColor = Color.FromArgb(241, 245, 249);
        tabInventory.Controls.Add(cardInv);
        tabInventory.Controls.Add(actionsInv);
        tabInventory.Location = new Point(4, 24);
        tabInventory.Name = "tabInventory";
        tabInventory.Padding = new Padding(4);
        tabInventory.Size = new Size(985, 613);
        tabInventory.TabIndex = 1;
        tabInventory.Text = "Fuel Tanks & Stock";
        // 
        // cardInv
        // 
        cardInv.BackColor = Color.White;
        cardInv.Controls.Add(gridInventory);
        cardInv.Dock = DockStyle.Fill;
        cardInv.Location = new Point(4, 56);
        cardInv.Name = "cardInv";
        cardInv.Padding = new Padding(16);
        cardInv.Size = new Size(977, 553);
        cardInv.TabIndex = 0;
        // 
        // gridInventory
        // 
        gridInventory.Dock = DockStyle.Fill;
        gridInventory.Location = new Point(16, 16);
        gridInventory.Name = "gridInventory";
        gridInventory.Size = new Size(945, 521);
        gridInventory.TabIndex = 0;
        // 
        // actionsInv
        // 
        actionsInv.Controls.Add(btnRefill);
        actionsInv.Controls.Add(btnPrice);
        actionsInv.Controls.Add(btnAddTank);
        actionsInv.Controls.Add(btnDelTank);
        actionsInv.Dock = DockStyle.Top;
        actionsInv.Location = new Point(4, 4);
        actionsInv.Name = "actionsInv";
        actionsInv.Size = new Size(977, 52);
        actionsInv.TabIndex = 1;
        // 
        // btnRefill
        // 
        btnRefill.BackColor = Color.FromArgb(22, 163, 74);
        btnRefill.Cursor = Cursors.Hand;
        btnRefill.FlatAppearance.BorderSize = 0;
        btnRefill.FlatStyle = FlatStyle.Flat;
        btnRefill.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnRefill.ForeColor = Color.White;
        btnRefill.Location = new Point(0, 0);
        btnRefill.Name = "btnRefill";
        btnRefill.Size = new Size(140, 36);
        btnRefill.TabIndex = 0;
        btnRefill.Text = "+ Refill Tank";
        btnRefill.UseVisualStyleBackColor = false;
        btnRefill.Click += btnRefill_Click;
        // 
        // btnPrice
        // 
        btnPrice.BackColor = Color.FromArgb(2, 132, 199);
        btnPrice.Cursor = Cursors.Hand;
        btnPrice.FlatAppearance.BorderSize = 0;
        btnPrice.FlatStyle = FlatStyle.Flat;
        btnPrice.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnPrice.ForeColor = Color.White;
        btnPrice.Location = new Point(150, 0);
        btnPrice.Name = "btnPrice";
        btnPrice.Size = new Size(155, 36);
        btnPrice.TabIndex = 1;
        btnPrice.Text = "Set Selling Price";
        btnPrice.UseVisualStyleBackColor = false;
        btnPrice.Click += btnPrice_Click;
        // 
        // btnAddTank
        // 
        btnAddTank.BackColor = Color.FromArgb(217, 119, 6);
        btnAddTank.Cursor = Cursors.Hand;
        btnAddTank.FlatAppearance.BorderSize = 0;
        btnAddTank.FlatStyle = FlatStyle.Flat;
        btnAddTank.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnAddTank.ForeColor = Color.White;
        btnAddTank.Location = new Point(315, 0);
        btnAddTank.Name = "btnAddTank";
        btnAddTank.Size = new Size(150, 36);
        btnAddTank.TabIndex = 2;
        btnAddTank.Text = "+ Add Fuel Tank";
        btnAddTank.UseVisualStyleBackColor = false;
        btnAddTank.Click += btnAddTank_Click;
        // 
        // btnDelTank
        // 
        btnDelTank.BackColor = Color.FromArgb(220, 38, 38);
        btnDelTank.Cursor = Cursors.Hand;
        btnDelTank.FlatAppearance.BorderSize = 0;
        btnDelTank.FlatStyle = FlatStyle.Flat;
        btnDelTank.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnDelTank.ForeColor = Color.White;
        btnDelTank.Location = new Point(475, 0);
        btnDelTank.Name = "btnDelTank";
        btnDelTank.Size = new Size(130, 36);
        btnDelTank.TabIndex = 3;
        btnDelTank.Text = "Delete Tank";
        btnDelTank.UseVisualStyleBackColor = false;
        btnDelTank.Click += btnDelTank_Click;
        // 
        // tabOrders
        // 
        tabOrders.BackColor = Color.FromArgb(241, 245, 249);
        tabOrders.Controls.Add(cardOrders);
        tabOrders.Controls.Add(actionsOrders);
        tabOrders.Location = new Point(4, 24);
        tabOrders.Name = "tabOrders";
        tabOrders.Padding = new Padding(4);
        tabOrders.Size = new Size(985, 613);
        tabOrders.TabIndex = 2;
        tabOrders.Text = "Orders & Sales";
        // 
        // cardOrders
        // 
        cardOrders.BackColor = Color.White;
        cardOrders.Controls.Add(gridOrders);
        cardOrders.Dock = DockStyle.Fill;
        cardOrders.Location = new Point(4, 56);
        cardOrders.Name = "cardOrders";
        cardOrders.Padding = new Padding(16);
        cardOrders.Size = new Size(977, 553);
        cardOrders.TabIndex = 0;
        // 
        // gridOrders
        // 
        gridOrders.Dock = DockStyle.Fill;
        gridOrders.Location = new Point(16, 16);
        gridOrders.Name = "gridOrders";
        gridOrders.Size = new Size(945, 521);
        gridOrders.TabIndex = 0;
        // 
        // actionsOrders
        // 
        actionsOrders.Controls.Add(btnDispense);
        actionsOrders.Controls.Add(btnCancelOrder);
        actionsOrders.Controls.Add(btnDelOrder);
        actionsOrders.Controls.Add(btnPos);
        actionsOrders.Dock = DockStyle.Top;
        actionsOrders.Location = new Point(4, 4);
        actionsOrders.Name = "actionsOrders";
        actionsOrders.Size = new Size(977, 52);
        actionsOrders.TabIndex = 1;
        // 
        // btnDispense
        // 
        btnDispense.BackColor = Color.FromArgb(22, 163, 74);
        btnDispense.Cursor = Cursors.Hand;
        btnDispense.FlatAppearance.BorderSize = 0;
        btnDispense.FlatStyle = FlatStyle.Flat;
        btnDispense.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnDispense.ForeColor = Color.White;
        btnDispense.Location = new Point(0, 0);
        btnDispense.Name = "btnDispense";
        btnDispense.Size = new Size(180, 36);
        btnDispense.TabIndex = 0;
        btnDispense.Text = "Dispense & Complete";
            btnDispense.UseMnemonic = false;
        btnDispense.UseVisualStyleBackColor = false;
        btnDispense.Click += btnDispense_Click;
        // 
        // btnCancelOrder
        // 
        btnCancelOrder.BackColor = Color.FromArgb(220, 38, 38);
        btnCancelOrder.Cursor = Cursors.Hand;
        btnCancelOrder.FlatAppearance.BorderSize = 0;
        btnCancelOrder.FlatStyle = FlatStyle.Flat;
        btnCancelOrder.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnCancelOrder.ForeColor = Color.White;
        btnCancelOrder.Location = new Point(190, 0);
        btnCancelOrder.Name = "btnCancelOrder";
        btnCancelOrder.Size = new Size(135, 36);
        btnCancelOrder.TabIndex = 1;
        btnCancelOrder.Text = "Cancel Order";
        btnCancelOrder.UseVisualStyleBackColor = false;
        btnCancelOrder.Click += btnCancelOrder_Click;
        // 
        // btnDelOrder
        // 
        btnDelOrder.BackColor = Color.FromArgb(100, 116, 139);
        btnDelOrder.Cursor = Cursors.Hand;
        btnDelOrder.FlatAppearance.BorderSize = 0;
        btnDelOrder.FlatStyle = FlatStyle.Flat;
        btnDelOrder.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnDelOrder.ForeColor = Color.White;
        btnDelOrder.Location = new Point(335, 0);
        btnDelOrder.Name = "btnDelOrder";
        btnDelOrder.Size = new Size(130, 36);
        btnDelOrder.TabIndex = 2;
        btnDelOrder.Text = "Delete Order";
        btnDelOrder.UseVisualStyleBackColor = false;
        btnDelOrder.Click += btnDelOrder_Click;
        // 
        // btnPos
        // 
        btnPos.BackColor = Color.FromArgb(2, 132, 199);
        btnPos.Cursor = Cursors.Hand;
        btnPos.FlatAppearance.BorderSize = 0;
        btnPos.FlatStyle = FlatStyle.Flat;
        btnPos.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnPos.ForeColor = Color.White;
        btnPos.Location = new Point(475, 0);
        btnPos.Name = "btnPos";
        btnPos.Size = new Size(175, 36);
        btnPos.TabIndex = 3;
        btnPos.Text = "+ Direct Station Sale";
        btnPos.UseVisualStyleBackColor = false;
        btnPos.Click += btnPos_Click;
        // 
        // tabPumps
        // 
        tabPumps.BackColor = Color.FromArgb(241, 245, 249);
        tabPumps.Controls.Add(cardPumps);
        tabPumps.Controls.Add(actionsPumps);
        tabPumps.Location = new Point(4, 24);
        tabPumps.Name = "tabPumps";
        tabPumps.Padding = new Padding(4);
        tabPumps.Size = new Size(985, 613);
        tabPumps.TabIndex = 3;
        tabPumps.Text = "Fuel Pumps";
        // 
        // cardPumps
        // 
        cardPumps.BackColor = Color.White;
        cardPumps.Controls.Add(gridPumps);
        cardPumps.Dock = DockStyle.Fill;
        cardPumps.Location = new Point(4, 56);
        cardPumps.Name = "cardPumps";
        cardPumps.Padding = new Padding(16);
        cardPumps.Size = new Size(977, 553);
        cardPumps.TabIndex = 0;
        // 
        // gridPumps
        // 
        gridPumps.Dock = DockStyle.Fill;
        gridPumps.Location = new Point(16, 16);
        gridPumps.Name = "gridPumps";
        gridPumps.Size = new Size(945, 521);
        gridPumps.TabIndex = 0;
        // 
        // actionsPumps
        // 
        actionsPumps.Controls.Add(btnUpdatePumps);
        actionsPumps.Dock = DockStyle.Top;
        actionsPumps.Location = new Point(4, 4);
        actionsPumps.Name = "actionsPumps";
        actionsPumps.Size = new Size(977, 52);
        actionsPumps.TabIndex = 1;
        // 
        // btnUpdatePumps
        // 
        btnUpdatePumps.BackColor = Color.FromArgb(2, 132, 199);
        btnUpdatePumps.Cursor = Cursors.Hand;
        btnUpdatePumps.FlatAppearance.BorderSize = 0;
        btnUpdatePumps.FlatStyle = FlatStyle.Flat;
        btnUpdatePumps.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnUpdatePumps.ForeColor = Color.White;
        btnUpdatePumps.Location = new Point(0, 0);
        btnUpdatePumps.Name = "btnUpdatePumps";
        btnUpdatePumps.Size = new Size(145, 36);
        btnUpdatePumps.TabIndex = 0;
        btnUpdatePumps.Text = "Update Pumps";
        btnUpdatePumps.UseVisualStyleBackColor = false;
        btnUpdatePumps.Click += btnUpdatePumps_Click;
        // 
        // tabRefills
        // 
        tabRefills.BackColor = Color.FromArgb(241, 245, 249);
        tabRefills.Controls.Add(cardRefills);
        tabRefills.Location = new Point(4, 24);
        tabRefills.Name = "tabRefills";
        tabRefills.Padding = new Padding(4);
        tabRefills.Size = new Size(985, 613);
        tabRefills.TabIndex = 4;
        tabRefills.Text = "Refill History";
        // 
        // cardRefills
        // 
        cardRefills.BackColor = Color.White;
        cardRefills.Controls.Add(gridRefills);
        cardRefills.Dock = DockStyle.Fill;
        cardRefills.Location = new Point(4, 4);
        cardRefills.Name = "cardRefills";
        cardRefills.Padding = new Padding(16);
        cardRefills.Size = new Size(977, 605);
        cardRefills.TabIndex = 0;
        // 
        // gridRefills
        // 
        gridRefills.Dock = DockStyle.Fill;
        gridRefills.Location = new Point(16, 16);
        gridRefills.Name = "gridRefills";
        gridRefills.Size = new Size(945, 573);
        gridRefills.TabIndex = 0;
        // 
        // tabReviews
        // 
        tabReviews.BackColor = Color.FromArgb(241, 245, 249);
        tabReviews.Controls.Add(cardReviews);
        tabReviews.Controls.Add(kpiReviews);
        tabReviews.Location = new Point(4, 24);
        tabReviews.Name = "tabReviews";
        tabReviews.Padding = new Padding(4);
        tabReviews.Size = new Size(985, 613);
        tabReviews.TabIndex = 5;
        tabReviews.Text = "Customer Reviews";
        // 
        // cardReviews
        // 
        cardReviews.BackColor = Color.White;
        cardReviews.Controls.Add(gridReviews);
        cardReviews.Dock = DockStyle.Fill;
        cardReviews.Location = new Point(4, 126);
        cardReviews.Name = "cardReviews";
        cardReviews.Padding = new Padding(16);
        cardReviews.Size = new Size(977, 483);
        cardReviews.TabIndex = 0;
        // 
        // gridReviews
        // 
        gridReviews.Dock = DockStyle.Fill;
        gridReviews.Location = new Point(16, 16);
        gridReviews.Name = "gridReviews";
        gridReviews.Size = new Size(945, 451);
        gridReviews.TabIndex = 0;
        // 
        // kpiReviews
        // 
        kpiReviews.Controls.Add(cardAvg);
        kpiReviews.Controls.Add(cardCnt);
        kpiReviews.Dock = DockStyle.Top;
        kpiReviews.Location = new Point(4, 4);
        kpiReviews.Name = "kpiReviews";
        kpiReviews.Size = new Size(977, 122);
        kpiReviews.TabIndex = 1;
        // 
        // cardAvg
        // 
        cardAvg.BackColor = Color.White;
        cardAvg.Controls.Add(lblAvgTitle);
        cardAvg.Controls.Add(lblAvg);
        cardAvg.Controls.Add(barAvg);
        cardAvg.Location = new Point(0, 0);
        cardAvg.Margin = new Padding(0, 0, 16, 12);
        cardAvg.Name = "cardAvg";
        cardAvg.Padding = new Padding(18, 14, 18, 14);
        cardAvg.Size = new Size(216, 96);
        cardAvg.TabIndex = 0;
        // 
        // lblAvgTitle
        // 
        lblAvgTitle.AutoSize = true;
        lblAvgTitle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        lblAvgTitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblAvgTitle.Location = new Point(16, 16);
        lblAvgTitle.Name = "lblAvgTitle";
        lblAvgTitle.Size = new Size(106, 15);
        lblAvgTitle.TabIndex = 0;
        lblAvgTitle.Text = "AVERAGE RATING";
        // 
        // lblAvg
        // 
        lblAvg.AutoSize = true;
        lblAvg.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        lblAvg.ForeColor = Color.FromArgb(15, 23, 42);
        lblAvg.Location = new Point(14, 46);
        lblAvg.Name = "lblAvg";
        lblAvg.Size = new Size(33, 37);
        lblAvg.TabIndex = 1;
        lblAvg.Text = "0";
        // 
        // barAvg
        // 
        barAvg.BackColor = Color.FromArgb(217, 119, 6); barAvg.Visible = false;
        barAvg.Location = new Point(16, 86);
        barAvg.Name = "barAvg";
        barAvg.Size = new Size(44, 3); barAvg.Visible = false; barAvg.Size = new Size(44, 3); barAvg.Visible = false;
        barAvg.TabIndex = 2;
        // 
        // cardCnt
        // 
        cardCnt.BackColor = Color.White;
        cardCnt.Controls.Add(lblCntTitle);
        cardCnt.Controls.Add(lblCnt);
        cardCnt.Controls.Add(barCnt);
        cardCnt.Location = new Point(232, 0);
        cardCnt.Margin = new Padding(0, 0, 16, 12);
        cardCnt.Name = "cardCnt";
        cardCnt.Padding = new Padding(18, 14, 18, 14);
        cardCnt.Size = new Size(216, 96);
        cardCnt.TabIndex = 1;
        // 
        // lblCntTitle
        // 
        lblCntTitle.AutoSize = true;
        lblCntTitle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        lblCntTitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblCntTitle.Location = new Point(16, 16);
        lblCntTitle.Name = "lblCntTitle";
        lblCntTitle.Size = new Size(97, 15);
        lblCntTitle.TabIndex = 0;
        lblCntTitle.Text = "TOTAL REVIEWS";
        // 
        // lblCnt
        // 
        lblCnt.AutoSize = true;
        lblCnt.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        lblCnt.ForeColor = Color.FromArgb(15, 23, 42);
        lblCnt.Location = new Point(14, 46);
        lblCnt.Name = "lblCnt";
        lblCnt.Size = new Size(33, 37);
        lblCnt.TabIndex = 1;
        lblCnt.Text = "0";
        // 
        // barCnt
        // 
        barCnt.BackColor = Color.FromArgb(2, 132, 199); barCnt.Visible = false;
        barCnt.Location = new Point(16, 86);
        barCnt.Name = "barCnt";
        barCnt.Size = new Size(44, 3); barCnt.Visible = false; barCnt.Size = new Size(44, 3); barCnt.Visible = false;
        barCnt.TabIndex = 2;
        // 
        // topBar
        // 
        topBar.BackColor = Color.White;
        topBar.Controls.Add(_lblHeader);
        topBar.Controls.Add(rightTop);
        topBar.Dock = DockStyle.Top;
        topBar.Location = new Point(0, 0);
        topBar.Name = "topBar";
        topBar.Padding = new Padding(24, 14, 24, 12);
        topBar.Size = new Size(1029, 64);
        topBar.TabIndex = 1;
        // 
        // _lblHeader
        // 
        _lblHeader.AutoSize = true;
        _lblHeader.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        _lblHeader.ForeColor = Color.FromArgb(15, 23, 42);
        _lblHeader.Location = new Point(24, 16);
        _lblHeader.Name = "_lblHeader";
        _lblHeader.Size = new Size(191, 30);
        _lblHeader.TabIndex = 0;
        _lblHeader.Text = "Station Overview";
        _lblHeader.UseMnemonic = false;
        // 
        // rightTop
        // 
        rightTop.Controls.Add(lblOwner);
        rightTop.Controls.Add(_cmbStation);
        rightTop.Dock = DockStyle.Right;
        rightTop.FlowDirection = FlowDirection.RightToLeft;
        rightTop.Location = new Point(425, 14);
        rightTop.Name = "rightTop";
        rightTop.Padding = new Padding(0, 6, 0, 0);
        rightTop.Size = new Size(580, 38);
        rightTop.TabIndex = 1;
        rightTop.WrapContents = false;
        // 
        // lblOwner
        // 
        lblOwner.AutoSize = true;
        lblOwner.Font = new Font("Segoe UI", 10F);
        lblOwner.ForeColor = Color.FromArgb(100, 116, 139);
        lblOwner.Location = new Point(512, 6);
        lblOwner.Name = "lblOwner";
        lblOwner.Padding = new Padding(12, 6, 0, 0);
        lblOwner.Size = new Size(65, 25);
        lblOwner.TabIndex = 0;
        lblOwner.Text = "Owner:";
        // 
        // _cmbStation
        // 
        _cmbStation.DropDownStyle = ComboBoxStyle.DropDownList;
        _cmbStation.Font = new Font("Segoe UI", 10F);
        _cmbStation.Location = new Point(266, 9);
        _cmbStation.Name = "_cmbStation";
        _cmbStation.Size = new Size(240, 25);
        _cmbStation.TabIndex = 1;
        _cmbStation.SelectedIndexChanged += cmbStation_SelectedIndexChanged;
        // 
        // AdminDashboardForm
        // 
        BackColor = Color.FromArgb(241, 245, 249);
        ClientSize = new Size(1080, 590);
        Controls.Add(mainContainer);
        Controls.Add(sidebar);
        MinimumSize = new Size(960, 540);
        Name = "AdminDashboardForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "FuelFlow - Station Admin Portal";
        sidebar.ResumeLayout(false);
        brandPanel.ResumeLayout(false);
        brandPanel.PerformLayout();
        mainContainer.ResumeLayout(false);
        _contentPanel.ResumeLayout(false);
        tabControl.ResumeLayout(false);
        tabOverview.ResumeLayout(false);
        cardOverviewGrid.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)gridOverview).EndInit();
        kpiFlow.ResumeLayout(false);
        cardRev.ResumeLayout(false);
        cardRev.PerformLayout();
        cardPend.ResumeLayout(false);
        cardPend.PerformLayout();
        cardPump.ResumeLayout(false);
        cardPump.PerformLayout();
        tabInventory.ResumeLayout(false);
        cardInv.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)gridInventory).EndInit();
        actionsInv.ResumeLayout(false);
        tabOrders.ResumeLayout(false);
        cardOrders.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)gridOrders).EndInit();
        actionsOrders.ResumeLayout(false);
        tabPumps.ResumeLayout(false);
        cardPumps.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)gridPumps).EndInit();
        actionsPumps.ResumeLayout(false);
        tabRefills.ResumeLayout(false);
        cardRefills.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)gridRefills).EndInit();
        tabReviews.ResumeLayout(false);
        cardReviews.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)gridReviews).EndInit();
        kpiReviews.ResumeLayout(false);
        cardAvg.ResumeLayout(false);
        cardAvg.PerformLayout();
        cardCnt.ResumeLayout(false);
        cardCnt.PerformLayout();
        topBar.ResumeLayout(false);
        topBar.PerformLayout();
        rightTop.ResumeLayout(false);
        rightTop.PerformLayout();
        ResumeLayout(false);
    }
}





