using System.ComponentModel;
using System.Globalization;
using System.Reflection;
using NaturalGasUsageOptimization.Lib;
using NaturalGasUsageOptimization.Lib.Models;

namespace NaturalGasUsageOptimization.WinForms;

public partial class Form1 : Form
{
    private static readonly PropertyInfo[] PlantProperties = GetEditableProperties<PlantCharacteristics>();
    private static readonly PropertyInfo[] FurnaceProperties = GetEditableProperties<FurnanceCharacteristics>();

    private readonly GasUsageSolver _solver = new();
    private readonly Dictionary<PropertyInfo, TextBox> _plantEditors = [];
    private readonly List<Dictionary<PropertyInfo, TextBox>> _furnaceEditors = [];

    private NumericUpDown _furnaceCountInput = null!;
    private TabControl _furnaceTabs = null!;
    private DataGridView _resultsGrid = null!;
    private Label _statusLabel = null!;

    public Form1()
    {
        InitializeComponent();
        BuildUi();
        LoadDefaults();
    }

    private void BuildUi()
    {
        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            Padding = new Padding(12)
        };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 64));
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36));

        var inputLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            RowCount = 3,
            ColumnCount = 1
        };
        inputLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        inputLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        inputLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var plantGroup = new GroupBox
        {
            Dock = DockStyle.Top,
            Text = "Глобальные параметры",
            Padding = new Padding(12),
            Height = 220
        };
        plantGroup.Controls.Add(CreatePropertyEditorPanel(new PlantCharacteristics(), PlantProperties, _plantEditors));

        var furnaceHeader = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            WrapContents = false,
            Padding = new Padding(0, 6, 0, 6)
        };

        furnaceHeader.Controls.Add(new Label
        {
            AutoSize = true,
            Text = "Количество печей:",
            Margin = new Padding(0, 8, 8, 0)
        });

        _furnaceCountInput = new NumericUpDown
        {
            Width = 80,
            Minimum = 1,
            Maximum = 100,
            Value = 1
        };
        _furnaceCountInput.ValueChanged += FurnaceCountInputOnValueChanged;
        furnaceHeader.Controls.Add(_furnaceCountInput);

        var solveButton = new Button
        {
            AutoSize = true,
            Text = "Рассчитать",
            Margin = new Padding(16, 0, 0, 0)
        };
        solveButton.Click += SolveButtonOnClick;
        furnaceHeader.Controls.Add(solveButton);

        var furnaceGroup = new GroupBox
        {
            Dock = DockStyle.Fill,
            Text = "Печи",
            Padding = new Padding(12)
        };

        _furnaceTabs = new TabControl
        {
            Dock = DockStyle.Fill
        };
        furnaceGroup.Controls.Add(_furnaceTabs);

        inputLayout.Controls.Add(plantGroup, 0, 0);
        inputLayout.Controls.Add(furnaceHeader, 0, 1);
        inputLayout.Controls.Add(furnaceGroup, 0, 2);

        var resultLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            RowCount = 3,
            ColumnCount = 1,
            Padding = new Padding(12)
        };
        resultLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        resultLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        resultLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        var resultHeader = new Label
        {
            AutoSize = true,
            Font = new Font(Font, FontStyle.Bold),
            Text = "Предлагаемое потребление природного газа"
        };

        _resultsGrid = new DataGridView
        {
            Dock = DockStyle.Fill,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AllowUserToResizeRows = false,
            ReadOnly = true,
            RowHeadersVisible = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false
        };
        _resultsGrid.Columns.Add("Furnace", "Печь");
        _resultsGrid.Columns.Add("GasUsage", "Потребление газа");

        _statusLabel = new Label
        {
            AutoSize = true,
            Text = "Заполни параметры и нажми \"Рассчитать\"."
        };

        resultLayout.Controls.Add(resultHeader, 0, 0);
        resultLayout.Controls.Add(_resultsGrid, 0, 1);
        resultLayout.Controls.Add(_statusLabel, 0, 2);

        var resultGroup = new GroupBox
        {
            Dock = DockStyle.Fill,
            Text = "Результаты",
            Padding = new Padding(12)
        };
        resultGroup.Controls.Add(resultLayout);

        root.Controls.Add(inputLayout, 0, 0);
        root.Controls.Add(resultGroup, 1, 0);

        Controls.Add(root);
    }

    private void LoadDefaults()
    {
        var defaults = CreateDefaultInput();

        SetEditorValues(defaults.Plant, _plantEditors, PlantProperties);

        _furnaceCountInput.ValueChanged -= FurnaceCountInputOnValueChanged;
        _furnaceCountInput.Value = defaults.Furnances.Count;
        _furnaceCountInput.ValueChanged += FurnaceCountInputOnValueChanged;

        RebuildFurnaceTabs(defaults.Furnances.Count, defaults.Furnances);
    }

    private static GasUsageOptimizationInput CreateDefaultInput()
    {
        return new GasUsageOptimizationInput
        {
            Furnances =
            [
                new FurnanceCharacteristics
                {
                    NaturalGasUsage = 15_000, MinGasUsage = 10_000, MaxGasUsage = 20_000,
                    KoksUsage = 64.25, KoksReplacementCoeff = 0.59, CastIronProductivity = 146.4,
                    TheorBurningTemperature = 1938, MinTheorBurningTemperature = 1900, MaxTheorBurningTemperature = 2100,
                    CastIronChangeByGasChange = -0.0007295, CastIronChangeByKoksChange = -0.00297, BurningTempChangeByGasUsageChange = -0.0265
                },
                new FurnanceCharacteristics
                {
                    NaturalGasUsage = 17_000, MinGasUsage = 10_000, MaxGasUsage = 20_000,
                    KoksUsage = 66.76, KoksReplacementCoeff = 0.53, CastIronProductivity = 136.4,
                    TheorBurningTemperature = 1959, MinTheorBurningTemperature = 1900, MaxTheorBurningTemperature = 2100,
                    CastIronChangeByGasChange = -0.0006695, CastIronChangeByKoksChange = -0.00297, BurningTempChangeByGasUsageChange = -0.0356
                },
                new FurnanceCharacteristics
                {
                    NaturalGasUsage = 11_000, MinGasUsage = 10_000, MaxGasUsage = 20_000,
                    KoksUsage = 56.08, KoksReplacementCoeff = 0.85, CastIronProductivity = 134.3,
                    TheorBurningTemperature = 2091, MinTheorBurningTemperature = 1900, MaxTheorBurningTemperature = 2100,
                    CastIronChangeByGasChange = 0.0, CastIronChangeByKoksChange = -0.002928, BurningTempChangeByGasUsageChange = -0.038
                },
                new FurnanceCharacteristics
                {
                    NaturalGasUsage = 13_000, MinGasUsage = 10_000, MaxGasUsage = 20_000,
                    KoksUsage = 49.78, KoksReplacementCoeff = 0.59, CastIronProductivity = 122.2,
                    TheorBurningTemperature = 1990, MinTheorBurningTemperature = 1900, MaxTheorBurningTemperature = 2100,
                    CastIronChangeByGasChange = -0.00072373, CastIronChangeByKoksChange = -0.002897, BurningTempChangeByGasUsageChange = -0.0334
                },
                new FurnanceCharacteristics
                {
                    NaturalGasUsage = 12_000, MinGasUsage = 10_000, MaxGasUsage = 20_000,
                    KoksUsage = 62.92, KoksReplacementCoeff = 0.75, CastIronProductivity = 138.2,
                    TheorBurningTemperature = 1997, MinTheorBurningTemperature = 1900, MaxTheorBurningTemperature = 2100,
                    CastIronChangeByGasChange = -0.0007724, CastIronChangeByKoksChange = -0.00297, BurningTempChangeByGasUsageChange = -0.02984
                },
                new FurnanceCharacteristics
                {
                    NaturalGasUsage = 15_000, MinGasUsage = 10_000, MaxGasUsage = 20_000,
                    KoksUsage = 60.02, KoksReplacementCoeff = 0.79, CastIronProductivity = 138.8,
                    TheorBurningTemperature = 1925, MinTheorBurningTemperature = 1900, MaxTheorBurningTemperature = 2100,
                    CastIronChangeByGasChange = -0.0006872, CastIronChangeByKoksChange = -0.00297, BurningTempChangeByGasUsageChange = -0.0314
                }
            ],
            Plant = new PlantCharacteristics
            {
                KoksPrice = 1.8,
                GasPrice = 0.6,
                MaxGasAmount = 95_000,
                MaxKoksAmount = 400,
                MinCastIronProductivity = 800
            }
        };
    }

    private static PropertyInfo[] GetEditableProperties<T>()
    {
        return typeof(T)
            .GetProperties(BindingFlags.Instance | BindingFlags.Public)
            .Where(x => x.CanRead && x.CanWrite && x.PropertyType == typeof(double))
            .ToArray();
    }

    private Control CreatePropertyEditorPanel<T>(T model, IReadOnlyList<PropertyInfo> properties, Dictionary<PropertyInfo, TextBox> editors)
    {
        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            ColumnCount = 2
        };
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38));

        for (var i = 0; i < properties.Count; i++)
        {
            var property = properties[i];
            panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            var label = new Label
            {
                AutoSize = true,
                Text = GetDisplayName(property),
                Margin = new Padding(3, 8, 3, 0)
            };

            var textBox = new TextBox
            {
                Dock = DockStyle.Top,
                Text = Convert.ToString(property.GetValue(model), CultureInfo.CurrentCulture) ?? "0"
            };

            panel.Controls.Add(label, 0, i);
            panel.Controls.Add(textBox, 1, i);
            editors[property] = textBox;
        }

        return panel;
    }

    private void RebuildFurnaceTabs(int count, IReadOnlyList<FurnanceCharacteristics>? source = null)
    {
        var existingValues = source?.ToList() ?? ReadFurnaceValues();

        _furnaceTabs.TabPages.Clear();
        _furnaceEditors.Clear();

        for (var i = 0; i < count; i++)
        {
            var furnace = i < existingValues.Count ? existingValues[i] : new FurnanceCharacteristics();
            var editors = new Dictionary<PropertyInfo, TextBox>();

            var page = new TabPage($"Печь {i + 1}");
            var container = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                Padding = new Padding(8)
            };
            container.Controls.Add(CreatePropertyEditorPanel(furnace, FurnaceProperties, editors));
            page.Controls.Add(container);

            _furnaceTabs.TabPages.Add(page);
            _furnaceEditors.Add(editors);
        }
    }

    private List<FurnanceCharacteristics> ReadFurnaceValues()
    {
        var furnaces = new List<FurnanceCharacteristics>();

        foreach (var editors in _furnaceEditors)
        {
            if (TryCreateModel(editors, FurnaceProperties, out FurnanceCharacteristics furnace, out _))
            {
                furnaces.Add(furnace);
            }
        }

        return furnaces;
    }

    private static void SetEditorValues<T>(T model, IReadOnlyDictionary<PropertyInfo, TextBox> editors, IReadOnlyList<PropertyInfo> properties)
    {
        foreach (var property in properties)
        {
            if (editors.TryGetValue(property, out var editor))
            {
                editor.Text = Convert.ToString(property.GetValue(model), CultureInfo.CurrentCulture) ?? "0";
            }
        }
    }

    private static string GetDisplayName(MemberInfo memberInfo)
    {
        return memberInfo.GetCustomAttribute<DisplayNameAttribute>()?.DisplayName ?? memberInfo.Name;
    }

    private void FurnaceCountInputOnValueChanged(object? sender, EventArgs e)
    {
        RebuildFurnaceTabs((int)_furnaceCountInput.Value);
    }

    private void SolveButtonOnClick(object? sender, EventArgs e)
    {
        if (!TryCreateModel(_plantEditors, PlantProperties, out PlantCharacteristics plant, out var plantError))
        {
            ShowValidationError($"Ошибка в параметрах предприятия: {plantError}");
            return;
        }

        var furnaces = new List<FurnanceCharacteristics>();
        for (var i = 0; i < _furnaceEditors.Count; i++)
        {
            if (!TryCreateModel(_furnaceEditors[i], FurnaceProperties, out FurnanceCharacteristics furnace, out var furnaceError))
            {
                ShowValidationError($"Ошибка в печи {i + 1}: {furnaceError}");
                return;
            }

            furnaces.Add(furnace);
        }

        var result = _solver.CalcOfferedGasUsages(new GasUsageOptimizationInput
        {
            Plant = plant,
            Furnances = furnaces
        });

        _resultsGrid.Rows.Clear();

        if (result == null)
        {
            _statusLabel.Text = "Решение не найдено. Проверь ограничения и входные данные.";
            MessageBox.Show(this, _statusLabel.Text, "Расчет не выполнен", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        for (var i = 0; i < result.Count; i++)
        {
            _resultsGrid.Rows.Add($"Печь {i + 1}", result[i].ToString("N3", CultureInfo.CurrentCulture));
        }

        _statusLabel.Text = $"Расчет выполнен. Найдено решений: {result.Count}.";
    }

    private void ShowValidationError(string message)
    {
        _statusLabel.Text = message;
        MessageBox.Show(this, message, "Некорректные данные", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    private static bool TryCreateModel<T>(
        IReadOnlyDictionary<PropertyInfo, TextBox> editors,
        IEnumerable<PropertyInfo> properties,
        out T model,
        out string error)
        where T : new()
    {
        model = new T();

        foreach (var property in properties)
        {
            if (!editors.TryGetValue(property, out var editor))
            {
                continue;
            }

            if (!TryParseDouble(editor.Text, out var value))
            {
                error = $"поле \"{GetDisplayName(property)}\" содержит некорректное число";
                return false;
            }

            property.SetValue(model, value);
        }

        error = string.Empty;
        return true;
    }

    private static bool TryParseDouble(string text, out double value)
    {
        return double.TryParse(text, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.CurrentCulture, out value)
               || double.TryParse(text, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out value);
    }
}
