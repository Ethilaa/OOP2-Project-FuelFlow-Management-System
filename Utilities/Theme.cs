using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace FuelManagementSystem.Utilities;

public static class Theme
{
    public static readonly Color SidebarBg = Color.FromArgb(15, 23, 42);       // Slate 900
    public static readonly Color SidebarHover = Color.FromArgb(30, 41, 59);    // Slate 800
    public static readonly Color SidebarActive = Color.FromArgb(56, 189, 248); // Sky 400
    public static readonly Color PageBg = Color.FromArgb(241, 245, 249);       // Slate 100
    public static readonly Color CardBg = Color.White;
    public static readonly Color BorderColor = Color.FromArgb(226, 232, 240);  // Slate 200
    public static readonly Color TextPrimary = Color.FromArgb(15, 23, 42);     // Slate 900
    public static readonly Color TextMuted = Color.FromArgb(100, 116, 139);    // Slate 500
    public static readonly Color Primary = Color.FromArgb(2, 132, 199);        // Sky 600
    public static readonly Color Success = Color.FromArgb(22, 163, 74);        // Green 600
    public static readonly Color Warning = Color.FromArgb(217, 119, 6);        // Amber 600
    public static readonly Color Danger = Color.FromArgb(220, 38, 38);         // Red 600
    public static readonly Color Purple = Color.FromArgb(124, 58, 237);        // Violet 600

    public static readonly Font TitleFont = new("Segoe UI", 16.5F, FontStyle.Bold);
    public static readonly Font SubtitleFont = new("Segoe UI", 11F, FontStyle.Bold);
    public static readonly Font BodyFont = new("Segoe UI", 9.5F, FontStyle.Regular);
    public static readonly Font SmallFont = new("Segoe UI", 8.5F, FontStyle.Regular);

    public static GraphicsPath CreateRoundedPath(Rectangle rect, int radius)
    {
        var path = new GraphicsPath();
        int d = radius * 2;
        if (d > rect.Width) d = rect.Width;
        if (d > rect.Height) d = rect.Height;
        path.AddArc(rect.X, rect.Y, d, d, 180, 90);
        path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
        path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
        path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }

    public static Button CreateActionButton(string text, Color bgColor, int width = 145, int height = 38)
    {
        Color hoverColor = ControlPaint.Dark(bgColor, 0.08f);
        var btn = new Button
        {
            Text = text,
            UseMnemonic = false,
            BackColor = bgColor,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            Size = new Size(width, height),
            Cursor = Cursors.Hand
        };
        btn.FlatAppearance.BorderSize = 0;
        btn.FlatAppearance.MouseOverBackColor = hoverColor;
        ApplyRoundedButton(btn);
        return btn;
    }

    public static void ApplyRoundedButton(Button btn, int radius = 0)
    {
        btn.Region = null;
    }

