using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;

namespace LibraryManagementSystem_Project
{
    public class DataAddLibrarian
    {
        private string connectionString =
        @"Data Source=PENHBOROMEY\SQLEXPRESS;
        Initial Catalog=LibraryManagementSystem;
        Integrated Security=True;
        Trust Server Certificate=True";

        public List<LibrarianModel> GetLibrarians()
        {
            List<LibrarianModel> librarians = new List<LibrarianModel>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string query = "SELECT * FROM Librarian ORDER BY librarian_id";

                using (SqlCommand cmd = new SqlCommand(query, con))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                        librarians.Add(MapReader(reader));
                }
            }

            return librarians;
        }

        public void InsertLibrarian(LibrarianModel librarian)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string query = @"INSERT INTO Librarian
                                (librarian_id, national_id, khname, engname, gender, dob, pob, address,
                                phonenumber, email, position, department, degree,
                                specialization, experience, starteddate, endeddate,
                                reason, librarianphoto)
                            VALUES
                                (@librarianid, @nationalid, @khname, @engname, @gender, @dob, @pob, @address,
                                @phone, @email, @position, @department, @degree,
                                @specialization, @experience, @starteddate, @endeddate,
                                @reason, @photo)";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@librarianid", librarian.LibrarianID);
                    cmd.Parameters.AddWithValue("@nationalid", librarian.NationalID);
                    cmd.Parameters.AddWithValue("@khname", librarian.KhmerName);
                    cmd.Parameters.AddWithValue("@engname", librarian.EnglishName);
                    cmd.Parameters.AddWithValue("@gender", librarian.Gender);
                    cmd.Parameters.AddWithValue("@dob", librarian.DOB);
                    cmd.Parameters.AddWithValue("@pob", librarian.POB);
                    cmd.Parameters.AddWithValue("@address", librarian.Address);
                    cmd.Parameters.AddWithValue("@phone", librarian.PhoneNumber);
                    cmd.Parameters.AddWithValue("@email", librarian.Email);
                    cmd.Parameters.AddWithValue("@position", librarian.Position);
                    cmd.Parameters.AddWithValue("@department", librarian.Department);
                    cmd.Parameters.AddWithValue("@degree", librarian.Degree);
                    cmd.Parameters.AddWithValue("@specialization", librarian.Specialization);
                    cmd.Parameters.AddWithValue("@experience", librarian.Experience);
                    cmd.Parameters.AddWithValue("@starteddate", librarian.StartedDate);
                    cmd.Parameters.AddWithValue("@endeddate", librarian.EndedDate);
                    cmd.Parameters.AddWithValue("@reason", librarian.Reason);

                    SqlParameter photoParam = new SqlParameter("@photo", SqlDbType.VarBinary);
                    photoParam.Value = (object)librarian.LibrarianPhoto ?? DBNull.Value;
                    cmd.Parameters.Add(photoParam);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void UpdateLibrarian(LibrarianModel librarian)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string query = @"UPDATE Librarian SET
                                national_id    = @nationalid,
                                khname         = @khname,
                                engname        = @engname,
                                gender         = @gender,
                                dob            = @dob,
                                pob            = @pob,
                                address        = @address,
                                phonenumber    = @phone,
                                email          = @email,
                                position       = @position,
                                department     = @department,
                                degree         = @degree,
                                specialization = @specialization,
                                experience     = @experience,
                                starteddate    = @starteddate,
                                endeddate      = @endeddate,
                                reason         = @reason,
                                librarianphoto = @photo
                            WHERE librarian_id = @librarianid";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@librarianid", librarian.LibrarianID);
                    cmd.Parameters.AddWithValue("@nationalid", librarian.NationalID);
                    cmd.Parameters.AddWithValue("@khname", librarian.KhmerName);
                    cmd.Parameters.AddWithValue("@engname", librarian.EnglishName);
                    cmd.Parameters.AddWithValue("@gender", librarian.Gender);
                    cmd.Parameters.AddWithValue("@dob", librarian.DOB);
                    cmd.Parameters.AddWithValue("@pob", librarian.POB);
                    cmd.Parameters.AddWithValue("@address", librarian.Address);
                    cmd.Parameters.AddWithValue("@phone", librarian.PhoneNumber);
                    cmd.Parameters.AddWithValue("@email", librarian.Email);
                    cmd.Parameters.AddWithValue("@position", librarian.Position);
                    cmd.Parameters.AddWithValue("@department", librarian.Department);
                    cmd.Parameters.AddWithValue("@degree", librarian.Degree);
                    cmd.Parameters.AddWithValue("@specialization", librarian.Specialization);
                    cmd.Parameters.AddWithValue("@experience", librarian.Experience);
                    cmd.Parameters.AddWithValue("@starteddate", librarian.StartedDate);
                    cmd.Parameters.AddWithValue("@endeddate", librarian.EndedDate);
                    cmd.Parameters.AddWithValue("@reason", librarian.Reason);

                    SqlParameter photoParam = new SqlParameter("@photo", SqlDbType.VarBinary);
                    photoParam.Value = (object)librarian.LibrarianPhoto ?? DBNull.Value;
                    cmd.Parameters.Add(photoParam);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void DeleteLibrarian(string librarianID)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string query = "DELETE FROM Librarian WHERE librarian_id = @librarianid";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@librarianid", librarianID);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public List<LibrarianModel> SearchLibrarians(string librarianID, string nationalID,
                                                      string khmerName, string englishName)
        {
            List<LibrarianModel> librarians = new List<LibrarianModel>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string query = "SELECT * FROM Librarian WHERE 1=1";

                if (!string.IsNullOrWhiteSpace(librarianID))
                    query += " AND librarian_id LIKE @librarianid";
                if (!string.IsNullOrWhiteSpace(nationalID))
                    query += " AND national_id  LIKE @nationalid";
                if (!string.IsNullOrWhiteSpace(khmerName))
                    query += " AND khname       LIKE @khname";
                if (!string.IsNullOrWhiteSpace(englishName))
                    query += " AND engname      LIKE @engname";

                query += " ORDER BY librarian_id";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    if (!string.IsNullOrWhiteSpace(librarianID))
                        cmd.Parameters.AddWithValue("@librarianid", "%" + librarianID + "%");
                    if (!string.IsNullOrWhiteSpace(nationalID))
                        cmd.Parameters.AddWithValue("@nationalid", "%" + nationalID + "%");
                    if (!string.IsNullOrWhiteSpace(khmerName))
                        cmd.Parameters.AddWithValue("@khname", "%" + khmerName + "%");
                    if (!string.IsNullOrWhiteSpace(englishName))
                        cmd.Parameters.AddWithValue("@engname", "%" + englishName + "%");

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                            librarians.Add(MapReader(reader));
                    }
                }
            }

            return librarians;
        }

        private LibrarianModel MapReader(SqlDataReader reader)
        {
            return new LibrarianModel
            {
                LibrarianID = reader["librarian_id"] == DBNull.Value ? "" : reader["librarian_id"].ToString(),
                NationalID = reader["national_id"] == DBNull.Value ? "" : reader["national_id"].ToString(),
                KhmerName = reader["khname"] == DBNull.Value ? "" : reader["khname"].ToString(),
                EnglishName = reader["engname"] == DBNull.Value ? "" : reader["engname"].ToString(),
                Gender = reader["gender"] != DBNull.Value && Convert.ToBoolean(reader["gender"]),
                DOB = reader["dob"] == DBNull.Value ? DateTime.Today : Convert.ToDateTime(reader["dob"]),
                POB = reader["pob"] == DBNull.Value ? "" : reader["pob"].ToString(),
                Address = reader["address"] == DBNull.Value ? "" : reader["address"].ToString(),
                PhoneNumber = reader["phonenumber"] == DBNull.Value ? "" : reader["phonenumber"].ToString(),
                Email = reader["email"] == DBNull.Value ? "" : reader["email"].ToString(),
                Position = reader["position"] == DBNull.Value ? "" : reader["position"].ToString(),
                Department = reader["department"] == DBNull.Value ? "" : reader["department"].ToString(),
                Degree = reader["degree"] == DBNull.Value ? "" : reader["degree"].ToString(),
                Specialization = reader["specialization"] == DBNull.Value ? "" : reader["specialization"].ToString(),
                Experience = reader["experience"] == DBNull.Value ? 0 : Convert.ToInt32(reader["experience"]),
                StartedDate = reader["starteddate"] == DBNull.Value ? DateTime.Today : Convert.ToDateTime(reader["starteddate"]),
                EndedDate = reader["endeddate"] == DBNull.Value ? DateTime.Today.AddYears(2) : Convert.ToDateTime(reader["endeddate"]),
                Reason = reader["reason"] == DBNull.Value ? "" : reader["reason"].ToString(),
                LibrarianPhoto = reader["librarianphoto"] as byte[]
            };
        }
    }
}