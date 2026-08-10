using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;

namespace LibraryManagementSystem_Project
{
    public class DataAddStudents
    {
        private string connectionString =
        @"Data Source=PENHBOROMEY\SQLEXPRESS;
        Initial Catalog=LibraryManagementSystem;
        Integrated Security=True;
        Trust Server Certificate=True";

        public List<StudentModel> GetStudents()
        {
            List<StudentModel> students = new List<StudentModel>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string query = "SELECT * FROM Student ORDER BY student_id";

                using (SqlCommand cmd = new SqlCommand(query, con))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                        students.Add(MapReader(reader));
                }
            }

            return students;
        }

        public void InsertStudent(StudentModel student)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string query = @"INSERT INTO Student
                (student_id, national_id, khname, engname, gender, dob, pob,
                address, phonenumber, email, program, faculty, major,
                batch, yearofstudy, shift, room, studentphoto)
                VALUES
                (@studentid, @nationalid, @khname, @engname, @gender, @dob, @pob,
                @address, @phone, @email, @program, @faculty, @major,
                @batch, @yearofstudy, @shift, @room, @photo)";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    AddParameters(cmd, student);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void UpdateStudent(StudentModel student)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string query = @"UPDATE Student SET
                national_id  = @nationalid,
                khname       = @khname,
                engname      = @engname,
                gender       = @gender,
                dob          = @dob,
                pob          = @pob,
                address      = @address,
                phonenumber  = @phone,
                email        = @email,
                program      = @program,
                faculty      = @faculty,
                major        = @major,
                batch        = @batch,
                yearofstudy  = @yearofstudy,
                shift        = @shift,
                room         = @room,
                studentphoto = @photo
                WHERE student_id = @studentid";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    AddParameters(cmd, student);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void DeleteStudent(string studentID)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string query = "DELETE FROM Student WHERE student_id = @studentid";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@studentid", studentID);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public List<StudentModel> SearchStudents(string studentID, string nationalID,
                                                  string khmerName, string englishName)
        {
            List<StudentModel> students = new List<StudentModel>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string query = "SELECT * FROM Student WHERE 1=1";

                if (!string.IsNullOrWhiteSpace(studentID))
                    query += " AND student_id  LIKE @studentid";
                if (!string.IsNullOrWhiteSpace(nationalID))
                    query += " AND national_id LIKE @nationalid";
                if (!string.IsNullOrWhiteSpace(khmerName))
                    query += " AND khname      LIKE @khname";
                if (!string.IsNullOrWhiteSpace(englishName))
                    query += " AND engname     LIKE @engname";

                query += " ORDER BY student_id";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    if (!string.IsNullOrWhiteSpace(studentID))
                        cmd.Parameters.AddWithValue("@studentid", "%" + studentID + "%");
                    if (!string.IsNullOrWhiteSpace(nationalID))
                        cmd.Parameters.AddWithValue("@nationalid", "%" + nationalID + "%");
                    if (!string.IsNullOrWhiteSpace(khmerName))
                        cmd.Parameters.AddWithValue("@khname", "%" + khmerName + "%");
                    if (!string.IsNullOrWhiteSpace(englishName))
                        cmd.Parameters.AddWithValue("@engname", "%" + englishName + "%");

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                            students.Add(MapReader(reader));
                    }
                }
            }

            return students;
        }

        private StudentModel MapReader(SqlDataReader reader)
        {
            return new StudentModel
            {
                StudentID = reader["student_id"] == DBNull.Value ? "" : reader["student_id"].ToString(),
                NationalID = reader["national_id"] == DBNull.Value ? "" : reader["national_id"].ToString(),
                KhmerName = reader["khname"] == DBNull.Value ? "" : reader["khname"].ToString(),
                EnglishName = reader["engname"] == DBNull.Value ? "" : reader["engname"].ToString(),
                Gender = reader["gender"] != DBNull.Value && Convert.ToBoolean(reader["gender"]),
                DOB = reader["dob"] == DBNull.Value ? DateTime.Today : Convert.ToDateTime(reader["dob"]),
                POB = reader["pob"] == DBNull.Value ? "" : reader["pob"].ToString(),
                Address = reader["address"] == DBNull.Value ? "" : reader["address"].ToString(),
                PhoneNumber = reader["phonenumber"] == DBNull.Value ? "" : reader["phonenumber"].ToString(),
                Email = reader["email"] == DBNull.Value ? "" : reader["email"].ToString(),
                Program = reader["program"] == DBNull.Value ? "" : reader["program"].ToString(),
                Faculty = reader["faculty"] == DBNull.Value ? "" : reader["faculty"].ToString(),
                Major = reader["major"] == DBNull.Value ? "" : reader["major"].ToString(),
                Batch = reader["batch"] == DBNull.Value ? 0 : Convert.ToInt32(reader["batch"]),
                YearOfStudy = reader["yearofstudy"] == DBNull.Value ? 0 : Convert.ToInt32(reader["yearofstudy"]),
                Shift = reader["shift"] == DBNull.Value ? "" : reader["shift"].ToString(),
                Room = reader["room"] == DBNull.Value ? "" : reader["room"].ToString(),
                StudentPhoto = reader["studentphoto"] as byte[]
            };
        }

        private void AddParameters(SqlCommand cmd, StudentModel student)
        {
            cmd.Parameters.AddWithValue("@studentid", student.StudentID);
            cmd.Parameters.AddWithValue("@nationalid", student.NationalID);
            cmd.Parameters.AddWithValue("@khname", student.KhmerName);
            cmd.Parameters.AddWithValue("@engname", student.EnglishName);
            cmd.Parameters.AddWithValue("@gender", student.Gender);
            cmd.Parameters.AddWithValue("@dob", student.DOB);
            cmd.Parameters.AddWithValue("@pob", student.POB);
            cmd.Parameters.AddWithValue("@address", student.Address);
            cmd.Parameters.AddWithValue("@phone", student.PhoneNumber);
            cmd.Parameters.AddWithValue("@email", student.Email);
            cmd.Parameters.AddWithValue("@program", student.Program);
            cmd.Parameters.AddWithValue("@faculty", student.Faculty);
            cmd.Parameters.AddWithValue("@major", student.Major);
            cmd.Parameters.AddWithValue("@batch", student.Batch);
            cmd.Parameters.AddWithValue("@yearofstudy", student.YearOfStudy);
            cmd.Parameters.AddWithValue("@shift", student.Shift);
            cmd.Parameters.AddWithValue("@room", student.Room);

            SqlParameter photoParam = new SqlParameter("@photo", SqlDbType.VarBinary);
            photoParam.Value = (object)student.StudentPhoto ?? DBNull.Value;
            cmd.Parameters.Add(photoParam);
        }
    }
}