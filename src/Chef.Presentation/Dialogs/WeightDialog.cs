namespace Chef.Presentation.Dialogs;

internal sealed class WeightDialog : Form
{
    private readonly NumericUpDown _weight;
    public decimal WeightGrams => _weight.Value;
    public WeightDialog(string ingredientName, decimal currentWeight)
    {
        Text = "Изменить массу порции"; StartPosition = FormStartPosition.CenterParent;
        Font = new Font("Segoe UI", 10); AutoScaleMode = AutoScaleMode.Dpi;
        FormBorderStyle = FormBorderStyle.FixedDialog; MaximizeBox = false; MinimizeBox = false;
        ClientSize = new Size(440, 190);
        var panel = new FlowLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(18), FlowDirection = FlowDirection.TopDown, WrapContents = false };
        panel.Controls.Add(Ui.Label(ingredientName)); panel.Controls.Add(Ui.Label("Масса порции, г"));
        _weight = Ui.Number(0.1m, 100000m, currentWeight); panel.Controls.Add(_weight);
        var actions = new FlowLayoutPanel { AutoSize = true };
        var ok = Ui.Button("Применить", () => DialogResult = DialogResult.OK);
        var cancel = Ui.Button("Отмена", () => DialogResult = DialogResult.Cancel);
        actions.Controls.AddRange(new Control[] { ok, cancel }); panel.Controls.Add(actions); Controls.Add(panel);
        AcceptButton = ok; CancelButton = cancel;
    }
}
