#nullable enable
using System.Drawing;
using System.Windows.Forms;

namespace FuelManagementSystem.Forms;

partial class SuperAdminDashboardForm
{
    private System.ComponentModel.IContainer? components = null;

    private Panel sidebar = null!;
    private Panel brandPanel = null!;
    private Label lblBrand = null!;
    private Label lblRole = null!;
    private Button btnOverview = null!;
    private Button btnStations = null!;
    private Button btnUsers = null!;
    private Button btnFuels = null!;
    private Button btnLogout = null!;
    private Panel mainContainer = null!;
    private Panel topBar = null!;
    private Label _lblHeader = null!;
    private Label lblUser = null!;
    private Panel _contentPanel = null!;
    private TabControl tabControl = null!;

    // Tab 1: System Overview
    private TabPage tabOverview = null!;
    private FlowLayoutPanel kpiFlow = null!;
    private Panel cardStn = null!; private Label lblStnTitle = null!; private Label lblStn = null!; private Panel barStn = null!;
    private Panel cardAdm = null!; private Label lblAdmTitle = null!; private Label lblAdm = null!; private Panel barAdm = null!;
    private Panel cardCust = null!; private Label lblCustTitle = null!; private Label lblCust = null!; private Panel barCust = null!;
    private Panel cardRev = null!; private Label lblRevTitle = null!; private Label lblRev = null!; private Panel barRev = null!;
    private Panel cardAlerts = null!; private Label lblA = null!; private DataGridView gridAlerts = null!;
    private Panel spacerOverview = null!;
    private Panel cardOrders = null!; private Label lblO = null!; private DataGridView gridOrders = null!;

    // Tab 2: Gas Stations
    private TabPage tabStations = null!;
    private Panel actionsStations = null!;
    private Button btnAddStation = null!;
    private Button btnEditStation = null!;
    private Button btnDeleteStation = null!;
    private Panel cardStations = null!;
    private DataGridView gridStations = null!;

    // Tab 3: Admins & Users
    private TabPage tabUsers = null!;
    private Panel actionsUsers = null!;
    private Button btnAddAdmin = null!;
    private Button btnEditUser = null!;
    private Button btnDelUser = null!;
    private Button btnToggleUser = null!;
    private Panel cardUsers = null!;
    private DataGridView gridUsers = null!;

