using System.Globalization;
using ClinicManagementSystem.Classes;

namespace ClinicManagementSystem.Forms
{
    public partial class AppointmentsForm : Form
    {
        private readonly FileManager _fileManager = new();
        private readonly TextBox _filterBox = new();
        private readonly ComboBox _statusFilter = new();
        private readonly Button _exportButton = new();
        private readonly Button _printButton = new();
        private readonly Button _themeButton = new();
        private bool _suppressSelection;

        public AppointmentsForm()
        {
            InitializeComponent();
            ConfigureLayout();
        }

        private void ConfigureLayout()
        {
            FormStyles.ConfigureForm(this);
            Text = "Appointment Management";
            ClientSize = new Size(1180, 790);
            MinimumSize = new Size(1180, 790);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            labelTitle.Text = "Appointment Management";
            labelTitle.Location = new Point(32, 24);
            FormStyles.StyleTitle(labelTitle);

            Label[] labels = { labelAppointmentID, labelPatientID, labelDoctorName, labelDate, labelTime, labelReason, labelStatus };
            Control[] fields = { txtAppointmentID, cmbPatientID, txtDoctorName, dtpDate, dtpTime, txtReason, cmbStatus };
            string[] captions = { "Appointment ID", "Patient", "Doctor name", "Date", "Time", "Reason", "Status" };
            for (int i = 0; i < labels.Length; i++)
            {
                int y = 96 + i * 48;
                labels[i].Text = captions[i];
                labels[i].Location = new Point(42, y + 3);
                labels[i].Size = new Size(145, 28);
                FormStyles.StyleLabel(labels[i]);
                fields[i].Location = new Point(195, y);
                fields[i].Size = new Size(360, 34);
                fields[i].Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
                FormStyles.StyleInput(fields[i]);
            }

            cmbPatientID.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            dtpDate.Format = DateTimePickerFormat.Custom;
            dtpDate.CustomFormat = "dd MMM yyyy";
            dtpTime.Format = DateTimePickerFormat.Custom;
            dtpTime.CustomFormat = "HH:mm";
            dtpTime.ShowUpDown = true;

            Button[] buttons = { btnAdd, btnUpdate, btnDelete, btnSearch, btnDisplay, btnClear, btnBack };
            for (int i = 0; i < buttons.Length; i++)
            {
                buttons[i].Location = new Point(i % 2 == 0 ? 650 : 865, 112 + (i / 2) * 58);
                buttons[i].Size = new Size(190, 42);
                buttons[i].Anchor = AnchorStyles.Top | AnchorStyles.Right;
                FormStyles.StyleButton(buttons[i], primary: i == 0, destructive: i == 2);
            }

            _filterBox.Location = new Point(32, 430);
            _filterBox.Size = new Size(320, 34);
            _filterBox.PlaceholderText = "Filter ID, patient, doctor, or reason...";
            _filterBox.TextChanged += (_, _) => RunFileOperation(LoadAppointments);
            FormStyles.StyleInput(_filterBox);
            Controls.Add(_filterBox);

            _statusFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            _statusFilter.Items.AddRange(new object[] { "All statuses", "Scheduled", "Completed", "Cancelled" });
            _statusFilter.SelectedIndex = 0;
            _statusFilter.Location = new Point(365, 430);
            _statusFilter.Size = new Size(160, 34);
            _statusFilter.SelectedIndexChanged += (_, _) => RunFileOperation(LoadAppointments);
            FormStyles.StyleInput(_statusFilter);
            Controls.Add(_statusFilter);

            _exportButton.Text = "Export CSV";
            _exportButton.Location = new Point(545, 425);
            _exportButton.Size = new Size(130, 40);
            FormStyles.StyleButton(_exportButton);
            _exportButton.Click += ExportButton_Click;
            Controls.Add(_exportButton);

            _printButton.Text = "Print report";
            _printButton.Location = new Point(690, 425);
            _printButton.Size = new Size(130, 40);
            FormStyles.StyleButton(_printButton);
            _printButton.Click += (_, _) => RunFileOperation(() => ClinicReports.ShowAppointmentsPrintPreview(this, GetFilteredAppointments()));
            Controls.Add(_printButton);

            _themeButton.Text = FormStyles.IsDarkMode ? "Light mode" : "Dark mode";
            _themeButton.Location = new Point(835, 425);
            _themeButton.Size = new Size(130, 40);
            FormStyles.StyleButton(_themeButton);
            _themeButton.Click += (_, _) =>
            {
                FormStyles.ToggleTheme(this);
                _themeButton.Text = FormStyles.IsDarkMode ? "Light mode" : "Dark mode";
            };
            Controls.Add(_themeButton);

            dgvAppointments.Location = new Point(32, 475);
            dgvAppointments.Size = new Size(1116, 265);
            dgvAppointments.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvAppointments.CellFormatting += dgvAppointments_CellFormatting;
            FormStyles.StyleGrid(dgvAppointments);
        }

