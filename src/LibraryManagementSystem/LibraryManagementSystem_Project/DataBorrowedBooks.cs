using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;

namespace LibraryManagementSystem_Project
{
    public class DataBorrowedBooks
    {
        private string connectionString =
        @"Data Source=PENHBOROMEY\SQLEXPRESS;
        Initial Catalog=LibraryManagementSystem;
        Integrated Security=True;
        Trust Server Certificate=True";

        public List<BorrowedBookModel> GetBorrowedBooks()
        {
            List<BorrowedBookModel> list = new List<BorrowedBookModel>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string query = "SELECT * FROM BorrowedBook ORDER BY borrowedbook_id";

                using (SqlCommand cmd = new SqlCommand(query, con))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                        list.Add(MapReader(reader));
                }
            }

            return list;
        }

        public int GetActiveBorrowCount(string studentID, string memberID)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string query;

                if (!string.IsNullOrWhiteSpace(studentID))
                {
                    query = @"SELECT COUNT(*) FROM BorrowedBook 
                      WHERE return_status = 'Not Returned'
                      AND student_id = @studentid";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@studentid", studentID);
                        return (int)cmd.ExecuteScalar();
                    }
                }
                else
                {
                    query = @"SELECT COUNT(*) FROM BorrowedBook 
                      WHERE return_status = 'Not Returned'
                      AND member_id = @memberid";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@memberid", memberID);
                        return (int)cmd.ExecuteScalar();
                    }
                }
            }
        }

        public void InsertBorrowedBook(BorrowedBookModel b)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string query = @"INSERT INTO BorrowedBook
                (student_id, member_id, barcode, borrowed_date, due_date,
                renewedcount, lastrenewdate, return_status, coverbook)
                VALUES
                (@studentid, @memberid, @barcode, @borroweddate, @duedate,
                @renewedcount, @lastrenewdate, @returnstatus, @coverbook)";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    AddParameters(cmd, b);
                    cmd.ExecuteNonQuery();
                }

            }
        }

        public int GetAvailableQuantity(string barcode)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                // Total quantity from Book table
                string qtyQuery = "SELECT availableqty FROM Book WHERE barcode = @barcode";
                int totalQty = 0;

                using (SqlCommand cmd = new SqlCommand(qtyQuery, con))
                {
                    cmd.Parameters.AddWithValue("@barcode", barcode);
                    object result = cmd.ExecuteScalar();
                    if (result == null || result == DBNull.Value)
                        return -1; // Book not found
                    totalQty = Convert.ToInt32(result);
                }

                // Count how many are currently borrowed (not returned)
                string borrowedQuery = @"SELECT COUNT(*) FROM BorrowedBook 
                                 WHERE barcode = @barcode 
                                 AND return_status = 'Not Returned'";
                int borrowedCount = 0;

                using (SqlCommand cmd = new SqlCommand(borrowedQuery, con))
                {
                    cmd.Parameters.AddWithValue("@barcode", barcode);
                    borrowedCount = (int)cmd.ExecuteScalar();
                }

                return totalQty - borrowedCount;
            }
        }

        public void UpdateBorrowedBook(BorrowedBookModel b)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string query = @"UPDATE BorrowedBook SET
                student_id    = @studentid,
                member_id     = @memberid,
                barcode       = @barcode,
                borrowed_date = @borroweddate,
                due_date      = @duedate,
                renewedcount  = @renewedcount,
                lastrenewdate = @lastrenewdate,
                return_status = @returnstatus,
                coverbook     = @coverbook
                WHERE borrowedbook_id = @borrowedbookid";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@borrowedbookid", b.BorrowedBookID);
                    AddParameters(cmd, b);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void DeleteBorrowedBook(int borrowedBookID)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string query = "DELETE FROM BorrowedBook WHERE borrowedbook_id = @id";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@id", borrowedBookID);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public List<BorrowedBookModel> SearchBorrowedBooks(string borrowedBookID,
                                                            string barcode,
                                                            string studentID,
                                                            string memberID)
        {
            List<BorrowedBookModel> list = new List<BorrowedBookModel>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string query = "SELECT * FROM BorrowedBook WHERE 1=1";

                if (!string.IsNullOrWhiteSpace(borrowedBookID))
                    query += " AND CAST(borrowedbook_id AS NVARCHAR) LIKE @borrowedbookid";
                if (!string.IsNullOrWhiteSpace(barcode))
                    query += " AND barcode    LIKE @barcode";
                if (!string.IsNullOrWhiteSpace(studentID))
                    query += " AND student_id LIKE @studentid";
                if (!string.IsNullOrWhiteSpace(memberID))
                    query += " AND CAST(member_id AS NVARCHAR) LIKE @memberid";

                query += " ORDER BY borrowedbook_id";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    if (!string.IsNullOrWhiteSpace(borrowedBookID))
                        cmd.Parameters.AddWithValue("@borrowedbookid", "%" + borrowedBookID + "%");
                    if (!string.IsNullOrWhiteSpace(barcode))
                        cmd.Parameters.AddWithValue("@barcode", "%" + barcode + "%");
                    if (!string.IsNullOrWhiteSpace(studentID))
                        cmd.Parameters.AddWithValue("@studentid", "%" + studentID + "%");
                    if (!string.IsNullOrWhiteSpace(memberID))
                        cmd.Parameters.AddWithValue("@memberid", "%" + memberID + "%");

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                            list.Add(MapReader(reader));
                    }
                }
            }

            return list;
        }

        // ── Load book cover image by Barcode ──────────────────────────
        public byte[] GetCoverByBarcode(string barcode)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string query = "SELECT coverbook FROM Book WHERE barcode = @barcode";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@barcode", barcode);
                    object result = cmd.ExecuteScalar();
                    return result as byte[];
                }
            }
        }

        // ── Calculate DueDate = BorrowedDate + 7 days ─────────────────
        public DateTime CalculateDueDate(DateTime borrowedDate)
        {
            return borrowedDate.AddDays(7);
        }
        public DateTime CalculateRenewedDueDate(DateTime currentDueDate, int renewedCount)
        {
            return currentDueDate.AddDays(renewedCount * 7);
        }

        private BorrowedBookModel MapReader(SqlDataReader reader)
        {
            return new BorrowedBookModel
            {
                BorrowedBookID = Convert.ToInt32(reader["borrowedbook_id"]),
                StudentID = reader["student_id"] == DBNull.Value ? "" : reader["student_id"].ToString(),
                MemberID = reader["member_id"] == DBNull.Value ? null : reader["member_id"].ToString(),
                Barcode = reader["barcode"] == DBNull.Value ? "" : reader["barcode"].ToString(),
                BorrowedDate = reader["borrowed_date"] == DBNull.Value ? DateTime.Today : Convert.ToDateTime(reader["borrowed_date"]),
                DueDate = reader["due_date"] == DBNull.Value ? DateTime.Today.AddDays(7) : Convert.ToDateTime(reader["due_date"]),
                RenewedCount = reader["renewedcount"] == DBNull.Value ? 0 : Convert.ToInt32(reader["renewedcount"]),
                LastRenewDate = reader["lastrenewdate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["lastrenewdate"]),
                ReturnStatus = reader["return_status"] == DBNull.Value ? "Not Returned" : reader["return_status"].ToString(),
                CoverBook = reader["coverbook"] as byte[]
            };
        }

        private void AddParameters(SqlCommand cmd, BorrowedBookModel b)
        {
            // student_id — nullable
            if (string.IsNullOrWhiteSpace(b.StudentID))
                cmd.Parameters.AddWithValue("@studentid", DBNull.Value);
            else
                cmd.Parameters.AddWithValue("@studentid", b.StudentID);

            // member_id — nullable
            if (string.IsNullOrWhiteSpace(b.MemberID))
                cmd.Parameters.AddWithValue("@memberid", DBNull.Value);
            else
                cmd.Parameters.AddWithValue("@memberid", b.MemberID);

            cmd.Parameters.AddWithValue("@barcode", b.Barcode);
            cmd.Parameters.AddWithValue("@borroweddate", b.BorrowedDate);
            cmd.Parameters.AddWithValue("@duedate", b.DueDate);
            cmd.Parameters.AddWithValue("@renewedcount", b.RenewedCount);

            // lastrenewdate — nullable
            if (b.LastRenewDate == null)
                cmd.Parameters.AddWithValue("@lastrenewdate", DBNull.Value);
            else
                cmd.Parameters.AddWithValue("@lastrenewdate", b.LastRenewDate);

            cmd.Parameters.AddWithValue("@returnstatus", b.ReturnStatus);

            SqlParameter coverParam = new SqlParameter("@coverbook", SqlDbType.VarBinary);
            coverParam.Value = (object)b.CoverBook ?? DBNull.Value;
            cmd.Parameters.Add(coverParam);
        }
    }
}