using System.Text;
using Chef.Presentation.Dialogs;
using Chef.Services.Contracts;
namespace Chef.Presentation;

internal sealed class MainForm : Form
{
    private readonly IChefService _service;
    private readonly ComboBox _salads = new() { Width = 330, DropDownStyle = ComboBoxStyle.DropDownList, DisplayMember = nameof(SaladOption.Name) };
    private readonly DataGridView _catalog = Ui.Grid(("Name", "Ингредиент", 130), ("Category", "Категория", 95), ("CaloriesPer100Grams", "Ккал / 100 г", 75));
    private readonly DataGridView _composition = CompositionGrid();
    private readonly DataGridView _found = CompositionGrid();
    private readonly NumericUpDown _portion = Ui.Number(0.1m, 100000m, 100);
    private readonly NumericUpDown _min = Ui.Number(0, 10000000m, 20);
    private readonly NumericUpDown _max = Ui.Number(0, 10000000m, 40);
    private readonly Label _totals = new() { AutoSize = true, Font = new Font("Segoe UI", 11, FontStyle.Bold), Margin = new Padding(8) };
    private readonly Label _searchInfo = Ui.Label("Задайте диапазон калорийности порции и нажмите «Найти овощи». Границы включены.");
    private readonly TabControl _tabs = new() { Dock = DockStyle.Fill };
    private readonly ToolStripStatusLabel _status = new("Изменения сохраняются автоматически.");
    private bool _loading;
    private Guid CurrentSaladId => (_salads.SelectedItem as SaladOption)?.Id
        ?? throw new InvalidOperationException("Сначала создайте или выберите салат.");
    public MainForm(IChefService service)
    {
        _service = service; Text = "Шеф-повар — Лабораторная работа №6";
        Font = new Font("Segoe UI", 10); AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(1320, 820); MinimumSize = new Size(1100, 720); StartPosition = FormStartPosition.CenterScreen;
        var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, Padding = new Padding(12) };
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize)); root.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        var toolbar = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, WrapContents = true };
        toolbar.Controls.Add(Ui.Label("Салат:")); toolbar.Controls.Add(_salads);
        toolbar.Controls.Add(Ui.Button("Новый салат", NewSalad)); toolbar.Controls.Add(Ui.Button("Переименовать", RenameSalad));
        toolbar.Controls.Add(Ui.Button("Экспорт рецепта", Export)); toolbar.Controls.Add(Ui.Button("Обновить", () => ReloadAll()));
        root.Controls.Add(toolbar, 0, 0);
        var columns = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
        columns.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36)); columns.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 64));
        var left = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4, Padding = new Padding(0, 8, 10, 0) };
        left.RowStyles.Add(new RowStyle(SizeType.AutoSize)); left.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        left.RowStyles.Add(new RowStyle(SizeType.AutoSize)); left.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        left.Controls.Add(Ui.Label("КАТАЛОГ ИНГРЕДИЕНТОВ"), 0, 0); left.Controls.Add(_catalog, 0, 1);
        var add = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Fill };
        add.Controls.Add(Ui.Label("Порция, г:")); add.Controls.Add(_portion); add.Controls.Add(Ui.Button("Добавить в салат", AddPortion));
        left.Controls.Add(add, 0, 2);
        var custom = Ui.Button("Новый ингредиент каталога", NewCatalogIngredient); custom.Dock = DockStyle.Fill; left.Controls.Add(custom, 0, 3);
        columns.Controls.Add(left, 0, 0);
        var right = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, Padding = new Padding(0, 8, 0, 0) };
        right.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); right.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        var compositionPage = new TabPage("Состав салата");
        var compositionLayout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, Padding = new Padding(6) };
        compositionLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize)); compositionLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        var edits = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true };
        edits.Controls.Add(Ui.Button("Изменить массу", EditWeight)); edits.Controls.Add(Ui.Button("Убрать из салата", Remove));
        edits.Controls.Add(Ui.Button("Сортировать по калорийности", () => { _service.SortByCalories(CurrentSaladId); ShowSalad(); }));
        compositionLayout.Controls.Add(edits, 0, 0); compositionLayout.Controls.Add(_composition, 0, 1); compositionPage.Controls.Add(compositionLayout);
        var searchPage = new TabPage("Поиск овощей");
        var searchLayout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, Padding = new Padding(6) };
        searchLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize)); searchLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize)); searchLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        var search = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Fill };
        search.Controls.Add(Ui.Label("Ккал в порции: от")); search.Controls.Add(_min); search.Controls.Add(Ui.Label("до")); search.Controls.Add(_max);
        search.Controls.Add(Ui.Button("Найти овощи", Search));
        searchLayout.Controls.Add(search, 0, 0); searchLayout.Controls.Add(_searchInfo, 0, 1); searchLayout.Controls.Add(_found, 0, 2); searchPage.Controls.Add(searchLayout);
        _tabs.TabPages.Add(compositionPage); _tabs.TabPages.Add(searchPage); right.Controls.Add(_tabs, 0, 0); right.Controls.Add(_totals, 0, 1);
        columns.Controls.Add(right, 1, 0); root.Controls.Add(columns, 0, 1);
        var status = new StatusStrip { Dock = DockStyle.Fill, SizingGrip = false }; status.Items.Add(_status); root.Controls.Add(status, 0, 2);
        Controls.Add(root);
        _salads.SelectedIndexChanged += (_, _) => { if (!_loading) Ui.Run(ShowSalad); };
        _catalog.SelectionChanged += (_, _) => { if (_catalog.CurrentRow?.DataBoundItem is IngredientRow row) _portion.Value = row.WeightGrams; };
        _composition.CellDoubleClick += (_, e) => { if (e.RowIndex >= 0) Ui.Run(EditWeight); };
        Shown += (_, _) => Ui.Run(() => ReloadAll());
    }
    private static DataGridView CompositionGrid() => Ui.Grid(("Name", "Название", 125), ("WeightGrams", "Масса, г", 65),
        ("Calories", "Ккал в порции", 70), ("Description", "Описание", 160));
    private void ReloadAll(Guid? selectSalad = null, Guid? selectCatalog = null)
    {
        Guid? previous = selectSalad ?? (_salads.SelectedItem as SaladOption)?.Id;
        var catalog = _service.GetCatalog(); var salads = _service.GetSalads();
        _loading = true;
        try
        {
            _catalog.DataSource = catalog.ToList(); _salads.DataSource = salads.ToList();
            if (previous is Guid id)
                for (int i = 0; i < _salads.Items.Count; i++)
                    if (_salads.Items[i] is SaladOption item && item.Id == id) { _salads.SelectedIndex = i; break; }
            if (selectCatalog is Guid ingredientId)
                foreach (DataGridViewRow row in _catalog.Rows)
                    if (row.DataBoundItem is IngredientRow item && item.Id == ingredientId)
                    { _catalog.CurrentCell = row.Cells[0]; break; }
        }
        finally { _loading = false; }
        ShowSalad();
    }
    private void ShowSalad()
    {
        if (_salads.SelectedItem is not SaladOption selected)
        {
            _composition.DataSource = new List<IngredientRow>(); _totals.Text = "Создайте новый салат."; return;
        }
        var salad = _service.GetSalad(selected.Id);
        _composition.DataSource = salad.Ingredients.ToList(); _found.DataSource = new List<IngredientRow>();
        _searchInfo.Text = "Поиск только среди овощей. Калорийность относится к указанной порции.";
        _totals.Text = $"Масса: {salad.TotalWeightGrams:0.##} г    Калорийность: {salad.TotalCalories:0.##} ккал\nНа 100 г салата: {salad.CaloriesPer100Grams:0.##} ккал";
        _status.Text = "Изменения сохранены. Для редактирования массы дважды щёлкните ингредиент.";
    }
    private void NewSalad()
    {
        using var dialog = new NameDialog("Новый салат", "Мой салат");
        if (dialog.ShowDialog(this) == DialogResult.OK) ReloadAll(_service.CreateSalad(dialog.DishName));
    }
    private void RenameSalad()
    {
        var salad = _service.GetSalad(CurrentSaladId);
        using var dialog = new NameDialog("Переименовать салат", salad.Name);
        if (dialog.ShowDialog(this) == DialogResult.OK) { _service.RenameSalad(salad.Id, dialog.DishName); ReloadAll(salad.Id); }
    }
    private void NewCatalogIngredient()
    {
        using var dialog = new IngredientDialog(_service);
        if (dialog.ShowDialog(this) == DialogResult.OK) ReloadAll(selectCatalog: dialog.CreatedId);
    }
    private void AddPortion()
    {
        var item = _catalog.CurrentRow?.DataBoundItem as IngredientRow ?? throw new InvalidOperationException("Выберите ингредиент каталога.");
        _service.AddIngredient(CurrentSaladId, item.Id, _portion.Value); ShowSalad(); _tabs.SelectedIndex = 0;
    }
    private IngredientRow SelectedPortion() => _composition.CurrentRow?.DataBoundItem as IngredientRow
        ?? throw new InvalidOperationException("Выберите ингредиент в составе салата.");
    private void EditWeight()
    {
        var selected = SelectedPortion(); using var dialog = new WeightDialog(selected.Name, selected.WeightGrams);
        if (dialog.ShowDialog(this) == DialogResult.OK) { _service.ChangeWeight(CurrentSaladId, selected.Id, dialog.WeightGrams); ShowSalad(); }
    }
    private void Remove()
    {
        var selected = SelectedPortion();
        if (MessageBox.Show($"Убрать «{selected.Name}» из салата?", "Изменение состава", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        _service.RemoveIngredient(CurrentSaladId, selected.Id); ShowSalad();
    }
    private void Search()
    {
        var found = _service.FindVegetables(CurrentSaladId, _min.Value, _max.Value); _found.DataSource = found.ToList();
        _searchInfo.Text = found.Count == 0 ? "Подходящих овощей не найдено." : $"Найдено овощей: {found.Count}. Границы диапазона включены.";
    }
    private void Export()
    {
        var salad = _service.GetSalad(CurrentSaladId);
        var name = new string(salad.Name.Where(c => !Path.GetInvalidFileNameChars().Contains(c)).ToArray());
        using var dialog = new SaveFileDialog { Filter = "Текстовый рецепт (*.txt)|*.txt", FileName = name + ".txt", DefaultExt = "txt", AddExtension = true };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        File.WriteAllText(dialog.FileName, _service.ExportRecipe(salad.Id), new UTF8Encoding(true));
        _status.Text = "Рецепт сохранён в файл.";
    }
}
