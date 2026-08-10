using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;

namespace LibraryManagementSystem_Project
{
    public class DataAddMembers
    {
        private string connectionString =
        @"Data Source=PENHBOROMEY\SQLEXPRESS;
        Initial Catalog=LibraryManagementSystem;
        Integrated Security=True;
        Trust Server Certificate=True";

        public List<MemberModel> GetMembers()
        {
            List<MemberModel> members = new List<MemberModel>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string query = "SELECT * FROM Member ORDER BY member_id";

                using (SqlCommand cmd = new SqlCommand(query, con))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                        members.Add(MapReader(reader));
                }
            }

            return members;
        }

        public void InsertMember(MemberModel member)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string query = @"INSERT INTO Member
                               (member_id, national_id, khname, engname, gender, dob, pob, address,
                               phonenumber, email, occupation, organization, membershiptype,
                               memberfee, starteddate, endeddate, applicationform, photo,
                               status, createddate)
                               VALUES
                               (@memberid, @nationalid, @khname, @engname, @gender, @dob, @pob, @address,
                               @phone, @email, @occupation, @organization, @membershiptype,
                               @memberfee, @starteddate, @endeddate, @appform, @photo,
                               @status, @createddate)";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@memberid", member.MemberID);  // ✅ Now included
                    AddParameters(cmd, member);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void UpdateMember(MemberModel member)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string query = @"UPDATE Member SET
                national_id     = @nationalid,
                khname          = @khname,
                engname         = @engname,
                gender          = @gender,
                dob             = @dob,
                pob             = @pob,
                address         = @address,
                phonenumber     = @phone,
                email           = @email,
                occupation      = @occupation,
                organization    = @organization,
                membershiptype  = @membershiptype,
                memberfee       = @memberfee,
                starteddate     = @starteddate,
                endeddate       = @endeddate,
                applicationform = @appform,
                photo           = @photo,
                status          = @status,
                createddate     = @createddate
                WHERE member_id = @memberid";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@memberid", member.MemberID);  // ✅ Now string
                    AddParameters(cmd, member);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void DeleteMember(string memberID)  // ✅ Changed from int to string
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string query = "DELETE FROM Member WHERE member_id = @memberid";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@memberid", memberID);  // ✅ Now string
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public List<MemberModel> SearchMembers(string memberID, string nationalID,
                                                string khmerName, string englishName)
        {
            List<MemberModel> members = new List<MemberModel>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string query = "SELECT * FROM Member WHERE 1=1";

                if (!string.IsNullOrWhiteSpace(memberID))
                    query += " AND member_id LIKE @memberid";  // ✅ No CAST needed, already NVARCHAR
                if (!string.IsNullOrWhiteSpace(nationalID))
                    query += " AND national_id LIKE @nationalid";
                if (!string.IsNullOrWhiteSpace(khmerName))
                    query += " AND khname LIKE @khname";
                if (!string.IsNullOrWhiteSpace(englishName))
                    query += " AND engname LIKE @engname";

                query += " ORDER BY member_id";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    if (!string.IsNullOrWhiteSpace(memberID))
                        cmd.Parameters.AddWithValue("@memberid", "%" + memberID + "%");
                    if (!string.IsNullOrWhiteSpace(nationalID))
                        cmd.Parameters.AddWithValue("@nationalid", "%" + nationalID + "%");
                    if (!string.IsNullOrWhiteSpace(khmerName))
                        cmd.Parameters.AddWithValue("@khname", "%" + khmerName + "%");
                    if (!string.IsNullOrWhiteSpace(englishName))
                        cmd.Parameters.AddWithValue("@engname", "%" + englishName + "%");

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                            members.Add(MapReader(reader));
                    }
                }
            }

            return members;
        }

        private MemberModel MapReader(SqlDataReader reader)
        {
            return new MemberModel
            {
                MemberID = reader["member_id"].ToString(),  
                NationalID = reader["national_id"] == DBNull.Value ? "" : reader["national_id"].ToString(),
                KhmerName = reader["khname"] == DBNull.Value ? "" : reader["khname"].ToString(),
                EnglishName = reader["engname"] == DBNull.Value ? "" : reader["engname"].ToString(),
                Gender = reader["gender"] != DBNull.Value && Convert.ToBoolean(reader["gender"]),
                DOB = reader["dob"] == DBNull.Value ? DateTime.Today : Convert.ToDateTime(reader["dob"]),
                POB = reader["pob"] == DBNull.Value ? "" : reader["pob"].ToString(),
                Address = reader["address"] == DBNull.Value ? "" : reader["address"].ToString(),
                PhoneNumber = reader["phonenumber"] == DBNull.Value ? "" : reader["phonenumber"].ToString(),
                Email = reader["email"] == DBNull.Value ? "" : reader["email"].ToString(),
                Occupation = reader["occupation"] == DBNull.Value ? "" : reader["occupation"].ToString(),
                Organization = reader["organization"] == DBNull.Value ? "" : reader["organization"].ToString(),
                MembershipType = reader["membershiptype"] == DBNull.Value ? "" : reader["membershiptype"].ToString(),
                MemberFee = reader["memberfee"] == DBNull.Value ? 0 : Convert.ToDecimal(reader["memberfee"]),
                StartedDate = reader["starteddate"] == DBNull.Value ? DateTime.Today : Convert.ToDateTime(reader["starteddate"]),
                EndedDate = reader["endeddate"] == DBNull.Value ? DateTime.Today.AddYears(1) : Convert.ToDateTime(reader["endeddate"]),
                ApplicationForm = reader["applicationform"] as byte[],
                Photo = reader["photo"] as byte[],
                Status = reader["status"] != DBNull.Value && Convert.ToBoolean(reader["status"]),
                CreatedDate = reader["createddate"] == DBNull.Value ? DateTime.Today : Convert.ToDateTime(reader["createddate"])
            };
        }

        private void AddParameters(SqlCommand cmd, MemberModel member)
        {
            cmd.Parameters.AddWithValue("@nationalid", member.NationalID);
            cmd.Parameters.AddWithValue("@khname", member.KhmerName);
            cmd.Parameters.AddWithValue("@engname", member.EnglishName);
            cmd.Parameters.AddWithValue("@gender", member.Gender);
            cmd.Parameters.AddWithValue("@dob", member.DOB);
            cmd.Parameters.AddWithValue("@pob", member.POB);
            cmd.Parameters.AddWithValue("@address", member.Address);
            cmd.Parameters.AddWithValue("@phone", member.PhoneNumber);
            cmd.Parameters.AddWithValue("@email", member.Email);
            cmd.Parameters.AddWithValue("@occupation", member.Occupation);
            cmd.Parameters.AddWithValue("@organization", member.Organization);
            cmd.Parameters.AddWithValue("@membershiptype", member.MembershipType);
            cmd.Parameters.AddWithValue("@memberfee", member.MemberFee);
            cmd.Parameters.AddWithValue("@starteddate", member.StartedDate);
            cmd.Parameters.AddWithValue("@endeddate", member.EndedDate);
            cmd.Parameters.AddWithValue("@status", member.Status);
            cmd.Parameters.AddWithValue("@createddate", member.CreatedDate);

            SqlParameter appFormParam = new SqlParameter("@appform", SqlDbType.VarBinary);
            appFormParam.Value = (object)member.ApplicationForm ?? DBNull.Value;
            cmd.Parameters.Add(appFormParam);

            SqlParameter photoParam = new SqlParameter("@photo", SqlDbType.VarBinary);
            photoParam.Value = (object)member.Photo ?? DBNull.Value;
            cmd.Parameters.Add(photoParam);
        }
    }
}