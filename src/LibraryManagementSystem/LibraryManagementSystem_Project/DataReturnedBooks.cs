using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;

namespace LibraryManagementSystem_Project
{
    public class DataReturnedBooks
    {
        private string connectionString =
        @"Data Source=PENHBOROMEY\SQLEXPRESS;
        Initial Catalog=LibraryManagementSystem;
        Integrated Security=True;
        Trust Server Certificate=True";

        public List<ReturnedBookModel> GetReturnedBooks()
        {
            List<ReturnedBookModel> list = new List<ReturnedBookModel>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string query = "SELECT * FROM ReturnedBook ORDER BY returnedbook_id";

                using (SqlCommand cmd = new SqlCommand(query, con))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                        list.Add(MapReader(reader));
                }
            }

            return list;
        }

        public void InsertReturnedBook(ReturnedBookModel r)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string query = @"INSERT INTO ReturnedBook
                (borrowedbook_id, returned_date, latedday, fineamount)
                VALUES
                (@borrowedbookid, @returneddate, @lateday, @fineamount)";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@borrowedbookid", r.BorrowedBookID);
                    cmd.Parameters.AddWithValue("@returneddate", r.ReturnedDate);
                    cmd.Parameters.AddWithValue("@lateday", r.LateDay);
                    cmd.Parameters.AddWithValue("@fineamount", r.FineAmount);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void UpdateReturnedBook(ReturnedBookModel r)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string query = @"UPDATE ReturnedBook SET
                borrowedbook_id = @borrowedbookid,
                returned_date   = @returneddate,
                latedday        = @lateday,
                fineamount      = @fineamount
                WHERE returnedbook_id = @returnedbookid";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@returnedbookid", r.ReturnedBookID);
                    cmd.Parameters.AddWithValue("@borrowedbookid", r.BorrowedBookID);
                    cmd.Parameters.AddWithValue("@returneddate", r.ReturnedDate);
                    cmd.Parameters.AddWithValue("@lateday", r.LateDay);
                    cmd.Parameters.AddWithValue("@fineamount", r.FineAmount);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void DeleteReturnedBook(int returnedBookID)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string query = "DELETE FROM ReturnedBook WHERE returnedbook_id = @id";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@id", returnedBookID);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public List<ReturnedBookModel> SearchReturnedBooks(string returnedBookID,
                                                            string borrowedBookID)
        {
            List<ReturnedBookModel> list = new List<ReturnedBookModel>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string query = "SELECT * FROM ReturnedBook WHERE 1=1";

                if (!string.IsNullOrWhiteSpace(returnedBookID))
                    query += " AND CAST(returnedbook_id AS NVARCHAR) LIKE @returnedbookid";
                if (!string.IsNullOrWhiteSpace(borrowedBookID))
                    query += " AND CAST(borrowedbook_id AS NVARCHAR) LIKE @borrowedbookid";

                query += " ORDER BY returnedbook_id";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    if (!string.IsNullOrWhiteSpace(returnedBookID))
                        cmd.Parameters.AddWithValue("@returnedbookid", "%" + returnedBookID + "%");
                    if (!string.IsNullOrWhiteSpace(borrowedBookID))
                        cmd.Parameters.AddWithValue("@borrowedbookid", "%" + borrowedBookID + "%");

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                            list.Add(MapReader(reader));
                    }
                }
            }

            return list;
        }

        // ── Load DueDate + CoverBook from BorrowedBook by BorrowedBookID
        public (DateTime? DueDate, byte[] CoverBook) GetBorrowedBookInfo(int borrowedBookID)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string query = @"SELECT due_date, coverbook
                                 FROM BorrowedBook
                                 WHERE borrowedbook_id = @id";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@id", borrowedBookID);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            DateTime? dueDate = reader["due_date"] == DBNull.Value
                                                ? (DateTime?)null
                                                : Convert.ToDateTime(reader["due_date"]);

                            byte[] coverBook = reader["coverbook"] as byte[];

                            return (dueDate, coverBook);
                        }
                    }
                }
            }

            return (null, null);
        }

        // ── Also update BorrowedBook return_status to "Returned" ──────
        public void MarkAsReturned(int borrowedBookID)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string query = @"UPDATE BorrowedBook
                                 SET return_status = 'Returned'
                                 WHERE borrowedbook_id = @id";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@id", borrowedBookID);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private ReturnedBookModel MapReader(SqlDataReader reader)
        {
            return new ReturnedBookModel
            {
                ReturnedBookID = Convert.ToInt32(reader["returnedbook_id"]),
                BorrowedBookID = Convert.ToInt32(reader["borrowedbook_id"]),
                ReturnedDate = reader["returned_date"] == DBNull.Value
                                 ? DateTime.Today
                                 : Convert.ToDateTime(reader["returned_date"]),
                LateDay = reader["latedday"] == DBNull.Value
                                 ? 0
                                 : Convert.ToInt32(reader["latedday"]),
                FineAmount = reader["fineamount"] == DBNull.Value
                                 ? 0
                                 : Convert.ToDecimal(reader["fineamount"])
            };
        }
    }
}