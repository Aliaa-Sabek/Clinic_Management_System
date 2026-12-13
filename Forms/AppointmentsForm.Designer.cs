namespace ClinicManagementSystem.Forms
{
    partial class AppointmentsForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            labelTitle = new Label();
            labelAppointmentID = new Label();
            labelPatientID = new Label();
            labelDoctorName = new Label();
            labelDate = new Label();
            labelTime = new Label();
            labelReason = new Label();
            labelStatus = new Label();
            txtAppointmentID = new TextBox();
            cmbPatientID = new ComboBox();
            txtDoctorName = new TextBox();
            dtpDate = new DateTimePicker();
            dtpTime = new DateTimePicker();
            txtReason = new TextBox();
            cmbStatus = new ComboBox();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnSearch = new Button();
            btnDisplay = new Button();
            btnClear = new Button();
            btnBack = new Button();
            dgvAppointments = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvAppointments).BeginInit();
            SuspendLayout();
            // 
            // labelTitle
            // 
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            labelTitle.Location = new Point(430, 20);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(300, 32);
            labelTitle.TabIndex = 0;
            labelTitle.Text = "APPOINTMENTS MANAGEMENT";
            // 
            // labels
            // 
            labelAppointmentID.AutoSize = true;
            labelAppointmentID.Location = new Point(45, 100);
            labelAppointmentID.Text = "Appointment ID";
            labelPatientID.AutoSize = true;
            labelPatientID.Location = new Point(45, 150);
            labelPatientID.Text = "Patient ID";
            labelDoctorName.AutoSize = true;
            labelDoctorName.Location = new Point(45, 200);
            labelDoctorName.Text = "Doctor Name";
            labelDate.AutoSize = true;
            labelDate.Location = new Point(45, 250);
            labelDate.Text = "Date";
            labelTime.AutoSize = true;
            labelTime.Location = new Point(45, 300);
            labelTime.Text = "Time";
            labelReason.AutoSize = true;
            labelReason.Location = new Point(45, 350);
            labelReason.Text = "Reason";
            labelStatus.AutoSize = true;
            labelStatus.Location = new Point(45, 400);
            labelStatus.Text = "Status";
            // 
            // appointment fields
            // 
            txtAppointmentID.Location = new Point(190, 96);
            txtAppointmentID.Name = "txtAppointmentID";
            txtAppointmentID.Size = new Size(220, 27);
            cmbPatientID.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPatientID.Location = new Point(190, 146);
            cmbPatientID.Name = "cmbPatientID";
            cmbPatientID.Size = new Size(220, 28);
            txtDoctorName.Location = new Point(190, 196);
            txtDoctorName.Name = "txtDoctorName";
            txtDoctorName.Size = new Size(220, 27);
            dtpDate.Format = DateTimePickerFormat.Custom;
            dtpDate.CustomFormat = "yyyy-MM-dd";
            dtpDate.Location = new Point(190, 246);
            dtpDate.Name = "dtpDate";
            dtpDate.Size = new Size(220, 27);
            dtpTime.Format = DateTimePickerFormat.Custom;
            dtpTime.CustomFormat = "HH:mm";
            dtpTime.ShowUpDown = true;
            dtpTime.Location = new Point(190, 296);
            dtpTime.Name = "dtpTime";
            dtpTime.Size = new Size(220, 27);
            txtReason.Location = new Point(190, 346);
            txtReason.Name = "txtReason";
            txtReason.Size = new Size(220, 27);
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.Items.AddRange(new object[] { "Scheduled", "Completed", "Cancelled" });
            cmbStatus.Location = new Point(190, 396);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(220, 28);
            // 
            // appointment buttons
            // 
            btnAdd.Location = new Point(500, 110);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(180, 40);
            btnAdd.Text = "Add Appointment";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            btnUpdate.Location = new Point(710, 110);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(180, 40);
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Location = new Point(500, 175);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(180, 40);
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            btnSearch.Location = new Point(710, 175);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(180, 40);
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            btnDisplay.Location = new Point(500, 240);
            btnDisplay.Name = "btnDisplay";
            btnDisplay.Size = new Size(180, 40);
            btnDisplay.Text = "Display All";
            btnDisplay.UseVisualStyleBackColor = true;
            btnDisplay.Click += btnDisplay_Click;
            btnClear.Location = new Point(710, 240);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(180, 40);
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            btnBack.Location = new Point(500, 305);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(180, 40);
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // dgvAppointments
            // 
            dgvAppointments.AllowUserToAddRows = false;
            dgvAppointments.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAppointments.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAppointments.Location = new Point(35, 475);
            dgvAppointments.MultiSelect = false;
            dgvAppointments.Name = "dgvAppointments";
            dgvAppointments.ReadOnly = true;
            dgvAppointments.RowHeadersWidth = 51;
            dgvAppointments.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAppointments.Size = new Size(1120, 300);
            dgvAppointments.SelectionChanged += dgvAppointments_SelectionChanged;
            // 
            // AppointmentsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1190, 810);
            Controls.Add(dgvAppointments);
            Controls.Add(btnBack);
            Controls.Add(btnClear);
            Controls.Add(btnDisplay);
            Controls.Add(btnSearch);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(cmbStatus);
            Controls.Add(txtReason);
            Controls.Add(dtpTime);
            Controls.Add(dtpDate);
            Controls.Add(txtDoctorName);
            Controls.Add(cmbPatientID);
            Controls.Add(txtAppointmentID);
            Controls.Add(labelStatus);
            Controls.Add(labelReason);
            Controls.Add(labelTime);
            Controls.Add(labelDate);
            Controls.Add(labelDoctorName);
            Controls.Add(labelPatientID);
            Controls.Add(labelAppointmentID);
            Controls.Add(labelTitle);
            Name = "AppointmentsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Appointments Management";
            Load += AppointmentsForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvAppointments).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelTitle;
        private Label labelAppointmentID;
        private Label labelPatientID;
        private Label labelDoctorName;
        private Label labelDate;
        private Label labelTime;
        private Label labelReason;
        private Label labelStatus;
        private TextBox txtAppointmentID;
        private ComboBox cmbPatientID;
        private TextBox txtDoctorName;
        private DateTimePicker dtpDate;
        private DateTimePicker dtpTime;
        private TextBox txtReason;
        private ComboBox cmbStatus;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnSearch;
        private Button btnDisplay;
        private Button btnClear;
        private Button btnBack;
        private DataGridView dgvAppointments;
    }
}
