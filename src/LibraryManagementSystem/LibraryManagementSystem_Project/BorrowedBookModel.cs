using System;

namespace LibraryManagementSystem_Project
{
    public class BorrowedBookModel
    {
        public int BorrowedBookID { get; set; }
        public string StudentID { get; set; }
        public string MemberID { get; set; }
        public string Barcode { get; set; }
        public DateTime BorrowedDate { get; set; }
        public DateTime DueDate { get; set; }
        public int RenewedCount { get; set; }
        public DateTime? LastRenewDate { get; set; }
        public string ReturnStatus { get; set; }
        public byte[] CoverBook { get; set; }
    }
}