    public static void ApplyNavPaint(Button btn)
    {
        btn.Paint += (_, e) =>
        {
            if (btn.Tag is true)
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using var brush = new SolidBrush(SidebarActive);
                using var path = CreateRoundedPath(new Rectangle(0, 8, 4, btn.Height - 16), 2);
                e.Graphics.FillPath(brush, path);
            }
        };
    }

    public static void ApplyTopBarPaint(Panel topBar)
    {
        topBar.Paint += (_, e) =>
        {
            using var pen = new Pen(BorderColor, 1);
            e.Graphics.DrawLine(pen, 0, topBar.Height - 1, topBar.Width, topBar.Height - 1);
        };
    }

    public static void ApplyCardBorderPaint(Panel panel, int radius = 10)
    {
        panel.Paint += (_, e) =>
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var rect = new Rectangle(0, 0, panel.Width - 1, panel.Height - 1);
            using var path = CreateRoundedPath(rect, radius);
            using var pen = new Pen(BorderColor, 1);
            e.Graphics.DrawPath(pen, path);
        };
    }

    public static Button CreateNavButton(string text, string icon = "•")
    {
        var btn = new Button
        {
            Text = $"  {icon}   {text}",
            UseMnemonic = false,
            Dock = DockStyle.Top,
            Height = 48,
            FlatStyle = FlatStyle.Flat,
            BackColor = SidebarBg,
            ForeColor = Color.FromArgb(203, 213, 225),
            TextAlign = ContentAlignment.MiddleLeft,
            Font = new Font("Segoe UI", 10F, FontStyle.Regular),
            Cursor = Cursors.Hand,
            Padding = new Padding(14, 0, 8, 0),
            Tag = false // true when active
        };
        btn.FlatAppearance.BorderSize = 0;
        btn.FlatAppearance.MouseOverBackColor = SidebarHover;
        btn.Paint += (_, e) =>
        {
            if (btn.Tag is true)
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using var brush = new SolidBrush(SidebarActive);
                using var path = CreateRoundedPath(new Rectangle(0, 8, 4, btn.Height - 16), 2);
                e.Graphics.FillPath(brush, path);
            }
        };
        return btn;
    }

    public static void SetNavActive(IEnumerable<Button> buttons, Button active)
    {
        foreach (var b in buttons)
        {
            bool isActive = b == active;
            b.Tag = isActive;
            b.BackColor = isActive ? SidebarHover : SidebarBg;
            b.ForeColor = isActive ? Color.White : Color.FromArgb(203, 213, 225);
            b.Font = new Font("Segoe UI", 10F, isActive ? FontStyle.Bold : FontStyle.Regular);
            b.Invalidate();
        }
    }

    public static void StyleGrid(DataGridView grid)
    {
        grid.BackgroundColor = CardBg;
        grid.BorderStyle = BorderStyle.None;
        grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        grid.GridColor = BorderColor;
        grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        grid.EnableHeadersVisualStyles = false;
        grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
        grid.ColumnHeadersDefaultCellStyle.ForeColor = TextMuted;
        grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(226, 232, 240);
        grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = TextPrimary;
        grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 8.8F, FontStyle.Bold);
        grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(10, 8, 10, 8);
        grid.ColumnHeadersHeight = 42;
        grid.DefaultCellStyle.BackColor = CardBg;
        grid.DefaultCellStyle.ForeColor = TextPrimary;
        grid.DefaultCellStyle.Font = BodyFont;
        grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(224, 242, 254);
        grid.DefaultCellStyle.SelectionForeColor = TextPrimary;
        grid.DefaultCellStyle.Padding = new Padding(10, 6, 10, 6);
        grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 251, 253);
        grid.RowTemplate.Height = 40;
        grid.RowHeadersVisible = false;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.ReadOnly = true;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.MultiSelect = false;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.ScrollBars = ScrollBars.Vertical;
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;

        grid.CellFormatting += (_, e) =>
        {
            if (e.Value == null) return;
            string col = grid.Columns[e.ColumnIndex].Name;
            string val = e.Value.ToString() ?? string.Empty;

            if (col is "OrderStatus" or "Status" or "StockStatus" or "PaymentStatus")
            {
                e.CellStyle!.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                if (val is "Completed" or "HEALTHY" or "Active" or "Paid")
                {
                    e.CellStyle.ForeColor = Success;
                }
                else if (val is "Pending" or "Maintenance")
                {
                    e.CellStyle.ForeColor = Warning;
                }
                else if (val is "Cancelled" or "LOW STOCK" or "Offline" or "Unpaid")
                {
                    e.CellStyle.ForeColor = Danger;
                }
            }
        };
    }

    public static Panel CreateKpiCard(string title, out Label valueLabel, Color accentColor, string glyph = "●")
    {
        var card = new Panel
        {
            BackColor = CardBg,
            Margin = new Padding(0, 0, 14, 14),
            Padding = new Padding(18, 14, 16, 14),
            Height = 104,
            Width = 218
        };

        ApplyKpiCardPaint(card, accentColor, glyph);

        var lblTitle = new Label
        {
            Text = title.ToUpperInvariant(),
            Font = new Font("Segoe UI", 8F, FontStyle.Bold),
            ForeColor = TextMuted,
            Location = new Point(18, 16),
            AutoSize = true
        };

        valueLabel = new Label
        {
            Text = "0",
            Font = new Font("Segoe UI", 19F, FontStyle.Bold),
            ForeColor = TextPrimary,
            Location = new Point(16, 44),
            AutoSize = true
        };

        card.Controls.Add(valueLabel);
        card.Controls.Add(lblTitle);
        return card;
    }

    public static void ApplyKpiCardPaint(Panel card, Color accentColor, string glyph = "●")
    {
        card.Paint += (_, e) =>
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var rect = new Rectangle(0, 0, card.Width - 1, card.Height - 1);
            using var path = CreateRoundedPath(rect, 12);
            using var pen = new Pen(BorderColor, 1);
            e.Graphics.DrawPath(pen, path);

            // Colored icon badge on top-right (above value label)
            var badgeRect = new Rectangle(card.Width - 42, 10, 30, 30);
            using var badgePath = CreateRoundedPath(badgeRect, 6);
            using var badgeBg = new SolidBrush(Color.FromArgb(28, accentColor));
            e.Graphics.FillPath(badgeBg, badgePath);

            using var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            using var glyphBrush = new SolidBrush(accentColor);
            using var glyphFont = new Font(glyph == "৳" ? "Nirmala UI" : "Segoe UI", 12F, FontStyle.Bold);
            e.Graphics.DrawString(glyph, glyphFont, glyphBrush, badgeRect, sf);

            // Bottom subtle accent bar
            using var accentBrush = new SolidBrush(accentColor);
            using var barPath = CreateRoundedPath(new Rectangle(18, card.Height - 5, 48, 3), 2);
            e.Graphics.FillPath(accentBrush, barPath);
        };
    }

    public static void MakeCardClickable(Panel card, Action onClick)
    {
        card.Cursor = Cursors.Hand;
        card.Click += (_, _) => onClick();
        foreach (Control c in card.Controls)
        {
            c.Cursor = Cursors.Hand;
            c.Click += (_, _) => onClick();
        }
    }

    public static Panel CreateTankGaugeCard(string fuelName, string unit, decimal current, decimal capacity, decimal minAlert, decimal price)
    {
        bool isLow = current <= minAlert;
        Color barColor = isLow ? Danger : (current / Math.Max(1, capacity) < 0.35m ? Warning : Success);
        double pct = capacity > 0 ? Math.Min(1.0, (double)(current / capacity)) : 0.0;

        var card = new Panel
        {
            BackColor = CardBg,
            Margin = new Padding(0, 0, 12, 12),
            Size = new Size(220, 96)
        };

        card.Paint += (_, e) =>
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var rect = new Rectangle(0, 0, card.Width - 1, card.Height - 1);
            using var borderPath = CreateRoundedPath(rect, 12);
            using var pen = new Pen(BorderColor, 1);
            e.Graphics.DrawPath(pen, borderPath);
        };

        var lblFuel = new Label
        {
            Text = fuelName,
            Font = new Font("Segoe UI", 11F, FontStyle.Bold),
            ForeColor = TextPrimary,
            Location = new Point(15, 12),
            AutoSize = true
        };

        var lblBadge = new Label
        {
            Text = isLow ? "LOW STOCK" : $"{pct * 100:N0}% FULL",
            Font = new Font("Segoe UI", 8F, FontStyle.Bold),
            ForeColor = barColor,
            Location = new Point(138, 15),
            AutoSize = true
        };

        var lblStock = new Label
        {
            Text = $"{current:N0} / {capacity:N0} {unit}",
            Font = BodyFont,
            ForeColor = TextMuted,
            Location = new Point(15, 42),
            AutoSize = true
        };

        var lblPrice = new Label
        {
            Text = $"Rate: {price:N2} BDT/{unit}",
            Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
            ForeColor = Primary,
            Location = new Point(15, 68),
            AutoSize = true
        };

        card.Controls.AddRange(new Control[] { lblFuel, lblBadge, lblStock, lblPrice });
        return card;
    }

    public static Panel CreateCardContainer(DockStyle dock = DockStyle.Fill)
    {
        var panel = new Panel
        {
            BackColor = CardBg,
            Dock = dock,
            Padding = new Padding(18)
        };
        panel.Paint += (_, e) =>
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var rect = new Rectangle(0, 0, panel.Width - 1, panel.Height - 1);
            using var path = CreateRoundedPath(rect, 10);
            using var pen = new Pen(BorderColor, 1);
            e.Graphics.DrawPath(pen, path);
        };
        return panel;
    }

    public static Panel CreateTopBar(Label headerLabel, Control? rightControl = null)
    {
        var topBar = new Panel
        {
            Dock = DockStyle.Top,
            Height = 66,
            BackColor = Color.White,
            Padding = new Padding(22, 14, 22, 10)
        };
        topBar.Paint += (_, e) =>
        {
            using var pen = new Pen(BorderColor, 1);
            e.Graphics.DrawLine(pen, 0, topBar.Height - 1, topBar.Width, topBar.Height - 1);
        };
        headerLabel.Location = new Point(22, 17);
        topBar.Controls.Add(headerLabel);
        if (rightControl != null) topBar.Controls.Add(rightControl);
        return topBar;
    }
}
