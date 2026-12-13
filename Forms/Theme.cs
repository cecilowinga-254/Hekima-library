using System.Drawing;
using System.Windows.Forms;

namespace HekimaLibrarySystem.Forms;

// One place to modify the application colours and common Windows Forms controls.
internal static class Theme
{
    public static readonly Color Plum = ColorTranslator.FromHtml("#38264A");
    public static readonly Color Purple = ColorTranslator.FromHtml("#7651A6");
    public static readonly Color Lilac = ColorTranslator.FromHtml("#DCCCED");
    public static readonly Color Sage = ColorTranslator.FromHtml("#D9E5DF");
    public static readonly Color White = Color.White;
    public static readonly Color Background = Color.FromArgb(249, 248, 251);
    public static readonly Color Border = Color.FromArgb(230, 224, 237);
    public static readonly Color Muted = Color.FromArgb(105, 93, 119);

    public static Font Font(int size = 10, FontStyle style = FontStyle.Regular) =>
        new("Segoe UI", size, style);

    public static Label Label(string text, int size = 10, bool bold = false) => new()
    {
        Text = text, AutoSize = true, ForeColor = Plum,
        Font = Font(size, bold ? FontStyle.Bold : FontStyle.Regular)
    };

    public static Button Button(string text, bool primary = true, int width = 140)
    {
        var b = new Button
        {
            Text = text, Height = 38, Width = width, UseMnemonic = false,
            FlatStyle = FlatStyle.Flat, BackColor = primary ? Purple : White,
            ForeColor = primary ? White : Plum, Font = Font(9, FontStyle.Bold),
            Cursor = Cursors.Hand, Margin = new Padding(0, 0, 9, 0)
        };
        b.FlatAppearance.BorderSize = primary ? 0 : 1;
        b.FlatAppearance.BorderColor = Border;
        b.FlatAppearance.MouseOverBackColor = primary ? Plum : Lilac;
        return b;
    }

    public static DataGridView Grid()
    {
        var g = new DataGridView
        {
            BackgroundColor = White, BorderStyle = BorderStyle.None, Dock = DockStyle.Fill,
            AllowUserToAddRows = false, AllowUserToDeleteRows = false,
            AllowUserToResizeRows = false, ReadOnly = true,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false,
            RowHeadersVisible = false, EnableHeadersVisualStyles = false,
            ColumnHeadersHeight = 42, RowTemplate = { Height = 35 },
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            GridColor = Border, CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
        };
        g.ColumnHeadersDefaultCellStyle.BackColor = Lilac;
        g.ColumnHeadersDefaultCellStyle.ForeColor = Plum;
        g.ColumnHeadersDefaultCellStyle.Font = Font(9, FontStyle.Bold);
        g.ColumnHeadersDefaultCellStyle.SelectionBackColor = Lilac;
        g.DefaultCellStyle.BackColor = White;
        g.DefaultCellStyle.ForeColor = Plum;
        g.DefaultCellStyle.Font = Font(9);
        g.DefaultCellStyle.SelectionBackColor = Sage;
        g.DefaultCellStyle.SelectionForeColor = Plum;
        g.AlternatingRowsDefaultCellStyle.BackColor = Background;
        g.AlternatingRowsDefaultCellStyle.ForeColor = Plum;
        return g;
    }

    // Drawn rather than clipped labels: handles high-DPI and narrow sidebars.
    public static Panel Brand(bool large = false)
    {
        var p = new Panel { Dock = DockStyle.Top, Height = large ? 150 : 137, BackColor = Plum };
        p.Paint += (_, e) =>
        {
            int left = large ? 34 : 22;
            int maxW = Math.Max(160, p.Width - left - 17);
            const TextFormatFlags flags = TextFormatFlags.NoPadding | TextFormatFlags.SingleLine;
            using var title = Fit(e.Graphics, "HEKIMA", large ? 34 : 27, maxW, true);
            using var sub = Fit(e.Graphics, "LIBRARY MANAGEMENT SYSTEM", large ? 11 : 10, maxW, false);
            TextRenderer.DrawText(e.Graphics, "HEKIMA", title,
                new Rectangle(left, large ? 22 : 17, maxW, 52), White, flags);
            TextRenderer.DrawText(e.Graphics, "LIBRARY MANAGEMENT SYSTEM", sub,
                new Rectangle(left, large ? 83 : 70, maxW, 31), Lilac, flags);
            using var brush = new SolidBrush(Lilac);
            e.Graphics.FillRectangle(brush, left, large ? 121 : 106, 50, 3);
        };
        p.Resize += (_, _) => p.Invalidate();
        return p;
    }

    private static Font Fit(Graphics g, string label, int start, int width, bool bold)
    {
        for (int pt = start; pt >= 8; pt--)
        {
            var f = Font(pt, bold ? FontStyle.Bold : FontStyle.Regular);
            if (TextRenderer.MeasureText(g, label, f, new Size(3000, 100),
                TextFormatFlags.NoPadding | TextFormatFlags.SingleLine).Width <= width)
                return f;
            f.Dispose();
        }
        return Font(8);
    }

    public static void PrettyColumns(DataGridView grid, params (string Key, string Header)[] columns)
    {
        foreach (var (key, header) in columns)
            if (grid.Columns.Contains(key)) grid.Columns[key]!.HeaderText = header;
        foreach (DataGridViewColumn c in grid.Columns)
        {
            if (c.ValueType == typeof(DateTime)) c.DefaultCellStyle.Format = "dd MMM yyyy";
            if (c.ValueType == typeof(decimal)) c.DefaultCellStyle.Format = "N2";
        }
        grid.ClearSelection();
    }
}
