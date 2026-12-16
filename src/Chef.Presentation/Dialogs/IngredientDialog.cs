using Chef.Services.Contracts;
namespace Chef.Presentation.Dialogs;

internal sealed class IngredientDialog : Form
{
    private readonly IChefService _service;
    private readonly TextBox _name = new() { MaxLength = 100, Dock = DockStyle.Fill };
    private readonly ComboBox _kind = new() { DropDownStyle = ComboBoxStyle.DropDownList, Dock = DockStyle.Fill };
    private readonly NumericUpDown _calories = Ui.Number(0, 10000, 25, 2);
    private readonly TextBox _cut = new() { Text = "кубиками", MaxLength = 100, Dock = DockStyle.Fill };
    private readonly TextBox _base = new() { Text = "растительное масло", MaxLength = 100, Dock = DockStyle.Fill };
    public Guid CreatedId { get; private set; }
    public IngredientDialog(IChefService service)
    {
        _service = service; Text = "Новый ингредиент каталога"; StartPosition = FormStartPosition.CenterParent;
        Font = new Font("Segoe UI", 10); AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(580, 420); MinimumSize = new Size(580, 450);
        MaximizeBox = false; MinimizeBox = false;
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, AutoScroll = true, ColumnCount = 2, Padding = new Padding(18) };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 220)); layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        _kind.Items.AddRange(new object[] { "Овощ", "Заправка" });
        Add("Название", _name); Add("Категория", _kind); Add("Калорийность, ккал на 100 г", _calories);
        Add("Способ нарезки", _cut); Add("Основа заправки", _base);
        var buttons = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Fill };
        var ok = Ui.Button("Добавить в каталог", Submit);
        var cancel = Ui.Button("Отмена", () => DialogResult = DialogResult.Cancel);
        buttons.Controls.AddRange(new Control[] { ok, cancel }); Add("", buttons);
        Controls.Add(layout); AcceptButton = ok; CancelButton = cancel;
        _kind.SelectedIndexChanged += (_, _) =>
        {
            _cut.Enabled = _kind.SelectedIndex == 0;
            _base.Enabled = _kind.SelectedIndex == 1;
        };
        _kind.SelectedIndex = 0;
        void Add(string caption, Control control)
        {
            int row = layout.RowCount++; layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.Controls.Add(Ui.Label(caption), 0, row); control.Margin = new Padding(5, 8, 5, 8); layout.Controls.Add(control, 1, row);
        }
    }
    private void Submit()
    {
        CreatedId = _service.AddCatalogIngredient(new NewIngredientRequest(new[] { IngredientKind.Vegetable, IngredientKind.Dressing }[_kind.SelectedIndex],
            _name.Text, _calories.Value, _cut.Text, _base.Text));
        DialogResult = DialogResult.OK;
    }
}
