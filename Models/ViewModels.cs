using System.Collections.Generic;

namespace HospitalManagementSystem.Models
{
    public class DashboardViewModel
    {
        public int TotalPatients { get; set; }
        public int TotalDoctors { get; set; }
        public int TotalAppointments { get; set; }
        public List<Appointment> TodaysAppointments { get; set; } = new List<Appointment>();
    }

    public class ReportViewModel
    {
        public List<Patient> Patients { get; set; } = new List<Patient>();
        public List<Appointment> Appointments { get; set; } = new List<Appointment>();
        public string SearchTerm { get; set; }
    }
}
