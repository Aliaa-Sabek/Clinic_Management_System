namespace ClinicManagementSystem.Classes
{
    public class Appointment
    {
        public string AppointmentID { get; set; } = string.Empty;
        public string PatientID { get; set; } = string.Empty;
        public string DoctorName { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public string Time { get; set; } = string.Empty;
        public string Reason { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
    }
}