    // Tab 4: Fuel Catalog
    private TabPage tabFuels = null!;
    private Panel actionsFuels = null!;
    private Button btnAddFuel = null!;
    private Button btnEditFuel = null!;
    private Button btnDelFuel = null!;
    private Panel cardFuels = null!;
    private DataGridView gridFuels = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        sidebar = new Panel();
        btnFuels = new Button();
        btnUsers = new Button();
        btnStations = new Button();
        btnOverview = new Button();
        brandPanel = new Panel();
        lblBrand = new Label();
        lblRole = new Label();
        btnLogout = new Button();
        mainContainer = new Panel();
        _contentPanel = new Panel();
        tabControl = new TabControl();
        tabOverview = new TabPage();
        cardOrders = new Panel();
        gridOrders = new DataGridView();
        lblO = new Label();
        spacerOverview = new Panel();
        cardAlerts = new Panel();
        gridAlerts = new DataGridView();
        lblA = new Label();
        kpiFlow = new FlowLayoutPanel();
        cardStn = new Panel();
        lblStnTitle = new Label();
        lblStn = new Label();
        barStn = new Panel();
        cardAdm = new Panel();
        lblAdmTitle = new Label();
        lblAdm = new Label();
        barAdm = new Panel();
        cardCust = new Panel();
        lblCustTitle = new Label();
        lblCust = new Label();
        barCust = new Panel();
        cardRev = new Panel();
        lblRevTitle = new Label();
        lblRev = new Label();
        barRev = new Panel();
        tabStations = new TabPage();
        cardStations = new Panel();
        gridStations = new DataGridView();
        actionsStations = new Panel();
        btnAddStation = new Button();
        btnEditStation = new Button();
        btnDeleteStation = new Button();
        tabUsers = new TabPage();
        cardUsers = new Panel();
        gridUsers = new DataGridView();
        actionsUsers = new Panel();
        btnAddAdmin = new Button();
        btnEditUser = new Button();
        btnDelUser = new Button();
        btnToggleUser = new Button();
        tabFuels = new TabPage();
        cardFuels = new Panel();
        gridFuels = new DataGridView();
        actionsFuels = new Panel();
        btnAddFuel = new Button();
        btnEditFuel = new Button();
        btnDelFuel = new Button();
        topBar = new Panel();
        _lblHeader = new Label();
        lblUser = new Label();
        sidebar.SuspendLayout();
        brandPanel.SuspendLayout();
        mainContainer.SuspendLayout();
        _contentPanel.SuspendLayout();
        tabControl.SuspendLayout();
        tabOverview.SuspendLayout();
        cardOrders.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridOrders).BeginInit();
        cardAlerts.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridAlerts).BeginInit();
        kpiFlow.SuspendLayout();
        cardStn.SuspendLayout();
        cardAdm.SuspendLayout();
        cardCust.SuspendLayout();
        cardRev.SuspendLayout();
        tabStations.SuspendLayout();
        cardStations.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridStations).BeginInit();
        actionsStations.SuspendLayout();
        tabUsers.SuspendLayout();
        cardUsers.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridUsers).BeginInit();
        actionsUsers.SuspendLayout();
        tabFuels.SuspendLayout();
        cardFuels.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridFuels).BeginInit();
        actionsFuels.SuspendLayout();
        topBar.SuspendLayout();
        SuspendLayout();
        // 
        // sidebar
        // 
        sidebar.BackColor = Color.FromArgb(15, 23, 42);
        sidebar.Controls.Add(btnFuels);
        sidebar.Controls.Add(btnUsers);
        sidebar.Controls.Add(btnStations);
        sidebar.Controls.Add(btnOverview);
        sidebar.Controls.Add(brandPanel);
        sidebar.Controls.Add(btnLogout);
        sidebar.Dock = DockStyle.Left;
        sidebar.Location = new Point(0, 0);
        sidebar.Name = "sidebar";
        sidebar.Size = new Size(215, 590);
        sidebar.TabIndex = 1;
        // 
        // btnFuels
        // 
        btnFuels.BackColor = Color.FromArgb(15, 23, 42);
        btnFuels.Cursor = Cursors.Hand;
        btnFuels.Dock = DockStyle.Top;
        btnFuels.FlatAppearance.BorderSize = 0;
        btnFuels.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 41, 59);
        btnFuels.FlatStyle = FlatStyle.Flat;
        btnFuels.Font = new Font("Segoe UI", 10F);
        btnFuels.ForeColor = Color.FromArgb(203, 213, 225);
        btnFuels.Location = new Point(0, 223);
        btnFuels.Name = "btnFuels";
        btnFuels.Padding = new Padding(20, 0, 0, 0);
        btnFuels.Size = new Size(215, 46);
        btnFuels.TabIndex = 0;
        btnFuels.Text = "  ▣   Fuel Catalog";
        btnFuels.TextAlign = ContentAlignment.MiddleLeft;
        btnFuels.UseVisualStyleBackColor = false;
        btnFuels.Click += btnFuels_Click;
        // 
        // btnUsers
        // 
        btnUsers.BackColor = Color.FromArgb(15, 23, 42);
        btnUsers.Cursor = Cursors.Hand;
        btnUsers.Dock = DockStyle.Top;
        btnUsers.FlatAppearance.BorderSize = 0;
        btnUsers.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 41, 59);
        btnUsers.FlatStyle = FlatStyle.Flat;
        btnUsers.Font = new Font("Segoe UI", 10F);
        btnUsers.ForeColor = Color.FromArgb(203, 213, 225);
        btnUsers.Location = new Point(0, 177);
        btnUsers.Name = "btnUsers";
        btnUsers.Padding = new Padding(20, 0, 0, 0);
        btnUsers.Size = new Size(215, 46);
        btnUsers.TabIndex = 1;
        btnUsers.Text = "  ◉   Admins & Users";
        btnUsers.TextAlign = ContentAlignment.MiddleLeft;
        btnUsers.UseMnemonic = false;
        btnUsers.UseVisualStyleBackColor = false;
        btnUsers.Click += btnUsers_Click;
        // 
        // btnStations
        // 
        btnStations.BackColor = Color.FromArgb(15, 23, 42);
        btnStations.Cursor = Cursors.Hand;
        btnStations.Dock = DockStyle.Top;
        btnStations.FlatAppearance.BorderSize = 0;
        btnStations.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 41, 59);
        btnStations.FlatStyle = FlatStyle.Flat;
        btnStations.Font = new Font("Segoe UI", 10F);
        btnStations.ForeColor = Color.FromArgb(203, 213, 225);
        btnStations.Location = new Point(0, 131);
        btnStations.Name = "btnStations";
        btnStations.Padding = new Padding(20, 0, 0, 0);
        btnStations.Size = new Size(215, 46);
        btnStations.TabIndex = 2;
        btnStations.Text = "  ◈   Gas Stations";
        btnStations.TextAlign = ContentAlignment.MiddleLeft;
        btnStations.UseVisualStyleBackColor = false;
        btnStations.Click += btnStations_Click;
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
        btnOverview.Size = new Size(215, 46);
        btnOverview.TabIndex = 3;
        btnOverview.Text = "  ❖   System Overview";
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
        brandPanel.Size = new Size(215, 85);
        brandPanel.TabIndex = 4;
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
        lblRole.Size = new Size(96, 15);
        lblRole.TabIndex = 1;
        lblRole.Text = "SYSTEM ADMIN";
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
        btnLogout.Location = new Point(0, 552);
        btnLogout.Name = "btnLogout";
        btnLogout.Size = new Size(215, 38);
        btnLogout.TabIndex = 5;
        btnLogout.Text = "Sign Out";
        btnLogout.UseVisualStyleBackColor = false;
        btnLogout.Click += btnLogout_Click;
        // 
        // mainContainer
        // 
        mainContainer.Controls.Add(_contentPanel);
        mainContainer.Controls.Add(topBar);
        mainContainer.Dock = DockStyle.Fill;
        mainContainer.Location = new Point(215, 0);
        mainContainer.Name = "mainContainer";
        mainContainer.Size = new Size(865, 590);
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
        _contentPanel.Size = new Size(865, 526);
        _contentPanel.TabIndex = 0;
        // 
        // tabControl
        // 
        tabControl.Controls.Add(tabOverview);
        tabControl.Controls.Add(tabStations);
        tabControl.Controls.Add(tabUsers);
        tabControl.Controls.Add(tabFuels);
        tabControl.Dock = DockStyle.Fill;
        tabControl.Location = new Point(12, 12);
        tabControl.Name = "tabControl";
        tabControl.SelectedIndex = 0;
        tabControl.Size = new Size(841, 502);
        tabControl.TabIndex = 0;
        // 
        // tabOverview
        // 
        tabOverview.BackColor = Color.FromArgb(241, 245, 249);
        tabOverview.Controls.Add(cardOrders);
        tabOverview.Controls.Add(spacerOverview);
        tabOverview.Controls.Add(cardAlerts);
        tabOverview.Controls.Add(kpiFlow);
        tabOverview.Location = new Point(4, 24);
        tabOverview.Name = "tabOverview";
        tabOverview.Padding = new Padding(4);
        tabOverview.Size = new Size(833, 474);
        tabOverview.TabIndex = 0;
        tabOverview.Text = "System Overview";
        // 
        // cardOrders
        // 
        cardOrders.BackColor = Color.White;
        cardOrders.Controls.Add(gridOrders);
        cardOrders.Controls.Add(lblO);
        cardOrders.Dock = DockStyle.Fill;
        cardOrders.Location = new Point(4, 245);
        cardOrders.Name = "cardOrders";
        cardOrders.Padding = new Padding(16);
        cardOrders.Size = new Size(825, 225);
        cardOrders.TabIndex = 0;
        // 
        // gridOrders
        // 
        gridOrders.Dock = DockStyle.Fill;
        gridOrders.Location = new Point(16, 44);
        gridOrders.Name = "gridOrders";
        gridOrders.Size = new Size(793, 165);
        gridOrders.TabIndex = 0;
        // 
        // lblO
        // 
        lblO.Dock = DockStyle.Top;
        lblO.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblO.ForeColor = Color.FromArgb(15, 23, 42);
        lblO.Location = new Point(16, 16);
        lblO.Name = "lblO";
        lblO.Size = new Size(793, 28);
        lblO.TabIndex = 1;
        lblO.Text = "Recent System-Wide Fuel Orders";
        // 
        // spacerOverview
        // 
        spacerOverview.BackColor = Color.FromArgb(241, 245, 249);
        spacerOverview.Dock = DockStyle.Top;
        spacerOverview.Location = new Point(4, 233);
        spacerOverview.Name = "spacerOverview";
        spacerOverview.Size = new Size(825, 12);
        spacerOverview.TabIndex = 1;
        // 
        // cardAlerts
        // 
        cardAlerts.BackColor = Color.White;
        cardAlerts.Controls.Add(gridAlerts);
        cardAlerts.Controls.Add(lblA);
        cardAlerts.Dock = DockStyle.Top;
        cardAlerts.Location = new Point(4, 108);
        cardAlerts.Name = "cardAlerts";
        cardAlerts.Padding = new Padding(12);
        cardAlerts.Size = new Size(825, 125);
        cardAlerts.TabIndex = 2;
        // 
        // gridAlerts
        // 
        gridAlerts.Dock = DockStyle.Fill;
        gridAlerts.Location = new Point(12, 40);
        gridAlerts.Name = "gridAlerts";
        gridAlerts.Size = new Size(801, 73);
        gridAlerts.TabIndex = 0;
        // 
        // lblA
        // 
        lblA.Dock = DockStyle.Top;
        lblA.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblA.ForeColor = Color.FromArgb(220, 38, 38);
        lblA.Location = new Point(12, 12);
        lblA.Name = "lblA";
        lblA.Size = new Size(801, 28);
        lblA.TabIndex = 1;
        lblA.Text = "Low Stock Tank Alerts Across All Stations";
        // 
        // kpiFlow
        // 
        kpiFlow.Controls.Add(cardStn);
        kpiFlow.Controls.Add(cardAdm);
        kpiFlow.Controls.Add(cardCust);
        kpiFlow.Controls.Add(cardRev);
        kpiFlow.Dock = DockStyle.Top;
        kpiFlow.Location = new Point(4, 4);
        kpiFlow.Name = "kpiFlow";
        kpiFlow.Size = new Size(825, 104);
        kpiFlow.TabIndex = 3;
        // 
        // cardStn
        // 
        cardStn.BackColor = Color.White;
        cardStn.Controls.Add(lblStnTitle);
        cardStn.Controls.Add(lblStn);
        cardStn.Controls.Add(barStn);
        cardStn.Cursor = Cursors.Hand;
        cardStn.Location = new Point(0, 0);
        cardStn.Margin = new Padding(0, 0, 10, 8);
        cardStn.Name = "cardStn";
        cardStn.Padding = new Padding(14, 10, 14, 10);
        cardStn.Size = new Size(188, 96);
        cardStn.TabIndex = 0;
        cardStn.Click += cardStn_Click;
        // 
        // lblStnTitle
        // 
        lblStnTitle.AutoSize = true;
        lblStnTitle.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
        lblStnTitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblStnTitle.Location = new Point(12, 12);
        lblStnTitle.Name = "lblStnTitle";
        lblStnTitle.Size = new Size(97, 13);
        lblStnTitle.TabIndex = 0;
        lblStnTitle.Text = "ACTIVE STATIONS";
        lblStnTitle.Click += cardStn_Click;
        // 
        // lblStn
        // 
        lblStn.AutoSize = true;
        lblStn.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        lblStn.ForeColor = Color.FromArgb(15, 23, 42);
        lblStn.Location = new Point(12, 44);
        lblStn.Name = "lblStn";
        lblStn.Size = new Size(28, 32);
        lblStn.TabIndex = 1;
        lblStn.Text = "0";
        lblStn.Click += cardStn_Click;
        // 
        // barStn
        // 
        barStn.BackColor = Color.FromArgb(2, 132, 199);
        barStn.Location = new Point(12, 86);
        barStn.Name = "barStn";
        barStn.Size = new Size(40, 3);
        barStn.TabIndex = 2;
        barStn.Visible = false;
        // 
        // cardAdm
        // 
        cardAdm.BackColor = Color.White;
        cardAdm.Controls.Add(lblAdmTitle);
        cardAdm.Controls.Add(lblAdm);
        cardAdm.Controls.Add(barAdm);
        cardAdm.Cursor = Cursors.Hand;
        cardAdm.Location = new Point(198, 0);
        cardAdm.Margin = new Padding(0, 0, 10, 8);
        cardAdm.Name = "cardAdm";
        cardAdm.Padding = new Padding(14, 10, 14, 10);
        cardAdm.Size = new Size(188, 96);
        cardAdm.TabIndex = 1;
        cardAdm.Click += cardAdm_Click;
        // 
        // lblAdmTitle
        // 
        lblAdmTitle.AutoSize = true;
        lblAdmTitle.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
        lblAdmTitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblAdmTitle.Location = new Point(12, 12);
        lblAdmTitle.Name = "lblAdmTitle";
        lblAdmTitle.Size = new Size(99, 13);
        lblAdmTitle.TabIndex = 0;
        lblAdmTitle.Text = "STATION ADMINS";
        lblAdmTitle.Click += cardAdm_Click;
        // 
        // lblAdm
        // 
        lblAdm.AutoSize = true;
        lblAdm.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        lblAdm.ForeColor = Color.FromArgb(15, 23, 42);
        lblAdm.Location = new Point(12, 44);
        lblAdm.Name = "lblAdm";
        lblAdm.Size = new Size(28, 32);
        lblAdm.TabIndex = 1;
        lblAdm.Text = "0";
        lblAdm.Click += cardAdm_Click;
        // 
        // barAdm
        // 
        barAdm.BackColor = Color.FromArgb(22, 163, 74);
        barAdm.Location = new Point(12, 86);
        barAdm.Name = "barAdm";
        barAdm.Size = new Size(40, 3);
        barAdm.TabIndex = 2;
        barAdm.Visible = false;
        // 
        // cardCust
        // 
        cardCust.BackColor = Color.White;
        cardCust.Controls.Add(lblCustTitle);
        cardCust.Controls.Add(lblCust);
        cardCust.Controls.Add(barCust);
        cardCust.Cursor = Cursors.Hand;
        cardCust.Location = new Point(396, 0);
        cardCust.Margin = new Padding(0, 0, 10, 8);
        cardCust.Name = "cardCust";
        cardCust.Padding = new Padding(14, 10, 14, 10);
        cardCust.Size = new Size(188, 96);
        cardCust.TabIndex = 2;
        cardCust.Click += cardCust_Click;
        // 
        // lblCustTitle
        // 
        lblCustTitle.AutoSize = true;
        lblCustTitle.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
        lblCustTitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblCustTitle.Location = new Point(12, 12);
        lblCustTitle.Name = "lblCustTitle";
        lblCustTitle.Size = new Size(72, 13);
        lblCustTitle.TabIndex = 0;
        lblCustTitle.Text = "CUSTOMERS";
        lblCustTitle.Click += cardCust_Click;
        // 
        // lblCust
        // 
        lblCust.AutoSize = true;
        lblCust.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        lblCust.ForeColor = Color.FromArgb(15, 23, 42);
        lblCust.Location = new Point(12, 44);
        lblCust.Name = "lblCust";
        lblCust.Size = new Size(28, 32);
        lblCust.TabIndex = 1;
        lblCust.Text = "0";
        lblCust.Click += cardCust_Click;
        // 
        // barCust
        // 
        barCust.BackColor = Color.FromArgb(217, 119, 6);
        barCust.Location = new Point(12, 86);
        barCust.Name = "barCust";
        barCust.Size = new Size(40, 3);
        barCust.TabIndex = 2;
        barCust.Visible = false;
        // 
        // cardRev
        // 
        cardRev.BackColor = Color.White;
        cardRev.Controls.Add(lblRevTitle);
        cardRev.Controls.Add(lblRev);
        cardRev.Controls.Add(barRev);
        cardRev.Location = new Point(594, 0);
        cardRev.Margin = new Padding(0, 0, 10, 8);
        cardRev.Name = "cardRev";
        cardRev.Padding = new Padding(14, 10, 14, 10);
        cardRev.Size = new Size(188, 96);
        cardRev.TabIndex = 3;
        // 
        // lblRevTitle
        // 
        lblRevTitle.AutoSize = true;
        lblRevTitle.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
        lblRevTitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblRevTitle.Location = new Point(12, 12);
        lblRevTitle.Name = "lblRevTitle";
        lblRevTitle.Size = new Size(124, 13);
        lblRevTitle.TabIndex = 0;
        lblRevTitle.Text = "TOTAL REVENUE (BDT)";
        // 
        // lblRev
        // 
        lblRev.AutoSize = true;
        lblRev.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        lblRev.ForeColor = Color.FromArgb(15, 23, 42);
        lblRev.Location = new Point(12, 44);
        lblRev.Name = "lblRev";
        lblRev.Size = new Size(28, 32);
        lblRev.TabIndex = 1;
        lblRev.Text = "0";
        // 
        // barRev
        // 
        barRev.BackColor = Color.FromArgb(147, 51, 234);
        barRev.Location = new Point(12, 86);
        barRev.Name = "barRev";
        barRev.Size = new Size(40, 3);
        barRev.TabIndex = 2;
        barRev.Visible = false;
        // 
        // tabStations
        // 
        tabStations.BackColor = Color.FromArgb(241, 245, 249);
        tabStations.Controls.Add(cardStations);
        tabStations.Controls.Add(actionsStations);
        tabStations.Location = new Point(4, 24);
        tabStations.Name = "tabStations";
        tabStations.Padding = new Padding(4);
        tabStations.Size = new Size(833, 474);
        tabStations.TabIndex = 1;
        tabStations.Text = "Gas Stations";
        // 
        // cardStations
        // 
        cardStations.BackColor = Color.White;
        cardStations.Controls.Add(gridStations);
        cardStations.Dock = DockStyle.Fill;
        cardStations.Location = new Point(4, 56);
        cardStations.Name = "cardStations";
        cardStations.Padding = new Padding(16);
        cardStations.Size = new Size(825, 414);
        cardStations.TabIndex = 0;
        // 
        // gridStations
        // 
        gridStations.Dock = DockStyle.Fill;
        gridStations.Location = new Point(16, 16);
        gridStations.Name = "gridStations";
        gridStations.Size = new Size(793, 382);
        gridStations.TabIndex = 0;
        // 
        // actionsStations
        // 
        actionsStations.Controls.Add(btnAddStation);
        actionsStations.Controls.Add(btnEditStation);
        actionsStations.Controls.Add(btnDeleteStation);
        actionsStations.Dock = DockStyle.Top;
        actionsStations.Location = new Point(4, 4);
        actionsStations.Name = "actionsStations";
        actionsStations.Size = new Size(825, 52);
        actionsStations.TabIndex = 1;
        // 
        // btnAddStation
        // 
        btnAddStation.BackColor = Color.FromArgb(2, 132, 199);
        btnAddStation.Cursor = Cursors.Hand;
        btnAddStation.FlatAppearance.BorderSize = 0;
        btnAddStation.FlatStyle = FlatStyle.Flat;
        btnAddStation.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnAddStation.ForeColor = Color.White;
        btnAddStation.Location = new Point(0, 0);
        btnAddStation.Name = "btnAddStation";
        btnAddStation.Size = new Size(140, 36);
        btnAddStation.TabIndex = 0;
        btnAddStation.Text = "+ Add Station";
        btnAddStation.UseVisualStyleBackColor = false;
        btnAddStation.Click += btnAddStation_Click;
        // 
        // btnEditStation
        // 
        btnEditStation.BackColor = Color.FromArgb(22, 163, 74);
        btnEditStation.Cursor = Cursors.Hand;
        btnEditStation.FlatAppearance.BorderSize = 0;
        btnEditStation.FlatStyle = FlatStyle.Flat;
        btnEditStation.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnEditStation.ForeColor = Color.White;
        btnEditStation.Location = new Point(150, 0);
        btnEditStation.Name = "btnEditStation";
        btnEditStation.Size = new Size(130, 36);
        btnEditStation.TabIndex = 1;
        btnEditStation.Text = "Edit Station";
        btnEditStation.UseVisualStyleBackColor = false;
        btnEditStation.Click += btnEditStation_Click;
        // 
        // btnDeleteStation
        // 
        btnDeleteStation.BackColor = Color.FromArgb(220, 38, 38);
        btnDeleteStation.Cursor = Cursors.Hand;
        btnDeleteStation.FlatAppearance.BorderSize = 0;
        btnDeleteStation.FlatStyle = FlatStyle.Flat;
        btnDeleteStation.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnDeleteStation.ForeColor = Color.White;
        btnDeleteStation.Location = new Point(290, 0);
        btnDeleteStation.Name = "btnDeleteStation";
        btnDeleteStation.Size = new Size(140, 36);
        btnDeleteStation.TabIndex = 2;
        btnDeleteStation.Text = "Delete Station";
        btnDeleteStation.UseVisualStyleBackColor = false;
        btnDeleteStation.Click += btnDeleteStation_Click;
        // 
        // tabUsers
        // 
        tabUsers.BackColor = Color.FromArgb(241, 245, 249);
        tabUsers.Controls.Add(cardUsers);
        tabUsers.Controls.Add(actionsUsers);
        tabUsers.Location = new Point(4, 24);
        tabUsers.Name = "tabUsers";
        tabUsers.Padding = new Padding(4);
        tabUsers.Size = new Size(833, 474);
        tabUsers.TabIndex = 2;
        tabUsers.Text = "Admins & Users";
        // 
        // cardUsers
        // 
        cardUsers.BackColor = Color.White;
        cardUsers.Controls.Add(gridUsers);
        cardUsers.Dock = DockStyle.Fill;
        cardUsers.Location = new Point(4, 56);
        cardUsers.Name = "cardUsers";
        cardUsers.Padding = new Padding(16);
        cardUsers.Size = new Size(825, 414);
        cardUsers.TabIndex = 0;
        // 
        // gridUsers
        // 
        gridUsers.Dock = DockStyle.Fill;
        gridUsers.Location = new Point(16, 16);
        gridUsers.Name = "gridUsers";
        gridUsers.Size = new Size(793, 382);
        gridUsers.TabIndex = 0;
        // 
        // actionsUsers
        // 
        actionsUsers.Controls.Add(btnAddAdmin);
        actionsUsers.Controls.Add(btnEditUser);
        actionsUsers.Controls.Add(btnDelUser);
        actionsUsers.Controls.Add(btnToggleUser);
        actionsUsers.Dock = DockStyle.Top;
        actionsUsers.Location = new Point(4, 4);
        actionsUsers.Name = "actionsUsers";
        actionsUsers.Size = new Size(825, 52);
        actionsUsers.TabIndex = 1;
        // 
        // btnAddAdmin
        // 
        btnAddAdmin.BackColor = Color.FromArgb(2, 132, 199);
        btnAddAdmin.Cursor = Cursors.Hand;
        btnAddAdmin.FlatAppearance.BorderSize = 0;
        btnAddAdmin.FlatStyle = FlatStyle.Flat;
        btnAddAdmin.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnAddAdmin.ForeColor = Color.White;
        btnAddAdmin.Location = new Point(0, 0);
        btnAddAdmin.Name = "btnAddAdmin";
        btnAddAdmin.Size = new Size(150, 36);
        btnAddAdmin.TabIndex = 0;
        btnAddAdmin.Text = "+ Create Admin";
        btnAddAdmin.UseVisualStyleBackColor = false;
        btnAddAdmin.Click += btnAddAdmin_Click;
        // 
        // btnEditUser
        // 
        btnEditUser.BackColor = Color.FromArgb(22, 163, 74);
        btnEditUser.Cursor = Cursors.Hand;
        btnEditUser.FlatAppearance.BorderSize = 0;
        btnEditUser.FlatStyle = FlatStyle.Flat;
        btnEditUser.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnEditUser.ForeColor = Color.White;
        btnEditUser.Location = new Point(160, 0);
        btnEditUser.Name = "btnEditUser";
        btnEditUser.Size = new Size(120, 36);
        btnEditUser.TabIndex = 1;
        btnEditUser.Text = "Edit User";
        btnEditUser.UseVisualStyleBackColor = false;
        btnEditUser.Click += btnEditUser_Click;
        // 
        // btnDelUser
        // 
        btnDelUser.BackColor = Color.FromArgb(220, 38, 38);
        btnDelUser.Cursor = Cursors.Hand;
        btnDelUser.FlatAppearance.BorderSize = 0;
        btnDelUser.FlatStyle = FlatStyle.Flat;
        btnDelUser.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnDelUser.ForeColor = Color.White;
        btnDelUser.Location = new Point(290, 0);
        btnDelUser.Name = "btnDelUser";
        btnDelUser.Size = new Size(125, 36);
        btnDelUser.TabIndex = 2;
        btnDelUser.Text = "Delete User";
        btnDelUser.UseVisualStyleBackColor = false;
        btnDelUser.Click += btnDelUser_Click;
        // 
        // btnToggleUser
        // 
        btnToggleUser.BackColor = Color.FromArgb(217, 119, 6);
        btnToggleUser.Cursor = Cursors.Hand;
        btnToggleUser.FlatAppearance.BorderSize = 0;
        btnToggleUser.FlatStyle = FlatStyle.Flat;
        btnToggleUser.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnToggleUser.ForeColor = Color.White;
        btnToggleUser.Location = new Point(425, 0);
        btnToggleUser.Name = "btnToggleUser";
        btnToggleUser.Size = new Size(165, 36);
        btnToggleUser.TabIndex = 3;
        btnToggleUser.Text = "Activate / Suspend";
        btnToggleUser.UseVisualStyleBackColor = false;
        btnToggleUser.Click += btnToggleUser_Click;
        // 
        // tabFuels
        // 
        tabFuels.BackColor = Color.FromArgb(241, 245, 249);
        tabFuels.Controls.Add(cardFuels);
        tabFuels.Controls.Add(actionsFuels);
        tabFuels.Location = new Point(4, 24);
        tabFuels.Name = "tabFuels";
        tabFuels.Padding = new Padding(4);
        tabFuels.Size = new Size(833, 474);
        tabFuels.TabIndex = 3;
        tabFuels.Text = "Fuel Catalog";
        // 
        // cardFuels
        // 
        cardFuels.BackColor = Color.White;
        cardFuels.Controls.Add(gridFuels);
        cardFuels.Dock = DockStyle.Fill;
        cardFuels.Location = new Point(4, 56);
        cardFuels.Name = "cardFuels";
        cardFuels.Padding = new Padding(16);
        cardFuels.Size = new Size(825, 414);
        cardFuels.TabIndex = 0;
        // 
        // gridFuels
        // 
        gridFuels.Dock = DockStyle.Fill;
        gridFuels.Location = new Point(16, 16);
        gridFuels.Name = "gridFuels";
        gridFuels.Size = new Size(793, 382);
        gridFuels.TabIndex = 0;
        // 
        // actionsFuels
        // 
        actionsFuels.Controls.Add(btnAddFuel);
        actionsFuels.Controls.Add(btnEditFuel);
        actionsFuels.Controls.Add(btnDelFuel);
        actionsFuels.Dock = DockStyle.Top;
        actionsFuels.Location = new Point(4, 4);
        actionsFuels.Name = "actionsFuels";
        actionsFuels.Size = new Size(825, 52);
        actionsFuels.TabIndex = 1;
        // 
        // btnAddFuel
        // 
        btnAddFuel.BackColor = Color.FromArgb(2, 132, 199);
        btnAddFuel.Cursor = Cursors.Hand;
        btnAddFuel.FlatAppearance.BorderSize = 0;
        btnAddFuel.FlatStyle = FlatStyle.Flat;
        btnAddFuel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnAddFuel.ForeColor = Color.White;
        btnAddFuel.Location = new Point(0, 0);
        btnAddFuel.Name = "btnAddFuel";
        btnAddFuel.Size = new Size(155, 36);
        btnAddFuel.TabIndex = 0;
        btnAddFuel.Text = "+ Add Fuel Type";
        btnAddFuel.UseVisualStyleBackColor = false;
        btnAddFuel.Click += btnAddFuel_Click;
        // 
        // btnEditFuel
        // 
        btnEditFuel.BackColor = Color.FromArgb(22, 163, 74);
        btnEditFuel.Cursor = Cursors.Hand;
        btnEditFuel.FlatAppearance.BorderSize = 0;
        btnEditFuel.FlatStyle = FlatStyle.Flat;
        btnEditFuel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnEditFuel.ForeColor = Color.White;
        btnEditFuel.Location = new Point(165, 0);
        btnEditFuel.Name = "btnEditFuel";
        btnEditFuel.Size = new Size(165, 36);
        btnEditFuel.TabIndex = 1;
        btnEditFuel.Text = "Update Fuel Type";
        btnEditFuel.UseVisualStyleBackColor = false;
        btnEditFuel.Click += btnEditFuel_Click;
        // 
        // btnDelFuel
        // 
        btnDelFuel.BackColor = Color.FromArgb(220, 38, 38);
        btnDelFuel.Cursor = Cursors.Hand;
        btnDelFuel.FlatAppearance.BorderSize = 0;
        btnDelFuel.FlatStyle = FlatStyle.Flat;
        btnDelFuel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnDelFuel.ForeColor = Color.White;
        btnDelFuel.Location = new Point(340, 0);
        btnDelFuel.Name = "btnDelFuel";
        btnDelFuel.Size = new Size(155, 36);
        btnDelFuel.TabIndex = 2;
        btnDelFuel.Text = "Delete Fuel Type";
        btnDelFuel.UseVisualStyleBackColor = false;
        btnDelFuel.Click += btnDelFuel_Click;
        // 
        // topBar
        // 
        topBar.BackColor = Color.White;
        topBar.Controls.Add(_lblHeader);
        topBar.Controls.Add(lblUser);
        topBar.Dock = DockStyle.Top;
        topBar.Location = new Point(0, 0);
        topBar.Name = "topBar";
        topBar.Padding = new Padding(24, 14, 24, 12);
        topBar.Size = new Size(865, 64);
        topBar.TabIndex = 1;
        // 
        // _lblHeader
        // 
        _lblHeader.AutoSize = true;
        _lblHeader.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        _lblHeader.ForeColor = Color.FromArgb(15, 23, 42);
        _lblHeader.Location = new Point(24, 16);
        _lblHeader.Name = "_lblHeader";
        _lblHeader.Size = new Size(192, 30);
        _lblHeader.TabIndex = 0;
        _lblHeader.Text = "System Overview";
        _lblHeader.UseMnemonic = false;
        // 
        // lblUser
        // 
        lblUser.AutoSize = true;
        lblUser.Dock = DockStyle.Right;
        lblUser.Font = new Font("Segoe UI", 10F);
        lblUser.ForeColor = Color.FromArgb(100, 116, 139);
        lblUser.Location = new Point(773, 14);
        lblUser.Name = "lblUser";
        lblUser.Padding = new Padding(0, 8, 0, 0);
        lblUser.Size = new Size(68, 27);
        lblUser.TabIndex = 1;
        lblUser.Text = "Signed in:";
        // 
        // SuperAdminDashboardForm
        // 
        BackColor = Color.FromArgb(241, 245, 249);
        ClientSize = new Size(1080, 590);
        Controls.Add(mainContainer);
        Controls.Add(sidebar);
        MinimumSize = new Size(960, 540);
        Name = "SuperAdminDashboardForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "FuelFlow - System Admin Portal";
        sidebar.ResumeLayout(false);
        brandPanel.ResumeLayout(false);
        brandPanel.PerformLayout();
        mainContainer.ResumeLayout(false);
        _contentPanel.ResumeLayout(false);
        tabControl.ResumeLayout(false);
        tabOverview.ResumeLayout(false);
        cardOrders.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)gridOrders).EndInit();
        cardAlerts.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)gridAlerts).EndInit();
        kpiFlow.ResumeLayout(false);
        cardStn.ResumeLayout(false);
        cardStn.PerformLayout();
        cardAdm.ResumeLayout(false);
        cardAdm.PerformLayout();
        cardCust.ResumeLayout(false);
        cardCust.PerformLayout();
        cardRev.ResumeLayout(false);
        cardRev.PerformLayout();
        tabStations.ResumeLayout(false);
        cardStations.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)gridStations).EndInit();
        actionsStations.ResumeLayout(false);
        tabUsers.ResumeLayout(false);
        cardUsers.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)gridUsers).EndInit();
        actionsUsers.ResumeLayout(false);
        tabFuels.ResumeLayout(false);
        cardFuels.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)gridFuels).EndInit();
        actionsFuels.ResumeLayout(false);
        topBar.ResumeLayout(false);
        topBar.PerformLayout();
        ResumeLayout(false);
    }
}





