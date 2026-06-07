namespace ASOIU_Homework_3.WinForms;

internal sealed class MainForm : Form
{
    internal MainForm()
    {
        Text = "Авиарейсы — ДЗ №3";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(560, 360);
        Size = new Size(680, 430);

        var titleLabel = new Label
        {
            AutoSize = true,
            Font = new Font(Font.FontFamily, 20, FontStyle.Bold),
            Text = "Домашнее задание №3"
        };

        var subtitleLabel = new Label
        {
            AutoSize = true,
            Font = new Font(Font.FontFamily, 11),
            ForeColor = SystemColors.GrayText,
            Text = "Вариант 14: авиакомпании и рейсы"
        };

        var airlinesButton = CreateNavigationButton("Авиакомпании");
        airlinesButton.Click += (_, _) =>
        {
            using var form = new AirlinesForm();
            form.ShowDialog(this);
        };

        var flightsButton = CreateNavigationButton("Рейсы");
        flightsButton.Click += (_, _) =>
        {
            using var form = new FlightsForm();
            form.ShowDialog(this);
        };

        var reportButton = CreateNavigationButton("Отчет");
        reportButton.Click += (_, _) =>
        {
            using var form = new ReportForm();
            form.ShowDialog(this);
        };

        var buttonsPanel = new FlowLayoutPanel
        {
            AutoSize = true,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false
        };
        buttonsPanel.Controls.AddRange([airlinesButton, flightsButton, reportButton]);

        var contentPanel = new FlowLayoutPanel
        {
            AutoSize = true,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            Anchor = AnchorStyles.None
        };
        contentPanel.Controls.AddRange([titleLabel, subtitleLabel, buttonsPanel]);

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 1
        };
        layout.Controls.Add(contentPanel, 0, 0);
        Controls.Add(layout);
    }

    private static Button CreateNavigationButton(string text)
    {
        return new Button
        {
            Text = text,
            Width = 360,
            Height = 52,
            Margin = new Padding(0, 10, 0, 0)
        };
    }
}
