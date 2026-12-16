namespace Chef.Presentation.Dialogs;

internal sealed class NameDialog : Form
{
    private readonly TextBox _name = new() { Width = 380, MaxLength = 100 };
    public string DishName => _name.Text.Trim();
    public NameDialog(string title, string initial)
    {
        Text = title; StartPosition = FormStartPosition.CenterParent;
        Font = new Font("Segoe UI", 10); AutoScaleMode = AutoScaleMode.Dpi;
        FormBorderStyle = FormBorderStyle.FixedDialog; MaximizeBox = false; MinimizeBox = false;
        ClientSize = new Size(440, 160);
        var panel = new FlowLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(18), FlowDirection = FlowDirection.TopDown, WrapContents = false };
        panel.Controls.Add(Ui.Label("Название салата")); panel.Controls.Add(_name); _name.Text = initial;
        var actions = new FlowLayoutPanel { AutoSize = true };
        var ok = Ui.Button("Сохранить", () =>
        {
            if (DishName.Length == 0) throw new InvalidOperationException("Введите название салата.");
            DialogResult = DialogResult.OK;
        });
        var cancel = Ui.Button("Отмена", () => DialogResult = DialogResult.Cancel);
        actions.Controls.AddRange(new Control[] { ok, cancel }); panel.Controls.Add(actions); Controls.Add(panel);
        AcceptButton = ok; CancelButton = cancel;
    }
}