        private void AppointmentsForm_Load(object? sender, EventArgs e)
        {
            cmbStatus.SelectedItem = "Scheduled";
            LoadPatients();
            LoadAppointments();
        }

        private void btnAdd_Click(object? sender, EventArgs e)
        {
            if (!TryReadAppointment(out Appointment? appointment))
            {
                return;
            }

            RunFileOperation(() =>
            {
                List<Appointment> appointments = _fileManager.ReadAppointments();
                appointment!.AppointmentID = GenerateNextId(appointments);
                if (HasTimeConflict(appointment, appointments, excludingId: null))
                {
                    MessageBox.Show("This doctor already has a non-cancelled appointment at that date and time.", "Schedule conflict", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                _fileManager.AppendAppointment(appointment);
                LoadAppointments();
                ClearFields();
                MessageBox.Show("Appointment added successfully.", "Appointments", MessageBoxButtons.OK, MessageBoxIcon.Information);
            });
        }

        private void btnUpdate_Click(object? sender, EventArgs e)
        {
            string appointmentId = txtAppointmentID.Text.Trim();
            if (string.IsNullOrWhiteSpace(appointmentId))
            {
                ShowValidationMessage("Select or enter an Appointment ID to update.");
                return;
            }

            if (!TryReadAppointment(out Appointment? appointment))
            {
                return;
            }

            RunFileOperation(() =>
            {
                List<Appointment> appointments = _fileManager.ReadAppointments();
                int index = appointments.FindIndex(item => item.AppointmentID.Equals(appointmentId, StringComparison.OrdinalIgnoreCase));
                if (index < 0)
                {
                    MessageBox.Show("Appointment ID was not found.", "Appointments", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                appointment!.AppointmentID = appointments[index].AppointmentID;
                if (HasTimeConflict(appointment, appointments, appointment.AppointmentID))
                {
                    MessageBox.Show("This doctor already has a non-cancelled appointment at that date and time.", "Schedule conflict", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                appointments[index] = appointment;
                _fileManager.WriteAppointments(appointments);
                LoadAppointments();
                SelectAppointment(appointment.AppointmentID);
                MessageBox.Show("Appointment updated successfully.", "Appointments", MessageBoxButtons.OK, MessageBoxIcon.Information);
            });
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            string appointmentId = txtAppointmentID.Text.Trim();
            if (string.IsNullOrWhiteSpace(appointmentId))
            {
                ShowValidationMessage("Select or enter an Appointment ID to delete.");
                return;
            }

            RunFileOperation(() =>
            {
                List<Appointment> appointments = _fileManager.ReadAppointments();
                Appointment? appointment = appointments.Find(item => item.AppointmentID.Equals(appointmentId, StringComparison.OrdinalIgnoreCase));
                if (appointment is null)
                {
                    MessageBox.Show("Appointment ID was not found.", "Appointments", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                if (MessageBox.Show($"Delete appointment {appointment.AppointmentID}?", "Confirm delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    return;
                }

                appointments.Remove(appointment);
                _fileManager.WriteAppointments(appointments);
                LoadAppointments();
                ClearFields();
            });
        }

        private void btnSearch_Click(object? sender, EventArgs e)
        {
            string appointmentId = txtAppointmentID.Text.Trim();
            if (string.IsNullOrWhiteSpace(appointmentId))
            {
                ShowValidationMessage("Enter an Appointment ID to search.");
                return;
            }

            _filterBox.Clear();
            _statusFilter.SelectedIndex = 0;
            RunFileOperation(() =>
            {
                LoadAppointments();
                if (!SelectAppointment(appointmentId))
                {
                    MessageBox.Show("Appointment ID was not found.", "Appointments", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            });
        }

        private void btnDisplay_Click(object? sender, EventArgs e) => RunFileOperation(() =>
        {
            LoadPatients();
            LoadAppointments();
        });

        private void btnClear_Click(object? sender, EventArgs e) => ClearFields();

        private void btnBack_Click(object? sender, EventArgs e) => Close();

        private void dgvAppointments_SelectionChanged(object? sender, EventArgs e)
        {
            if (_suppressSelection || dgvAppointments.CurrentRow?.DataBoundItem is not Appointment appointment)
            {
                return;
            }

            DisplayAppointment(appointment);
        }

        private void LoadPatients()
        {
            string? selectedPatientId = cmbPatientID.SelectedItem as string;
            List<string> patientIds = _fileManager.ReadPatients().Select(patient => patient.PatientID).ToList();
            cmbPatientID.BeginUpdate();
            cmbPatientID.Items.Clear();
            cmbPatientID.Items.AddRange(patientIds.Cast<object>().ToArray());
            cmbPatientID.EndUpdate();
            if (selectedPatientId is not null && patientIds.Contains(selectedPatientId))
            {
                cmbPatientID.SelectedItem = selectedPatientId;
            }
        }

        private void LoadAppointments()
        {
            List<Appointment> appointments = GetFilteredAppointments();
            _suppressSelection = true;
            dgvAppointments.DataSource = null;
            dgvAppointments.DataSource = appointments;
            if (dgvAppointments.Columns[nameof(Appointment.AppointmentID)] is not null)
            {
                dgvAppointments.Columns[nameof(Appointment.AppointmentID)]!.HeaderText = "Appointment ID";
                dgvAppointments.Columns[nameof(Appointment.PatientID)]!.HeaderText = "Patient ID";
                dgvAppointments.Columns[nameof(Appointment.DoctorName)]!.HeaderText = "Doctor Name";
            }
            _suppressSelection = false;
        }

        private List<Appointment> GetFilteredAppointments()
        {
            string filter = _filterBox.Text.Trim();
            string status = _statusFilter.SelectedItem as string ?? "All statuses";
            return _fileManager.ReadAppointments()
                .Where(appointment => status == "All statuses" || appointment.Status.Equals(status, StringComparison.OrdinalIgnoreCase))
                .Where(appointment => filter.Length == 0 ||
                    appointment.AppointmentID.Contains(filter, StringComparison.OrdinalIgnoreCase) ||
                    appointment.PatientID.Contains(filter, StringComparison.OrdinalIgnoreCase) ||
                    appointment.DoctorName.Contains(filter, StringComparison.OrdinalIgnoreCase) ||
                    appointment.Reason.Contains(filter, StringComparison.OrdinalIgnoreCase))
                .OrderBy(appointment => appointment.Date)
                .ThenBy(appointment => appointment.Time)
                .ToList();
        }

        private static bool HasTimeConflict(Appointment candidate, IEnumerable<Appointment> appointments, string? excludingId)
        {
            return appointments.Any(existing =>
                (excludingId is null || !existing.AppointmentID.Equals(excludingId, StringComparison.OrdinalIgnoreCase)) &&
                !existing.Status.Equals("Cancelled", StringComparison.OrdinalIgnoreCase) &&
                !candidate.Status.Equals("Cancelled", StringComparison.OrdinalIgnoreCase) &&
                existing.DoctorName.Equals(candidate.DoctorName, StringComparison.OrdinalIgnoreCase) &&
                existing.Date.Date == candidate.Date.Date &&
                existing.Time.Equals(candidate.Time, StringComparison.Ordinal));
        }

        private void ExportButton_Click(object? sender, EventArgs e)
        {
            using var dialog = new SaveFileDialog { Filter = "CSV files (*.csv)|*.csv", FileName = $"Appointments-{DateTime.Today:yyyyMMdd}.csv" };
            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }
            RunFileOperation(() =>
            {
                List<Appointment> appointments = GetFilteredAppointments();
                ClinicReports.ExportAppointments(dialog.FileName, appointments);
                MessageBox.Show($"Exported {appointments.Count} appointment(s).", "Export complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
            });
        }

        private void dgvAppointments_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex >= 0 && dgvAppointments.Columns[e.ColumnIndex].Name == nameof(Appointment.Status) && e.Value is string status)
            {
                e.CellStyle.ForeColor = status switch
                {
                    "Scheduled" => Color.FromArgb(0, 130, 140),
                    "Completed" => Color.FromArgb(54, 130, 75),
                    "Cancelled" => Color.FromArgb(185, 62, 70),
                    _ => e.CellStyle.ForeColor
                };
                e.CellStyle.Font = new Font(dgvAppointments.Font, FontStyle.Bold);
            }
        }

        private bool TryReadAppointment(out Appointment? appointment)
        {
            appointment = null;
            if (cmbPatientID.SelectedItem is not string patientId)
            {
                ShowValidationMessage("Select a patient before creating an appointment.");
                return false;
            }

            string doctorName = txtDoctorName.Text.Trim();
            string reason = txtReason.Text.Trim();
            if (string.IsNullOrWhiteSpace(doctorName) || string.IsNullOrWhiteSpace(reason) || cmbStatus.SelectedItem is not string status)
            {
                ShowValidationMessage("Enter the doctor name and reason, and select a status.");
                return false;
            }

            if (!_fileManager.ReadPatients().Any(patient => patient.PatientID.Equals(patientId, StringComparison.OrdinalIgnoreCase)))
            {
                ShowValidationMessage("The selected patient no longer exists. Refresh the patient list and try again.");
                return false;
            }

            appointment = new Appointment
            {
                PatientID = patientId,
                DoctorName = doctorName,
                Date = dtpDate.Value.Date,
                Time = dtpTime.Value.ToString("HH:mm", CultureInfo.InvariantCulture),
                Reason = reason,
                Status = status
            };
            return true;
        }

        private static string GenerateNextId(IEnumerable<Appointment> appointments)
        {
            int nextNumber = appointments
                .Select(appointment => appointment.AppointmentID)
                .Where(id => id.StartsWith("A", StringComparison.OrdinalIgnoreCase) && int.TryParse(id.AsSpan(1), out _))
                .Select(id => int.Parse(id.AsSpan(1), CultureInfo.InvariantCulture))
                .DefaultIfEmpty(0)
                .Max() + 1;
            return $"A{nextNumber:D3}";
        }

        private bool SelectAppointment(string appointmentId)
        {
            foreach (DataGridViewRow row in dgvAppointments.Rows)
            {
                if (row.DataBoundItem is Appointment appointment && appointment.AppointmentID.Equals(appointmentId, StringComparison.OrdinalIgnoreCase))
                {
                    row.Selected = true;
                    dgvAppointments.CurrentCell = row.Cells[0];
                    DisplayAppointment(appointment);
                    return true;
                }
            }

            return false;
        }

        private void DisplayAppointment(Appointment appointment)
        {
            txtAppointmentID.Text = appointment.AppointmentID;
            cmbPatientID.SelectedItem = appointment.PatientID;
            txtDoctorName.Text = appointment.DoctorName;
            dtpDate.Value = appointment.Date;
            if (TimeSpan.TryParseExact(appointment.Time, "hh\\:mm", CultureInfo.InvariantCulture, out TimeSpan time))
            {
                dtpTime.Value = DateTime.Today.Add(time);
            }
            txtReason.Text = appointment.Reason;
            cmbStatus.SelectedItem = appointment.Status;
        }

        private void ClearFields()
        {
            _suppressSelection = true;
            dgvAppointments.ClearSelection();
            dgvAppointments.CurrentCell = null;
            txtAppointmentID.Clear();
            cmbPatientID.SelectedIndex = -1;
            txtDoctorName.Clear();
            dtpDate.Value = DateTime.Today;
            dtpTime.Value = DateTime.Today;
            txtReason.Clear();
            cmbStatus.SelectedItem = "Scheduled";
            _suppressSelection = false;
        }

        private static void ShowValidationMessage(string message) => MessageBox.Show(message, "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);

        private void RunFileOperation(Action operation)
        {
            try
            {
                operation();
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or FormatException or ArgumentException)
            {
                MessageBox.Show($"The data operation failed: {exception.Message}", "Data error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
