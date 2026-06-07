using System.Data;
using ASOIU_Homework_3.Data;
using Microsoft.EntityFrameworkCore;

namespace ASOIU_Homework_3.WinForms;

internal sealed class ReportForm : Form
{
    private readonly DataGridView _flightsGrid = GridFactory.Create();
    private readonly DataGridView _countsGrid = GridFactory.Create();
    private readonly DataGridView _averagesGrid = GridFactory.Create();

    internal ReportForm()
    {
        Text = "Отчет";
        StartPosition = FormStartPosition.CenterParent;
        MinimumSize = new Size(900, 650);
        Size = new Size(1080, 760);

        var refreshButton = new Button { Text = "Обновить", AutoSize = true };
        refreshButton.Click += (_, _) => LoadReport();

        var closeButton = new Button { Text = "Закрыть", AutoSize = true };
        closeButton.Click += (_, _) => Close();

        var buttonsPanel = new FlowLayoutPanel
        {
            AutoSize = true,
            Dock = DockStyle.Fill
        };
        buttonsPanel.Controls.AddRange([refreshButton, closeButton]);

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(10),
            ColumnCount = 1,
            RowCount = 7
        };
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 42));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 29));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 29));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.Controls.Add(CreateSectionLabel("Раздел 1. Полный список рейсов"), 0, 0);
        layout.Controls.Add(_flightsGrid, 0, 1);
        layout.Controls.Add(CreateSectionLabel("Раздел 2. Количество рейсов по авиакомпаниям"), 0, 2);
        layout.Controls.Add(_countsGrid, 0, 3);
        layout.Controls.Add(CreateSectionLabel("Раздел 3. Средняя дальность по авиакомпаниям"), 0, 4);
        layout.Controls.Add(_averagesGrid, 0, 5);
        layout.Controls.Add(buttonsPanel, 0, 6);
        Controls.Add(layout);

        Shown += (_, _) => LoadReport();
    }

    private void LoadReport()
    {
        try
        {
            using var context = new AppDbContext();

            var flights = context.Flights
                .AsNoTracking()
                .Include(flight => flight.Airline)
                .OrderBy(flight => flight.Name)
                .Select(flight => new
                {
                    flight.Name,
                    AirlineName = flight.Airline!.Name,
                    flight.DistanceKm
                })
                .ToList();

            var flightCounts = context.Flights
                .AsNoTracking()
                .GroupBy(flight => flight.Airline!.Name)
                .Select(group => new
                {
                    AirlineName = group.Key,
                    Count = group.Count()
                })
                .OrderBy(item => item.AirlineName)
                .ToList();

            var averageDistances = context.Flights
                .AsNoTracking()
                .GroupBy(flight => flight.Airline!.Name)
                .Select(group => new
                {
                    AirlineName = group.Key,
                    AverageDistanceKm = group.Average(flight => flight.DistanceKm)
                })
                .OrderByDescending(item => item.AverageDistanceKm)
                .ToList();

            _flightsGrid.DataSource = CreateFlightsTable(flights.Select(item =>
                (item.Name, item.AirlineName, item.DistanceKm)));
            _countsGrid.DataSource = CreateCountsTable(flightCounts.Select(item =>
                (item.AirlineName, item.Count)));
            _averagesGrid.DataSource = CreateAveragesTable(averageDistances.Select(item =>
                (item.AirlineName, item.AverageDistanceKm)));
        }
        catch (Exception exception)
        {
            MessageBox.Show(
                this,
                $"Не удалось сформировать отчет.\n\n{exception.Message}",
                "Ошибка",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private static DataTable CreateFlightsTable(IEnumerable<(string Name, string Airline, int Distance)> rows)
    {
        var table = new DataTable();
        table.Columns.Add("Название рейса", typeof(string));
        table.Columns.Add("Авиакомпания", typeof(string));
        table.Columns.Add("Дальность, км", typeof(int));

        foreach (var row in rows)
        {
            table.Rows.Add(row.Name, row.Airline, row.Distance);
        }

        return table;
    }

    private static DataTable CreateCountsTable(IEnumerable<(string Airline, int Count)> rows)
    {
        var table = new DataTable();
        table.Columns.Add("Авиакомпания", typeof(string));
        table.Columns.Add("Количество рейсов", typeof(int));

        foreach (var row in rows)
        {
            table.Rows.Add(row.Airline, row.Count);
        }

        return table;
    }

    private static DataTable CreateAveragesTable(IEnumerable<(string Airline, double Average)> rows)
    {
        var table = new DataTable();
        table.Columns.Add("Авиакомпания", typeof(string));
        table.Columns.Add("Средняя дальность, км", typeof(string));

        foreach (var row in rows)
        {
            table.Rows.Add(row.Airline, row.Average.ToString("F1"));
        }

        return table;
    }

    private static Label CreateSectionLabel(string text)
    {
        return new Label
        {
            AutoSize = true,
            Font = new Font(SystemFonts.DefaultFont, FontStyle.Bold),
            Margin = new Padding(0, 8, 0, 4),
            Text = text
        };
    }
}
