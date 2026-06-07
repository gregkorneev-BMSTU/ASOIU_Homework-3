namespace ASOIU_Homework_3.WinForms;

internal static class GridFactory
{
    internal static DataGridView Create()
    {
        return new DataGridView
        {
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AllowUserToResizeRows = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            BackgroundColor = SystemColors.Window,
            BorderStyle = BorderStyle.Fixed3D,
            Dock = DockStyle.Fill,
            MultiSelect = false,
            ReadOnly = true,
            RowHeadersVisible = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect
        };
    }

    internal static int? GetSelectedId(DataGridView grid)
    {
        if (grid.CurrentRow?.Cells["Id"].Value is int id)
        {
            return id;
        }

        return null;
    }
}
