using System;

namespace LibraryManagementSystem_Project
{
    public class ReturnedBookModel
    {
        public int ReturnedBookID { get; set; }
        public int BorrowedBookID { get; set; }
        public DateTime ReturnedDate { get; set; }
        public int LateDay { get; set; }
        public decimal FineAmount { get; set; }
    }
}