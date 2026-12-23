#nullable enable
using System.Drawing;
using System.Windows.Forms;

namespace FuelManagementSystem.Forms;

partial class CustomerDashboardForm
{
    private System.ComponentModel.IContainer? components = null;

    private Panel sidebar = null!; private Panel brandPanel = null!; private Label lblBrand = null!; private Label lblRole = null!;
    private Button btnOverview = null!; private Button btnOrderFuel = null!; private Button btnOrders = null!; private Button btnVehicles = null!; private Button btnLogout = null!;
    private Panel mainContainer = null!; private Panel topBar = null!; private Label _lblHeader = null!; private Label _lblTopUser = null!;
    private Panel _contentPanel = null!;
    private TabControl tabControl = null!;

    // Tab 1: Live Fuel Prices
    private TabPage tabOverview = null!;
    private FlowLayoutPanel kpiFlow = null!;
    private Panel cardVeh = null!; private Label lblVehTitle = null!; private Label lblVeh = null!; private Panel barVeh = null!;
    private Panel cardStn = null!; private Label lblStnTitle = null!; private Label lblStn = null!; private Panel barStn = null!;
    private Panel cardPrices = null!; private Label lblSubPrices = null!; private DataGridView gridPrices = null!;

    // Tab 2: Order Fuel
    private TabPage tabOrderFuel = null!;
    private Panel cardOrderFuel = null!; private Panel innerOrder = null!;
    private Label lblStnSel = null!; private ComboBox cmbStation = null!;
    private Label lblFuelSel = null!; private ComboBox cmbFuel = null!;
    private Label lblModel = null!; private TextBox txtVehicleModel = null!;
    private Label lblPlate = null!; private TextBox txtPlateNumber = null!;
    private Label lblQty = null!; private NumericUpDown numQty = null!;
    private Label lblPay = null!; private ComboBox cmbPay = null!;
    private Label lblMobile = null!; private ComboBox cmbMobile = null!;
    private Label lblNotes = null!; private TextBox txtNotes = null!;
    private Label lblSummary = null!;
    private Button btnPlace = null!; private Button btnClearOrder = null!;

    // Tab 3: My Orders & Receipts
    private TabPage tabOrders = null!;
    private Panel actionsOrders = null!;
    private Button btnReceipt = null!; private Button btnReview = null!; private Button btnDelOrder = null!;
    private Panel cardOrders = null!; private DataGridView gridOrders = null!;

    // Tab 4: My Vehicles
    private TabPage tabVehicles = null!;
    private Panel actionsVeh = null!;
    private TextBox txtSearchVeh = null!; private Button btnClearSearch = null!;
    private Button btnOrderAgain = null!; private Button btnEditVeh = null!; private Button btnDelVeh = null!;
    private Panel cardVehGrid = null!; private DataGridView gridVehicles = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        sidebar = new Panel(); brandPanel = new Panel(); lblBrand = new Label(); lblRole = new Label();
        btnOverview = new Button(); btnOrderFuel = new Button(); btnOrders = new Button(); btnVehicles = new Button(); btnLogout = new Button();
        mainContainer = new Panel(); topBar = new Panel(); _lblHeader = new Label(); _lblTopUser = new Label();
        _contentPanel = new Panel(); tabControl = new TabControl();

        tabOverview = new TabPage(); kpiFlow = new FlowLayoutPanel();
        cardVeh = new Panel(); lblVehTitle = new Label(); lblVeh = new Label(); barVeh = new Panel();
        cardStn = new Panel(); lblStnTitle = new Label(); lblStn = new Label(); barStn = new Panel();
        cardPrices = new Panel(); lblSubPrices = new Label(); gridPrices = new DataGridView();

        tabOrderFuel = new TabPage(); cardOrderFuel = new Panel(); innerOrder = new Panel();
        lblStnSel = new Label(); cmbStation = new ComboBox(); lblFuelSel = new Label(); cmbFuel = new ComboBox();
        lblModel = new Label(); txtVehicleModel = new TextBox(); lblPlate = new Label(); txtPlateNumber = new TextBox();
        lblQty = new Label(); numQty = new NumericUpDown(); lblPay = new Label(); cmbPay = new ComboBox();
        lblMobile = new Label(); cmbMobile = new ComboBox(); lblNotes = new Label(); txtNotes = new TextBox();
        lblSummary = new Label(); btnPlace = new Button(); btnClearOrder = new Button();

