using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;

namespace LibraryManagementSystem_Project
{
    public class DataAddBooks
    {
        private string connectionString =
        @"Data Source=PENHBOROMEY\SQLEXPRESS;
        Initial Catalog=LibraryManagementSystem;
        Integrated Security=True;
        Trust Server Certificate=True";

        public List<BookModel> GetBooks()
        {
            List<BookModel> books = new List<BookModel>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string query = "SELECT * FROM Book";

                using (SqlCommand cmd = new SqlCommand(query, con))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        books.Add(new BookModel
                        {
                            BookID = (int)reader["book_id"],
                            Barcode = reader["barcode"] == DBNull.Value ? "" : reader["barcode"].ToString(),
                            ISBN = reader["isbn_code"] == DBNull.Value ? "" : reader["isbn_code"].ToString(),
                            Title = reader["title"] == DBNull.Value ? "" : reader["title"].ToString(),
                            Edition = reader["edition"] == DBNull.Value ? "" : reader["edition"].ToString(),
                            Author = reader["author"] == DBNull.Value ? "" : reader["author"].ToString(),
                            Contributor = reader["contributor"] == DBNull.Value ? "" : reader["contributor"].ToString(),
                            Publisher = reader["publisher"] == DBNull.Value ? "" : reader["publisher"].ToString(),
                            CountryOfPublication = reader["countryofpublication"] == DBNull.Value ? "" : reader["countryofpublication"].ToString(),
                            PublicationDate = reader["publicationdate"] == DBNull.Value
                                            ? DateTime.Today
                                            : Convert.ToDateTime(reader["publicationdate"]),
                            Description = reader["description"] == DBNull.Value ? "" : reader["description"].ToString(),
                            Bookcase = reader["bookcase"] == DBNull.Value ? "" : reader["bookcase"].ToString(),
                            Shelf = reader["shelf"] == DBNull.Value ? "" : reader["shelf"].ToString(),
                            TotalQuantity = Convert.ToInt32(reader["totalqty"]),
                            AvailableQuantity = Convert.ToInt32(reader["availableqty"]),
                            CoverBook = reader["coverbook"] as byte[]
                        });
                    }
                }
            }

            return books;
        }

        public void InsertBook(BookModel book)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string query = @"INSERT INTO Book
                (barcode,title,isbn_code,edition,author,contributor,
                publisher,countryofpublication,publicationdate,
                description,bookcase,shelf,totalqty,availableqty,coverbook)
                VALUES
                (@barcode,@title,@isbn,@edition,@author,@contributor,
                @publisher,@country,@pubdate,
                @description,@bookcase,@shelf,@total,@available,@image)";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@barcode", book.Barcode);
                    cmd.Parameters.AddWithValue("@title", book.Title);
                    cmd.Parameters.AddWithValue("@isbn", book.ISBN);
                    cmd.Parameters.AddWithValue("@edition", book.Edition);
                    cmd.Parameters.AddWithValue("@author", book.Author);
                    cmd.Parameters.AddWithValue("@contributor", book.Contributor);
                    cmd.Parameters.AddWithValue("@publisher", book.Publisher);
                    cmd.Parameters.AddWithValue("@country", book.CountryOfPublication);
                    cmd.Parameters.AddWithValue("@pubdate", book.PublicationDate);
                    cmd.Parameters.AddWithValue("@description", book.Description);
                    cmd.Parameters.AddWithValue("@bookcase", book.Bookcase);
                    cmd.Parameters.AddWithValue("@shelf", book.Shelf);
                    cmd.Parameters.AddWithValue("@total", book.TotalQuantity);
                    cmd.Parameters.AddWithValue("@available", book.AvailableQuantity);

                    SqlParameter imgParam = new SqlParameter("@image", SqlDbType.VarBinary);
                    imgParam.Value = (object)book.CoverBook ?? DBNull.Value;
                    cmd.Parameters.Add(imgParam);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void UpdateBook(BookModel book)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string query = @"UPDATE Book SET
                barcode=@barcode,
                title=@title,
                isbn_code=@isbn,
                edition=@edition,
                author=@author,
                contributor=@contributor,
                publisher=@publisher,
                countryofpublication=@country,
                publicationdate=@pubdate,
                description=@description,
                bookcase=@bookcase,
                shelf=@shelf,
                totalqty=@total,
                availableqty=@available,
                coverbook=@image
                WHERE book_id=@id";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@id", book.BookID);
                    cmd.Parameters.AddWithValue("@barcode", book.Barcode);
                    cmd.Parameters.AddWithValue("@title", book.Title);
                    cmd.Parameters.AddWithValue("@isbn", book.ISBN);
                    cmd.Parameters.AddWithValue("@edition", book.Edition);
                    cmd.Parameters.AddWithValue("@author", book.Author);
                    cmd.Parameters.AddWithValue("@contributor", book.Contributor);
                    cmd.Parameters.AddWithValue("@publisher", book.Publisher);
                    cmd.Parameters.AddWithValue("@country", book.CountryOfPublication);
                    cmd.Parameters.AddWithValue("@pubdate", book.PublicationDate);
                    cmd.Parameters.AddWithValue("@description", book.Description);
                    cmd.Parameters.AddWithValue("@bookcase", book.Bookcase);
                    cmd.Parameters.AddWithValue("@shelf", book.Shelf);
                    cmd.Parameters.AddWithValue("@total", book.TotalQuantity);
                    cmd.Parameters.AddWithValue("@available", book.AvailableQuantity);

                    SqlParameter imgParam = new SqlParameter("@image", SqlDbType.VarBinary);
                    imgParam.Value = (object)book.CoverBook ?? DBNull.Value;
                    cmd.Parameters.Add(imgParam);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void DeleteBook(int bookID)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string query = "DELETE FROM Book WHERE book_id=@id";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@id", bookID);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public List<BookModel> SearchBooks(string keyword)
        {
            List<BookModel> books = new List<BookModel>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string query = @"SELECT * FROM Book
                        WHERE title      LIKE @kw
                        OR barcode       LIKE @kw
                        OR isbn_code     LIKE @kw
                        OR author        LIKE @kw";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@kw", "%" + keyword + "%");

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            books.Add(new BookModel
                            {
                                BookID = Convert.ToInt32(reader["book_id"]),
                                Barcode = reader["barcode"] == DBNull.Value ? "" : reader["barcode"].ToString(),
                                Title = reader["title"] == DBNull.Value ? "" : reader["title"].ToString(),
                                ISBN = reader["isbn_code"] == DBNull.Value ? "" : reader["isbn_code"].ToString(),
                                Edition = reader["edition"] == DBNull.Value ? "" : reader["edition"].ToString(),
                                Author = reader["author"] == DBNull.Value ? "" : reader["author"].ToString(),
                                Contributor = reader["contributor"] == DBNull.Value ? "" : reader["contributor"].ToString(),
                                Publisher = reader["publisher"] == DBNull.Value ? "" : reader["publisher"].ToString(),
                                CountryOfPublication = reader["countryofpublication"] == DBNull.Value ? "" : reader["countryofpublication"].ToString(),
                                PublicationDate = reader["publicationdate"] == DBNull.Value ? DateTime.Today : Convert.ToDateTime(reader["publicationdate"]),
                                Description = reader["description"] == DBNull.Value ? "" : reader["description"].ToString(),
                                Bookcase = reader["bookcase"] == DBNull.Value ? "" : reader["bookcase"].ToString(),
                                Shelf = reader["shelf"] == DBNull.Value ? "" : reader["shelf"].ToString(),
                                TotalQuantity = reader["totalqty"] == DBNull.Value ? 0 : Convert.ToInt32(reader["totalqty"]),
                                AvailableQuantity = reader["availableqty"] == DBNull.Value ? 0 : Convert.ToInt32(reader["availableqty"]),
                                CoverBook = reader["coverbook"] as byte[]
                            });
                        }
                    }
                }
            }

            return books;
        }
    }
}