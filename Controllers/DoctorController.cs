using HospitalManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace HospitalManagementSystem.Controllers
{
    public class DoctorController : Controller
    {
        private readonly string _connectionString;

        public DoctorController(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public IActionResult Index()
        {
            List<Doctor> doctors = new List<Doctor>();
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                string query = "SELECT * FROM Doctors";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    con.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            doctors.Add(new Doctor
                            {
                                DoctorId = Convert.ToInt32(reader["DoctorId"]),
                                Name = reader["Name"].ToString(),
                                Specialization = reader["Specialization"].ToString(),
                                Contact = reader["Contact"].ToString()
                            });
                        }
                    }
                }
            }
            return View(doctors);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Doctor doctor)
        {
            if (ModelState.IsValid)
            {
                using (SqlConnection con = new SqlConnection(_connectionString))
                {
                    string query = "INSERT INTO Doctors (Name, Specialization, Contact) VALUES (@Name, @Specialization, @Contact)";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Name", doctor.Name);
                        cmd.Parameters.AddWithValue("@Specialization", doctor.Specialization);
                        cmd.Parameters.AddWithValue("@Contact", doctor.Contact);

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(doctor);
        }

        public IActionResult Edit(int id)
        {
            Doctor doctor = new Doctor();
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                string query = "SELECT * FROM Doctors WHERE DoctorId = @DoctorId";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@DoctorId", id);
                    con.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            doctor.DoctorId = Convert.ToInt32(reader["DoctorId"]);
                            doctor.Name = reader["Name"].ToString();
                            doctor.Specialization = reader["Specialization"].ToString();
                            doctor.Contact = reader["Contact"].ToString();
                        }
                    }
                }
            }
            if (doctor.DoctorId == 0) return NotFound();
            return View(doctor);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Doctor doctor)
        {
            if (id != doctor.DoctorId) return NotFound();

            if (ModelState.IsValid)
            {
                using (SqlConnection con = new SqlConnection(_connectionString))
                {
                    string query = "UPDATE Doctors SET Name = @Name, Specialization = @Specialization, Contact = @Contact WHERE DoctorId = @DoctorId";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@DoctorId", doctor.DoctorId);
                        cmd.Parameters.AddWithValue("@Name", doctor.Name);
                        cmd.Parameters.AddWithValue("@Specialization", doctor.Specialization);
                        cmd.Parameters.AddWithValue("@Contact", doctor.Contact);

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(doctor);
        }

        public IActionResult Delete(int id)
        {
            Doctor doctor = new Doctor();
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                string query = "SELECT * FROM Doctors WHERE DoctorId = @DoctorId";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@DoctorId", id);
                    con.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            doctor.DoctorId = Convert.ToInt32(reader["DoctorId"]);
                            doctor.Name = reader["Name"].ToString();
                            doctor.Specialization = reader["Specialization"].ToString();
                            doctor.Contact = reader["Contact"].ToString();
                        }
                    }
                }
            }
            if (doctor.DoctorId == 0) return NotFound();
            return View(doctor);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                string query = "DELETE FROM Doctors WHERE DoctorId = @DoctorId";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@DoctorId", id);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
