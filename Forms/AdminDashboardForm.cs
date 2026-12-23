using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using FuelManagementSystem.Data;
using FuelManagementSystem.Utilities;

namespace FuelManagementSystem.Forms;

public partial class AdminDashboardForm : Form
{
    private readonly List<Button> _navButtons = new();
    private int _currentStationId;

    public AdminDashboardForm()
    {
        InitializeComponent();
        ApplyRuntimeStyling();

        if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || DesignMode || AppSession.CurrentUser == null)
            return;

        // Hide tab headers at runtime while keeping them visible & clickable in Visual Studio Designer
        tabControl.Appearance = TabAppearance.FlatButtons;
        tabControl.ItemSize = new Size(0, 1);
        tabControl.SizeMode = TabSizeMode.Fixed;

        gridOrders.DataBindingComplete += (_, _) =>
        {
            if (gridOrders.Columns["FuelTypeId"] != null) gridOrders.Columns["FuelTypeId"]!.Visible = false;
            if (gridOrders.Columns["CustomerId"] != null) gridOrders.Columns["CustomerId"]!.Visible = false;
        };

        lblOwner.Text = $"Owner: {AppSession.CurrentUser?.FullName}";
        LoadAdminStations();
    }

    private void ApplyRuntimeStyling()
    {
        _navButtons.AddRange(new[] { btnOverview, btnInventory, btnOrders, btnPumps, btnRefills, btnReviews });
        foreach (var btn in _navButtons)
        {
            btn.FlatAppearance.MouseOverBackColor = Theme.SidebarHover;
            Theme.ApplyNavPaint(btn);
        }

        Theme.ApplyRoundedButton(btnLogout); btnLogout.FlatAppearance.MouseOverBackColor = ControlPaint.Dark(Theme.Danger, 0.08f);
        Theme.ApplyTopBarPaint(topBar);
        Theme.SetNavActive(_navButtons, btnOverview);

        Theme.ApplyKpiCardPaint(cardRev, Theme.Success, "৳");
        Theme.ApplyKpiCardPaint(cardPend, Theme.Warning, "⚡");
        Theme.ApplyKpiCardPaint(cardPump, Theme.Primary, "⛽");
        Theme.ApplyKpiCardPaint(cardAvg, Theme.Warning, "★");
        Theme.ApplyKpiCardPaint(cardCnt, Theme.Primary, "▤");

        Theme.ApplyCardBorderPaint(cardOverviewGrid);
        Theme.ApplyCardBorderPaint(cardInv);
        Theme.ApplyCardBorderPaint(cardOrders);
        Theme.ApplyCardBorderPaint(cardPumps);
        Theme.ApplyCardBorderPaint(cardRefills);
        Theme.ApplyCardBorderPaint(cardReviews);

        Theme.ApplyRoundedButton(btnRefill); btnRefill.FlatAppearance.MouseOverBackColor = ControlPaint.Dark(Theme.Success, 0.08f);
        Theme.ApplyRoundedButton(btnPrice); btnPrice.FlatAppearance.MouseOverBackColor = ControlPaint.Dark(Theme.Primary, 0.08f);
        Theme.ApplyRoundedButton(btnAddTank); btnAddTank.FlatAppearance.MouseOverBackColor = ControlPaint.Dark(Theme.Warning, 0.08f);
        Theme.ApplyRoundedButton(btnDelTank); btnDelTank.FlatAppearance.MouseOverBackColor = ControlPaint.Dark(Theme.Danger, 0.08f);

        Theme.ApplyRoundedButton(btnDispense); btnDispense.FlatAppearance.MouseOverBackColor = ControlPaint.Dark(Theme.Success, 0.08f);
        Theme.ApplyRoundedButton(btnCancelOrder); btnCancelOrder.FlatAppearance.MouseOverBackColor = ControlPaint.Dark(Theme.Danger, 0.08f);
        Theme.ApplyRoundedButton(btnDelOrder); btnDelOrder.FlatAppearance.MouseOverBackColor = ControlPaint.Dark(Theme.TextMuted, 0.08f);
        Theme.ApplyRoundedButton(btnPos); btnPos.FlatAppearance.MouseOverBackColor = ControlPaint.Dark(Theme.Primary, 0.08f);

        Theme.ApplyRoundedButton(btnUpdatePumps); btnUpdatePumps.FlatAppearance.MouseOverBackColor = ControlPaint.Dark(Theme.Primary, 0.08f);

        Theme.StyleGrid(gridOverview);
        Theme.StyleGrid(gridInventory);
        Theme.StyleGrid(gridOrders);
        Theme.StyleGrid(gridPumps);
        Theme.StyleGrid(gridRefills);
        Theme.StyleGrid(gridReviews);
    }

    private void LoadAdminStations()
    {
        int adminId = AppSession.CurrentUser?.UserId ?? 0;
        DataTable dt = DatabaseHelper.QueryTable("SELECT StationId, StationName FROM dbo.Stations WHERE OwnerAdminId = @Id", new SqlParameter("@Id", adminId));
        if (dt.Rows.Count == 0)
        {
            _lblHeader.Text = "No Station Assigned";
            tabControl.Visible = false;
            _contentPanel.Controls.Add(new Label { Text = "No active gas station is assigned to your Admin account.\nPlease contact System Admin to assign a station.", Font = Theme.SubtitleFont, ForeColor = Theme.Danger, AutoSize = true, Location = new Point(30, 30) });
            return;
        }
        _cmbStation.DataSource = dt; _cmbStation.DisplayMember = "StationName"; _cmbStation.ValueMember = "StationId";
        _currentStationId = Convert.ToInt32(dt.Rows[0]["StationId"]);
        LoadOverview();
    }

    // ==================== NAVIGATION ====================
    private void cmbStation_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_cmbStation.SelectedValue is int sid) { _currentStationId = sid; Theme.SetNavActive(_navButtons, btnOverview); _lblHeader.Text = "Station Overview"; tabControl.SelectedTab = tabOverview; LoadOverview(); }
    }
    private void btnOverview_Click(object? sender, EventArgs e) { Theme.SetNavActive(_navButtons, btnOverview); _lblHeader.Text = "Station Overview"; tabControl.SelectedTab = tabOverview; LoadOverview(); }
    private void btnInventory_Click(object? sender, EventArgs e) { Theme.SetNavActive(_navButtons, btnInventory); _lblHeader.Text = "Fuel Tanks & Inventory"; tabControl.SelectedTab = tabInventory; LoadInventory(); }
    private void btnOrders_Click(object? sender, EventArgs e) { Theme.SetNavActive(_navButtons, btnOrders); _lblHeader.Text = "Customer Orders & Direct Sales"; tabControl.SelectedTab = tabOrders; LoadOrders(); }
    private void btnPumps_Click(object? sender, EventArgs e) { Theme.SetNavActive(_navButtons, btnPumps); _lblHeader.Text = "Station Pumps Management"; tabControl.SelectedTab = tabPumps; LoadPumps(); }
    private void btnRefills_Click(object? sender, EventArgs e) { Theme.SetNavActive(_navButtons, btnRefills); _lblHeader.Text = "Tank Refill History"; tabControl.SelectedTab = tabRefills; LoadRefills(); }
    private void btnReviews_Click(object? sender, EventArgs e) { Theme.SetNavActive(_navButtons, btnReviews); _lblHeader.Text = "Customer Reviews & Ratings"; tabControl.SelectedTab = tabReviews; LoadReviews(); }
    private void btnLogout_Click(object? sender, EventArgs e) => Close();

    // ==================== TAB 1: OVERVIEW ====================
    private void LoadOverview()
    {
        if (_currentStationId == 0) return;
        decimal rev = Convert.ToDecimal(DatabaseHelper.ExecuteScalar("SELECT ISNULL(SUM(TotalAmount),0) FROM dbo.FuelOrders WHERE StationId = @S AND OrderStatus = 'Completed'", new SqlParameter("@S", _currentStationId)) ?? 0m);
        lblRev.Text = $"{rev:N2}";
        lblPend.Text = Convert.ToString(DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM dbo.FuelOrders WHERE StationId = @S AND OrderStatus = 'Pending'", new SqlParameter("@S", _currentStationId))) ?? "0";
        lblPump.Text = Convert.ToString(DatabaseHelper.ExecuteScalar("SELECT ISNULL(PumpCount, 0) FROM dbo.Stations WHERE StationId = @S", new SqlParameter("@S", _currentStationId))) ?? "0";

        DataTable tankData = DatabaseHelper.QueryTable(
            @"SELECT f.FuelName, f.Unit, i.CurrentStock, i.TankCapacity, i.MinAlertLevel, i.SellingPrice,
                     CASE WHEN i.CurrentStock <= i.MinAlertLevel THEN 'LOW STOCK' ELSE 'HEALTHY' END AS StockStatus, i.LastUpdated
              FROM dbo.StationFuelInventory i JOIN dbo.FuelTypes f ON i.FuelTypeId = f.FuelTypeId WHERE i.StationId = @S",
            new SqlParameter("@S", _currentStationId));
        gaugeFlow.Controls.Clear();
        foreach (DataRow tr in tankData.Rows)
            gaugeFlow.Controls.Add(Theme.CreateTankGaugeCard(tr["FuelName"]?.ToString() ?? "", tr["Unit"]?.ToString() ?? "L", Convert.ToDecimal(tr["CurrentStock"]), Convert.ToDecimal(tr["TankCapacity"]), Convert.ToDecimal(tr["MinAlertLevel"]), Convert.ToDecimal(tr["SellingPrice"])));
        gridOverview.DataSource = tankData;
    }

    private void cardPend_Click(object? sender, EventArgs e)
    {
        DrilldownPageForm.Open(this, "Pending Orders",
            @"SELECT o.OrderId, o.OrderNumber, f.FuelName, o.VehicleModel, o.PlateNumber, o.Quantity, o.TotalAmount, o.PaymentMethod, o.PaymentStatus, o.OrderStatus, o.CreatedAt
              FROM dbo.FuelOrders o JOIN dbo.FuelTypes f ON o.FuelTypeId = f.FuelTypeId WHERE o.StationId = @S AND o.OrderStatus = 'Pending' ORDER BY o.CreatedAt DESC",
            new SqlParameter("@S", _currentStationId));
    }

    private void cardPump_Click(object? sender, EventArgs e)
    {
        DrilldownPageForm.Open(this, "Station Pumps", "SELECT StationId, StationCode, StationName, PumpCount, PumpStatus FROM dbo.Stations WHERE StationId = @S", new SqlParameter("@S", _currentStationId));
    }

    // ==================== TAB 2: INVENTORY (CRUD) ====================
    private void LoadInventory()
    {
        if (_currentStationId == 0) return;
        gridInventory.DataSource = DatabaseHelper.QueryTable(
            @"SELECT i.InventoryId, i.FuelTypeId, f.FuelName, f.Unit, i.CurrentStock, i.TankCapacity, i.MinAlertLevel, i.SellingPrice,
                     CASE WHEN i.CurrentStock <= i.MinAlertLevel THEN 'LOW STOCK' ELSE 'HEALTHY' END AS Status
              FROM dbo.StationFuelInventory i JOIN dbo.FuelTypes f ON i.FuelTypeId = f.FuelTypeId WHERE i.StationId = @S",
            new SqlParameter("@S", _currentStationId));
    }

    private void btnRefill_Click(object? sender, EventArgs e)
    {
        if (gridInventory.SelectedRows.Count == 0) return;
        int invId = Convert.ToInt32(gridInventory.SelectedRows[0].Cells["InventoryId"].Value);
        int fuelId = Convert.ToInt32(gridInventory.SelectedRows[0].Cells["FuelTypeId"].Value);
        string fuelName = gridInventory.SelectedRows[0].Cells["FuelName"].Value?.ToString() ?? "";
        decimal cur = Convert.ToDecimal(gridInventory.SelectedRows[0].Cells["CurrentStock"].Value);
        decimal cap = Convert.ToDecimal(gridInventory.SelectedRows[0].Cells["TankCapacity"].Value);
        string stnName = _cmbStation.Text;
        string defaultSupplier = stnName.Contains("Padma", StringComparison.OrdinalIgnoreCase) ? "Padma Oil Company Ltd."
            : stnName.Contains("Jamuna", StringComparison.OrdinalIgnoreCase) ? "Jamuna Oil Company Ltd."
            : stnName.Contains("Meghna", StringComparison.OrdinalIgnoreCase) ? "Meghna Petroleum Ltd." : $"{stnName} Oil Supplier";

        using var dlg = new Form { Text = $"Refill Tank: {fuelName}", Size = new Size(380, 290), StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog, BackColor = Color.White };
        var txtSup = new TextBox { Location = new Point(30, 45), Width = 300, Text = defaultSupplier };
        var numQty = new NumericUpDown { Location = new Point(30, 100), Width = 140, Maximum = Math.Max(1, cap - cur), DecimalPlaces = 2, Value = Math.Min(1000, Math.Max(1, cap - cur)) };
        var numCost = new NumericUpDown { Location = new Point(190, 100), Width = 140, Maximum = 1000, DecimalPlaces = 2, Value = 100 };
        var btnSave = Theme.CreateActionButton("Confirm Refill", Theme.Success, 150, 36); btnSave.Location = new Point(180, 185);
        btnSave.Click += (_, _) =>
        {
            if (numQty.Value <= 0) { MessageBox.Show("Tank is already at full capacity or invalid quantity."); return; }
            DatabaseHelper.ExecuteInTransaction((conn, tx) =>
            {
                using var c1 = new SqlCommand("UPDATE dbo.StationFuelInventory SET CurrentStock = CurrentStock + @Q, LastUpdated = GETDATE() WHERE InventoryId = @Id", conn, tx);
                c1.Parameters.AddWithValue("@Q", numQty.Value); c1.Parameters.AddWithValue("@Id", invId); c1.ExecuteNonQuery();
                using var c2 = new SqlCommand("INSERT INTO dbo.TankRefills (StationId, FuelTypeId, SupplierName, QuantityAdded, CostPerUnit, TotalCost, RecordedByAdminId) VALUES (@S, @F, @Sup, @Q, @C, @T, @A)", conn, tx);
                c2.Parameters.AddWithValue("@S", _currentStationId); c2.Parameters.AddWithValue("@F", fuelId); c2.Parameters.AddWithValue("@Sup", txtSup.Text.Trim());
                c2.Parameters.AddWithValue("@Q", numQty.Value); c2.Parameters.AddWithValue("@C", numCost.Value); c2.Parameters.AddWithValue("@T", numQty.Value * numCost.Value);
                c2.Parameters.AddWithValue("@A", AppSession.CurrentUser!.UserId); c2.ExecuteNonQuery();
            });
            dlg.DialogResult = DialogResult.OK;
        };
        dlg.Controls.AddRange(new Control[] { new Label { Text = "Supplier Name", Location = new Point(30, 25), AutoSize = true }, txtSup, new Label { Text = $"Qty to Add (Max {cap - cur:N0})", Location = new Point(30, 80), AutoSize = true }, numQty, new Label { Text = "Cost / Unit", Location = new Point(190, 80), AutoSize = true }, numCost, btnSave });
        dlg.ShowDialog(this);
        LoadInventory();
    }

    private void btnPrice_Click(object? sender, EventArgs e)
    {
        if (gridInventory.SelectedRows.Count == 0) return;
        int invId = Convert.ToInt32(gridInventory.SelectedRows[0].Cells["InventoryId"].Value);
        decimal price = Convert.ToDecimal(gridInventory.SelectedRows[0].Cells["SellingPrice"].Value);
        using var dlg = new Form { Text = "Update Station Selling Price", Size = new Size(320, 180), StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog, BackColor = Color.White };
        var num = new NumericUpDown { Location = new Point(30, 45), Width = 240, Maximum = 5000, DecimalPlaces = 2, Value = price };
        var btnOk = Theme.CreateActionButton("Update", Theme.Primary, 100, 34); btnOk.Location = new Point(170, 90);
        btnOk.Click += (_, _) => { DatabaseHelper.ExecuteNonQuery("UPDATE dbo.StationFuelInventory SET SellingPrice = @P, LastUpdated = GETDATE() WHERE InventoryId = @Id", new SqlParameter("@P", num.Value), new SqlParameter("@Id", invId)); dlg.DialogResult = DialogResult.OK; };
        dlg.Controls.AddRange(new Control[] { new Label { Text = "Selling Price (BDT)", Location = new Point(30, 22), AutoSize = true }, num, btnOk });
        dlg.ShowDialog(this);
        LoadInventory();
    }

    private void btnAddTank_Click(object? sender, EventArgs e)
    {
        var availableFuels = DatabaseHelper.QueryTable("SELECT FuelTypeId, FuelName, BasePrice FROM dbo.FuelTypes WHERE IsActive = 1 AND FuelTypeId NOT IN (SELECT FuelTypeId FROM dbo.StationFuelInventory WHERE StationId = @S)", new SqlParameter("@S", _currentStationId));
        if (availableFuels.Rows.Count == 0) { MessageBox.Show("All global fuel types are already configured for this station."); return; }
        using var dlg = new Form { Text = "Add Fuel Tank to Station", Size = new Size(360, 280), StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog, BackColor = Color.White };
        var cmb = new ComboBox { Location = new Point(30, 45), Width = 280, DropDownStyle = ComboBoxStyle.DropDownList, DataSource = availableFuels, DisplayMember = "FuelName", ValueMember = "FuelTypeId" };
        var numCap = new NumericUpDown { Location = new Point(30, 100), Width = 130, Maximum = 100000, Value = 20000 };
        var numInit = new NumericUpDown { Location = new Point(180, 100), Width = 130, Maximum = 100000, Value = 5000 };
        var btnSave = Theme.CreateActionButton("Add Tank", Theme.Success, 120, 34); btnSave.Location = new Point(190, 165);
        btnSave.Click += (_, _) =>
        {
            DatabaseHelper.ExecuteNonQuery("INSERT INTO dbo.StationFuelInventory (StationId, FuelTypeId, TankCapacity, CurrentStock, MinAlertLevel, SellingPrice) VALUES (@S, @F, @Cap, @Init, 1500, @Price)",
                new SqlParameter("@S", _currentStationId), new SqlParameter("@F", Convert.ToInt32(cmb.SelectedValue)), new SqlParameter("@Cap", numCap.Value), new SqlParameter("@Init", Math.Min(numInit.Value, numCap.Value)), new SqlParameter("@Price", Convert.ToDecimal(((DataRowView)cmb.SelectedItem!)["BasePrice"])));
            dlg.DialogResult = DialogResult.OK;
        };
        dlg.Controls.AddRange(new Control[] { new Label { Text = "Select Fuel Type", Location = new Point(30, 25), AutoSize = true }, cmb, new Label { Text = "Tank Capacity", Location = new Point(30, 80), AutoSize = true }, numCap, new Label { Text = "Initial Stock", Location = new Point(180, 80), AutoSize = true }, numInit, btnSave });
        dlg.ShowDialog(this);
        LoadInventory();
    }

    private void btnDelTank_Click(object? sender, EventArgs e)
    {
        if (gridInventory.SelectedRows.Count == 0) return;
        int invId = Convert.ToInt32(gridInventory.SelectedRows[0].Cells["InventoryId"].Value);
        if (MessageBox.Show($"Remove '{gridInventory.SelectedRows[0].Cells["FuelName"].Value}' tank from this station?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
        DatabaseHelper.ExecuteNonQuery("DELETE FROM dbo.StationFuelInventory WHERE InventoryId = @Id", new SqlParameter("@Id", invId));
        LoadInventory();
    }

    // ==================== TAB 3: ORDERS & POS (CRUD) ====================
    private void LoadOrders()
    {
        if (_currentStationId == 0) return;
        gridOrders.DataSource = DatabaseHelper.QueryTable(
            @"SELECT o.OrderId, o.OrderNumber, f.FuelName, o.FuelTypeId, o.Quantity, o.UnitPrice, o.TotalAmount, o.PaymentMethod, o.PaymentStatus, o.OrderStatus, o.CustomerId, o.CreatedAt
              FROM dbo.FuelOrders o JOIN dbo.FuelTypes f ON o.FuelTypeId = f.FuelTypeId WHERE o.StationId = @S ORDER BY CASE WHEN o.OrderStatus = 'Pending' THEN 0 ELSE 1 END, o.CreatedAt DESC",
            new SqlParameter("@S", _currentStationId));
    }

    private void btnDispense_Click(object? sender, EventArgs e)
    {
        if (gridOrders.SelectedRows.Count == 0) return;
        var row = gridOrders.SelectedRows[0];
        if ((row.Cells["OrderStatus"].Value?.ToString() ?? "") != "Pending") { MessageBox.Show("Only Pending orders can be dispensed."); return; }
        int orderId = Convert.ToInt32(row.Cells["OrderId"].Value);
        int fuelId = Convert.ToInt32(row.Cells["FuelTypeId"].Value);
        decimal qty = Convert.ToDecimal(row.Cells["Quantity"].Value);
        decimal stock = Convert.ToDecimal(DatabaseHelper.ExecuteScalar("SELECT CurrentStock FROM dbo.StationFuelInventory WHERE StationId = @S AND FuelTypeId = @F", new SqlParameter("@S", _currentStationId), new SqlParameter("@F", fuelId)) ?? 0m);
        if (stock < qty) { MessageBox.Show($"Insufficient tank stock ({stock:N2} available, {qty:N2} required). Please refill tank first.", "Stock Error", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

        DatabaseHelper.ExecuteInTransaction((conn, tx) =>
        {
            using var c1 = new SqlCommand("UPDATE dbo.StationFuelInventory SET CurrentStock = CurrentStock - @Q, LastUpdated = GETDATE() WHERE StationId = @S AND FuelTypeId = @F", conn, tx);
            c1.Parameters.AddWithValue("@Q", qty); c1.Parameters.AddWithValue("@S", _currentStationId); c1.Parameters.AddWithValue("@F", fuelId); c1.ExecuteNonQuery();
            using var c2 = new SqlCommand("UPDATE dbo.FuelOrders SET OrderStatus = 'Completed', PaymentStatus = 'Paid', CompletedAt = GETDATE(), ProcessedByAdminId = @A WHERE OrderId = @O", conn, tx);
            c2.Parameters.AddWithValue("@A", AppSession.CurrentUser!.UserId); c2.Parameters.AddWithValue("@O", orderId); c2.ExecuteNonQuery();
        });
        MessageBox.Show("Fuel dispensed and order completed!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        LoadOrders();
    }

    private void btnCancelOrder_Click(object? sender, EventArgs e)
    {
        if (gridOrders.SelectedRows.Count == 0) return;
        var row = gridOrders.SelectedRows[0];
        if (row.Cells["OrderStatus"].Value?.ToString() != "Pending") { MessageBox.Show("Only Pending orders can be cancelled."); return; }
        DatabaseHelper.ExecuteNonQuery("UPDATE dbo.FuelOrders SET OrderStatus = 'Cancelled', ProcessedByAdminId = @A WHERE OrderId = @O", new SqlParameter("@A", AppSession.CurrentUser!.UserId), new SqlParameter("@O", Convert.ToInt32(row.Cells["OrderId"].Value)));
        LoadOrders();
    }

    private void btnDelOrder_Click(object? sender, EventArgs e)
    {
        if (gridOrders.SelectedRows.Count == 0) return;
        int orderId = Convert.ToInt32(gridOrders.SelectedRows[0].Cells["OrderId"].Value);
        if (MessageBox.Show($"Delete order '{gridOrders.SelectedRows[0].Cells["OrderNumber"].Value}'?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
        DatabaseHelper.ExecuteNonQuery("DELETE FROM dbo.OrderReviews WHERE OrderId = @O; DELETE FROM dbo.FuelOrders WHERE OrderId = @O", new SqlParameter("@O", orderId));
        LoadOrders();
    }

    private void btnPos_Click(object? sender, EventArgs e) { ShowWalkInPosDialog(); LoadOrders(); }

    private void ShowWalkInPosDialog()
    {
        var fuels = DatabaseHelper.QueryTable("SELECT i.FuelTypeId, f.FuelName, i.SellingPrice, i.CurrentStock FROM dbo.StationFuelInventory i JOIN dbo.FuelTypes f ON i.FuelTypeId = f.FuelTypeId WHERE i.StationId = @S AND i.CurrentStock > 0", new SqlParameter("@S", _currentStationId));
        if (fuels.Rows.Count == 0) { MessageBox.Show("No fuel stock available for POS sale."); return; }
        using var dlg = new Form { Text = "Direct Station Fuel Sale", Size = new Size(380, 355), StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog, BackColor = Color.White };
        var cmbFuel = new ComboBox { Location = new Point(30, 45), Width = 300, DropDownStyle = ComboBoxStyle.DropDownList, DataSource = fuels, DisplayMember = "FuelName", ValueMember = "FuelTypeId" };
        var numQty = new NumericUpDown { Location = new Point(30, 100), Width = 140, Maximum = 5000, Minimum = 0, DecimalPlaces = 2, Value = 0 };
        var cmbPay = new ComboBox { Location = new Point(190, 100), Width = 140, DropDownStyle = ComboBoxStyle.DropDownList }; cmbPay.Items.AddRange(new[] { "Cash", "Card", "MobileBanking" }); cmbPay.SelectedIndex = 0;
        var lblMobile = new Label { Text = "Provider", Location = new Point(190, 132), AutoSize = true, Visible = false };
        var cmbMobile = new ComboBox { Location = new Point(190, 152), Width = 140, DropDownStyle = ComboBoxStyle.DropDownList, Visible = false }; cmbMobile.Items.AddRange(new[] { "bKash", "Nagad" }); cmbMobile.SelectedIndex = 0;
        cmbPay.SelectedIndexChanged += (_, _) => { bool isMob = cmbPay.SelectedItem?.ToString() == "MobileBanking"; lblMobile.Visible = isMob; cmbMobile.Visible = isMob; };
        var lblTotal = new Label { Text = "Total: 0.00 BDT", Font = Theme.SubtitleFont, ForeColor = Theme.Primary, Location = new Point(30, 192), AutoSize = true };
        void UpdateTotal() { if (cmbFuel.SelectedItem is DataRowView drv) lblTotal.Text = $"Total: {Convert.ToDecimal(drv["SellingPrice"]) * numQty.Value:N2} BDT (Stock: {Convert.ToDecimal(drv["CurrentStock"]):N1})"; }
        cmbFuel.SelectedIndexChanged += (_, _) => UpdateTotal(); numQty.ValueChanged += (_, _) => UpdateTotal(); UpdateTotal();
        var btnClearPos = Theme.CreateActionButton("Clear", Theme.TextMuted, 95, 38); btnClearPos.Location = new Point(30, 245);
        btnClearPos.Click += (_, _) => { if (cmbFuel.Items.Count > 0) cmbFuel.SelectedIndex = 0; numQty.Value = 0; cmbPay.SelectedIndex = 0; cmbMobile.SelectedIndex = 0; };
        var btnComplete = Theme.CreateActionButton("Complete Sale", Theme.Success, 165, 38); btnComplete.Location = new Point(165, 245);
        btnComplete.Click += (_, _) =>
        {
            var drv = (DataRowView)cmbFuel.SelectedItem!;
            int fuelId = Convert.ToInt32(drv["FuelTypeId"]); decimal price = Convert.ToDecimal(drv["SellingPrice"]); decimal stock = Convert.ToDecimal(drv["CurrentStock"]);
            if (numQty.Value <= 0) { MessageBox.Show("Please enter a quantity greater than 0."); return; }
            if (numQty.Value > stock) { MessageBox.Show("Quantity exceeds current tank stock."); return; }
            decimal total = price * numQty.Value; string selectedPay = cmbPay.SelectedItem!.ToString()!;
            string payMethod = selectedPay == "MobileBanking" ? cmbMobile.SelectedItem!.ToString()! : selectedPay; string notes = "Walk-in POS Sale";
            if (selectedPay == "MobileBanking") { using var payDlg = new MobilePaymentDialog(payMethod, total); if (payDlg.ShowDialog(dlg) != DialogResult.OK) return; notes = $"Direct Sale ({payMethod} {payDlg.AccountNumber} | {payDlg.TransactionId})"; }
            else if (selectedPay == "Card") { using var cardDlg = new CardPaymentDialog(total); if (cardDlg.ShowDialog(dlg) != DialogResult.OK) return; notes = $"Direct Sale (Card {cardDlg.CardMasked} | {cardDlg.TransactionId})"; }
            DatabaseHelper.ExecuteInTransaction((conn, tx) =>
            {
                using var c1 = new SqlCommand("UPDATE dbo.StationFuelInventory SET CurrentStock = CurrentStock - @Q, LastUpdated = GETDATE() WHERE StationId = @S AND FuelTypeId = @F", conn, tx);
                c1.Parameters.AddWithValue("@Q", numQty.Value); c1.Parameters.AddWithValue("@S", _currentStationId); c1.Parameters.AddWithValue("@F", fuelId); c1.ExecuteNonQuery();
                using var c2 = new SqlCommand("INSERT INTO dbo.FuelOrders (OrderNumber, CustomerId, StationId, FuelTypeId, Quantity, UnitPrice, TotalAmount, PaymentMethod, PaymentStatus, OrderStatus, Notes, CompletedAt, ProcessedByAdminId) VALUES (@No, NULL, @S, @F, @Q, @P, @T, @PM, 'Paid', 'Completed', @N, GETDATE(), @A)", conn, tx);
                c2.Parameters.AddWithValue("@No", $"POS-{DateTime.Now:yyyyMMddHHmmss}"); c2.Parameters.AddWithValue("@S", _currentStationId); c2.Parameters.AddWithValue("@F", fuelId); c2.Parameters.AddWithValue("@Q", numQty.Value); c2.Parameters.AddWithValue("@P", price); c2.Parameters.AddWithValue("@T", total); c2.Parameters.AddWithValue("@PM", payMethod); c2.Parameters.AddWithValue("@N", notes); c2.Parameters.AddWithValue("@A", AppSession.CurrentUser!.UserId); c2.ExecuteNonQuery();
            });
            dlg.DialogResult = DialogResult.OK;
        };
        dlg.Controls.AddRange(new Control[] { new Label { Text = "Select Fuel", Location = new Point(30, 25), AutoSize = true }, cmbFuel, new Label { Text = "Quantity", Location = new Point(30, 80), AutoSize = true }, numQty, new Label { Text = "Payment Method", Location = new Point(190, 80), AutoSize = true }, cmbPay, lblMobile, cmbMobile, lblTotal, btnClearPos, btnComplete });
        dlg.ShowDialog(this);
    }

    // ==================== TAB 4: PUMPS ====================
    private void LoadPumps() { if (_currentStationId > 0) gridPumps.DataSource = DatabaseHelper.QueryTable("SELECT StationId, StationCode, StationName, PumpCount, PumpStatus FROM dbo.Stations WHERE StationId = @S", new SqlParameter("@S", _currentStationId)); }

    private void btnUpdatePumps_Click(object? sender, EventArgs e)
    {
        if (gridPumps.Rows.Count == 0) return;
        int curCount = Convert.ToInt32(gridPumps.Rows[0].Cells["PumpCount"].Value);
        string curStatus = gridPumps.Rows[0].Cells["PumpStatus"].Value?.ToString() ?? "Active";
        using var dlg = new Form { Text = "Update Station Pumps", Size = new Size(340, 235), StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false, BackColor = Color.White };
        var numCount = new NumericUpDown { Location = new Point(30, 45), Width = 260, Minimum = 1, Maximum = 50, Value = curCount };
        var cmbSt = new ComboBox { Location = new Point(30, 100), Width = 260, DropDownStyle = ComboBoxStyle.DropDownList }; cmbSt.Items.AddRange(new[] { "Active", "Maintenance", "Offline" }); cmbSt.SelectedItem = curStatus;
        var btnClear = Theme.CreateActionButton("Reset", Theme.TextMuted, 90, 34); btnClear.Location = new Point(30, 145); btnClear.Click += (_, _) => { numCount.Value = 4; cmbSt.SelectedIndex = 0; };
        var btnSave = Theme.CreateActionButton("Save", Theme.Success, 120, 34); btnSave.Location = new Point(170, 145);
        btnSave.Click += (_, _) => { DatabaseHelper.ExecuteNonQuery("UPDATE dbo.Stations SET PumpCount = @C, PumpStatus = @St WHERE StationId = @S", new SqlParameter("@C", (int)numCount.Value), new SqlParameter("@St", cmbSt.SelectedItem!.ToString()), new SqlParameter("@S", _currentStationId)); dlg.DialogResult = DialogResult.OK; };
        dlg.Controls.AddRange(new Control[] { new Label { Text = "Total Pumps at Station", Location = new Point(30, 25), AutoSize = true }, numCount, new Label { Text = "Pump Status", Location = new Point(30, 80), AutoSize = true }, cmbSt, btnClear, btnSave });
        dlg.ShowDialog(this); LoadPumps();
    }

    // ==================== TAB 5: REFILL HISTORY ====================
    private void LoadRefills() { if (_currentStationId > 0) gridRefills.DataSource = DatabaseHelper.QueryTable("SELECT r.RefillId, f.FuelName, r.SupplierName, r.QuantityAdded, r.CostPerUnit, r.TotalCost, r.RefillDate FROM dbo.TankRefills r JOIN dbo.FuelTypes f ON r.FuelTypeId = f.FuelTypeId WHERE r.StationId = @S ORDER BY r.RefillDate DESC", new SqlParameter("@S", _currentStationId)); }

    // ==================== TAB 6: REVIEWS ====================
    private void LoadReviews()
    {
        if (_currentStationId == 0) return;
        decimal avg = Convert.ToDecimal(DatabaseHelper.ExecuteScalar("SELECT ISNULL(AVG(CAST(Rating AS DECIMAL(3,1))), 0) FROM dbo.OrderReviews WHERE StationId = @S", new SqlParameter("@S", _currentStationId)) ?? 0m);
        lblAvg.Text = avg > 0 ? $"{avg:N1} / 5" : "No Ratings";
        lblCnt.Text = Convert.ToString(DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM dbo.OrderReviews WHERE StationId = @S", new SqlParameter("@S", _currentStationId))) ?? "0";
        gridReviews.DataSource = DatabaseHelper.QueryTable("SELECT o.OrderNumber, u.FullName AS Customer, r.Rating, r.Comment, r.CreatedAt FROM dbo.OrderReviews r JOIN dbo.FuelOrders o ON r.OrderId = o.OrderId JOIN dbo.Users u ON r.CustomerId = u.UserId WHERE r.StationId = @S ORDER BY r.CreatedAt DESC", new SqlParameter("@S", _currentStationId));
    }
}
