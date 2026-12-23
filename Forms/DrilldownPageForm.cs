using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using FuelManagementSystem.Data;
using FuelManagementSystem.Utilities;

namespace FuelManagementSystem.Forms;

public partial class DrilldownPageForm : Form
{
    public DrilldownPageForm()
    {
        InitializeComponent();
        ApplyRuntimeStyling();
    }

    public DrilldownPageForm(string title, string sql, params SqlParameter[] parameters) : this()
    {
        Text = $"FuelFlow - {title}";
        lblTitle.Text = title;
        grid.DataSource = DatabaseHelper.QueryTable(sql, parameters);
    }

    private void ApplyRuntimeStyling()
    {
        Theme.ApplyRoundedButton(btnBack);
        btnBack.FlatAppearance.MouseOverBackColor = ControlPaint.Dark(Theme.Primary, 0.08f);
        Theme.ApplyTopBarPaint(topBar);
        Theme.ApplyCardBorderPaint(card, 10);
        Theme.StyleGrid(grid);
    }

    private void btnBack_Click(object? sender, EventArgs e)
    {
        Close();
    }

    public static void Open(Form ownerDashboard, string title, string sql, params SqlParameter[] parameters)
    {
        ownerDashboard.Hide();
        using var page = new DrilldownPageForm(title, sql, parameters);
        page.ShowDialog();
        ownerDashboard.Show();
    }
}
