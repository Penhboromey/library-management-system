using System;

namespace LibraryManagementSystem_Project
{
    public class MemberModel
    {
        public string MemberID { get; set; }  
        public string NationalID { get; set; }
        public string KhmerName { get; set; }
        public string EnglishName { get; set; }
        public bool Gender { get; set; }
        public DateTime DOB { get; set; }
        public string POB { get; set; }
        public string Address { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public string Occupation { get; set; }
        public string Organization { get; set; }
        public string MembershipType { get; set; }
        public decimal MemberFee { get; set; }
        public DateTime StartedDate { get; set; }
        public DateTime EndedDate { get; set; }
        public byte[] ApplicationForm { get; set; }
        public byte[] Photo { get; set; }
        public bool Status { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}