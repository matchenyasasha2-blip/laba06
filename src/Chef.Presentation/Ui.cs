namespace Chef.Presentation;

internal static class Ui
{
    public static Button Button(string text, Action action)
    {
        var button = new Button { Text = text, AutoSize = true, Padding = new Padding(10, 5, 10, 5), Margin = new Padding(4) };
        button.Click += (_, _) => Run(action);
        return button;
    }
    public static void Run(Action action)
    {
        try { action(); }
        catch (Exception ex) { MessageBox.Show(ex.Message, "Не удалось выполнить действие", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
    }
    public static DataGridView Grid(params (string Property, string Caption, float Width)[] columns)
    {
        var grid = new DataGridView
        {
            Dock = DockStyle.Fill, AutoGenerateColumns = false, ReadOnly = true,
            AllowUserToAddRows = false, AllowUserToDeleteRows = false, AllowUserToResizeRows = false,
            MultiSelect = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            RowHeadersVisible = false, BackgroundColor = Color.White, BorderStyle = BorderStyle.FixedSingle,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, RowTemplate = { Height = 30 },
            AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells,
            ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        };
        grid.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
        grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 248, 250);
        foreach (var column in columns)
        {
            var cell = new DataGridViewTextBoxColumn { DataPropertyName = column.Property, HeaderText = column.Caption,
                FillWeight = column.Width, MinimumWidth = 65, SortMode = DataGridViewColumnSortMode.NotSortable };
            if (column.Property is "Calories" or "CaloriesPer100Grams" or "WeightGrams") cell.DefaultCellStyle.Format = "0.##";
            grid.Columns.Add(cell);
        }
        return grid;
    }
    public static NumericUpDown Number(decimal min, decimal max, decimal value, int decimals = 1) => new()
    {
        Minimum = min, Maximum = max, Value = value, DecimalPlaces = decimals,
        Width = 130, ThousandsSeparator = true, Margin = new Padding(5)
    };
    public static Label Label(string text) => new() { Text = text, AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(5, 10, 5, 5) };
}
