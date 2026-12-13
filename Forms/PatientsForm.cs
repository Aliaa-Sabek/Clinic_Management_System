using System.Globalization;
using System.Text.RegularExpressions;
using ClinicManagementSystem.Classes;

namespace ClinicManagementSystem.Forms
{
    public partial class PatientsForm : Form
    {
        private readonly FileManager _fileManager = new();
        private readonly TextBox _filterBox = new();
        private readonly Button _exportButton = new();
        private readonly Button _themeButton = new();
        private bool _suppressSelection;

        public PatientsForm()
        {
            InitializeComponent();
            ConfigureLayout();
        }

        private void ConfigureLayout()
        {
            FormStyles.ConfigureForm(this);
            Text = "Patient Management";
            ClientSize = new Size(1120, 770);
            MinimumSize = new Size(1120, 770);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            label1.Text = "Patient Management";
            label1.Location = new Point(32, 24);
            FormStyles.StyleTitle(label1);

            Label[] labels = { label2, label3, label4, label5, label6, label7 };
            Control[] fields = { txtPatientID, txtFullName, txtAge, txtPhone, txtAddress, cmbGender };
            string[] captions = { "Patient ID", "Full name", "Age", "Phone", "Address", "Gender" };
            for (int i = 0; i < labels.Length; i++)
            {
                int y = 112 + i * 58;
                labels[i].Text = captions[i];
                labels[i].Location = new Point(42, y + 3);
                labels[i].AutoSize = false;
                labels[i].Size = new Size(130, 28);
                FormStyles.StyleLabel(labels[i]);
                fields[i].Location = new Point(178, y);
                fields[i].Size = new Size(390, 34);
                fields[i].Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
                FormStyles.StyleInput(fields[i]);
            }

            cmbGender.DropDownStyle = ComboBoxStyle.DropDownList;
            txtAge.TextAlign = HorizontalAlignment.Left;
            txtAddress.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            btnDelete.Enabled = AuthenticationSession.CurrentUser?.Role == "Admin";
            Button[] buttons = { btnAdd, btnUpdate, btnDelete, btnSearch, btnDisplay, btnClear, btnBack };
            for (int i = 0; i < buttons.Length; i++)
            {
                buttons[i].Location = new Point(i % 2 == 0 ? 640 : 850, 112 + (i / 2) * 58);
                buttons[i].Size = new Size(185, 42);
                buttons[i].Anchor = AnchorStyles.Top | AnchorStyles.Right;
                FormStyles.StyleButton(buttons[i], primary: i == 0, destructive: i == 2);
            }

            _filterBox.Location = new Point(32, 455);
            _filterBox.Size = new Size(510, 34);
            _filterBox.PlaceholderText = "Filter by ID, name, phone, or address...";
            _filterBox.TextChanged += (_, _) => RunFileOperation(LoadPatients);
            FormStyles.StyleInput(_filterBox);
            Controls.Add(_filterBox);

            _exportButton.Text = "Export CSV";
            _exportButton.Location = new Point(825, 450);
            _exportButton.Size = new Size(125, 40);
            _exportButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            FormStyles.StyleButton(_exportButton);
            _exportButton.Click += ExportButton_Click;
            Controls.Add(_exportButton);

            _themeButton.Text = FormStyles.IsDarkMode ? "Light mode" : "Dark mode";
            _themeButton.Location = new Point(963, 450);
            _themeButton.Size = new Size(125, 40);
            _themeButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            FormStyles.StyleButton(_themeButton);
            _themeButton.Click += (_, _) =>
            {
                FormStyles.ToggleTheme(this);
                _themeButton.Text = FormStyles.IsDarkMode ? "Light mode" : "Dark mode";
            };
            Controls.Add(_themeButton);

            dgvPatients.Location = new Point(32, 500);
            dgvPatients.Size = new Size(1056, 235);
            dgvPatients.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            FormStyles.StyleGrid(dgvPatients);
        }

        private void PatientsForm_Load(object sender, EventArgs e)
        {
            cmbGender.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGender.Items.Clear();
            cmbGender.Items.AddRange(new object[] { "Male", "Female" });
            LoadPatients();
        }

