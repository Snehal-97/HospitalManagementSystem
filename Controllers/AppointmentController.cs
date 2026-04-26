using HospitalManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;

namespace HospitalManagementSystem.Controllers
{
    public class AppointmentController : Controller
    {
        private readonly string _connectionString;

        public AppointmentController(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public IActionResult Index()
        {
            List<Appointment> appointments = new List<Appointment>();
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                string query = @"SELECT a.*, p.Name as PatientName, d.Name as DoctorName 
                                 FROM Appointments a
                                 JOIN Patients p ON a.PatientId = p.PatientId
                                 JOIN Doctors d ON a.DoctorId = d.DoctorId";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    con.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            appointments.Add(new Appointment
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
            return View(appointments);
        }

        private void PopulateDropDowns()
        {
            List<SelectListItem> patients = new List<SelectListItem>();
            List<SelectListItem> doctors = new List<SelectListItem>();

            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT PatientId, Name FROM Patients", con))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            patients.Add(new SelectListItem { Value = reader["PatientId"].ToString(), Text = reader["Name"].ToString() });
                        }
                    }
                }
                using (SqlCommand cmd = new SqlCommand("SELECT DoctorId, Name FROM Doctors", con))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            doctors.Add(new SelectListItem { Value = reader["DoctorId"].ToString(), Text = reader["Name"].ToString() });
                        }
                    }
                }
            }

            ViewBag.Patients = patients;
            ViewBag.Doctors = doctors;
        }

        public IActionResult Create()
        {
            PopulateDropDowns();
            return View(new Appointment { AppointmentDate = DateTime.Now.Date.AddDays(1), Status = "Scheduled" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Appointment appointment)
        {
            if (ModelState.IsValid)
            {
                using (SqlConnection con = new SqlConnection(_connectionString))
                {
                    string query = "INSERT INTO Appointments (PatientId, DoctorId, AppointmentDate, Status) VALUES (@PatientId, @DoctorId, @AppointmentDate, @Status)";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@PatientId", appointment.PatientId);
                        cmd.Parameters.AddWithValue("@DoctorId", appointment.DoctorId);
                        cmd.Parameters.AddWithValue("@AppointmentDate", appointment.AppointmentDate);
                        cmd.Parameters.AddWithValue("@Status", appointment.Status);

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            PopulateDropDowns();
            return View(appointment);
        }

        public IActionResult Edit(int id)
        {
            Appointment appointment = new Appointment();
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                string query = "SELECT * FROM Appointments WHERE AppointmentId = @AppointmentId";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@AppointmentId", id);
                    con.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            appointment.AppointmentId = Convert.ToInt32(reader["AppointmentId"]);
                            appointment.PatientId = Convert.ToInt32(reader["PatientId"]);
                            appointment.DoctorId = Convert.ToInt32(reader["DoctorId"]);
                            appointment.AppointmentDate = Convert.ToDateTime(reader["AppointmentDate"]);
                            appointment.Status = reader["Status"].ToString();
                        }
                    }
                }
            }
            if (appointment.AppointmentId == 0) return NotFound();
            
            PopulateDropDowns();
            return View(appointment);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Appointment appointment)
        {
            if (id != appointment.AppointmentId) return NotFound();

            if (ModelState.IsValid)
            {
                using (SqlConnection con = new SqlConnection(_connectionString))
                {
                    string query = "UPDATE Appointments SET PatientId = @PatientId, DoctorId = @DoctorId, AppointmentDate = @AppointmentDate, Status = @Status WHERE AppointmentId = @AppointmentId";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@AppointmentId", appointment.AppointmentId);
                        cmd.Parameters.AddWithValue("@PatientId", appointment.PatientId);
                        cmd.Parameters.AddWithValue("@DoctorId", appointment.DoctorId);
                        cmd.Parameters.AddWithValue("@AppointmentDate", appointment.AppointmentDate);
                        cmd.Parameters.AddWithValue("@Status", appointment.Status);

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            PopulateDropDowns();
            return View(appointment);
        }

        public IActionResult Delete(int id)
        {
            Appointment appointment = new Appointment();
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                string query = @"SELECT a.*, p.Name as PatientName, d.Name as DoctorName 
                                 FROM Appointments a
                                 JOIN Patients p ON a.PatientId = p.PatientId
                                 JOIN Doctors d ON a.DoctorId = d.DoctorId
                                 WHERE a.AppointmentId = @AppointmentId";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@AppointmentId", id);
                    con.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            appointment.AppointmentId = Convert.ToInt32(reader["AppointmentId"]);
                            appointment.PatientId = Convert.ToInt32(reader["PatientId"]);
                            appointment.DoctorId = Convert.ToInt32(reader["DoctorId"]);
                            appointment.AppointmentDate = Convert.ToDateTime(reader["AppointmentDate"]);
                            appointment.Status = reader["Status"].ToString();
                            appointment.PatientName = reader["PatientName"].ToString();
                            appointment.DoctorName = reader["DoctorName"].ToString();
                        }
                    }
                }
            }
            if (appointment.AppointmentId == 0) return NotFound();
            return View(appointment);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                string query = "DELETE FROM Appointments WHERE AppointmentId = @AppointmentId";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@AppointmentId", id);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