        tabOrders = new TabPage(); actionsOrders = new Panel();
        btnReceipt = new Button(); btnReview = new Button(); btnDelOrder = new Button();
        cardOrders = new Panel(); gridOrders = new DataGridView();

        tabVehicles = new TabPage(); actionsVeh = new Panel();
        txtSearchVeh = new TextBox(); btnClearSearch = new Button(); btnOrderAgain = new Button(); btnEditVeh = new Button(); btnDelVeh = new Button();
        cardVehGrid = new Panel(); gridVehicles = new DataGridView();

        sidebar.SuspendLayout(); brandPanel.SuspendLayout(); mainContainer.SuspendLayout(); topBar.SuspendLayout(); _contentPanel.SuspendLayout();
        tabControl.SuspendLayout();
        tabOverview.SuspendLayout(); kpiFlow.SuspendLayout(); cardVeh.SuspendLayout(); cardStn.SuspendLayout(); cardPrices.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridPrices).BeginInit();
        tabOrderFuel.SuspendLayout(); cardOrderFuel.SuspendLayout(); innerOrder.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numQty).BeginInit();
        tabOrders.SuspendLayout(); actionsOrders.SuspendLayout(); cardOrders.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridOrders).BeginInit();
        tabVehicles.SuspendLayout(); actionsVeh.SuspendLayout(); cardVehGrid.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridVehicles).BeginInit();
        SuspendLayout();

        // Sidebar
        sidebar.BackColor = Color.FromArgb(15, 23, 42);
        sidebar.Controls.Add(btnVehicles); sidebar.Controls.Add(btnOrders); sidebar.Controls.Add(btnOrderFuel); sidebar.Controls.Add(btnOverview); sidebar.Controls.Add(brandPanel); sidebar.Controls.Add(btnLogout);
        sidebar.Dock = DockStyle.Left; sidebar.Name = "sidebar"; sidebar.Size = new Size(215, 590);

        brandPanel.Controls.Add(lblBrand); brandPanel.Controls.Add(lblRole);
        brandPanel.Dock = DockStyle.Top; brandPanel.Height = 85; brandPanel.Padding = new Padding(18, 16, 10, 10);
        lblBrand.AutoSize = true; lblBrand.Font = new Font("Segoe UI", 16F, FontStyle.Bold); lblBrand.ForeColor = Color.FromArgb(56, 189, 248); lblBrand.Location = new Point(18, 16); lblBrand.Text = "FUELFLOW";
        lblRole.AutoSize = true; lblRole.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold); lblRole.ForeColor = Color.FromArgb(148, 163, 184); lblRole.Location = new Point(20, 48); lblRole.Text = "CUSTOMER PORTAL";

        btnOverview.BackColor = Color.FromArgb(15, 23, 42); btnOverview.Cursor = Cursors.Hand; btnOverview.Dock = DockStyle.Top; btnOverview.FlatAppearance.BorderSize = 0; btnOverview.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 41, 59); btnOverview.FlatStyle = FlatStyle.Flat; btnOverview.Font = new Font("Segoe UI", 10F); btnOverview.ForeColor = Color.FromArgb(203, 213, 225); btnOverview.Height = 46; btnOverview.Name = "btnOverview"; btnOverview.Padding = new Padding(20, 0, 0, 0); btnOverview.Text = "  ❖   Live Fuel Prices"; btnOverview.TextAlign = ContentAlignment.MiddleLeft; btnOverview.UseVisualStyleBackColor = false; btnOverview.Click += btnOverview_Click;
        btnOrderFuel.BackColor = Color.FromArgb(15, 23, 42); btnOrderFuel.Cursor = Cursors.Hand; btnOrderFuel.Dock = DockStyle.Top; btnOrderFuel.FlatAppearance.BorderSize = 0; btnOrderFuel.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 41, 59); btnOrderFuel.FlatStyle = FlatStyle.Flat; btnOrderFuel.Font = new Font("Segoe UI", 10F); btnOrderFuel.ForeColor = Color.FromArgb(203, 213, 225); btnOrderFuel.Height = 46; btnOrderFuel.Name = "btnOrderFuel"; btnOrderFuel.Padding = new Padding(20, 0, 0, 0); btnOrderFuel.Text = "  ⛽   Order Fuel"; btnOrderFuel.TextAlign = ContentAlignment.MiddleLeft; btnOrderFuel.UseVisualStyleBackColor = false; btnOrderFuel.Click += btnOrderFuel_Click;
        btnOrders.BackColor = Color.FromArgb(15, 23, 42); btnOrders.Cursor = Cursors.Hand; btnOrders.Dock = DockStyle.Top; btnOrders.FlatAppearance.BorderSize = 0; btnOrders.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 41, 59); btnOrders.FlatStyle = FlatStyle.Flat; btnOrders.Font = new Font("Segoe UI", 10F); btnOrders.ForeColor = Color.FromArgb(203, 213, 225); btnOrders.Height = 46; btnOrders.Name = "btnOrders"; btnOrders.Padding = new Padding(20, 0, 0, 0); btnOrders.Text = "  ▤   My Orders & Receipts"; btnOrders.TextAlign = ContentAlignment.MiddleLeft; btnOrders.UseMnemonic = false; btnOrders.UseVisualStyleBackColor = false; btnOrders.Click += btnOrders_Click;
        btnVehicles.BackColor = Color.FromArgb(15, 23, 42); btnVehicles.Cursor = Cursors.Hand; btnVehicles.Dock = DockStyle.Top; btnVehicles.FlatAppearance.BorderSize = 0; btnVehicles.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 41, 59); btnVehicles.FlatStyle = FlatStyle.Flat; btnVehicles.Font = new Font("Segoe UI", 10F); btnVehicles.ForeColor = Color.FromArgb(203, 213, 225); btnVehicles.Height = 46; btnVehicles.Name = "btnVehicles"; btnVehicles.Padding = new Padding(20, 0, 0, 0); btnVehicles.Text = "  ◈   My Vehicles"; btnVehicles.TextAlign = ContentAlignment.MiddleLeft; btnVehicles.UseVisualStyleBackColor = false; btnVehicles.Click += btnVehicles_Click;
        btnLogout.BackColor = Color.FromArgb(220, 38, 38); btnLogout.Cursor = Cursors.Hand; btnLogout.Dock = DockStyle.Bottom; btnLogout.FlatAppearance.BorderSize = 0; btnLogout.FlatStyle = FlatStyle.Flat; btnLogout.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold); btnLogout.ForeColor = Color.White; btnLogout.Height = 38; btnLogout.Name = "btnLogout"; btnLogout.Text = "Sign Out"; btnLogout.UseVisualStyleBackColor = false; btnLogout.Click += btnLogout_Click;

        // TopBar
        mainContainer.Controls.Add(_contentPanel); mainContainer.Controls.Add(topBar); mainContainer.Dock = DockStyle.Fill;
        topBar.BackColor = Color.White; topBar.Controls.Add(_lblHeader); topBar.Controls.Add(_lblTopUser); topBar.Dock = DockStyle.Top; topBar.Height = 64; topBar.Padding = new Padding(24, 14, 24, 12);
        _lblHeader.AutoSize = true; _lblHeader.Font = new Font("Segoe UI", 16F, FontStyle.Bold); _lblHeader.ForeColor = Color.FromArgb(15, 23, 42); _lblHeader.Location = new Point(24, 16); _lblHeader.Text = "Live Station Fuel Prices & Availability"; _lblHeader.UseMnemonic = false;
        _lblTopUser.AutoSize = true; _lblTopUser.Dock = DockStyle.Right; _lblTopUser.Font = new Font("Segoe UI", 10F); _lblTopUser.ForeColor = Color.FromArgb(100, 116, 139); _lblTopUser.Padding = new Padding(0, 8, 0, 0); _lblTopUser.Text = "Signed in:";

        _contentPanel.BackColor = Color.FromArgb(241, 245, 249); _contentPanel.Controls.Add(tabControl); _contentPanel.Dock = DockStyle.Fill; _contentPanel.Padding = new Padding(12);

        tabControl.Controls.Add(tabOverview); tabControl.Controls.Add(tabOrderFuel); tabControl.Controls.Add(tabOrders); tabControl.Controls.Add(tabVehicles);
        tabControl.Dock = DockStyle.Fill; tabControl.Name = "tabControl"; tabControl.SelectedIndex = 0;

        // Tab 1: Live Fuel Prices
        tabOverview.BackColor = Color.FromArgb(241, 245, 249); tabOverview.Controls.Add(cardPrices); tabOverview.Controls.Add(kpiFlow); tabOverview.Padding = new Padding(4); tabOverview.Text = "Live Fuel Prices";
        kpiFlow.Controls.Add(cardVeh); kpiFlow.Controls.Add(cardStn); kpiFlow.Dock = DockStyle.Top; kpiFlow.Height = 104;
        cardVeh.BackColor = Color.White; cardVeh.Cursor = Cursors.Hand; cardVeh.Margin = new Padding(0, 0, 16, 12); cardVeh.Padding = new Padding(18, 14, 18, 14); cardVeh.Size = new Size(216, 96); cardVeh.Controls.Add(lblVehTitle); cardVeh.Controls.Add(lblVeh); cardVeh.Controls.Add(barVeh); cardVeh.Click += cardVeh_Click;
        lblVehTitle.AutoSize = true; lblVehTitle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold); lblVehTitle.ForeColor = Color.FromArgb(100, 116, 139); lblVehTitle.Location = new Point(16, 16); lblVehTitle.Text = "MY VEHICLES"; lblVehTitle.Click += cardVeh_Click;
        lblVeh.AutoSize = true; lblVeh.Font = new Font("Segoe UI", 18F, FontStyle.Bold); lblVeh.ForeColor = Color.FromArgb(15, 23, 42); lblVeh.Location = new Point(14, 46); lblVeh.Text = "0"; lblVeh.Click += cardVeh_Click;
        barVeh.BackColor = Color.FromArgb(2, 132, 199); barVeh.Visible = false; barVeh.Location = new Point(16, 86); barVeh.Size = new Size(44, 3); barVeh.Visible = false; barVeh.Size = new Size(44, 3); barVeh.Visible = false;
        cardStn.BackColor = Color.White; cardStn.Cursor = Cursors.Hand; cardStn.Margin = new Padding(0, 0, 16, 12); cardStn.Padding = new Padding(18, 14, 18, 14); cardStn.Size = new Size(216, 96); cardStn.Controls.Add(lblStnTitle); cardStn.Controls.Add(lblStn); cardStn.Controls.Add(barStn); cardStn.Click += cardStn_Click;
        lblStnTitle.AutoSize = true; lblStnTitle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold); lblStnTitle.ForeColor = Color.FromArgb(100, 116, 139); lblStnTitle.Location = new Point(16, 16); lblStnTitle.Text = "ACTIVE STATIONS"; lblStnTitle.Click += cardStn_Click;
        lblStn.AutoSize = true; lblStn.Font = new Font("Segoe UI", 18F, FontStyle.Bold); lblStn.ForeColor = Color.FromArgb(15, 23, 42); lblStn.Location = new Point(14, 46); lblStn.Text = "0"; lblStn.Click += cardStn_Click;
        barStn.BackColor = Color.FromArgb(22, 163, 74); barStn.Visible = false; barStn.Location = new Point(16, 86); barStn.Size = new Size(44, 3); barStn.Visible = false; barStn.Size = new Size(44, 3); barStn.Visible = false;
        cardPrices.BackColor = Color.White; cardPrices.Controls.Add(gridPrices); cardPrices.Controls.Add(lblSubPrices); cardPrices.Dock = DockStyle.Fill; cardPrices.Padding = new Padding(16);
        lblSubPrices.Dock = DockStyle.Top; lblSubPrices.Font = new Font("Segoe UI", 11F, FontStyle.Bold); lblSubPrices.ForeColor = Color.FromArgb(15, 23, 42); lblSubPrices.Height = 32; lblSubPrices.Text = "Available Stations & Fuel Rates"; lblSubPrices.UseMnemonic = false;
        gridPrices.Dock = DockStyle.Fill;

        // Tab 2: Order Fuel
        tabOrderFuel.BackColor = Color.FromArgb(241, 245, 249); tabOrderFuel.Controls.Add(cardOrderFuel); tabOrderFuel.Padding = new Padding(4); tabOrderFuel.Text = "Order Fuel";
        cardOrderFuel.BackColor = Color.White; cardOrderFuel.Controls.Add(innerOrder); cardOrderFuel.Dock = DockStyle.Fill; cardOrderFuel.Padding = new Padding(16);
        innerOrder.Controls.AddRange(new Control[] { lblStnSel, cmbStation, lblFuelSel, cmbFuel, lblModel, txtVehicleModel, lblPlate, txtPlateNumber, lblQty, numQty, lblPay, cmbPay, lblMobile, cmbMobile, lblNotes, txtNotes, lblSummary, btnPlace, btnClearOrder });
        innerOrder.Location = new Point(14, 6); innerOrder.Size = new Size(580, 405);
        lblStnSel.AutoSize = true; lblStnSel.Font = new Font("Segoe UI", 11F, FontStyle.Bold); lblStnSel.Location = new Point(20, 8); lblStnSel.Text = "1. Select Gas Station";
        cmbStation.DropDownStyle = ComboBoxStyle.DropDownList; cmbStation.Location = new Point(20, 28); cmbStation.Width = 460; cmbStation.SelectedIndexChanged += cmbStation_SelectedIndexChanged;
        lblFuelSel.AutoSize = true; lblFuelSel.Font = new Font("Segoe UI", 11F, FontStyle.Bold); lblFuelSel.Location = new Point(20, 62); lblFuelSel.Text = "2. Select Fuel Type";
        cmbFuel.DropDownStyle = ComboBoxStyle.DropDownList; cmbFuel.Location = new Point(20, 82); cmbFuel.Width = 460; cmbFuel.SelectedIndexChanged += cmbFuel_SelectedIndexChanged;
        lblModel.AutoSize = true; lblModel.Font = new Font("Segoe UI", 11F, FontStyle.Bold); lblModel.Location = new Point(20, 116); lblModel.Text = "3. Vehicle Model";
        txtVehicleModel.Font = new Font("Segoe UI", 10F); txtVehicleModel.Location = new Point(20, 136); txtVehicleModel.PlaceholderText = "e.g. Toyota Allion"; txtVehicleModel.Width = 220; txtVehicleModel.TextChanged += txtVehicleModel_TextChanged;
        lblPlate.AutoSize = true; lblPlate.Font = new Font("Segoe UI", 11F, FontStyle.Bold); lblPlate.Location = new Point(255, 116); lblPlate.Text = "4. Plate Number";
        txtPlateNumber.Font = new Font("Segoe UI", 10F); txtPlateNumber.Location = new Point(255, 136); txtPlateNumber.PlaceholderText = "e.g. DHAKA-METRO-GA-11-2233"; txtPlateNumber.Width = 225;
        lblQty.AutoSize = true; lblQty.Font = new Font("Segoe UI", 11F, FontStyle.Bold); lblQty.Location = new Point(20, 170); lblQty.Text = "5. Quantity";
        numQty.DecimalPlaces = 2; numQty.Location = new Point(20, 190); numQty.Maximum = 5000; numQty.Minimum = 0; numQty.Width = 210; numQty.ValueChanged += numQty_ValueChanged;
        lblPay.AutoSize = true; lblPay.Font = new Font("Segoe UI", 11F, FontStyle.Bold); lblPay.Location = new Point(250, 170); lblPay.Text = "6. Payment Method";
        cmbPay.DropDownStyle = ComboBoxStyle.DropDownList; cmbPay.Items.AddRange(new object[] { "Cash", "Card", "MobileBanking" }); cmbPay.Location = new Point(250, 190); cmbPay.Width = 230; cmbPay.SelectedIndexChanged += cmbPay_SelectedIndexChanged;
        lblMobile.AutoSize = true; lblMobile.Location = new Point(250, 224); lblMobile.Text = "Mobile Banking Provider"; lblMobile.Visible = false;
        cmbMobile.DropDownStyle = ComboBoxStyle.DropDownList; cmbMobile.Items.AddRange(new object[] { "bKash", "Nagad" }); cmbMobile.Location = new Point(250, 244); cmbMobile.Visible = false; cmbMobile.Width = 230;
        lblNotes.AutoSize = true; lblNotes.Location = new Point(20, 224); lblNotes.Text = "Notes (Optional)";
        txtNotes.Location = new Point(20, 244); txtNotes.Width = 210;
        lblSummary.AutoSize = true; lblSummary.Font = new Font("Segoe UI", 11F, FontStyle.Bold); lblSummary.ForeColor = Color.FromArgb(2, 132, 199); lblSummary.Location = new Point(20, 284); lblSummary.Text = "Estimated Total: 0.00 BDT";
        btnPlace.BackColor = Color.FromArgb(22, 163, 74); btnPlace.Cursor = Cursors.Hand; btnPlace.FlatAppearance.BorderSize = 0; btnPlace.FlatStyle = FlatStyle.Flat; btnPlace.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold); btnPlace.ForeColor = Color.White; btnPlace.Location = new Point(20, 320); btnPlace.Size = new Size(185, 42); btnPlace.Text = "Place Fuel Order"; btnPlace.UseVisualStyleBackColor = false; btnPlace.Click += btnPlace_Click;
        btnClearOrder.BackColor = Color.FromArgb(100, 116, 139); btnClearOrder.Cursor = Cursors.Hand; btnClearOrder.FlatAppearance.BorderSize = 0; btnClearOrder.FlatStyle = FlatStyle.Flat; btnClearOrder.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold); btnClearOrder.ForeColor = Color.White; btnClearOrder.Location = new Point(215, 320); btnClearOrder.Size = new Size(100, 42); btnClearOrder.Text = "Clear"; btnClearOrder.UseVisualStyleBackColor = false; btnClearOrder.Click += btnClearOrder_Click;

        // Tab 3: My Orders
        tabOrders.BackColor = Color.FromArgb(241, 245, 249); tabOrders.Controls.Add(cardOrders); tabOrders.Controls.Add(actionsOrders); tabOrders.Padding = new Padding(4); tabOrders.Text = "My Orders & Receipts";
        actionsOrders.Controls.Add(btnReceipt); actionsOrders.Controls.Add(btnReview); actionsOrders.Controls.Add(btnDelOrder); actionsOrders.Dock = DockStyle.Top; actionsOrders.Height = 52;
        btnReceipt.BackColor = Color.FromArgb(2, 132, 199); btnReceipt.Cursor = Cursors.Hand; btnReceipt.FlatAppearance.BorderSize = 0; btnReceipt.FlatStyle = FlatStyle.Flat; btnReceipt.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold); btnReceipt.ForeColor = Color.White; btnReceipt.Location = new Point(0, 0); btnReceipt.Size = new Size(175, 36); btnReceipt.Text = "View Digital Receipt"; btnReceipt.UseVisualStyleBackColor = false; btnReceipt.Click += btnReceipt_Click;
        btnReview.BackColor = Color.FromArgb(217, 119, 6); btnReview.Cursor = Cursors.Hand; btnReview.FlatAppearance.BorderSize = 0; btnReview.FlatStyle = FlatStyle.Flat; btnReview.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold); btnReview.ForeColor = Color.White; btnReview.Location = new Point(185, 0); btnReview.Size = new Size(155, 36); btnReview.Text = "★ Leave Review"; btnReview.UseVisualStyleBackColor = false; btnReview.Click += btnReview_Click;
        btnDelOrder.BackColor = Color.FromArgb(220, 38, 38); btnDelOrder.Cursor = Cursors.Hand; btnDelOrder.FlatAppearance.BorderSize = 0; btnDelOrder.FlatStyle = FlatStyle.Flat; btnDelOrder.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold); btnDelOrder.ForeColor = Color.White; btnDelOrder.Location = new Point(350, 0); btnDelOrder.Size = new Size(130, 36); btnDelOrder.Text = "Delete Order"; btnDelOrder.UseVisualStyleBackColor = false; btnDelOrder.Click += btnDelOrder_Click;
        cardOrders.BackColor = Color.White; cardOrders.Controls.Add(gridOrders); cardOrders.Dock = DockStyle.Fill; cardOrders.Padding = new Padding(16);
        gridOrders.Dock = DockStyle.Fill;

        // Tab 4: My Vehicles
        tabVehicles.BackColor = Color.FromArgb(241, 245, 249); tabVehicles.Controls.Add(cardVehGrid); tabVehicles.Controls.Add(actionsVeh); tabVehicles.Padding = new Padding(4); tabVehicles.Text = "My Vehicles";
        actionsVeh.Controls.Add(txtSearchVeh); actionsVeh.Controls.Add(btnClearSearch); actionsVeh.Controls.Add(btnOrderAgain); actionsVeh.Controls.Add(btnEditVeh); actionsVeh.Controls.Add(btnDelVeh); actionsVeh.Dock = DockStyle.Top; actionsVeh.Height = 52;
        txtSearchVeh.Font = new Font("Segoe UI", 10F); txtSearchVeh.Location = new Point(0, 6); txtSearchVeh.PlaceholderText = "Search by model or plate number..."; txtSearchVeh.Width = 250; txtSearchVeh.TextChanged += txtSearchVeh_TextChanged;
        btnClearSearch.BackColor = Color.FromArgb(100, 116, 139); btnClearSearch.Cursor = Cursors.Hand; btnClearSearch.FlatAppearance.BorderSize = 0; btnClearSearch.FlatStyle = FlatStyle.Flat; btnClearSearch.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold); btnClearSearch.ForeColor = Color.White; btnClearSearch.Location = new Point(258, 2); btnClearSearch.Size = new Size(75, 32); btnClearSearch.Text = "Clear"; btnClearSearch.UseVisualStyleBackColor = false; btnClearSearch.Click += btnClearSearch_Click;
        btnOrderAgain.BackColor = Color.FromArgb(22, 163, 74); btnOrderAgain.Cursor = Cursors.Hand; btnOrderAgain.FlatAppearance.BorderSize = 0; btnOrderAgain.FlatStyle = FlatStyle.Flat; btnOrderAgain.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold); btnOrderAgain.ForeColor = Color.White; btnOrderAgain.Location = new Point(345, 0); btnOrderAgain.Size = new Size(145, 36); btnOrderAgain.Text = "⚡ Order Again"; btnOrderAgain.UseVisualStyleBackColor = false; btnOrderAgain.Click += btnOrderAgain_Click;
        btnEditVeh.BackColor = Color.FromArgb(2, 132, 199); btnEditVeh.Cursor = Cursors.Hand; btnEditVeh.FlatAppearance.BorderSize = 0; btnEditVeh.FlatStyle = FlatStyle.Flat; btnEditVeh.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold); btnEditVeh.ForeColor = Color.White; btnEditVeh.Location = new Point(500, 0); btnEditVeh.Size = new Size(125, 36); btnEditVeh.Text = "Edit Vehicle"; btnEditVeh.UseVisualStyleBackColor = false; btnEditVeh.Click += btnEditVeh_Click;
        btnDelVeh.BackColor = Color.FromArgb(220, 38, 38); btnDelVeh.Cursor = Cursors.Hand; btnDelVeh.FlatAppearance.BorderSize = 0; btnDelVeh.FlatStyle = FlatStyle.Flat; btnDelVeh.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold); btnDelVeh.ForeColor = Color.White; btnDelVeh.Location = new Point(635, 0); btnDelVeh.Size = new Size(140, 36); btnDelVeh.Text = "Remove Vehicle"; btnDelVeh.UseVisualStyleBackColor = false; btnDelVeh.Click += btnDelVeh_Click;
        cardVehGrid.BackColor = Color.White; cardVehGrid.Controls.Add(gridVehicles); cardVehGrid.Dock = DockStyle.Fill; cardVehGrid.Padding = new Padding(16);
        gridVehicles.Dock = DockStyle.Fill;

        BackColor = Color.FromArgb(241, 245, 249); ClientSize = new Size(1080, 590);
        Controls.Add(mainContainer); Controls.Add(sidebar);
        MinimumSize = new Size(960, 540);
        Name = "CustomerDashboardForm"; StartPosition = FormStartPosition.CenterScreen; Text = "FuelFlow - Customer Portal";

        sidebar.ResumeLayout(false); brandPanel.ResumeLayout(false); brandPanel.PerformLayout();
        mainContainer.ResumeLayout(false); topBar.ResumeLayout(false); topBar.PerformLayout(); _contentPanel.ResumeLayout(false);
        tabControl.ResumeLayout(false);
        tabOverview.ResumeLayout(false); kpiFlow.ResumeLayout(false); cardVeh.ResumeLayout(false); cardVeh.PerformLayout(); cardStn.ResumeLayout(false); cardStn.PerformLayout(); cardPrices.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)gridPrices).EndInit();
        tabOrderFuel.ResumeLayout(false); cardOrderFuel.ResumeLayout(false); innerOrder.ResumeLayout(false); innerOrder.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)numQty).EndInit();
        tabOrders.ResumeLayout(false); actionsOrders.ResumeLayout(false); cardOrders.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)gridOrders).EndInit();
        tabVehicles.ResumeLayout(false); actionsVeh.ResumeLayout(false); actionsVeh.PerformLayout(); cardVehGrid.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)gridVehicles).EndInit();
        ResumeLayout(false);
    }
}





