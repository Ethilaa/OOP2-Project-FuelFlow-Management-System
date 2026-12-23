using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using FuelManagementSystem.Data;
using FuelManagementSystem.Utilities;

namespace FuelManagementSystem.Forms;

public partial class CustomerDashboardForm : Form
{
    private readonly List<Button> _navButtons = new();

    public CustomerDashboardForm()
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
            if (gridOrders.Columns["OrderId"] != null) gridOrders.Columns["OrderId"]!.Visible = false;
            if (gridOrders.Columns["StationId"] != null) gridOrders.Columns["StationId"]!.Visible = false;
        };
        gridVehicles.DataBindingComplete += (_, _) =>
        {
            if (gridVehicles.Columns["VehicleId"] != null) gridVehicles.Columns["VehicleId"]!.Visible = false;
            if (gridVehicles.Columns["PreferredFuelTypeId"] != null) gridVehicles.Columns["PreferredFuelTypeId"]!.Visible = false;
        };

        cmbPay.SelectedIndex = 0;
        cmbMobile.SelectedIndex = 0;
        _lblTopUser.Text = $"Signed in: {AppSession.CurrentUser?.FullName}";
        LoadOverview();
    }

    private void ApplyRuntimeStyling()
    {
        _navButtons.AddRange(new[] { btnOverview, btnOrderFuel, btnOrders, btnVehicles });
        foreach (var btn in _navButtons)
        {
            btn.FlatAppearance.MouseOverBackColor = Theme.SidebarHover;
            Theme.ApplyNavPaint(btn);
        }

        Theme.ApplyRoundedButton(btnLogout); btnLogout.FlatAppearance.MouseOverBackColor = ControlPaint.Dark(Theme.Danger, 0.08f);
        Theme.ApplyTopBarPaint(topBar);
        Theme.SetNavActive(_navButtons, btnOverview);

        Theme.ApplyKpiCardPaint(cardVeh, Theme.Primary, "◈");
        Theme.ApplyKpiCardPaint(cardStn, Theme.Success, "⛽");
        Theme.ApplyCardBorderPaint(cardPrices);
        Theme.ApplyCardBorderPaint(cardOrderFuel);
        Theme.ApplyCardBorderPaint(cardOrders);
        Theme.ApplyCardBorderPaint(cardVehGrid);

        Theme.ApplyRoundedButton(btnPlace); btnPlace.FlatAppearance.MouseOverBackColor = ControlPaint.Dark(Theme.Success, 0.08f);
        Theme.ApplyRoundedButton(btnClearOrder); btnClearOrder.FlatAppearance.MouseOverBackColor = ControlPaint.Dark(Theme.TextMuted, 0.08f);
        Theme.ApplyRoundedButton(btnReceipt); btnReceipt.FlatAppearance.MouseOverBackColor = ControlPaint.Dark(Theme.Primary, 0.08f);
        Theme.ApplyRoundedButton(btnReview); btnReview.FlatAppearance.MouseOverBackColor = ControlPaint.Dark(Theme.Warning, 0.08f);
        Theme.ApplyRoundedButton(btnDelOrder); btnDelOrder.FlatAppearance.MouseOverBackColor = ControlPaint.Dark(Theme.Danger, 0.08f);
        Theme.ApplyRoundedButton(btnClearSearch); btnClearSearch.FlatAppearance.MouseOverBackColor = ControlPaint.Dark(Theme.TextMuted, 0.08f);
        Theme.ApplyRoundedButton(btnOrderAgain); btnOrderAgain.FlatAppearance.MouseOverBackColor = ControlPaint.Dark(Theme.Success, 0.08f);
        Theme.ApplyRoundedButton(btnEditVeh); btnEditVeh.FlatAppearance.MouseOverBackColor = ControlPaint.Dark(Theme.Primary, 0.08f);
        Theme.ApplyRoundedButton(btnDelVeh); btnDelVeh.FlatAppearance.MouseOverBackColor = ControlPaint.Dark(Theme.Danger, 0.08f);

        Theme.StyleGrid(gridPrices);
        Theme.StyleGrid(gridOrders);
        Theme.StyleGrid(gridVehicles);
    }

    // ==================== NAVIGATION ====================
    private void btnOverview_Click(object? sender, EventArgs e) { Theme.SetNavActive(_navButtons, btnOverview); _lblHeader.Text = "Live Station Fuel Prices & Availability"; tabControl.SelectedTab = tabOverview; LoadOverview(); }
    private void btnOrderFuel_Click(object? sender, EventArgs e) { Theme.SetNavActive(_navButtons, btnOrderFuel); _lblHeader.Text = "Pre-Book / Order Fuel"; tabControl.SelectedTab = tabOrderFuel; LoadOrderFuelDropdowns(); }
    private void btnOrders_Click(object? sender, EventArgs e) { Theme.SetNavActive(_navButtons, btnOrders); _lblHeader.Text = "My Orders & Digital Receipts"; tabControl.SelectedTab = tabOrders; LoadOrders(); }
    private void btnVehicles_Click(object? sender, EventArgs e) { Theme.SetNavActive(_navButtons, btnVehicles); _lblHeader.Text = "My Registered Vehicles"; tabControl.SelectedTab = tabVehicles; LoadVehicles(txtSearchVeh.Text); }
    private void btnLogout_Click(object? sender, EventArgs e) => Close();

    // ==================== TAB 1: LIVE FUEL PRICES ====================
    private void LoadOverview()
    {
        int uid = AppSession.CurrentUser?.UserId ?? 0;
        lblVeh.Text = Convert.ToString(DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM dbo.Vehicles WHERE CustomerId = @U", new SqlParameter("@U", uid))) ?? "0";
        lblStn.Text = Convert.ToString(DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM dbo.Stations WHERE PumpStatus = 'Active'")) ?? "0";
        gridPrices.DataSource = DatabaseHelper.QueryTable(
            @"SELECT s.StationName, s.City, s.Address, f.FuelName, f.Unit, i.SellingPrice, i.CurrentStock AS AvailableStock
              FROM dbo.StationFuelInventory i JOIN dbo.Stations s ON i.StationId = s.StationId JOIN dbo.FuelTypes f ON i.FuelTypeId = f.FuelTypeId
              WHERE s.PumpStatus = 'Active' AND i.CurrentStock > 0 ORDER BY s.StationName, f.FuelName");
    }

    private void cardVeh_Click(object? sender, EventArgs e)
    {
        DrilldownPageForm.Open(this, "My Registered Vehicles",
            @"SELECT v.VehicleId, v.BrandModel AS ModelName, v.PlateNumber, v.VehicleType, ISNULL(f.FuelName, 'Any') AS PreferredFuel
              FROM dbo.Vehicles v LEFT JOIN dbo.FuelTypes f ON v.PreferredFuelTypeId = f.FuelTypeId WHERE v.CustomerId = @U ORDER BY v.VehicleId ASC",
            new SqlParameter("@U", AppSession.CurrentUser?.UserId ?? 0));
    }

    private void cardStn_Click(object? sender, EventArgs e)
    {
        DrilldownPageForm.Open(this, "Active Gas Stations", "SELECT StationId, StationCode, StationName, City, Address, Phone, PumpCount, PumpStatus FROM dbo.Stations WHERE PumpStatus = 'Active' ORDER BY StationId ASC");
    }

    // ==================== TAB 2: ORDER FUEL ====================
    private void LoadOrderFuelDropdowns()
    {
        cmbStation.DataSource = DatabaseHelper.QueryTable("SELECT StationId, StationName + ' (' + City + ')' AS DisplayName FROM dbo.Stations WHERE PumpStatus = 'Active'");
        cmbStation.DisplayMember = "DisplayName"; cmbStation.ValueMember = "StationId";
        LoadStationFuels(); UpdateSummary();
    }

    private int? ResolveFuelIdForModel(string model)
    {
        if (string.IsNullOrWhiteSpace(model)) return null;
        object? dbFuel = DatabaseHelper.ExecuteScalar("SELECT TOP 1 PreferredFuelTypeId FROM dbo.Vehicles WHERE LOWER(BrandModel) = LOWER(@M) AND PreferredFuelTypeId IS NOT NULL", new SqlParameter("@M", model.Trim()));
        if (dbFuel != null) return Convert.ToInt32(dbFuel);
        string m = model.ToLowerInvariant(); string? fuelName = null;
        if (m.Contains("cng") || m.Contains("auto") || m.Contains("bajaj re")) fuelName = "CNG";
        else if (m.Contains("diesel") || m.Contains("hiace") || m.Contains("truck") || m.Contains("lpt") || m.Contains("pajero") || m.Contains("bus")) fuelName = "Diesel";
        else if (m.Contains("bike") || m.Contains("motorcycle") || m.Contains("yamaha") || m.Contains("suzuki") || m.Contains("bajaj") || m.Contains("pulsar") || m.Contains("fz") || m.Contains("gixxer") || m.Contains("apache")) fuelName = "Petrol";
        else if (m.Contains("corolla") || m.Contains("axio") || m.Contains("premio") || m.Contains("civic") || m.Contains("cr-v") || m.Contains("tucson") || m.Contains("allion")) fuelName = "Octane";
        if (fuelName == null) return null;
        object? byName = DatabaseHelper.ExecuteScalar("SELECT TOP 1 FuelTypeId FROM dbo.FuelTypes WHERE FuelName = @FN", new SqlParameter("@FN", fuelName));
        return byName != null ? Convert.ToInt32(byName) : null;
    }

    private void LoadStationFuels()
    {
        if (cmbStation.SelectedValue == null || cmbStation.SelectedValue is DataRowView) return;
        int sid = Convert.ToInt32(cmbStation.SelectedValue);
        int? prefFuelId = ResolveFuelIdForModel(txtVehicleModel.Text);
        string sql = @"SELECT i.FuelTypeId, f.FuelName + ' - ' + CAST(i.SellingPrice AS VARCHAR) + ' BDT/' + f.Unit AS DisplayName, i.SellingPrice, i.CurrentStock
                       FROM dbo.StationFuelInventory i JOIN dbo.FuelTypes f ON i.FuelTypeId = f.FuelTypeId WHERE i.StationId = @S AND i.CurrentStock > 0";
        var parameters = new List<SqlParameter> { new("@S", sid) };
        if (prefFuelId.HasValue) { sql += " AND i.FuelTypeId = @PF"; parameters.Add(new SqlParameter("@PF", prefFuelId.Value)); }
        cmbFuel.DataSource = DatabaseHelper.QueryTable(sql, parameters.ToArray());
        cmbFuel.DisplayMember = "DisplayName"; cmbFuel.ValueMember = "FuelTypeId";
    }

    private void UpdateSummary()
    {
        if (cmbFuel.SelectedItem is DataRowView drv) lblSummary.Text = $"Estimated Total: {Convert.ToDecimal(drv["SellingPrice"]) * numQty.Value:N2} BDT  (Available: {Convert.ToDecimal(drv["CurrentStock"]):N1})";
        else lblSummary.Text = "No fuel available at this station.";
    }

    private void cmbStation_SelectedIndexChanged(object? sender, EventArgs e) { LoadStationFuels(); UpdateSummary(); }
    private void txtVehicleModel_TextChanged(object? sender, EventArgs e) { LoadStationFuels(); UpdateSummary(); }
    private void cmbFuel_SelectedIndexChanged(object? sender, EventArgs e) => UpdateSummary();
    private void numQty_ValueChanged(object? sender, EventArgs e) => UpdateSummary();
    private void cmbPay_SelectedIndexChanged(object? sender, EventArgs e) { bool isMob = cmbPay.SelectedItem?.ToString() == "MobileBanking"; lblMobile.Visible = isMob; cmbMobile.Visible = isMob; }
    private void btnClearOrder_Click(object? sender, EventArgs e) { txtVehicleModel.Clear(); txtPlateNumber.Clear(); numQty.Value = 0; cmbPay.SelectedIndex = 0; cmbMobile.SelectedIndex = 0; txtNotes.Clear(); }

    private void btnPlace_Click(object? sender, EventArgs e)
    {
        int uid = AppSession.CurrentUser!.UserId;
        string modelName = txtVehicleModel.Text.Trim();
        if (!Regex.IsMatch(modelName, @"^[A-Za-z0-9][A-Za-z0-9\s\-\.\(\)]{1,60}$")) { MessageBox.Show("Please enter a valid vehicle model name (e.g. Toyota Corolla Axio).", "Invalid Vehicle Model", MessageBoxButtons.OK, MessageBoxIcon.Warning); txtVehicleModel.Focus(); return; }
        string plateNumber = txtPlateNumber.Text.Trim().ToUpperInvariant();
        if (!Regex.IsMatch(plateNumber, @"^[A-Za-z0-9][A-Za-z0-9\s\-]{2,35}$")) { MessageBox.Show("Please enter a valid vehicle plate number (e.g. DHAKA-METRO-GA-11-2233).", "Invalid Plate Number", MessageBoxButtons.OK, MessageBoxIcon.Warning); txtPlateNumber.Focus(); return; }
        if (cmbFuel.SelectedItem is not DataRowView drv) { MessageBox.Show("Please select an available fuel."); return; }
        int sid = Convert.ToInt32(cmbStation.SelectedValue); int fid = Convert.ToInt32(drv["FuelTypeId"]);
        decimal price = Convert.ToDecimal(drv["SellingPrice"]); decimal stock = Convert.ToDecimal(drv["CurrentStock"]); decimal qty = numQty.Value;
        if (qty <= 0) { MessageBox.Show("Please enter a quantity greater than 0."); return; }
        if (qty > stock) { MessageBox.Show("Requested quantity exceeds station stock."); return; }

        decimal total = price * qty; string selectedPay = cmbPay.SelectedItem!.ToString()!;
        string payMethod = selectedPay == "MobileBanking" ? cmbMobile.SelectedItem!.ToString()! : selectedPay;
        string payStatus = payMethod == "Cash" ? "Unpaid" : "Paid"; string extraNote = txtNotes.Text.Trim();

        if (selectedPay == "MobileBanking") { using var payDlg = new MobilePaymentDialog(payMethod, total); if (payDlg.ShowDialog(this) != DialogResult.OK) return; string t = $"{payMethod} ({payDlg.AccountNumber}) | {payDlg.TransactionId}"; extraNote = string.IsNullOrEmpty(extraNote) ? t : $"{extraNote} | {t}"; }
        else if (selectedPay == "Card") { using var cardDlg = new CardPaymentDialog(total); if (cardDlg.ShowDialog(this) != DialogResult.OK) return; string t = $"Card ({cardDlg.CardMasked}) | {cardDlg.TransactionId}"; extraNote = string.IsNullOrEmpty(extraNote) ? t : $"{extraNote} | {t}"; }

        string orderNo = $"ORD-{DateTime.Now:yyyyMMddHHmmss}";
        DatabaseHelper.ExecuteInTransaction((conn, tx) =>
        {
            int vehId;
            using (var cv = new SqlCommand("SELECT TOP 1 VehicleId FROM dbo.Vehicles WHERE CustomerId = @U AND LOWER(BrandModel) = LOWER(@M) AND (UPPER(PlateNumber) = @P OR PlateNumber = '')", conn, tx))
            {
                cv.Parameters.AddWithValue("@U", uid); cv.Parameters.AddWithValue("@M", modelName); cv.Parameters.AddWithValue("@P", plateNumber);
                object? found = cv.ExecuteScalar();
                if (found != null && found != DBNull.Value)
                {
                    vehId = Convert.ToInt32(found);
                    using var updP = new SqlCommand("UPDATE dbo.Vehicles SET PlateNumber = @P WHERE VehicleId = @V AND PlateNumber = ''", conn, tx);
                    updP.Parameters.AddWithValue("@P", plateNumber); updP.Parameters.AddWithValue("@V", vehId); updP.ExecuteNonQuery();
                }
                else
                {
                    string lm = modelName.ToLowerInvariant();
                    string inferredType = lm.Contains("bike") || lm.Contains("fz") || lm.Contains("gixxer") || lm.Contains("pulsar") || lm.Contains("yamaha") || lm.Contains("suzuki") ? "Motorcycle"
                        : lm.Contains("truck") || lm.Contains("lpt") ? "Truck" : lm.Contains("hiace") || lm.Contains("van") ? "Van"
                        : lm.Contains("auto") || lm.Contains("re cng") ? "Auto" : lm.Contains("suv") || lm.Contains("pajero") || lm.Contains("cr-v") || lm.Contains("tucson") ? "SUV" : "Car";
                    using var insV = new SqlCommand("INSERT INTO dbo.Vehicles (CustomerId, PlateNumber, VehicleType, BrandModel, PreferredFuelTypeId) OUTPUT INSERTED.VehicleId VALUES (@U, @P, @VT, @BM, @PF)", conn, tx);
                    insV.Parameters.AddWithValue("@U", uid); insV.Parameters.AddWithValue("@P", plateNumber); insV.Parameters.AddWithValue("@VT", inferredType); insV.Parameters.AddWithValue("@BM", modelName); insV.Parameters.AddWithValue("@PF", fid);
                    vehId = Convert.ToInt32(insV.ExecuteScalar());
                }
            }
            using var co = new SqlCommand("INSERT INTO dbo.FuelOrders (OrderNumber, CustomerId, StationId, FuelTypeId, VehicleId, VehicleModel, PlateNumber, Quantity, UnitPrice, TotalAmount, PaymentMethod, PaymentStatus, OrderStatus, Notes) VALUES (@No, @C, @S, @F, @V, @VM, @PN, @Q, @P, @T, @PM, @PS, 'Pending', @N)", conn, tx);
            co.Parameters.AddWithValue("@No", orderNo); co.Parameters.AddWithValue("@C", uid); co.Parameters.AddWithValue("@S", sid); co.Parameters.AddWithValue("@F", fid); co.Parameters.AddWithValue("@V", vehId); co.Parameters.AddWithValue("@VM", modelName); co.Parameters.AddWithValue("@PN", plateNumber); co.Parameters.AddWithValue("@Q", qty); co.Parameters.AddWithValue("@P", price); co.Parameters.AddWithValue("@T", total); co.Parameters.AddWithValue("@PM", payMethod); co.Parameters.AddWithValue("@PS", payStatus); co.Parameters.AddWithValue("@N", extraNote);
            co.ExecuteNonQuery();
        });
        MessageBox.Show($"Order {orderNo} placed successfully!\nPresent this order number at the station pump.", "Order Confirmed", MessageBoxButtons.OK, MessageBoxIcon.Information);
        btnOrders_Click(sender, e);
    }

    // ==================== TAB 3: MY ORDERS (CRUD) ====================
    private void LoadOrders()
    {
        int uid = AppSession.CurrentUser?.UserId ?? 0;
        gridOrders.DataSource = DatabaseHelper.QueryTable(
            @"SELECT o.OrderId, o.StationId, o.OrderNumber, s.StationName, f.FuelName, o.Quantity, o.UnitPrice, o.TotalAmount, o.PaymentMethod, o.PaymentStatus, o.OrderStatus,
                     CASE WHEN r.ReviewId IS NOT NULL THEN CAST(r.Rating AS NVARCHAR(10)) + N' ★' ELSE N'Not Rated' END AS MyRating, o.CreatedAt
              FROM dbo.FuelOrders o JOIN dbo.Stations s ON o.StationId = s.StationId JOIN dbo.FuelTypes f ON o.FuelTypeId = f.FuelTypeId LEFT JOIN dbo.OrderReviews r ON o.OrderId = r.OrderId
              WHERE o.CustomerId = @U ORDER BY o.CreatedAt DESC",
            new SqlParameter("@U", uid));
    }

    private void btnReceipt_Click(object? sender, EventArgs e)
    {
        if (gridOrders.SelectedRows.Count == 0) return;
        var r = gridOrders.SelectedRows[0];
        MessageBox.Show($"========================================\n        FUELFLOW DIGITAL RECEIPT        \n========================================\nOrder No   : {r.Cells["OrderNumber"].Value}\nCustomer   : {AppSession.CurrentUser?.FullName}\nStation    : {r.Cells["StationName"].Value}\nFuel       : {r.Cells["FuelName"].Value}\nQuantity   : {r.Cells["Quantity"].Value}\nUnit Price : {r.Cells["UnitPrice"].Value} BDT\nTotal      : {r.Cells["TotalAmount"].Value} BDT\nPayment    : {r.Cells["PaymentMethod"].Value} ({r.Cells["PaymentStatus"].Value})\nStatus     : {r.Cells["OrderStatus"].Value}\nDate       : {r.Cells["CreatedAt"].Value}\n========================================", "FuelFlow Receipt", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void btnReview_Click(object? sender, EventArgs e)
    {
        if (gridOrders.SelectedRows.Count == 0) return;
        int uid = AppSession.CurrentUser!.UserId; var r = gridOrders.SelectedRows[0];
        if ((r.Cells["OrderStatus"].Value?.ToString() ?? "") != "Completed") { MessageBox.Show("You can only review Completed orders.", "Review", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
        int orderId = Convert.ToInt32(r.Cells["OrderId"].Value); int stationId = Convert.ToInt32(r.Cells["StationId"].Value);
        DataTable existing = DatabaseHelper.QueryTable("SELECT Rating, Comment FROM dbo.OrderReviews WHERE OrderId = @O", new SqlParameter("@O", orderId));
        int curRating = existing.Rows.Count > 0 ? Convert.ToInt32(existing.Rows[0]["Rating"]) : 5;
        string curComment = existing.Rows.Count > 0 ? (existing.Rows[0]["Comment"]?.ToString() ?? "") : "";
        using var dlg = new Form { Text = $"Review Order: {r.Cells["OrderNumber"].Value}", Size = new Size(380, 300), StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false, BackColor = Color.White };
        var cmbRating = new ComboBox { Location = new Point(28, 72), Width = 305, DropDownStyle = ComboBoxStyle.DropDownList }; cmbRating.Items.AddRange(new[] { "5 ★ - Excellent", "4 ★ - Good", "3 ★ - Average", "2 ★ - Fair", "1 ★ - Poor" }); cmbRating.SelectedIndex = Math.Clamp(5 - curRating, 0, 4);
        var txtComment = new TextBox { Location = new Point(28, 128), Width = 305, Height = 64, Multiline = true, Text = curComment, PlaceholderText = "Share your experience..." };
        var btnSubmit = Theme.CreateActionButton("Submit Review", Theme.Success, 145, 36); btnSubmit.Location = new Point(188, 208);
        btnSubmit.Click += (_, _) =>
        {
            int rating = 5 - cmbRating.SelectedIndex;
            if (existing.Rows.Count > 0) DatabaseHelper.ExecuteNonQuery("UPDATE dbo.OrderReviews SET Rating = @R, Comment = @C WHERE OrderId = @O", new SqlParameter("@R", rating), new SqlParameter("@C", txtComment.Text.Trim()), new SqlParameter("@O", orderId));
            else DatabaseHelper.ExecuteNonQuery("INSERT INTO dbo.OrderReviews (OrderId, CustomerId, StationId, Rating, Comment) VALUES (@O, @U, @S, @R, @C)", new SqlParameter("@O", orderId), new SqlParameter("@U", uid), new SqlParameter("@S", stationId), new SqlParameter("@R", rating), new SqlParameter("@C", txtComment.Text.Trim()));
            dlg.DialogResult = DialogResult.OK;
        };
        dlg.Controls.AddRange(new Control[] { new Label { Text = $"Station: {r.Cells["StationName"].Value}", Font = Theme.SubtitleFont, ForeColor = Theme.TextPrimary, Location = new Point(28, 20), AutoSize = true }, new Label { Text = "Rating", Location = new Point(28, 52), AutoSize = true }, cmbRating, new Label { Text = "Review Comment", Location = new Point(28, 108), AutoSize = true }, txtComment, btnSubmit });
        if (dlg.ShowDialog(this) == DialogResult.OK) LoadOrders();
    }

    private void btnDelOrder_Click(object? sender, EventArgs e)
    {
        if (gridOrders.SelectedRows.Count == 0) return;
        int uid = AppSession.CurrentUser!.UserId; var r = gridOrders.SelectedRows[0];
        if ((r.Cells["OrderStatus"].Value?.ToString() ?? "") == "Completed") { MessageBox.Show("Completed orders cannot be deleted.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
        if (MessageBox.Show($"Delete order '{r.Cells["OrderNumber"].Value}'?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
        DatabaseHelper.ExecuteNonQuery("DELETE FROM dbo.FuelOrders WHERE OrderId = @O AND CustomerId = @U", new SqlParameter("@O", Convert.ToInt32(r.Cells["OrderId"].Value)), new SqlParameter("@U", uid));
        LoadOrders();
    }

    // ==================== TAB 4: MY VEHICLES (CRUD) ====================
    private void LoadVehicles(string filter = "")
    {
        int uid = AppSession.CurrentUser?.UserId ?? 0;
        gridVehicles.DataSource = DatabaseHelper.QueryTable(
            @"SELECT v.VehicleId, v.PreferredFuelTypeId, v.BrandModel AS ModelName, v.PlateNumber, v.VehicleType, ISNULL(f.FuelName, 'Any') AS PreferredFuel
              FROM dbo.Vehicles v LEFT JOIN dbo.FuelTypes f ON v.PreferredFuelTypeId = f.FuelTypeId
              WHERE v.CustomerId = @U AND (@Q = '' OR v.BrandModel LIKE '%' + @Q + '%' OR v.PlateNumber LIKE '%' + @Q + '%') ORDER BY v.VehicleId ASC",
            new SqlParameter("@U", uid), new SqlParameter("@Q", filter.Trim()));
    }

    private void txtSearchVeh_TextChanged(object? sender, EventArgs e) => LoadVehicles(txtSearchVeh.Text);
    private void btnClearSearch_Click(object? sender, EventArgs e) => txtSearchVeh.Clear();

    private void btnEditVeh_Click(object? sender, EventArgs e)
    {
        if (gridVehicles.SelectedRows.Count == 0) return;
        var r = gridVehicles.SelectedRows[0]; int vid = Convert.ToInt32(r.Cells["VehicleId"].Value);
        int? curFuel = r.Cells["PreferredFuelTypeId"].Value == DBNull.Value ? null : Convert.ToInt32(r.Cells["PreferredFuelTypeId"].Value);
        var fuels = DatabaseHelper.QueryTable("SELECT FuelTypeId, FuelName FROM dbo.FuelTypes WHERE IsActive = 1");
        using var dlg = new Form { Text = $"Edit Vehicle: {r.Cells["ModelName"].Value}", Size = new Size(360, 335), StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false, BackColor = Color.White };
        var txtM = new TextBox { Location = new Point(30, 45), Width = 280, Text = r.Cells["ModelName"].Value?.ToString() ?? "" };
        var txtP = new TextBox { Location = new Point(30, 100), Width = 280, Text = r.Cells["PlateNumber"].Value?.ToString() ?? "" };
        var cmbT = new ComboBox { Location = new Point(30, 155), Width = 280, DropDownStyle = ComboBoxStyle.DropDownList }; cmbT.Items.AddRange(new[] { "Car", "Motorcycle", "SUV", "Van", "Truck", "Bus", "Auto" }); cmbT.SelectedItem = r.Cells["VehicleType"].Value?.ToString() ?? "Car";
        var cmbF = new ComboBox { Location = new Point(30, 210), Width = 280, DropDownStyle = ComboBoxStyle.DropDownList, DataSource = fuels, DisplayMember = "FuelName", ValueMember = "FuelTypeId" }; if (curFuel.HasValue) cmbF.SelectedValue = curFuel.Value;
        var btnSave = Theme.CreateActionButton("Save Changes", Theme.Success, 130, 36); btnSave.Location = new Point(180, 252);
        btnSave.Click += (_, _) => { if (string.IsNullOrWhiteSpace(txtM.Text)) { MessageBox.Show("Model name is required."); return; } DatabaseHelper.ExecuteNonQuery("UPDATE dbo.Vehicles SET BrandModel = @M, PlateNumber = @P, VehicleType = @T, PreferredFuelTypeId = @F WHERE VehicleId = @V", new SqlParameter("@M", txtM.Text.Trim()), new SqlParameter("@P", txtP.Text.Trim().ToUpperInvariant()), new SqlParameter("@T", cmbT.SelectedItem!.ToString()), new SqlParameter("@F", cmbF.SelectedValue), new SqlParameter("@V", vid)); dlg.DialogResult = DialogResult.OK; };
        dlg.Controls.AddRange(new Control[] { new Label { Text = "Model Name", Location = new Point(30, 25), AutoSize = true }, txtM, new Label { Text = "Plate Number", Location = new Point(30, 80), AutoSize = true }, txtP, new Label { Text = "Vehicle Type", Location = new Point(30, 135), AutoSize = true }, cmbT, new Label { Text = "Preferred Fuel", Location = new Point(30, 190), AutoSize = true }, cmbF, btnSave });
        dlg.ShowDialog(this); LoadVehicles(txtSearchVeh.Text);
    }

    private void btnOrderAgain_Click(object? sender, EventArgs e)
    {
        if (gridVehicles.SelectedRows.Count == 0) { MessageBox.Show("Please select a vehicle first."); return; }
        int uid = AppSession.CurrentUser!.UserId; var row = gridVehicles.SelectedRows[0];
        int vid = Convert.ToInt32(row.Cells["VehicleId"].Value); string modelName = row.Cells["ModelName"].Value?.ToString() ?? ""; string plateNumber = row.Cells["PlateNumber"].Value?.ToString() ?? "";
        int? prefFuelId = row.Cells["PreferredFuelTypeId"].Value == DBNull.Value ? null : Convert.ToInt32(row.Cells["PreferredFuelTypeId"].Value);
        string sqlStations = @"SELECT i.StationId, i.FuelTypeId, s.StationName + ' (' + f.FuelName + ' - ' + CAST(i.SellingPrice AS VARCHAR) + ' BDT/' + f.Unit + ')' AS DisplayName, i.SellingPrice, i.CurrentStock FROM dbo.StationFuelInventory i JOIN dbo.Stations s ON i.StationId = s.StationId JOIN dbo.FuelTypes f ON i.FuelTypeId = f.FuelTypeId WHERE s.PumpStatus = 'Active' AND i.CurrentStock > 0";
        var stnParams = new List<SqlParameter>(); if (prefFuelId.HasValue) { sqlStations += " AND i.FuelTypeId = @PF"; stnParams.Add(new SqlParameter("@PF", prefFuelId.Value)); }
        DataTable stnOptions = DatabaseHelper.QueryTable(sqlStations, stnParams.ToArray());
        if (stnOptions.Rows.Count == 0) { MessageBox.Show("No station currently has stock for this vehicle's fuel type.", "Out of Stock", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
        DataTable lastOrder = DatabaseHelper.QueryTable("SELECT TOP 1 Quantity, Notes FROM dbo.FuelOrders WHERE CustomerId = @U AND VehicleId = @V ORDER BY CreatedAt DESC", new SqlParameter("@U", uid), new SqlParameter("@V", vid));
        decimal lastQty = lastOrder.Rows.Count > 0 ? Convert.ToDecimal(lastOrder.Rows[0]["Quantity"]) : 10m; string lastNote = lastOrder.Rows.Count > 0 ? (lastOrder.Rows[0]["Notes"]?.ToString() ?? "") : "";
        using var dlg = new Form { Text = $"Order Again: {modelName}", Size = new Size(540, 420), StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false, BackColor = Color.White };
        var cmbStn = new ComboBox { Location = new Point(25, 68), Width = 475, DropDownStyle = ComboBoxStyle.DropDownList, DataSource = stnOptions, DisplayMember = "DisplayName", ValueMember = "StationId" };
        var numQty = new NumericUpDown { Location = new Point(25, 125), Width = 225, Minimum = 0, Maximum = 5000, DecimalPlaces = 2, Value = lastQty };
        var cmbPay = new ComboBox { Location = new Point(270, 125), Width = 230, DropDownStyle = ComboBoxStyle.DropDownList }; cmbPay.Items.AddRange(new[] { "Cash", "Card", "MobileBanking" }); cmbPay.SelectedIndex = 0;
        var lblMob = new Label { Text = "Provider", Location = new Point(270, 160), AutoSize = true, Visible = false };
        var cmbMob = new ComboBox { Location = new Point(270, 180), Width = 230, DropDownStyle = ComboBoxStyle.DropDownList, Visible = false }; cmbMob.Items.AddRange(new[] { "bKash", "Nagad" }); cmbMob.SelectedIndex = 0;
        cmbPay.SelectedIndexChanged += (_, _) => { bool isMob = cmbPay.SelectedItem?.ToString() == "MobileBanking"; lblMob.Visible = isMob; cmbMob.Visible = isMob; };
        var txtNote = new TextBox { Location = new Point(25, 180), Width = 225, Height = 55, Multiline = true, Text = lastNote };
        var lblEst = new Label { Font = Theme.SubtitleFont, ForeColor = Theme.Success, Location = new Point(25, 255), AutoSize = true };
        void UpdateEst() { if (cmbStn.SelectedItem is DataRowView drv) lblEst.Text = $"Total: {Convert.ToDecimal(drv["SellingPrice"]) * numQty.Value:N2} BDT  (Available: {Convert.ToDecimal(drv["CurrentStock"]):N1})"; }
        cmbStn.SelectedIndexChanged += (_, _) => UpdateEst(); numQty.ValueChanged += (_, _) => UpdateEst(); UpdateEst();
        var btnConfirm = Theme.CreateActionButton("Confirm Order", Theme.Success, 160, 40); btnConfirm.Location = new Point(340, 315);
        btnConfirm.Click += (_, _) =>
        {
            var drv = (DataRowView)cmbStn.SelectedItem!; int sid = Convert.ToInt32(drv["StationId"]); int fid = Convert.ToInt32(drv["FuelTypeId"]);
            decimal price = Convert.ToDecimal(drv["SellingPrice"]); decimal stock = Convert.ToDecimal(drv["CurrentStock"]); decimal qty = numQty.Value;
            if (qty <= 0) { MessageBox.Show("Please enter a quantity greater than 0."); return; } if (qty > stock) { MessageBox.Show("Quantity exceeds station stock."); return; }
            decimal total = price * qty; string selectedPay = cmbPay.SelectedItem!.ToString()!; string payMethod = selectedPay == "MobileBanking" ? cmbMob.SelectedItem!.ToString()! : selectedPay; string payStatus = payMethod == "Cash" ? "Unpaid" : "Paid"; string note = txtNote.Text.Trim();
            if (selectedPay == "MobileBanking") { using var payDlg = new MobilePaymentDialog(payMethod, total); if (payDlg.ShowDialog(dlg) != DialogResult.OK) return; string txn = $"{payMethod} ({payDlg.AccountNumber}) | {payDlg.TransactionId}"; note = string.IsNullOrEmpty(note) ? txn : $"{note} | {txn}"; }
            else if (selectedPay == "Card") { using var cardDlg = new CardPaymentDialog(total); if (cardDlg.ShowDialog(dlg) != DialogResult.OK) return; string txn = $"Card ({cardDlg.CardMasked}) | {cardDlg.TransactionId}"; note = string.IsNullOrEmpty(note) ? txn : $"{note} | {txn}"; }
            string orderNo = $"ORD-{DateTime.Now:yyyyMMddHHmmss}";
            DatabaseHelper.ExecuteNonQuery("INSERT INTO dbo.FuelOrders (OrderNumber, CustomerId, StationId, FuelTypeId, VehicleId, VehicleModel, PlateNumber, Quantity, UnitPrice, TotalAmount, PaymentMethod, PaymentStatus, OrderStatus, Notes) VALUES (@No, @C, @S, @F, @V, @VM, @PN, @Q, @P, @T, @PM, @PS, 'Pending', @N)",
                new SqlParameter("@No", orderNo), new SqlParameter("@C", uid), new SqlParameter("@S", sid), new SqlParameter("@F", fid), new SqlParameter("@V", vid), new SqlParameter("@VM", modelName), new SqlParameter("@PN", plateNumber), new SqlParameter("@Q", qty), new SqlParameter("@P", price), new SqlParameter("@T", total), new SqlParameter("@PM", payMethod), new SqlParameter("@PS", payStatus), new SqlParameter("@N", note));
            MessageBox.Show($"Order {orderNo} placed successfully!", "Order Confirmed", MessageBoxButtons.OK, MessageBoxIcon.Information); dlg.DialogResult = DialogResult.OK;
        };
        dlg.Controls.AddRange(new Control[] { new Label { Text = $"Vehicle: {modelName}  |  Plate: {(string.IsNullOrEmpty(plateNumber) ? "N/A" : plateNumber)}", Font = Theme.SubtitleFont, ForeColor = Theme.Primary, Location = new Point(25, 18), AutoSize = true }, new Label { Text = "Select Station & Rate", UseMnemonic = false, Location = new Point(25, 48), AutoSize = true }, cmbStn, new Label { Text = "Quantity", Location = new Point(25, 105), AutoSize = true }, numQty, new Label { Text = "Payment Method", Location = new Point(270, 105), AutoSize = true }, cmbPay, lblMob, cmbMob, new Label { Text = "Notes", Location = new Point(25, 160), AutoSize = true }, txtNote, lblEst, btnConfirm });
        if (dlg.ShowDialog(this) == DialogResult.OK) btnOrders_Click(sender, e);
    }

    private void btnDelVeh_Click(object? sender, EventArgs e)
    {
        if (gridVehicles.SelectedRows.Count == 0) return;
        int vid = Convert.ToInt32(gridVehicles.SelectedRows[0].Cells["VehicleId"].Value);
        DatabaseHelper.ExecuteNonQuery("UPDATE dbo.FuelOrders SET VehicleId = NULL WHERE VehicleId = @V; DELETE FROM dbo.Vehicles WHERE VehicleId = @V", new SqlParameter("@V", vid));
        LoadVehicles(txtSearchVeh.Text);
    }
}
