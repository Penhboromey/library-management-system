using System;

namespace LibraryManagementSystem_Project
{
    public class LibrarianModel
    {
        public string LibrarianID { get; set; }   
        public string NationalID { get; set; }
        public string KhmerName { get; set; }
        public string EnglishName { get; set; }
        public bool Gender { get; set; }
        public DateTime DOB { get; set; }
        public string POB { get; set; }
        public string Address { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public string Position { get; set; }
        public string Department { get; set; }
        public string Degree { get; set; }
        public string Specialization { get; set; }
        public int Experience { get; set; }
        public DateTime StartedDate { get; set; }
        public DateTime EndedDate { get; set; }
        public string Reason { get; set; }
        public byte[] LibrarianPhoto { get; set; }
    }
}