        private void btnAdd_Click(object? sender, EventArgs e)
        {
            if (!TryReadPatient(out Patient? patient))
            {
                return;
            }

            RunFileOperation(() =>
            {
                List<Patient> patients = _fileManager.ReadPatients();
                patient!.PatientID = GenerateNextId(patients);
                _fileManager.AppendPatient(patient);
                LoadPatients();
                ClearFields();
                MessageBox.Show("Patient added successfully.", "Patients", MessageBoxButtons.OK, MessageBoxIcon.Information);
            });
        }

        private void btnUpdate_Click(object? sender, EventArgs e)
        {
            string patientId = txtPatientID.Text.Trim();
            if (string.IsNullOrWhiteSpace(patientId))
            {
                ShowValidationMessage("Select or enter a Patient ID to update.");
                return;
            }

            if (!TryReadPatient(out Patient? patient))
            {
                return;
            }

            RunFileOperation(() =>
            {
                List<Patient> patients = _fileManager.ReadPatients();
                int index = patients.FindIndex(item => item.PatientID.Equals(patientId, StringComparison.OrdinalIgnoreCase));
                if (index < 0)
                {
                    MessageBox.Show("Patient ID was not found.", "Patients", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                patient!.PatientID = patients[index].PatientID;
                patients[index] = patient;
                _fileManager.WritePatients(patients);
                LoadPatients();
                SelectPatient(patient.PatientID);
                MessageBox.Show("Patient updated successfully.", "Patients", MessageBoxButtons.OK, MessageBoxIcon.Information);
            });
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            string patientId = txtPatientID.Text.Trim();
            if (string.IsNullOrWhiteSpace(patientId))
            {
                ShowValidationMessage("Select or enter a Patient ID to delete.");
                return;
            }

            RunFileOperation(() =>
            {
                List<Patient> patients = _fileManager.ReadPatients();
                Patient? patient = patients.Find(item => item.PatientID.Equals(patientId, StringComparison.OrdinalIgnoreCase));
                if (patient is null)
                {
                    MessageBox.Show("Patient ID was not found.", "Patients", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                if (_fileManager.ReadAppointments().Any(item => item.PatientID.Equals(patient.PatientID, StringComparison.OrdinalIgnoreCase)))
                {
                    MessageBox.Show("This patient has appointments. Delete or reassign those appointments first.", "Patients", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (MessageBox.Show($"Delete patient {patient.FullName}?", "Confirm delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    return;
                }

                patients.Remove(patient);
                _fileManager.WritePatients(patients);
                LoadPatients();
                ClearFields();
            });
        }

        private void btnSearch_Click(object? sender, EventArgs e)
        {
            string patientId = txtPatientID.Text.Trim();
            if (string.IsNullOrWhiteSpace(patientId))
            {
                ShowValidationMessage("Enter a Patient ID to search.");
                return;
            }

            _filterBox.Clear();
            RunFileOperation(() =>
            {
                LoadPatients();
                if (!SelectPatient(patientId))
                {
                    MessageBox.Show("Patient ID was not found.", "Patients", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            });
        }

        private void btnDisplay_Click(object? sender, EventArgs e) => RunFileOperation(LoadPatients);

        private void btnClear_Click(object? sender, EventArgs e) => ClearFields();

        private void btnBack_Click(object? sender, EventArgs e) => Close();

        private void ExportButton_Click(object? sender, EventArgs e)
        {
            using var dialog = new SaveFileDialog { Filter = "CSV files (*.csv)|*.csv", FileName = $"Patients-{DateTime.Today:yyyyMMdd}.csv" };
            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }
            RunFileOperation(() =>
            {
                string filter = _filterBox.Text.Trim();
                List<Patient> patients = _fileManager.ReadPatients().Where(patient => filter.Length == 0 ||
                    patient.PatientID.Contains(filter, StringComparison.OrdinalIgnoreCase) ||
                    patient.FullName.Contains(filter, StringComparison.OrdinalIgnoreCase) ||
                    patient.Phone.Contains(filter, StringComparison.OrdinalIgnoreCase) ||
                    patient.Address.Contains(filter, StringComparison.OrdinalIgnoreCase)).ToList();
                ClinicReports.ExportPatients(dialog.FileName, patients);
                MessageBox.Show($"Exported {patients.Count} patient(s).", "Export complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
            });
        }

        private void dgvPatients_SelectionChanged(object? sender, EventArgs e)
        {
            if (_suppressSelection || dgvPatients.CurrentRow?.DataBoundItem is not Patient patient)
            {
                return;
            }

            DisplayPatient(patient);
        }

        private void LoadPatients()
        {
            string filter = _filterBox.Text.Trim();
            List<Patient> patients = _fileManager.ReadPatients()
                .Where(patient => filter.Length == 0 ||
                    patient.PatientID.Contains(filter, StringComparison.OrdinalIgnoreCase) ||
                    patient.FullName.Contains(filter, StringComparison.OrdinalIgnoreCase) ||
                    patient.Phone.Contains(filter, StringComparison.OrdinalIgnoreCase) ||
                    patient.Address.Contains(filter, StringComparison.OrdinalIgnoreCase))
                .ToList();
            _suppressSelection = true;
            dgvPatients.DataSource = null;
            dgvPatients.DataSource = patients;
            if (dgvPatients.Columns[nameof(Patient.PatientID)] is not null)
            {
                dgvPatients.Columns[nameof(Patient.PatientID)]!.HeaderText = "Patient ID";
                dgvPatients.Columns[nameof(Patient.FullName)]!.HeaderText = "Full Name";
            }
            _suppressSelection = false;
        }

        private bool TryReadPatient(out Patient? patient)
        {
            patient = null;
            string fullName = txtFullName.Text.Trim();
            string ageText = txtAge.Text.Trim();
            string gender = cmbGender.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string address = txtAddress.Text.Trim();

            if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(ageText) ||
                string.IsNullOrWhiteSpace(gender) || string.IsNullOrWhiteSpace(phone) || string.IsNullOrWhiteSpace(address))
            {
                ShowValidationMessage("Complete all patient fields.");
                return false;
            }

            if (!int.TryParse(ageText, NumberStyles.Integer, CultureInfo.InvariantCulture, out int age) || age < 0)
            {
                ShowValidationMessage("Age must be a non-negative whole number.");
                return false;
            }

            if (!Regex.IsMatch(phone, @"^\+?[0-9]{7,15}$"))
            {
                ShowValidationMessage("Enter a valid phone number containing 7 to 15 digits, optionally prefixed with +.");
                return false;
            }

            patient = new Patient { FullName = fullName, Age = age, Gender = gender, Phone = phone, Address = address };
            return true;
        }

        private static string GenerateNextId(IEnumerable<Patient> patients)
        {
            int nextNumber = patients
                .Select(patient => patient.PatientID)
                .Where(id => id.StartsWith("P", StringComparison.OrdinalIgnoreCase) && int.TryParse(id.AsSpan(1), out _))
                .Select(id => int.Parse(id.AsSpan(1), CultureInfo.InvariantCulture))
                .DefaultIfEmpty(0)
                .Max() + 1;
            return $"P{nextNumber:D3}";
        }

        private bool SelectPatient(string patientId)
        {
            foreach (DataGridViewRow row in dgvPatients.Rows)
            {
                if (row.DataBoundItem is Patient patient && patient.PatientID.Equals(patientId, StringComparison.OrdinalIgnoreCase))
                {
                    row.Selected = true;
                    dgvPatients.CurrentCell = row.Cells[0];
                    DisplayPatient(patient);
                    return true;
                }
            }

            return false;
        }

        private void DisplayPatient(Patient patient)
        {
            txtPatientID.Text = patient.PatientID;
            txtFullName.Text = patient.FullName;
            txtAge.Text = patient.Age.ToString(CultureInfo.InvariantCulture);
            cmbGender.SelectedItem = patient.Gender;
            txtPhone.Text = patient.Phone;
            txtAddress.Text = patient.Address;
        }

        private void ClearFields()
        {
            _suppressSelection = true;
            dgvPatients.ClearSelection();
            dgvPatients.CurrentCell = null;
            txtPatientID.Clear();
            txtFullName.Clear();
            txtAge.Clear();
            cmbGender.SelectedIndex = -1;
            txtPhone.Clear();
            txtAddress.Clear();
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

        private void label1_Click(object sender, EventArgs e) { }
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void label3_Click(object sender, EventArgs e) { }
        private void label6_Click(object sender, EventArgs e) { }
        private void label4_Click(object sender, EventArgs e) { }
    }
}
