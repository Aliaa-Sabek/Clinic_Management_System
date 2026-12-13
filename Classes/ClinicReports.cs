using System.Drawing.Printing;
using System.Text;

namespace ClinicManagementSystem.Classes
{
    public static class ClinicReports
    {
        public static void ExportPatients(string path, IEnumerable<Patient> patients)
        {
            using var writer = new StreamWriter(path, false, new UTF8Encoding(true));
            writer.WriteLine("Patient ID,Full Name,Age,Gender,Phone,Address");
            foreach (Patient patient in patients)
            {
                WriteCsvRow(writer, patient.PatientID, patient.FullName, patient.Age.ToString(), patient.Gender, patient.Phone, patient.Address);
            }
        }

        public static void ExportAppointments(string path, IEnumerable<Appointment> appointments)
        {
            using var writer = new StreamWriter(path, false, new UTF8Encoding(true));
            writer.WriteLine("Appointment ID,Patient ID,Doctor Name,Date,Time,Reason,Status");
            foreach (Appointment appointment in appointments)
            {
                WriteCsvRow(writer,
                    appointment.AppointmentID,
                    appointment.PatientID,
                    appointment.DoctorName,
                    appointment.Date.ToString("yyyy-MM-dd"),
                    appointment.Time,
                    appointment.Reason,
                    appointment.Status);
            }
        }

        public static void ShowAppointmentsPrintPreview(IWin32Window owner, IEnumerable<Appointment> appointments)
        {
            Appointment[] rows = appointments.ToArray();
            int rowIndex = 0;
            using var document = new PrintDocument();
            document.DocumentName = "Clinic appointments report";
            document.DefaultPageSettings.Margins = new Margins(45, 45, 55, 55);
            document.PrintPage += (_, args) =>
            {
                using var titleFont = new Font("Segoe UI", 16, FontStyle.Bold);
                using var headerFont = new Font("Segoe UI", 9, FontStyle.Bold);
                using var bodyFont = new Font("Segoe UI", 8, FontStyle.Regular);
                float y = args.MarginBounds.Top;
                args.Graphics!.DrawString("Clinic appointments report", titleFont, Brushes.Black, args.MarginBounds.Left, y);
                y += 38;
                args.Graphics.DrawString($"Printed: {DateTime.Now:dd MMM yyyy HH:mm}", bodyFont, Brushes.Black, args.MarginBounds.Left, y);
                y += 26;
                args.Graphics.DrawString("ID       Patient       Doctor       Date       Time       Reason       Status", headerFont, Brushes.Black, args.MarginBounds.Left, y);
                y += 22;

                while (rowIndex < rows.Length && y + 34 < args.MarginBounds.Bottom)
                {
                    Appointment appointment = rows[rowIndex++];
                    string text = $"{appointment.AppointmentID}   {appointment.PatientID}   {appointment.DoctorName}   {appointment.Date:yyyy-MM-dd}   {appointment.Time}   {appointment.Reason}   {appointment.Status}";
                    args.Graphics.DrawString(text, bodyFont, Brushes.Black, new RectangleF(args.MarginBounds.Left, y, args.MarginBounds.Width, 32));
                    y += 34;
                }
                args.HasMorePages = rowIndex < rows.Length;
            };

            using var preview = new PrintPreviewDialog { Document = document, Width = 1000, Height = 750 };
            preview.ShowDialog(owner);
        }

        private static void WriteCsvRow(StreamWriter writer, params string[] fields)
        {
            writer.WriteLine(string.Join(',', fields.Select(field => $"\"{field.Replace("\"", "\"\"")}\"")));
        }
    }
}
