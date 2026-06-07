namespace ASOIU_Homework_3.WinForms;

internal sealed class AirlineEditForm : Form
{
    private readonly TextBox _nameTextBox = new();

    internal AirlineEditForm(string title, string initialName = "")
    {
        Text = title;
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ClientSize = new Size(460, 150);

        _nameTextBox.Text = initialName;
        _nameTextBox.Dock = DockStyle.Fill;

        var saveButton = new Button
        {
            Text = "Сохранить",
            AutoSize = true
        };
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
            RowCount = 3
        };
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.Controls.Add(new Label { Text = "Название авиакомпании", AutoSize = true }, 0, 0);
        layout.Controls.Add(_nameTextBox, 0, 1);
        layout.Controls.Add(buttonsPanel, 0, 2);

        AcceptButton = saveButton;
        CancelButton = cancelButton;
        Controls.Add(layout);
    }

    internal string AirlineName => _nameTextBox.Text.Trim();

    private void SaveButton_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(AirlineName))
        {
            MessageBox.Show(
                this,
                "Введите название авиакомпании.",
                "Ошибка ввода",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            _nameTextBox.Focus();
            return;
        }

        DialogResult = DialogResult.OK;
    }
}
