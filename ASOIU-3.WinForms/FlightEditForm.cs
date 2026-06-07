using ASOIU_Homework_3.Data;
using ASOIU_Homework_3.Models;
using Microsoft.EntityFrameworkCore;

namespace ASOIU_Homework_3.WinForms;

internal sealed class FlightEditForm : Form
{
    private readonly ComboBox _airlineComboBox = new();
    private readonly TextBox _nameTextBox = new();
    private readonly TextBox _distanceTextBox = new();

    internal FlightEditForm(string title, Flight? flight = null)
    {
        Text = title;
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ClientSize = new Size(520, 280);

        _airlineComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        _airlineComboBox.Dock = DockStyle.Fill;
        _nameTextBox.Dock = DockStyle.Fill;
        _distanceTextBox.Dock = DockStyle.Fill;

        LoadAirlines(flight?.AirlineId);
        _nameTextBox.Text = flight?.Name ?? string.Empty;
        _distanceTextBox.Text = flight?.DistanceKm.ToString() ?? string.Empty;

        var saveButton = new Button { Text = "Сохранить", AutoSize = true };
        saveButton.Click += SaveButton_Click;

        var cancelButton = new Button
        {
            Text = "Отмена",
            AutoSize = true,
            DialogResult = DialogResult.Cancel
        };

        var buttonsPanel = new FlowLayoutPanel
        {
            AutoSize = true,
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft
        };
        buttonsPanel.Controls.AddRange([cancelButton, saveButton]);

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(14),
            ColumnCount = 1,
            RowCount = 7
        };
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.Controls.Add(new Label { Text = "Авиакомпания", AutoSize = true }, 0, 0);
        layout.Controls.Add(_airlineComboBox, 0, 1);
        layout.Controls.Add(new Label { Text = "Название рейса", AutoSize = true }, 0, 2);
        layout.Controls.Add(_nameTextBox, 0, 3);
        layout.Controls.Add(new Label { Text = "Дальность, км", AutoSize = true }, 0, 4);
        layout.Controls.Add(_distanceTextBox, 0, 5);
        layout.Controls.Add(buttonsPanel, 0, 6);

        AcceptButton = saveButton;
        CancelButton = cancelButton;
        Controls.Add(layout);
    }

    internal int AirlineId => _airlineComboBox.SelectedValue is int id ? id : 0;

    internal string FlightName => _nameTextBox.Text.Trim();

    internal int DistanceKm { get; private set; }

    private void LoadAirlines(int? selectedAirlineId)
    {
        using var context = new AppDbContext();
        var airlines = context.Airlines
            .AsNoTracking()
            .OrderBy(airline => airline.Name)
            .ToList();

        _airlineComboBox.DataSource = airlines;
        _airlineComboBox.DisplayMember = nameof(Airline.Name);
        _airlineComboBox.ValueMember = nameof(Airline.Id);

        if (selectedAirlineId.HasValue)
        {
            _airlineComboBox.SelectedValue = selectedAirlineId.Value;
        }
    }

    private void SaveButton_Click(object? sender, EventArgs e)
    {
        if (AirlineId <= 0)
        {
            MessageBox.Show(this, "Выберите авиакомпанию.", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _airlineComboBox.Focus();
            return;
        }

        if (string.IsNullOrWhiteSpace(FlightName))
        {
            MessageBox.Show(this, "Введите название рейса.", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _nameTextBox.Focus();
            return;
        }

        if (!int.TryParse(_distanceTextBox.Text.Trim(), out var distance))
        {
            MessageBox.Show(this, "Введите дальность целым числом.", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _distanceTextBox.Focus();
            return;
        }

        if (distance < 0)
        {
            MessageBox.Show(this, "Дальность маршрута не может быть отрицательной.", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _distanceTextBox.Focus();
            return;
        }

        DistanceKm = distance;
        DialogResult = DialogResult.OK;
    }
}
