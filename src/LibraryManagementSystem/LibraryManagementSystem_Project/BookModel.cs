using System;

namespace LibraryManagementSystem_Project
{
    public class BookModel
    {
        public int BookID { get; set; }
        public string Barcode { get; set; }
        public string Title { get; set; }
        public string ISBN { get; set; }
        public string Edition { get; set; }
        public string Author { get; set; }
        public string Contributor { get; set; }
        public string Publisher { get; set; }
        public string CountryOfPublication { get; set; }
        public DateTime PublicationDate { get; set; }
        public string Description { get; set; }
        public string Bookcase { get; set; }
        public string Shelf { get; set; }
        public int TotalQuantity { get; set; }
        public int AvailableQuantity { get; set; }
        public byte[] CoverBook { get; set; }
    }
}