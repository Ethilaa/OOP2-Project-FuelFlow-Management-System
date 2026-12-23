using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using FuelManagementSystem.Data;
using FuelManagementSystem.Utilities;

namespace FuelManagementSystem.Forms;

public partial class SuperAdminDashboardForm : Form
{
    private readonly List<Button> _navButtons = new();

    public SuperAdminDashboardForm()
    {
        InitializeComponent();
        ApplyRuntimeStyling();

        if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || DesignMode || AppSession.CurrentUser == null)
            return;

        // Hide tab headers at runtime while keeping them visible & clickable in Visual Studio Designer
        tabControl.Appearance = TabAppearance.FlatButtons;
        tabControl.ItemSize = new Size(0, 1);
        tabControl.SizeMode = TabSizeMode.Fixed;

        lblUser.Text = $"Signed in: {AppSession.CurrentUser?.FullName}";
        LoadOverview();
    }

    private void ApplyRuntimeStyling()
    {
        _navButtons.AddRange(new[] { btnOverview, btnStations, btnUsers, btnFuels });
        foreach (var btn in _navButtons)
        {
            btn.FlatAppearance.MouseOverBackColor = Theme.SidebarHover;
            Theme.ApplyNavPaint(btn);
        }

        Theme.ApplyRoundedButton(btnLogout);
        btnLogout.FlatAppearance.MouseOverBackColor = ControlPaint.Dark(Theme.Danger, 0.08f);
        Theme.ApplyTopBarPaint(topBar);
        Theme.SetNavActive(_navButtons, btnOverview);

        Theme.ApplyKpiCardPaint(cardStn, Theme.Primary, "◈");
        Theme.ApplyKpiCardPaint(cardAdm, Theme.Success, "◉");
        Theme.ApplyKpiCardPaint(cardCust, Theme.Warning, "★");
        Theme.ApplyKpiCardPaint(cardRev, Theme.Purple, "৳");
        Theme.ApplyCardBorderPaint(cardAlerts);
        Theme.ApplyCardBorderPaint(cardOrders);
        Theme.ApplyCardBorderPaint(cardStations);
        Theme.ApplyCardBorderPaint(cardUsers);
        Theme.ApplyCardBorderPaint(cardFuels);

        Theme.ApplyRoundedButton(btnAddStation); btnAddStation.FlatAppearance.MouseOverBackColor = ControlPaint.Dark(Theme.Primary, 0.08f);
        Theme.ApplyRoundedButton(btnEditStation); btnEditStation.FlatAppearance.MouseOverBackColor = ControlPaint.Dark(Theme.Success, 0.08f);
        Theme.ApplyRoundedButton(btnDeleteStation); btnDeleteStation.FlatAppearance.MouseOverBackColor = ControlPaint.Dark(Theme.Danger, 0.08f);

        Theme.ApplyRoundedButton(btnAddAdmin); btnAddAdmin.FlatAppearance.MouseOverBackColor = ControlPaint.Dark(Theme.Primary, 0.08f);
        Theme.ApplyRoundedButton(btnEditUser); btnEditUser.FlatAppearance.MouseOverBackColor = ControlPaint.Dark(Theme.Success, 0.08f);
        Theme.ApplyRoundedButton(btnDelUser); btnDelUser.FlatAppearance.MouseOverBackColor = ControlPaint.Dark(Theme.Danger, 0.08f);
        Theme.ApplyRoundedButton(btnToggleUser); btnToggleUser.FlatAppearance.MouseOverBackColor = ControlPaint.Dark(Theme.Warning, 0.08f);

        Theme.ApplyRoundedButton(btnAddFuel); btnAddFuel.FlatAppearance.MouseOverBackColor = ControlPaint.Dark(Theme.Primary, 0.08f);
        Theme.ApplyRoundedButton(btnEditFuel); btnEditFuel.FlatAppearance.MouseOverBackColor = ControlPaint.Dark(Theme.Success, 0.08f);
        Theme.ApplyRoundedButton(btnDelFuel); btnDelFuel.FlatAppearance.MouseOverBackColor = ControlPaint.Dark(Theme.Danger, 0.08f);

        Theme.StyleGrid(gridAlerts);
        Theme.StyleGrid(gridOrders);
        Theme.StyleGrid(gridStations);
        Theme.StyleGrid(gridUsers);
        Theme.StyleGrid(gridFuels);
    }

    // ==================== NAVIGATION ====================
    private void btnOverview_Click(object? sender, EventArgs e)
    {
        Theme.SetNavActive(_navButtons, btnOverview);
        _lblHeader.Text = "System Overview";
        tabControl.SelectedTab = tabOverview;
        LoadOverview();
    }

    private void btnStations_Click(object? sender, EventArgs e)
    {
        Theme.SetNavActive(_navButtons, btnStations);
        _lblHeader.Text = "Gas Stations Management";
        tabControl.SelectedTab = tabStations;
        LoadStations();
    }

    private void btnUsers_Click(object? sender, EventArgs e)
    {
        Theme.SetNavActive(_navButtons, btnUsers);
        _lblHeader.Text = "Station Admins & Users";
        tabControl.SelectedTab = tabUsers;
        LoadUsers();
    }

    private void btnFuels_Click(object? sender, EventArgs e)
    {
        Theme.SetNavActive(_navButtons, btnFuels);
        _lblHeader.Text = "Global Fuel Catalog & Base Pricing";
        tabControl.SelectedTab = tabFuels;
        LoadFuels();
    }

    private void btnLogout_Click(object? sender, EventArgs e) => Close();

    // ==================== TAB 1: OVERVIEW ====================
    private void LoadOverview()
    {
        lblStn.Text = Convert.ToString(DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM dbo.Stations WHERE PumpStatus = 'Active'")) ?? "0";
        lblAdm.Text = Convert.ToString(DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM dbo.Users WHERE Role = 'Admin' AND IsActive = 1")) ?? "0";
        lblCust.Text = Convert.ToString(DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM dbo.Users WHERE Role = 'Customer'")) ?? "0";
        decimal rev = Convert.ToDecimal(DatabaseHelper.ExecuteScalar("SELECT ISNULL(SUM(TotalAmount),0) FROM dbo.FuelOrders WHERE OrderStatus = 'Completed'") ?? 0m);
        lblRev.Text = $"{rev:N2}";

        gridAlerts.DataSource = DatabaseHelper.QueryTable(
            @"SELECT s.StationName, f.FuelName, i.CurrentStock, i.MinAlertLevel, i.TankCapacity, f.Unit
              FROM dbo.StationFuelInventory i
              JOIN dbo.Stations s ON i.StationId = s.StationId
              JOIN dbo.FuelTypes f ON i.FuelTypeId = f.FuelTypeId
              WHERE i.CurrentStock <= i.MinAlertLevel
              ORDER BY i.CurrentStock ASC");

        gridOrders.DataSource = DatabaseHelper.QueryTable(
            @"SELECT TOP 25 o.OrderNumber, s.StationName, f.FuelName, o.Quantity, o.TotalAmount, o.PaymentMethod, o.OrderStatus, o.CreatedAt
              FROM dbo.FuelOrders o
              JOIN dbo.Stations s ON o.StationId = s.StationId
              JOIN dbo.FuelTypes f ON o.FuelTypeId = f.FuelTypeId
              ORDER BY o.CreatedAt DESC");
    }

    private void cardStn_Click(object? sender, EventArgs e)
    {
        DrilldownPageForm.Open(this, "Active Stations",
            @"SELECT s.StationId, s.StationCode, s.StationName, s.City, s.Address, s.Phone, s.PumpCount, s.PumpStatus, ISNULL(u.FullName, 'Unassigned') AS OwnerAdmin
              FROM dbo.Stations s LEFT JOIN dbo.Users u ON s.OwnerAdminId = u.UserId WHERE s.PumpStatus = 'Active' ORDER BY s.StationId ASC");
    }

    private void cardAdm_Click(object? sender, EventArgs e)
    {
        DrilldownPageForm.Open(this, "Station Admins",
            @"SELECT u.UserId, u.FullName, u.Username, u.Email, u.Phone, ISNULL(s.StationName, 'Unassigned') AS AssignedStation, u.IsActive
              FROM dbo.Users u LEFT JOIN dbo.Stations s ON s.OwnerAdminId = u.UserId WHERE u.Role = 'Admin' ORDER BY u.UserId ASC");
    }

    private void cardCust_Click(object? sender, EventArgs e)
    {
        DrilldownPageForm.Open(this, "Registered Customers",
            @"SELECT UserId, FullName, Username, Email, Phone, IsActive, CreatedAt FROM dbo.Users WHERE Role = 'Customer' ORDER BY UserId ASC");
    }

    // ==================== TAB 2: GAS STATIONS (CRUD) ====================
    private void LoadStations()
    {
        gridStations.DataSource = DatabaseHelper.QueryTable(
            @"SELECT s.StationId, s.StationCode, s.StationName, s.City, s.Address, s.Phone,
                     s.PumpCount, s.PumpStatus, ISNULL(u.FullName, 'Unassigned') AS OwnerAdmin,
                     ISNULL((SELECT CAST(CAST(AVG(CAST(r.Rating AS DECIMAL(3,1))) AS DECIMAL(3,1)) AS NVARCHAR(10)) + N' ★' FROM dbo.OrderReviews r WHERE r.StationId = s.StationId), N'No Ratings') AS AvgRating
              FROM dbo.Stations s
              LEFT JOIN dbo.Users u ON s.OwnerAdminId = u.UserId
              ORDER BY s.StationId ASC");
    }

    private void btnAddStation_Click(object? sender, EventArgs e) { ShowStationDialog(null); LoadStations(); }

    private void btnEditStation_Click(object? sender, EventArgs e)
    {
        if (gridStations.SelectedRows.Count == 0) return;
        int id = Convert.ToInt32(gridStations.SelectedRows[0].Cells["StationId"].Value);
        ShowStationDialog(id);
        LoadStations();
    }

    private void btnDeleteStation_Click(object? sender, EventArgs e)
    {
        if (gridStations.SelectedRows.Count == 0) return;
        int id = Convert.ToInt32(gridStations.SelectedRows[0].Cells["StationId"].Value);
        string name = gridStations.SelectedRows[0].Cells["StationName"].Value?.ToString() ?? "";
        if (MessageBox.Show($"Delete station '{name}'?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
        try
        {
            DatabaseHelper.ExecuteNonQuery("DELETE FROM dbo.StationFuelInventory WHERE StationId = @Id; DELETE FROM dbo.Stations WHERE StationId = @Id", new SqlParameter("@Id", id));
            LoadStations();
        }
        catch (SqlException)
        {
            if (MessageBox.Show($"'{name}' has existing orders/refills and cannot be hard-deleted.\n\nSet status to Offline instead?", "In Use", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
            {
                DatabaseHelper.ExecuteNonQuery("UPDATE dbo.Stations SET PumpStatus = 'Offline' WHERE StationId = @Id", new SqlParameter("@Id", id));
                LoadStations();
            }
        }
    }

    private void ShowStationDialog(int? editStationId)
    {
        using var dlg = new Form { Text = editStationId.HasValue ? "Update Gas Station" : "Add New Gas Station", Size = new Size(440, 500), StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false, BackColor = Color.White };
        var txtName = new TextBox { Location = new Point(30, 40), Width = 360 };
        var txtCode = new TextBox { Location = new Point(30, 95), Width = 360 };
        var txtCity = new TextBox { Location = new Point(30, 150), Width = 170 };
        var txtPhone = new TextBox { Location = new Point(220, 150), Width = 170 };
        var txtAddr = new TextBox { Location = new Point(30, 205), Width = 360 };
        var numPumps = new NumericUpDown { Location = new Point(30, 260), Width = 170, Minimum = 1, Maximum = 50, Value = 4 };
        var cmbPumpSt = new ComboBox { Location = new Point(220, 260), Width = 170, DropDownStyle = ComboBoxStyle.DropDownList };
        cmbPumpSt.Items.AddRange(new[] { "Active", "Maintenance", "Offline" });
        cmbPumpSt.SelectedIndex = 0;
        var cmbOwner = new ComboBox { Location = new Point(30, 315), Width = 360, DropDownStyle = ComboBoxStyle.DropDownList };
        cmbOwner.DataSource = DatabaseHelper.QueryTable("SELECT UserId, FullName FROM dbo.Users WHERE Role = 'Admin' AND IsActive = 1");
        cmbOwner.DisplayMember = "FullName"; cmbOwner.ValueMember = "UserId";

        if (editStationId.HasValue)
        {
            DataTable dt = DatabaseHelper.QueryTable("SELECT * FROM dbo.Stations WHERE StationId = @Id", new SqlParameter("@Id", editStationId.Value));
            if (dt.Rows.Count > 0)
            {
                var r = dt.Rows[0];
                txtName.Text = r["StationName"]?.ToString() ?? ""; txtCode.Text = r["StationCode"]?.ToString() ?? "";
                txtCity.Text = r["City"]?.ToString() ?? ""; txtPhone.Text = r["Phone"]?.ToString() ?? "";
                txtAddr.Text = r["Address"]?.ToString() ?? ""; numPumps.Value = Convert.ToDecimal(r["PumpCount"]);
                cmbPumpSt.SelectedItem = r["PumpStatus"]?.ToString() ?? "Active";
                if (r["OwnerAdminId"] != DBNull.Value) cmbOwner.SelectedValue = Convert.ToInt32(r["OwnerAdminId"]);
            }
        }

        var btnClear = Theme.CreateActionButton("Clear", Theme.TextMuted, 100, 36); btnClear.Location = new Point(30, 385);
        btnClear.Click += (_, _) => { txtName.Clear(); txtCode.Clear(); txtCity.Clear(); txtPhone.Clear(); txtAddr.Clear(); numPumps.Value = 4; cmbPumpSt.SelectedIndex = 0; };
        var btnSave = Theme.CreateActionButton(editStationId.HasValue ? "Update Station" : "Save Station", Theme.Success, 150, 36); btnSave.Location = new Point(240, 385);
        btnSave.Click += (_, _) =>
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtCode.Text)) { MessageBox.Show("Station Name and Code are required."); return; }
            if (editStationId.HasValue)
                DatabaseHelper.ExecuteNonQuery(@"UPDATE dbo.Stations SET StationName = @N, StationCode = @C, City = @City, Address = @Addr, Phone = @Ph, OwnerAdminId = @Own, PumpCount = @PC, PumpStatus = @PS WHERE StationId = @Id",
                    new SqlParameter("@N", txtName.Text.Trim()), new SqlParameter("@C", txtCode.Text.Trim()), new SqlParameter("@City", txtCity.Text.Trim()), new SqlParameter("@Addr", txtAddr.Text.Trim()), new SqlParameter("@Ph", txtPhone.Text.Trim()), new SqlParameter("@Own", cmbOwner.SelectedValue ?? DBNull.Value), new SqlParameter("@PC", (int)numPumps.Value), new SqlParameter("@PS", cmbPumpSt.SelectedItem!.ToString()), new SqlParameter("@Id", editStationId.Value));
            else
                DatabaseHelper.ExecuteNonQuery(@"INSERT INTO dbo.Stations (StationName, StationCode, City, Address, Phone, OwnerAdminId, PumpCount, PumpStatus) VALUES (@N, @C, @City, @Addr, @Ph, @Own, @PC, @PS)",
                    new SqlParameter("@N", txtName.Text.Trim()), new SqlParameter("@C", txtCode.Text.Trim()), new SqlParameter("@City", txtCity.Text.Trim()), new SqlParameter("@Addr", txtAddr.Text.Trim()), new SqlParameter("@Ph", txtPhone.Text.Trim()), new SqlParameter("@Own", cmbOwner.SelectedValue ?? DBNull.Value), new SqlParameter("@PC", (int)numPumps.Value), new SqlParameter("@PS", cmbPumpSt.SelectedItem!.ToString()));
            dlg.DialogResult = DialogResult.OK;
        };
        dlg.Controls.AddRange(new Control[]
        {
            new Label { Text = "Station Name", Location = new Point(30, 20), AutoSize = true }, txtName,
            new Label { Text = "Station Code (e.g. STN-DHK-01)", Location = new Point(30, 75), AutoSize = true }, txtCode,
            new Label { Text = "City", Location = new Point(30, 130), AutoSize = true }, txtCity,
            new Label { Text = "Phone", Location = new Point(220, 130), AutoSize = true }, txtPhone,
            new Label { Text = "Address (Town, District)", Location = new Point(30, 185), AutoSize = true }, txtAddr,
            new Label { Text = "Pump Count", Location = new Point(30, 240), AutoSize = true }, numPumps,
            new Label { Text = "Pump Status", Location = new Point(220, 240), AutoSize = true }, cmbPumpSt,
            new Label { Text = "Assign Owner Admin", Location = new Point(30, 295), AutoSize = true }, cmbOwner, btnClear, btnSave
        });
        dlg.ShowDialog(this);
    }

    // ==================== TAB 3: ADMINS & USERS (CRUD) ====================
    private void LoadUsers() => gridUsers.DataSource = DatabaseHelper.QueryTable("SELECT UserId, FullName, Username, Email, Phone, Role, IsActive, CreatedAt FROM dbo.Users ORDER BY Role, UserId");

    private void btnAddAdmin_Click(object? sender, EventArgs e) { ShowUserDialog(null); LoadUsers(); }

    private void btnEditUser_Click(object? sender, EventArgs e)
    {
        if (gridUsers.SelectedRows.Count == 0) return;
        int id = Convert.ToInt32(gridUsers.SelectedRows[0].Cells["UserId"].Value);
        ShowUserDialog(id);
        LoadUsers();
    }

    private void btnDelUser_Click(object? sender, EventArgs e)
    {
        if (gridUsers.SelectedRows.Count == 0) return;
        int id = Convert.ToInt32(gridUsers.SelectedRows[0].Cells["UserId"].Value);
        string role = gridUsers.SelectedRows[0].Cells["Role"].Value?.ToString() ?? "";
        string name = gridUsers.SelectedRows[0].Cells["FullName"].Value?.ToString() ?? "";
        if (role == "SuperAdmin") { MessageBox.Show("System Admin cannot be deleted."); return; }
        if (MessageBox.Show($"Delete user '{name}'?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
        try { DatabaseHelper.ExecuteNonQuery("DELETE FROM dbo.Users WHERE UserId = @Id", new SqlParameter("@Id", id)); LoadUsers(); }
        catch (SqlException)
        {
            if (MessageBox.Show($"'{name}' is linked to existing stations or orders.\n\nSuspend this account instead?", "In Use", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
            {
                DatabaseHelper.ExecuteNonQuery("UPDATE dbo.Users SET IsActive = 0 WHERE UserId = @Id", new SqlParameter("@Id", id));
                LoadUsers();
            }
        }
    }

    private void btnToggleUser_Click(object? sender, EventArgs e)
    {
        if (gridUsers.SelectedRows.Count == 0) return;
        int id = Convert.ToInt32(gridUsers.SelectedRows[0].Cells["UserId"].Value);
        if ((gridUsers.SelectedRows[0].Cells["Role"].Value?.ToString() ?? "") == "SuperAdmin") { MessageBox.Show("System Admin cannot be suspended."); return; }
        bool active = Convert.ToBoolean(gridUsers.SelectedRows[0].Cells["IsActive"].Value);
        DatabaseHelper.ExecuteNonQuery("UPDATE dbo.Users SET IsActive = @A WHERE UserId = @Id", new SqlParameter("@A", !active), new SqlParameter("@Id", id));
        LoadUsers();
    }

    private void ShowUserDialog(int? editUserId)
    {
        bool isEdit = editUserId.HasValue;
        using var dlg = new Form { Text = isEdit ? "Update User" : "Create Station Admin", Size = new Size(400, isEdit ? 365 : 420), StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false, BackColor = Color.White };
        var txtName = new TextBox { Location = new Point(30, 45), Width = 320 };
        var txtUser = new TextBox { Location = new Point(30, 100), Width = 320 };
        var txtEmail = new TextBox { Location = new Point(30, 155), Width = 320 };
        var txtPhone = new TextBox { Location = new Point(30, 210), Width = 320 };
        var txtPass = new TextBox { Location = new Point(30, 265), Width = 320, UseSystemPasswordChar = true, Visible = !isEdit };
        var lblPass = new Label { Text = "Initial Password", Location = new Point(30, 245), AutoSize = true, Visible = !isEdit };

        if (isEdit)
        {
            DataTable dt = DatabaseHelper.QueryTable("SELECT FullName, Username, Email, Phone FROM dbo.Users WHERE UserId = @Id", new SqlParameter("@Id", editUserId!.Value));
            if (dt.Rows.Count > 0) { var r = dt.Rows[0]; txtName.Text = r["FullName"]?.ToString() ?? ""; txtUser.Text = r["Username"]?.ToString() ?? ""; txtEmail.Text = r["Email"]?.ToString() ?? ""; txtPhone.Text = r["Phone"]?.ToString() ?? ""; }
        }

        int btnY = isEdit ? 260 : 315;
        var btnClear = Theme.CreateActionButton("Clear", Theme.TextMuted, 95, 36); btnClear.Location = new Point(30, btnY);
        btnClear.Click += (_, _) => { txtName.Clear(); txtUser.Clear(); txtEmail.Clear(); txtPhone.Clear(); if (!isEdit) txtPass.Clear(); };
        var btnSave = Theme.CreateActionButton(isEdit ? "Save Changes" : "Create Admin", Theme.Success, 145, 36); btnSave.Location = new Point(205, btnY);
        btnSave.Click += (_, _) =>
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtUser.Text) || (!isEdit && string.IsNullOrWhiteSpace(txtPass.Text))) { MessageBox.Show(isEdit ? "Name and Username are required." : "Name, Username, and Password are required."); return; }
            if (isEdit)
            {
                if (Convert.ToInt32(DatabaseHelper.ExecuteScalar("SELECT COUNT(1) FROM dbo.Users WHERE Username = @U AND UserId <> @Id", new SqlParameter("@U", txtUser.Text.Trim()), new SqlParameter("@Id", editUserId!.Value))) > 0) { MessageBox.Show("Username is already taken by another user."); return; }
                DatabaseHelper.ExecuteNonQuery("UPDATE dbo.Users SET FullName = @N, Username = @U, Email = @E, Phone = @P WHERE UserId = @Id", new SqlParameter("@N", txtName.Text.Trim()), new SqlParameter("@U", txtUser.Text.Trim()), new SqlParameter("@E", txtEmail.Text.Trim()), new SqlParameter("@P", txtPhone.Text.Trim()), new SqlParameter("@Id", editUserId!.Value));
            }
            else
            {
                DatabaseHelper.ExecuteNonQuery("INSERT INTO dbo.Users (FullName, Username, Email, Phone, [Password], Role, IsActive) VALUES (@N, @U, @E, @P, @Pass, 'Admin', 1)", new SqlParameter("@N", txtName.Text.Trim()), new SqlParameter("@U", txtUser.Text.Trim()), new SqlParameter("@E", txtEmail.Text.Trim()), new SqlParameter("@P", txtPhone.Text.Trim()), new SqlParameter("@Pass", txtPass.Text));
            }
            dlg.DialogResult = DialogResult.OK;
        };
        dlg.Controls.AddRange(new Control[]
        {
            new Label { Text = "Full Name", Location = new Point(30, 25), AutoSize = true }, txtName,
            new Label { Text = "Username", Location = new Point(30, 80), AutoSize = true }, txtUser,
            new Label { Text = "Email", Location = new Point(30, 135), AutoSize = true }, txtEmail,
            new Label { Text = "Phone", Location = new Point(30, 190), AutoSize = true }, txtPhone, lblPass, txtPass, btnClear, btnSave
        });
        dlg.ShowDialog(this);
    }

    // ==================== TAB 4: FUEL CATALOG (CRUD) ====================
    private void LoadFuels() => gridFuels.DataSource = DatabaseHelper.QueryTable("SELECT FuelTypeId, FuelName, Unit, BasePrice, Description, IsActive FROM dbo.FuelTypes ORDER BY FuelTypeId ASC");

    private void btnAddFuel_Click(object? sender, EventArgs e)
    {
        using var dlg = new Form { Text = "Add Fuel Type", Size = new Size(380, 290), StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog, BackColor = Color.White };
        var txtName = new TextBox { Location = new Point(30, 45), Width = 300 };
        var cmbUnit = new ComboBox { Location = new Point(30, 100), Width = 140, DropDownStyle = ComboBoxStyle.DropDownList }; cmbUnit.Items.AddRange(new[] { "Liter", "Kg" }); cmbUnit.SelectedIndex = 0;
        var numPrice = new NumericUpDown { Location = new Point(185, 100), Width = 145, Maximum = 5000, DecimalPlaces = 2, Value = 120 };
        var txtDesc = new TextBox { Location = new Point(30, 155), Width = 300 };
        var btnClear = Theme.CreateActionButton("Clear", Theme.TextMuted, 90, 36); btnClear.Location = new Point(30, 198);
        btnClear.Click += (_, _) => { txtName.Clear(); cmbUnit.SelectedIndex = 0; numPrice.Value = 120; txtDesc.Clear(); };
        var btnSave = Theme.CreateActionButton("Save Fuel", Theme.Success, 120, 36); btnSave.Location = new Point(210, 198);
        btnSave.Click += (_, _) =>
        {
            if (string.IsNullOrWhiteSpace(txtName.Text)) { MessageBox.Show("Fuel Name is required."); return; }
            DatabaseHelper.ExecuteNonQuery("INSERT INTO dbo.FuelTypes (FuelName, FuelCode, Unit, BasePrice, Description) VALUES (@N, @C, @U, @P, @D)",
                new SqlParameter("@N", txtName.Text.Trim()), new SqlParameter("@C", $"FL-{DateTime.Now:HHmmss}"), new SqlParameter("@U", cmbUnit.SelectedItem!.ToString()), new SqlParameter("@P", numPrice.Value), new SqlParameter("@D", txtDesc.Text.Trim()));
            dlg.DialogResult = DialogResult.OK;
        };
        dlg.Controls.AddRange(new Control[]
        {
            new Label { Text = "Fuel Name", Location = new Point(30, 25), AutoSize = true }, txtName,
            new Label { Text = "Unit & Base Price", UseMnemonic = false, Location = new Point(30, 80), AutoSize = true }, cmbUnit, numPrice,
            new Label { Text = "Description", Location = new Point(30, 135), AutoSize = true }, txtDesc, btnClear, btnSave
        });
        dlg.ShowDialog(this);
        LoadFuels();
    }

    private void btnEditFuel_Click(object? sender, EventArgs e)
    {
        if (gridFuels.SelectedRows.Count == 0) return;
        var row = gridFuels.SelectedRows[0];
        int id = Convert.ToInt32(row.Cells["FuelTypeId"].Value);
        string curName = row.Cells["FuelName"].Value?.ToString() ?? "";
        string curUnit = row.Cells["Unit"].Value?.ToString() ?? "Liter";
        decimal curPrice = Convert.ToDecimal(row.Cells["BasePrice"].Value);
        string curDesc = row.Cells["Description"].Value?.ToString() ?? "";
        bool curActive = Convert.ToBoolean(row.Cells["IsActive"].Value);

        using var dlg = new Form { Text = $"Update Fuel Type: {curName}", Size = new Size(380, 325), StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog, BackColor = Color.White };
        var txtName = new TextBox { Location = new Point(30, 45), Width = 300, Text = curName };
        var cmbUnit = new ComboBox { Location = new Point(30, 100), Width = 140, DropDownStyle = ComboBoxStyle.DropDownList }; cmbUnit.Items.AddRange(new[] { "Liter", "Kg" }); cmbUnit.SelectedItem = curUnit;
        var numPrice = new NumericUpDown { Location = new Point(185, 100), Width = 145, Maximum = 5000, DecimalPlaces = 2, Value = curPrice };
        var txtDesc = new TextBox { Location = new Point(30, 155), Width = 300, Text = curDesc };
        var chkActive = new CheckBox { Text = "Is Active", Location = new Point(30, 192), AutoSize = true, Checked = curActive };
        var btnOk = Theme.CreateActionButton("Save Changes", Theme.Success, 130, 36); btnOk.Location = new Point(200, 228);
        btnOk.Click += (_, _) =>
        {
            if (string.IsNullOrWhiteSpace(txtName.Text)) { MessageBox.Show("Fuel Name is required."); return; }
            DatabaseHelper.ExecuteNonQuery("UPDATE dbo.FuelTypes SET FuelName = @N, Unit = @U, BasePrice = @P, Description = @D, IsActive = @A WHERE FuelTypeId = @Id",
                new SqlParameter("@N", txtName.Text.Trim()), new SqlParameter("@U", cmbUnit.SelectedItem!.ToString()), new SqlParameter("@P", numPrice.Value), new SqlParameter("@D", txtDesc.Text.Trim()), new SqlParameter("@A", chkActive.Checked), new SqlParameter("@Id", id));
            dlg.DialogResult = DialogResult.OK;
        };
        dlg.Controls.AddRange(new Control[]
        {
            new Label { Text = "Fuel Name", Location = new Point(30, 25), AutoSize = true }, txtName,
            new Label { Text = "Unit & Base Price", UseMnemonic = false, Location = new Point(30, 80), AutoSize = true }, cmbUnit, numPrice,
            new Label { Text = "Description", Location = new Point(30, 135), AutoSize = true }, txtDesc, chkActive, btnOk
        });
        dlg.ShowDialog(this);
        LoadFuels();
    }

    private void btnDelFuel_Click(object? sender, EventArgs e)
    {
        if (gridFuels.SelectedRows.Count == 0) return;
        int id = Convert.ToInt32(gridFuels.SelectedRows[0].Cells["FuelTypeId"].Value);
        string name = gridFuels.SelectedRows[0].Cells["FuelName"].Value?.ToString() ?? "";
        if (MessageBox.Show($"Delete fuel type '{name}'?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
        try { DatabaseHelper.ExecuteNonQuery("DELETE FROM dbo.FuelTypes WHERE FuelTypeId = @Id", new SqlParameter("@Id", id)); LoadFuels(); }
        catch (SqlException)
        {
            if (MessageBox.Show($"'{name}' is already used in existing station tanks or orders and cannot be hard-deleted.\n\nDo you want to deactivate it instead?", "In Use", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
            {
                DatabaseHelper.ExecuteNonQuery("UPDATE dbo.FuelTypes SET IsActive = 0 WHERE FuelTypeId = @Id", new SqlParameter("@Id", id));
                LoadFuels();
            }
        }
    }
}
