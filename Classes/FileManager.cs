using System.Globalization;
using System.Text;

namespace ClinicManagementSystem.Classes
{
    public class FileManager
    {
        private const char Delimiter = '|';
        private readonly string _patientsPath;
        private readonly string _appointmentsPath;

        public FileManager()
        {
            string dataDirectory = Path.Combine(Application.StartupPath, "Data");
            Directory.CreateDirectory(dataDirectory);
            _patientsPath = Path.Combine(dataDirectory, "Patients.txt");
            _appointmentsPath = Path.Combine(dataDirectory, "Appointments.txt");
            EnsureFileExists(_patientsPath);
            EnsureFileExists(_appointmentsPath);
        }

        public string CreateBackup()
        {
            string backupRoot = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "ClinicManagementSystemBackups");
            string backupDirectory = Path.Combine(backupRoot, DateTime.Now.ToString("yyyyMMdd-HHmmssfff", CultureInfo.InvariantCulture));
            Directory.CreateDirectory(backupDirectory);
            File.Copy(_patientsPath, Path.Combine(backupDirectory, "Patients.txt"));
            File.Copy(_appointmentsPath, Path.Combine(backupDirectory, "Appointments.txt"));
            return backupDirectory;
        }

        public List<Patient> ReadPatients() => ReadRecords(_patientsPath, ParsePatient);

        public List<Appointment> ReadAppointments() => ReadRecords(_appointmentsPath, ParseAppointment);

        public void AppendPatient(Patient patient) => AppendRecord(_patientsPath, FormatPatient(patient));

        public void AppendAppointment(Appointment appointment) => AppendRecord(_appointmentsPath, FormatAppointment(appointment));

        public void WritePatients(IEnumerable<Patient> patients) => WriteRecords(_patientsPath, patients.Select(FormatPatient));

        public void WriteAppointments(IEnumerable<Appointment> appointments) => WriteRecords(_appointmentsPath, appointments.Select(FormatAppointment));

        private static void EnsureFileExists(string path)
        {
            if (!File.Exists(path))
            {
                using FileStream _ = File.Create(path);
            }
        }

        private static List<T> ReadRecords<T>(string path, Func<string[], T> parse)
        {
            var records = new List<T>();
            using var reader = new StreamReader(path);
            string? line;
            int lineNumber = 0;
            while ((line = reader.ReadLine()) is not null)
            {
                lineNumber++;
                if (line.Length == 0)
                {
                    continue;
                }

                try
                {
                    records.Add(parse(line.Split(Delimiter)));
                }
                catch (Exception exception) when (exception is FormatException or ArgumentException or OverflowException)
                {
                    throw new FormatException($"Invalid data in {Path.GetFileName(path)} at line {lineNumber}.", exception);
                }
            }

            return records;
        }

        private static Patient ParsePatient(string[] fields)
        {
            if (fields.Length != 6 || !int.TryParse(fields[2], NumberStyles.Integer, CultureInfo.InvariantCulture, out int age))
            {
                throw new FormatException("Invalid patient record.");
            }

            return new Patient
            {
                PatientID = fields[0],
                FullName = fields[1],
                Age = age,
                Gender = fields[3],
                Phone = fields[4],
                Address = fields[5]
            };
        }

        private static Appointment ParseAppointment(string[] fields)
        {
            if (fields.Length != 7 ||
                !DateTime.TryParseExact(fields[3], "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date) ||
                !TimeSpan.TryParseExact(fields[4], "hh\\:mm", CultureInfo.InvariantCulture, out TimeSpan time))
            {
                throw new FormatException("Invalid appointment record.");
            }

            return new Appointment
            {
                AppointmentID = fields[0],
                PatientID = fields[1],
                DoctorName = fields[2],
                Date = date,
                Time = time.ToString("hh\\:mm", CultureInfo.InvariantCulture),
                Reason = fields[5],
                Status = fields[6]
            };
        }

        private static string FormatPatient(Patient patient)
        {
            ValidateFields(patient.PatientID, patient.FullName, patient.Gender, patient.Phone, patient.Address);
            return string.Join(Delimiter, patient.PatientID, patient.FullName, patient.Age.ToString(CultureInfo.InvariantCulture), patient.Gender, patient.Phone, patient.Address);
        }

        private static string FormatAppointment(Appointment appointment)
        {
            ValidateFields(appointment.AppointmentID, appointment.PatientID, appointment.DoctorName, appointment.Time, appointment.Reason, appointment.Status);
            return string.Join(Delimiter,
                appointment.AppointmentID,
                appointment.PatientID,
                appointment.DoctorName,
                appointment.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                appointment.Time,
                appointment.Reason,
                appointment.Status);
        }

        private static void ValidateFields(params string[] fields)
        {
            if (fields.Any(field => field.Contains(Delimiter) || field.Contains('\r') || field.Contains('\n')))
            {
                throw new ArgumentException("Fields cannot contain the | character or line breaks.");
            }
        }

        private static void AppendRecord(string path, string record)
        {
            File.AppendAllText(path, record + Environment.NewLine, Encoding.UTF8);
        }

        private static void WriteRecords(string path, IEnumerable<string> records)
        {
            using var writer = new StreamWriter(path, false, Encoding.UTF8);
            foreach (string record in records)
            {
                writer.WriteLine(record);
            }
        }
    }
}
