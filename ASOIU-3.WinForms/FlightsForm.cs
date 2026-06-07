using System.Data;
using ASOIU_Homework_3.Data;
using ASOIU_Homework_3.Models;
using Microsoft.EntityFrameworkCore;

namespace ASOIU_Homework_3.WinForms;

internal sealed class FlightsForm : Form
{
    private readonly DataGridView _grid = GridFactory.Create();

    internal FlightsForm()
    {
        Text = "Рейсы";
        StartPosition = FormStartPosition.CenterParent;
        MinimumSize = new Size(820, 480);
        Size = new Size(980, 600);

        var addButton = new Button { Text = "Добавить", AutoSize = true };
        addButton.Click += AddButton_Click;

        var editButton = new Button { Text = "Редактировать", AutoSize = true };
        editButton.Click += EditButton_Click;

        var deleteButton = new Button { Text = "Удалить", AutoSize = true };
        deleteButton.Click += DeleteButton_Click;

        var closeButton = new Button { Text = "Закрыть", AutoSize = true };
        closeButton.Click += (_, _) => Close();

        var buttonsPanel = new FlowLayoutPanel
        {
            AutoSize = true,
            Dock = DockStyle.Fill
        };
        buttonsPanel.Controls.AddRange([addButton, editButton, deleteButton, closeButton]);

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(10),
            ColumnCount = 1,
            RowCount = 2
        };
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.Controls.Add(_grid, 0, 0);
        layout.Controls.Add(buttonsPanel, 0, 1);
        Controls.Add(layout);

        Shown += (_, _) => LoadFlights();
    }

    private void LoadFlights()
    {
        try
        {
            using var context = new AppDbContext();
            var flights = context.Flights
                .AsNoTracking()
                .Include(flight => flight.Airline)
                .OrderBy(flight => flight.Name)
                .ToList();

            var table = new DataTable();
            table.Columns.Add("Id", typeof(int));
            table.Columns.Add("Название рейса", typeof(string));
            table.Columns.Add("Авиакомпания", typeof(string));
            table.Columns.Add("Дальность, км", typeof(int));

            foreach (var flight in flights)
            {
                table.Rows.Add(flight.Id, flight.Name, flight.Airline?.Name, flight.DistanceKm);
            }

            _grid.DataSource = table;
            if (_grid.Columns["Id"] is DataGridViewColumn idColumn)
            {
                idColumn.Visible = false;
            }
        }
        catch (Exception exception)
        {
            ShowError("Не удалось загрузить рейсы.", exception);
        }
    }

    private void AddButton_Click(object? sender, EventArgs e)
    {
        try
        {
            using (var context = new AppDbContext())
            {
                if (!context.Airlines.Any())
                {
                    MessageBox.Show(
                        this,
                        "Сначала добавьте хотя бы одну авиакомпанию.",
                        "Нет авиакомпаний",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }
            }

            using var form = new FlightEditForm("Добавление рейса");
            if (form.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            using var saveContext = new AppDbContext();
            saveContext.Flights.Add(new Flight
            {
                AirlineId = form.AirlineId,
                Name = form.FlightName,
                DistanceKm = form.DistanceKm
            });
            saveContext.SaveChanges();
            LoadFlights();
        }
        catch (Exception exception)
        {
            ShowError("Не удалось добавить рейс.", exception);
        }
    }

    private void EditButton_Click(object? sender, EventArgs e)
    {
        var id = GetSelectedFlightId();
        if (id is null)
        {
            return;
        }

        try
        {
            using var context = new AppDbContext();
            var flight = context.Flights.Find(id.Value);
            if (flight is null)
            {
                MessageBox.Show(this, "Рейс не найден.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                LoadFlights();
                return;
            }

            using var form = new FlightEditForm("Редактирование рейса", flight);
            if (form.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            flight.AirlineId = form.AirlineId;
            flight.Name = form.FlightName;
            flight.DistanceKm = form.DistanceKm;
            context.SaveChanges();
            LoadFlights();
        }
        catch (Exception exception)
        {
            ShowError("Не удалось изменить рейс.", exception);
        }
    }

    private void DeleteButton_Click(object? sender, EventArgs e)
    {
        var id = GetSelectedFlightId();
        if (id is null)
        {
            return;
        }

        try
        {
            using var context = new AppDbContext();
            var flight = context.Flights
                .Include(item => item.Airline)
                .FirstOrDefault(item => item.Id == id.Value);

            if (flight is null)
            {
                MessageBox.Show(this, "Рейс не найден.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                LoadFlights();
                return;
            }

            var answer = MessageBox.Show(
                this,
                $"Удалить рейс «{flight.Name}» авиакомпании «{flight.Airline?.Name}»?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (answer != DialogResult.Yes)
            {
                return;
            }

            context.Flights.Remove(flight);
            context.SaveChanges();
            LoadFlights();
        }
        catch (Exception exception)
        {
            ShowError("Не удалось удалить рейс.", exception);
        }
    }

    private int? GetSelectedFlightId()
    {
        var id = GridFactory.GetSelectedId(_grid);
        if (id is null)
        {
            MessageBox.Show(this, "Выберите рейс.", "Нет выбранной записи", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        return id;
    }

    private void ShowError(string message, Exception exception)
    {
        MessageBox.Show(this, $"{message}\n\n{exception.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
