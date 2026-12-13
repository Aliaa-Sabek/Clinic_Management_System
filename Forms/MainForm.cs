using ClinicManagementSystem.Classes;
using ClinicManagementSystem.Forms;

namespace ClinicManagementSystem
{
    public partial class MainForm : Form
    {
        private readonly FileManager _fileManager = new();
        private readonly DataGridView _todayGrid = new();
        private readonly Label _todayCount = new();
        private readonly Label _welcomeLabel = new();
        private readonly Button _themeButton = new();
        private readonly Button _backupButton = new();
        private readonly Button _exportButton = new();
        private readonly Button _usersButton = new();
        private readonly Button _signOutButton = new();
        private readonly System.Windows.Forms.Timer _reminderTimer = new() { Interval = 60_000 };
        private readonly HashSet<string> _remindedAppointmentIds = new(StringComparer.OrdinalIgnoreCase);

        public MainForm()
        {
            InitializeComponent();
            ConfigureLayout();
            Load += MainForm_Load;
            _reminderTimer.Tick += (_, _) => CheckUpcomingReminders();
            FormClosed += (_, _) => _reminderTimer.Dispose();
        }

        private void ConfigureLayout()
        {
            FormStyles.ConfigureForm(this);
            Text = "Clinic Management System";
            ClientSize = new Size(1080, 760);
            MinimumSize = new Size(1080, 760);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            lblTitle.Text = "CLINIC MANAGEMENT SYSTEM";
            lblTitle.Location = new Point(36, 24);
            lblTitle.Size = new Size(650, 48);
            FormStyles.StyleTitle(lblTitle);
            lblSubtitle.Text = "Your clinic, organized in one place";
            lblSubtitle.Location = new Point(40, 76);
            lblSubtitle.Size = new Size(500, 28);
            lblSubtitle.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            lblSubtitle.ForeColor = Color.FromArgb(102, 117, 135);

            Button[] navigationButtons = { btnPatients, btnAppointments, btnExit };
            string[] captions = { "Manage Patients", "Manage Appointments", "Exit" };
            int[] lefts = { 40, 295, 550 };
            for (int i = 0; i < navigationButtons.Length; i++)
            {
                navigationButtons[i].Text = captions[i];
                navigationButtons[i].Location = new Point(lefts[i], 125);
                navigationButtons[i].Size = new Size(225, 76);
                FormStyles.StyleButton(navigationButtons[i], primary: i < 2, destructive: i == 2);
            }

            StyleDashboardCard(lblPatientsCount, new Point(40, 220), "Patients");
            StyleDashboardCard(label2, new Point(380, 220), "All appointments");
            StyleDashboardCard(_todayCount, new Point(720, 220), "Today's appointments");

            ConfigureToolbarButton(_themeButton, FormStyles.IsDarkMode ? "Light mode" : "Dark mode", new Point(40, 300));
            _themeButton.Click += (_, _) =>
            {
                FormStyles.ToggleTheme(this);
                _themeButton.Text = FormStyles.IsDarkMode ? "Light mode" : "Dark mode";
            };
            ConfigureToolbarButton(_backupButton, "Back up data", new Point(175, 300));
            _backupButton.Click += BackupButton_Click;
            ConfigureToolbarButton(_exportButton, "Export report", new Point(310, 300));
            _exportButton.Click += ExportButton_Click;
            ConfigureToolbarButton(_usersButton, "User accounts", new Point(445, 300));
            _usersButton.Visible = AuthenticationSession.CurrentUser?.Role == "Admin";
            _usersButton.Click += (_, _) =>
            {
                using var usersForm = new ManageUsersForm();
                usersForm.ShowDialog(this);
            };
            ConfigureToolbarButton(_signOutButton, "Sign out", new Point(580, 300));
            _signOutButton.Click += SignOutButton_Click;
            Controls.AddRange(new Control[] { _themeButton, _backupButton, _exportButton, _usersButton, _signOutButton });

            _welcomeLabel.Text = $"Signed in: {AuthenticationSession.CurrentUser?.Username} ({AuthenticationSession.CurrentUser?.Role})";
            _welcomeLabel.Location = new Point(715, 307);
            _welcomeLabel.Size = new Size(325, 28);
            _welcomeLabel.TextAlign = ContentAlignment.MiddleRight;
            _welcomeLabel.ForeColor = Color.FromArgb(102, 117, 135);
            Controls.Add(_welcomeLabel);

            var scheduleTitle = new Label { Text = "Today and upcoming appointments", Location = new Point(40, 360), Size = new Size(500, 32) };
            FormStyles.StyleLabel(scheduleTitle);
            scheduleTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            Controls.Add(scheduleTitle);
            _todayGrid.Location = new Point(40, 400);
            _todayGrid.Size = new Size(1000, 310);
            _todayGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            FormStyles.StyleGrid(_todayGrid);
            Controls.Add(_todayGrid);
        }

        private static void StyleDashboardCard(Label label, Point location, string heading)
        {
            label.Text = $"{heading}: 0";
            label.Location = location;
            label.Size = new Size(320, 58);
            label.TextAlign = ContentAlignment.MiddleCenter;
            label.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            label.ForeColor = Color.FromArgb(24, 46, 77);
            label.BackColor = Color.White;
        }

