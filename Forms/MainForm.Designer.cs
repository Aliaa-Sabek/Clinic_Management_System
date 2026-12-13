namespace ClinicManagementSystem
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblSubtitle = new Label();
            btnPatients = new Button();
            btnAppointments = new Button();
            btnExit = new Button();
            lblPatientsCount = new Label();
            label2 = new Label();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.DarkBlue;
            lblTitle.Location = new Point(251, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(569, 50);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "\tCLINIC MANAGEMENT SYSTEM";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSubtitle.ForeColor = Color.DimGray;
            lblSubtitle.Location = new Point(12, 65);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(240, 25);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "\tManage your clinic efficiently";
            // 
            // btnPatients
            // 
            btnPatients.Location = new Point(12, 229);
            btnPatients.Name = "btnPatients";
            btnPatients.Size = new Size(220, 60);
            btnPatients.TabIndex = 2;
            btnPatients.Text = "\tManage Patients";
            btnPatients.UseVisualStyleBackColor = true;
            btnPatients.Click += btnPatients_Click;
            // 
            // btnAppointments
            // 
            btnAppointments.Location = new Point(450, 229);
            btnAppointments.Name = "btnAppointments";
            btnAppointments.Size = new Size(220, 60);
            btnAppointments.TabIndex = 3;
            btnAppointments.Text = "\tManage Appointments";
            btnAppointments.UseVisualStyleBackColor = true;
            btnAppointments.Click += btnAppointments_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(856, 229);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(220, 60);
            btnExit.TabIndex = 4;
            btnExit.Text = "\tExit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += button3_Click;
            // 
            // lblPatientsCount
            // 
            lblPatientsCount.AutoSize = true;
            lblPatientsCount.Location = new Point(370, 395);
            lblPatientsCount.Name = "lblPatientsCount";
            lblPatientsCount.Size = new Size(135, 23);
            lblPatientsCount.TabIndex = 5;
            lblPatientsCount.Text = "lblPatientsCount";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(659, 395);
            label2.Name = "label2";
            label2.Size = new Size(183, 23);
            label2.TabIndex = 6;
            label2.Text = "lblAppointmentsCount";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1105, 693);
            Controls.Add(label2);
            Controls.Add(lblPatientsCount);
            Controls.Add(btnExit);
            Controls.Add(btnAppointments);
            Controls.Add(btnPatients);
            Controls.Add(lblSubtitle);
            Controls.Add(lblTitle);
            Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "\tClinic Management System";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblSubtitle;
        private Button btnPatients;
        private Button btnAppointments;
        private Button btnExit;
        private Label lblPatientsCount;
        private Label label2;
    }
}
