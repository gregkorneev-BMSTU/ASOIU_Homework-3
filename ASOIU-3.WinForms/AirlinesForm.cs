using System.Data;
using ASOIU_Homework_3.Data;
using ASOIU_Homework_3.Models;
using Microsoft.EntityFrameworkCore;

namespace ASOIU_Homework_3.WinForms;

internal sealed class AirlinesForm : Form
{
    private readonly DataGridView _grid = GridFactory.Create();

    internal AirlinesForm()
    {
        Text = "Авиакомпании";
        StartPosition = FormStartPosition.CenterParent;
        MinimumSize = new Size(700, 450);
        Size = new Size(820, 520);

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

        Shown += (_, _) => LoadAirlines();
    }

    private void LoadAirlines()
    {
        try
        {
            using var context = new AppDbContext();
            var airlines = context.Airlines
                .AsNoTracking()
                .OrderBy(airline => airline.Name)
                .ToList();

            var table = new DataTable();
            table.Columns.Add("Id", typeof(int));
            table.Columns.Add("Название", typeof(string));

            foreach (var airline in airlines)
            {
                table.Rows.Add(airline.Id, airline.Name);
            }

            _grid.DataSource = table;
            if (_grid.Columns["Id"] is DataGridViewColumn idColumn)
            {
                idColumn.Visible = false;
            }
        }
        catch (Exception exception)
        {
            ShowError("Не удалось загрузить авиакомпании.", exception);
        }
    }

    private void AddButton_Click(object? sender, EventArgs e)
    {
        using var form = new AirlineEditForm("Добавление авиакомпании");
        if (form.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            using var context = new AppDbContext();
            context.Airlines.Add(new Airline { Name = form.AirlineName });
            context.SaveChanges();
            LoadAirlines();
        }
        catch (Exception exception)
        {
            ShowError("Не удалось добавить авиакомпанию.", exception);
        }
    }

    private void EditButton_Click(object? sender, EventArgs e)
    {
        var id = GetSelectedAirlineId();
        if (id is null)
        {
            return;
        }

        try
        {
            using var context = new AppDbContext();
            var airline = context.Airlines.Find(id.Value);
            if (airline is null)
            {
                MessageBox.Show(this, "Авиакомпания не найдена.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                LoadAirlines();
                return;
            }

            using var form = new AirlineEditForm("Редактирование авиакомпании", airline.Name);
            if (form.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            airline.Name = form.AirlineName;
            context.SaveChanges();
            LoadAirlines();
        }
        catch (Exception exception)
        {
            ShowError("Не удалось изменить авиакомпанию.", exception);
        }
    }

    private void DeleteButton_Click(object? sender, EventArgs e)
    {
        var id = GetSelectedAirlineId();
        if (id is null)
        {
            return;
        }

        try
        {
            using var context = new AppDbContext();
            var airline = context.Airlines.Find(id.Value);
            if (airline is null)
            {
                MessageBox.Show(this, "Авиакомпания не найдена.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                LoadAirlines();
                return;
            }

            if (context.Flights.Any(flight => flight.AirlineId == airline.Id))
            {
                MessageBox.Show(
                    this,
                    "Удаление запрещено: у авиакомпании есть связанные рейсы.",
                    "Удаление невозможно",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            var answer = MessageBox.Show(
                this,
                $"Удалить авиакомпанию «{airline.Name}»?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (answer != DialogResult.Yes)
            {
                return;
            }

            context.Airlines.Remove(airline);
            context.SaveChanges();
            LoadAirlines();
        }
        catch (Exception exception)
        {
            ShowError("Не удалось удалить авиакомпанию.", exception);
        }
    }

    private int? GetSelectedAirlineId()
    {
        var id = GridFactory.GetSelectedId(_grid);
        if (id is null)
        {
            MessageBox.Show(this, "Выберите авиакомпанию.", "Нет выбранной записи", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        return id;
    }

    private void ShowError(string message, Exception exception)
    {
        MessageBox.Show(this, $"{message}\n\n{exception.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
