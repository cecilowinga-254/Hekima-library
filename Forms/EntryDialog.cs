using System.Drawing;
using System.Windows.Forms;

namespace HekimaLibrarySystem.Forms;

// Reusable small form for new/edit book, member, loan, user and settings dialogs.
public sealed class EntryDialog : Form
{
    private readonly TableLayoutPanel _fields;
    private readonly Dictionary<string, Control> _inputs = new();

    public EntryDialog(string title)
    {
        Text = title;
        StartPosition = FormStartPosition.CenterParent;
        BackColor = Theme.White;
        ClientSize = new Size(470, 200);
        MinimumSize = new Size(460, 210);
        Font = Theme.Font();
        AutoScaleMode = AutoScaleMode.Font;
        var footer = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill, Height = 65, FlowDirection = FlowDirection.RightToLeft,
            BackColor = Theme.Background, Padding = new Padding(14, 12, 18, 8)
        };
        var save = Theme.Button("Save", true, 100);
        save.DialogResult = DialogResult.OK;
        var cancel = Theme.Button("Cancel", false, 100);
        cancel.DialogResult = DialogResult.Cancel;
        footer.Controls.Add(save);
        footer.Controls.Add(cancel);
        _fields = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, ColumnCount = 2, AutoScroll = true,
            Padding = new Padding(22, 18, 22, 14), BackColor = Theme.White
        };
        _fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));
        _fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60));
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, RowCount = 2, ColumnCount = 1,
            BackColor = Theme.White
        };
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 65));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.Controls.Add(_fields, 0, 0);
        layout.Controls.Add(footer, 0, 1);
        Controls.Add(layout);
        AcceptButton = save;
        CancelButton = cancel;
    }

    private void Add(string name, string label, Control input)
    {
        if (_inputs.ContainsKey(name)) throw new InvalidOperationException("Duplicate field: " + name);
        int row = _fields.RowCount++;
        _fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 51));
        var lab = Theme.Label(label, 9, true);
        lab.Margin = new Padding(0, 12, 5, 0);
        input.Dock = DockStyle.Top;
        input.Margin = new Padding(0, 5, 0, 0);
        input.Height = 34;
        _fields.Controls.Add(lab, 0, row);
        _fields.Controls.Add(input, 1, row);
        _inputs[name] = input;
        ClientSize = new Size(470, Math.Min(665, Math.Max(230, (_fields.RowCount * 51) + 113)));
    }

    public void AddText(string key, string label, string value = "", bool password = false)
    {
        Add(key, label, new TextBox
        {
            Text = value, Font = Theme.Font(10), BorderStyle = BorderStyle.FixedSingle,
            UseSystemPasswordChar = password
        });
    }

    public void AddNumber(string key, string label, int value = 1, int min = 0, int max = 100000)
    {
        Add(key, label, new NumericUpDown
        {
            Minimum = min, Maximum = max, Value = Math.Clamp(value, min, max),
            Font = Theme.Font(10)
        });
    }

    public void AddMoney(string key, string label, decimal value = 0)
    {
        Add(key, label, new NumericUpDown
        {
            Minimum = 0, Maximum = 10000, DecimalPlaces = 2, Increment = 1,
            Value = Math.Clamp(value, 0, 10000), Font = Theme.Font(10)
        });
    }

    public void AddChoice(string key, string label,
        IEnumerable<(int Id, string Name)> choices, int selected = 0)
    {
        var cb = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Font = Theme.Font(9) };
        foreach (var choice in choices) cb.Items.Add(new Choice(choice.Id, choice.Name));
        if (cb.Items.Count > 0)
        {
            cb.SelectedIndex = 0;
            for (int i = 0; i < cb.Items.Count; i++)
                if (((Choice)cb.Items[i]!).Id == selected) cb.SelectedIndex = i;
        }
        Add(key, label, cb);
    }

    public void AddOptions(string key, string label, string[] options, string selected = "")
    {
        var cb = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Font = Theme.Font(10) };
        cb.Items.AddRange(options);
        if (cb.Items.Count > 0) cb.SelectedItem = options.Contains(selected) ? selected : options[0];
        Add(key, label, cb);
    }

    public void AddDate(string key, string label, DateTime date)
    {
        Add(key, label, new DateTimePicker { Format = DateTimePickerFormat.Short, Value = date });
    }

    public void AddCheck(string key, string label, bool check)
    {
        Add(key, label, new CheckBox { Checked = check, Text = "Active", Font = Theme.Font(10) });
    }

    public string TextValue(string key) => ((TextBox)_inputs[key]).Text;
    public int IntValue(string key) => (int)((NumericUpDown)_inputs[key]).Value;
    public decimal MoneyValue(string key) => ((NumericUpDown)_inputs[key]).Value;
    public int IdValue(string key) => ((Choice)((ComboBox)_inputs[key]).SelectedItem!).Id;
    public string OptionValue(string key) => Convert.ToString(((ComboBox)_inputs[key]).SelectedItem) ?? "";
    public DateTime DateValue(string key) => ((DateTimePicker)_inputs[key]).Value.Date;
    public bool CheckValue(string key) => ((CheckBox)_inputs[key]).Checked;

    private sealed record Choice(int Id, string Name)
    {
        public override string ToString() => Name;
    }
}
