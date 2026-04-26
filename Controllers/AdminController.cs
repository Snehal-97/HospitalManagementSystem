using HospitalManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace HospitalManagementSystem.Controllers
{
    public class AdminController : Controller
    {
        private readonly string _connectionString;

        public AdminController(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public IActionResult Index()
        {
            DashboardViewModel dashboard = new DashboardViewModel();

            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                con.Open();
                
                using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Patients", con))
                {
                    dashboard.TotalPatients = (int)cmd.ExecuteScalar();
                }

                using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Doctors", con))
                {
                    dashboard.TotalDoctors = (int)cmd.ExecuteScalar();
                }

                using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Appointments", con))
                {
                    dashboard.TotalAppointments = (int)cmd.ExecuteScalar();
                }

                string todayQuery = @"SELECT a.*, p.Name as PatientName, d.Name as DoctorName 
                                      FROM Appointments a
                                      JOIN Patients p ON a.PatientId = p.PatientId
                                      JOIN Doctors d ON a.DoctorId = d.DoctorId
                                      WHERE CAST(a.AppointmentDate AS DATE) = CAST(GETDATE() AS DATE)";
                using (SqlCommand cmd = new SqlCommand(todayQuery, con))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            dashboard.TodaysAppointments.Add(new Appointment
                            {
                                AppointmentId = Convert.ToInt32(reader["AppointmentId"]),
                                PatientId = Convert.ToInt32(reader["PatientId"]),
                                DoctorId = Convert.ToInt32(reader["DoctorId"]),
                                AppointmentDate = Convert.ToDateTime(reader["AppointmentDate"]),
                                Status = reader["Status"].ToString(),
                                PatientName = reader["PatientName"].ToString(),
                                DoctorName = reader["DoctorName"].ToString()
                            });
                        }
                    }
                }
            }

            return View(dashboard);
        }

        public IActionResult Reports(string searchTerm = "")
        {
            ReportViewModel report = new ReportViewModel();
            report.SearchTerm = searchTerm;

            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                con.Open();

                // Fetch Patients
                string patientQuery = "SELECT * FROM Patients WHERE @SearchTerm = '' OR Name LIKE '%' + @SearchTerm + '%'";
                using (SqlCommand cmd = new SqlCommand(patientQuery, con))
                {
                    cmd.Parameters.AddWithValue("@SearchTerm", searchTerm ?? "");
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            report.Patients.Add(new Patient
                            {
                                PatientId = Convert.ToInt32(reader["PatientId"]),
                                Name = reader["Name"].ToString(),
                                Age = Convert.ToInt32(reader["Age"]),
                                Gender = reader["Gender"].ToString(),
                                Contact = reader["Contact"].ToString(),
                                Address = reader["Address"].ToString()
                            });
                        }
                    }
                }

                // Fetch Appointments
                string appQuery = @"SELECT a.*, p.Name as PatientName, d.Name as DoctorName 
                                    FROM Appointments a
                                    JOIN Patients p ON a.PatientId = p.PatientId
                                    JOIN Doctors d ON a.DoctorId = d.DoctorId
                                    WHERE @SearchTerm = '' OR p.Name LIKE '%' + @SearchTerm + '%' OR d.Name LIKE '%' + @SearchTerm + '%'";
                using (SqlCommand cmd = new SqlCommand(appQuery, con))
                {
                    cmd.Parameters.AddWithValue("@SearchTerm", searchTerm ?? "");
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            report.Appointments.Add(new Appointment
                            {
                                AppointmentId = Convert.ToInt32(reader["AppointmentId"]),
                                PatientId = Convert.ToInt32(reader["PatientId"]),
                                DoctorId = Convert.ToInt32(reader["DoctorId"]),
                                AppointmentDate = Convert.ToDateTime(reader["AppointmentDate"]),
                                Status = reader["Status"].ToString(),
                                PatientName = reader["PatientName"].ToString(),
                                DoctorName = reader["DoctorName"].ToString()
                            });
                        }
                    }
                }
            }

            return View(report);
        }
    }
}
