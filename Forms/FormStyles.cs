namespace ClinicManagementSystem.Forms
{
    internal static class FormStyles
    {
        private static readonly Color Navy = Color.FromArgb(24, 46, 77);
        private static readonly Color Teal = Color.FromArgb(0, 130, 140);
        private static readonly Color Muted = Color.FromArgb(102, 117, 135);
        public static bool IsDarkMode { get; private set; }

        public static void ConfigureForm(Form form)
        {
            form.BackColor = IsDarkMode ? Color.FromArgb(30, 36, 46) : Color.FromArgb(244, 247, 250);
            form.ForeColor = IsDarkMode ? Color.FromArgb(231, 236, 243) : Navy;
            form.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            form.StartPosition = FormStartPosition.CenterScreen;
        }

        public static void ToggleTheme(Form form)
        {
            IsDarkMode = !IsDarkMode;
            ApplyTheme(form);
        }

        private static void ApplyTheme(Control control)
        {
            Color surface = IsDarkMode ? Color.FromArgb(39, 47, 59) : Color.White;
            Color background = IsDarkMode ? Color.FromArgb(30, 36, 46) : Color.FromArgb(244, 247, 250);
            Color foreground = IsDarkMode ? Color.FromArgb(231, 236, 243) : Navy;
            control.BackColor = control is Form or Panel ? background : surface;
            control.ForeColor = foreground;

            if (control is Button button)
            {
                bool primary = Equals(button.Tag, "primary");
                bool danger = Equals(button.Tag, "danger");
                button.BackColor = danger ? Color.FromArgb(185, 62, 70) : primary ? Teal : IsDarkMode ? Color.FromArgb(55, 66, 82) : Color.FromArgb(226, 234, 241);
                button.ForeColor = primary || danger ? Color.White : foreground;
            }
            else if (control is DataGridView grid)
            {
                StyleGrid(grid);
            }
            else if (control is TextBox or ComboBox or DateTimePicker or ListBox)
            {
                control.BackColor = surface;
            }

            foreach (Control child in control.Controls)
            {
                ApplyTheme(child);
            }
        }

        public static void StyleTitle(Label label)
        {
            label.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            label.ForeColor = IsDarkMode ? Color.FromArgb(231, 236, 243) : Navy;
        }

        public static void StyleLabel(Label label)
        {
            label.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label.ForeColor = IsDarkMode ? Color.FromArgb(220, 228, 238) : Navy;
        }

        public static void StyleInput(Control control)
        {
            control.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            control.BackColor = IsDarkMode ? Color.FromArgb(39, 47, 59) : Color.White;
            control.ForeColor = IsDarkMode ? Color.FromArgb(231, 236, 243) : Navy;
            if (control is TextBox textBox)
            {
                textBox.BorderStyle = BorderStyle.FixedSingle;
            }
        }

        public static void StyleButton(Button button, bool primary = false, bool destructive = false)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.Tag = destructive ? "danger" : primary ? "primary" : null;
            button.BackColor = destructive ? Color.FromArgb(185, 62, 70) : primary ? Teal : IsDarkMode ? Color.FromArgb(55, 66, 82) : Color.FromArgb(226, 234, 241);
            button.ForeColor = primary || destructive ? Color.White : IsDarkMode ? Color.FromArgb(231, 236, 243) : Navy;
            button.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            button.Cursor = Cursors.Hand;
            button.UseVisualStyleBackColor = false;
        }

        public static void StyleGrid(DataGridView grid)
        {
            Color surface = IsDarkMode ? Color.FromArgb(39, 47, 59) : Color.White;
            Color foreground = IsDarkMode ? Color.FromArgb(231, 236, 243) : Navy;
            grid.BackgroundColor = surface;
            grid.BorderStyle = BorderStyle.None;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.GridColor = IsDarkMode ? Color.FromArgb(60, 70, 84) : Color.FromArgb(230, 235, 240);
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.ColumnHeadersDefaultCellStyle.BackColor = IsDarkMode ? Color.FromArgb(22, 29, 39) : Navy;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grid.ColumnHeadersHeight = 38;
            grid.DefaultCellStyle.BackColor = surface;
            grid.DefaultCellStyle.ForeColor = foreground;
            grid.DefaultCellStyle.SelectionBackColor = IsDarkMode ? Color.FromArgb(43, 95, 104) : Color.FromArgb(207, 235, 236);
            grid.DefaultCellStyle.SelectionForeColor = foreground;
            grid.DefaultCellStyle.Padding = new Padding(6, 2, 6, 2);
            grid.AlternatingRowsDefaultCellStyle.BackColor = IsDarkMode ? Color.FromArgb(34, 41, 52) : Color.FromArgb(247, 249, 251);
            grid.RowTemplate.Height = 34;
            grid.RowHeadersVisible = false;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.MultiSelect = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
    }
}