        private void ConfigureToolbarButton(Button button, string caption, Point location)
        {
            button.Text = caption;
            button.Location = location;
            button.Size = new Size(125, 40);
            FormStyles.StyleButton(button);
        }

        private void MainForm_Load(object? sender, EventArgs e)
        {
            LoadDashboard();
            _reminderTimer.Start();
            CheckUpcomingReminders();
        }

        private void LoadDashboard()
        {
            try
            {
                List<Patient> patients = _fileManager.ReadPatients();
                List<Appointment> appointments = _fileManager.ReadAppointments();
                lblPatientsCount.Text = $"Patients: {patients.Count}";
                label2.Text = $"All appointments: {appointments.Count}";
                List<Appointment> today = appointments
                    .Where(appointment => appointment.Date.Date == DateTime.Today)
                    .ToList();
                List<Appointment> upcoming = appointments
                    .Where(appointment => appointment.Date.Date >= DateTime.Today && appointment.Date.Date <= DateTime.Today.AddDays(7))
                    .OrderBy(appointment => appointment.Date)
                    .ThenBy(appointment => appointment.Time)
                    .ToList();
                _todayCount.Text = $"Today: {today.Count}  |  Next 7 days: {upcoming.Count}";
                var patientNames = patients.ToDictionary(patient => patient.PatientID, patient => patient.FullName, StringComparer.OrdinalIgnoreCase);
                _todayGrid.DataSource = upcoming.Select(appointment => new
                {
                    Date = appointment.Date.ToString("ddd, dd MMM"),
                    appointment.Time,
                    Patient = patientNames.TryGetValue(appointment.PatientID, out string? name) ? name : appointment.PatientID,
                    appointment.DoctorName,
                    appointment.Reason,
                    appointment.Status
                }).ToList();
                if (_todayGrid.Columns[nameof(Appointment.DoctorName)] is not null)
                {
                    _todayGrid.Columns[nameof(Appointment.DoctorName)]!.HeaderText = "Doctor";
                }
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or FormatException or ArgumentException)
            {
                MessageBox.Show($"Could not load clinic data: {exception.Message}", "Data error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CheckUpcomingReminders()
        {
            try
            {
                DateTime now = DateTime.Now;
                foreach (Appointment appointment in _fileManager.ReadAppointments().Where(item => item.Status == "Scheduled"))
                {
                    if (!TimeSpan.TryParseExact(appointment.Time, "hh\\:mm", System.Globalization.CultureInfo.InvariantCulture, out TimeSpan time))
                    {
                        continue;
                    }
                    DateTime start = appointment.Date.Date.Add(time);
                    if (start >= now && start <= now.AddMinutes(15) && _remindedAppointmentIds.Add(appointment.AppointmentID))
                    {
                        MessageBox.Show($"Upcoming appointment {appointment.AppointmentID} with {appointment.DoctorName} starts at {start:HH:mm}.", "Appointment reminder", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or FormatException)
            {
                _reminderTimer.Stop();
                MessageBox.Show($"Appointment reminders stopped because the data could not be read: {exception.Message}", "Reminder error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BackupButton_Click(object? sender, EventArgs e)
        {
            try
            {
                string backupPath = _fileManager.CreateBackup();
                MessageBox.Show($"Backup created at:\n{backupPath}", "Backup complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
                MessageBox.Show($"Could not create a backup: {exception.Message}", "Backup error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ExportButton_Click(object? sender, EventArgs e)
        {
            using var dialog = new SaveFileDialog { Filter = "CSV files (*.csv)|*.csv", FileName = $"Appointments-{DateTime.Today:yyyyMMdd}.csv" };
            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }
            try
            {
                List<Appointment> appointments = _fileManager.ReadAppointments();
                ClinicReports.ExportAppointments(dialog.FileName, appointments);
                MessageBox.Show($"Exported {appointments.Count} appointment(s).", "Export complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or FormatException)
            {
                MessageBox.Show($"Could not export the report: {exception.Message}", "Export error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SignOutButton_Click(object? sender, EventArgs e)
        {
            using var login = new LoginForm();
            if (login.ShowDialog(this) != DialogResult.OK)
            {
                Close();
                return;
            }
            _welcomeLabel.Text = $"Signed in: {AuthenticationSession.CurrentUser?.Username} ({AuthenticationSession.CurrentUser?.Role})";
            _usersButton.Visible = AuthenticationSession.CurrentUser?.Role == "Admin";
            LoadDashboard();
        }

        private void btnPatients_Click(object? sender, EventArgs e)
        {
            using var form = new PatientsForm();
            form.ShowDialog(this);
            LoadDashboard();
        }

        private void btnAppointments_Click(object? sender, EventArgs e)
        {
            using var form = new AppointmentsForm();
            form.ShowDialog(this);
            LoadDashboard();
        }

        private void button3_Click(object? sender, EventArgs e) => Application.Exit();
    }
}
