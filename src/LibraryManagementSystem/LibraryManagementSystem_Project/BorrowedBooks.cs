using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace LibraryManagementSystem_Project
{
    public partial class BorrowedBooks : UserControl
    {
        private int selectedBorrowedBookID = 0;
        private byte[] selectedCoverBytes = null;

        DataBorrowedBooks db = new DataBorrowedBooks();

        public BorrowedBooks()
        {
            InitializeComponent();
            DisplayBorrowedBooks();

            TxtBorrowedBookID.ReadOnly = true;
            TxtBorrowedBookID.BackColor = Color.FromArgb(220, 245, 210);

            DtpBorrowedDate.ValueChanged += DtpBorrowedDate_ValueChanged;

            TxtRenewedCount.TextChanged += TxtRenewedCount_TextChanged;

            BorrowedBooks_DGV.EnableHeadersVisualStyles = false;
            BorrowedBooks_DGV.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(37, 103, 30);
            BorrowedBooks_DGV.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            BorrowedBooks_DGV.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(37, 103, 30);
            BorrowedBooks_DGV.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
            BorrowedBooks_DGV.ColumnHeadersDefaultCellStyle.Font = new Font("Suwannaphum", 12F, FontStyle.Bold);
            BorrowedBooks_DGV.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            BorrowedBooks_DGV.DefaultCellStyle.BackColor = Color.FromArgb(188, 217, 162);
            BorrowedBooks_DGV.DefaultCellStyle.ForeColor = Color.White;
            BorrowedBooks_DGV.DefaultCellStyle.SelectionBackColor = Color.FromArgb(37, 103, 30);
            BorrowedBooks_DGV.DefaultCellStyle.SelectionForeColor = Color.White;
            BorrowedBooks_DGV.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        private void DtpBorrowedDate_ValueChanged(object sender, EventArgs e)
        {
            DtpDueDate.Value = DtpBorrowedDate.Value.AddDays(7);
        }

        private void TxtRenewedCount_TextChanged(object sender, EventArgs e)
        {
            if (int.TryParse(TxtRenewedCount.Text, out int count) && count > 0)
            {
                
                DtpDueDate.Value = DtpBorrowedDate.Value.AddDays(7 + (count * 7));

                DtpLastRenewDate.Value = DateTime.Today;
            }
            else
            {
                
                DtpDueDate.Value = DtpBorrowedDate.Value.AddDays(7);
                DtpLastRenewDate.Value = DtpBorrowedDate.Value;
            }
        }

        private void DisplayBorrowedBooks()
        {
            BorrowedBooks_DGV.DataSource = null;
            BorrowedBooks_DGV.DataSource = db.GetBorrowedBooks();
        }

        private void BtnBringData_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtBarcode.Text))
            {
                MessageBox.Show("Please enter a Barcode first.",
                    "Barcode Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            byte[] cover = db.GetCoverByBarcode(TxtBarcode.Text.Trim());

            if (cover != null && cover.Length > 0)
            {
                selectedCoverBytes = cover;
                using (MemoryStream ms = new MemoryStream(cover))
                {
                    PBoxCoverBook.Image = new Bitmap(Image.FromStream(ms));
                }
            }
            else
            {
                selectedCoverBytes = null;
                PBoxCoverBook.Image = null;
                MessageBox.Show("No cover image found for this barcode.",
                    "No Image", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtBarcode.Text))
            {
                MessageBox.Show("Please fill in at least the Barcode.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(TxtStudentID.Text) &&
                string.IsNullOrWhiteSpace(TxtMemberID.Text))
            {
                MessageBox.Show("Please enter either a Student ID or a Member ID.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int activeCount = db.GetActiveBorrowCount(TxtStudentID.Text.Trim(),
                                                      TxtMemberID.Text.Trim());
            if (activeCount >= 2)
            {
                MessageBox.Show(
                    "This borrower already has 2 unreturned books.\n" +
                    "They must return a book before borrowing another.",
                    "Borrow Limit Reached",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            int availableQty = db.GetAvailableQuantity(TxtBarcode.Text.Trim());

            if (availableQty == -1)
            {
                MessageBox.Show(
                    "No book found with this barcode. Please check and try again.",
                    "Book Not Found",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (availableQty <= 0)
            {
                MessageBox.Show(
                    "This book is currently out of stock.\n" +
                    "All copies are borrowed. Please wait for someone to return it.",
                    "No Copies Available",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }
            
            BorrowedBookModel b = new BorrowedBookModel
            {
                StudentID = string.IsNullOrWhiteSpace(TxtStudentID.Text)
                                ? null : TxtStudentID.Text.Trim(),
                MemberID = string.IsNullOrWhiteSpace(TxtMemberID.Text)
                                ? null : TxtMemberID.Text.Trim(),
                Barcode = TxtBarcode.Text.Trim(),
                BorrowedDate = DtpBorrowedDate.Value,
                DueDate = DtpDueDate.Value,
                RenewedCount = int.TryParse(TxtRenewedCount.Text, out int rc) ? rc : 0,
                LastRenewDate = int.TryParse(TxtRenewedCount.Text, out int rc2) && rc2 > 0
                                    ? DtpLastRenewDate.Value : (DateTime?)null,
                ReturnStatus = rdbReturned.Checked ? "Returned" : "Not Returned",
                CoverBook = selectedCoverBytes
            };

            db.InsertBorrowedBook(b);
            MessageBox.Show("Borrowed book record saved successfully!", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            DisplayBorrowedBooks();
            ClearFields();
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedBorrowedBookID == 0)
            {
                MessageBox.Show("Please select a record from the table first.",
                    "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(TxtStudentID.Text) &&
                string.IsNullOrWhiteSpace(TxtMemberID.Text))
            {
                MessageBox.Show("Please enter either a Student ID or a Member ID.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            BorrowedBookModel b = new BorrowedBookModel
            {
                BorrowedBookID = selectedBorrowedBookID,
                StudentID = string.IsNullOrWhiteSpace(TxtStudentID.Text)
                                ? null : TxtStudentID.Text.Trim(),
                MemberID = string.IsNullOrWhiteSpace(TxtMemberID.Text)
                                ? null : TxtMemberID.Text.Trim(),
                Barcode = TxtBarcode.Text.Trim(),
                BorrowedDate = DtpBorrowedDate.Value,
                DueDate = DtpDueDate.Value,
                RenewedCount = int.TryParse(TxtRenewedCount.Text, out int rc) ? rc : 0,
                LastRenewDate = int.TryParse(TxtRenewedCount.Text, out int rc2) && rc2 > 0
                                    ? DtpLastRenewDate.Value : (DateTime?)null,
                ReturnStatus = rdbReturned.Checked ? "Returned" : "Not Returned",
                CoverBook = selectedCoverBytes
            };

            db.UpdateBorrowedBook(b);  
            MessageBox.Show("Borrowed book record updated successfully!", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            DisplayBorrowedBooks();
            ClearFields();
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (selectedBorrowedBookID == 0)
            {
                MessageBox.Show("Please select a record from the table first.",
                    "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this borrowed book record?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                db.DeleteBorrowedBook(selectedBorrowedBookID);
                MessageBox.Show("Record deleted successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                DisplayBorrowedBooks();
                ClearFields();
            }
        }
        
        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            DisplayBorrowedBooks();
            ClearFields();
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            string borrowedBookID = TxtBorrowedBookID.Text.Trim();
            string barcode = TxtBarcode.Text.Trim();
            string studentID = TxtStudentID.Text.Trim();
            string memberID = TxtMemberID.Text.Trim();

            if (string.IsNullOrWhiteSpace(borrowedBookID) &&
                string.IsNullOrWhiteSpace(barcode) &&
                string.IsNullOrWhiteSpace(studentID) &&
                string.IsNullOrWhiteSpace(memberID))
            {
                MessageBox.Show("Please fill in at least one field to search:\nBorrowed Book ID, Barcode, Student ID, or Member ID.",
                    "Search", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            BorrowedBooks_DGV.DataSource = db.SearchBorrowedBooks(borrowedBookID,
                                                                   barcode,
                                                                   studentID,
                                                                   memberID);

            if (BorrowedBooks_DGV.Rows.Count > 0)
            {
                BorrowedBooks_DGV.Rows[0].Selected = true;
                BorrowedBooks_DGV_CellClick(BorrowedBooks_DGV,
                    new DataGridViewCellEventArgs(0, 0));
            }
            else
            {
                MessageBox.Show("No records found matching your search.",
                    "Search", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
            }
        }

        private void BorrowedBooks_DGV_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = BorrowedBooks_DGV.Rows[e.RowIndex];

            if (row.Cells["BorrowedBookID"].Value == null) return;

            selectedBorrowedBookID = Convert.ToInt32(row.Cells["BorrowedBookID"].Value);

            TxtBorrowedBookID.Text = row.Cells["BorrowedBookID"].Value?.ToString() ?? "";
            TxtBarcode.Text = row.Cells["Barcode"].Value?.ToString() ?? "";
            TxtStudentID.Text = row.Cells["StudentID"].Value?.ToString() ?? "";
            TxtMemberID.Text = row.Cells["MemberID"].Value?.ToString() ?? "";
            TxtRenewedCount.Text = row.Cells["RenewedCount"].Value?.ToString() ?? "0";

            // Return status radio buttons
            string status = row.Cells["ReturnStatus"].Value?.ToString() ?? "Not Returned";
            rdbReturned.Checked = status == "Returned";
            rdbNotReturned.Checked = status == "Not Returned";

            // DateTimePickers
            SetDatePicker(DtpBorrowedDate, row.Cells["BorrowedDate"].Value);
            SetDatePicker(DtpDueDate, row.Cells["DueDate"].Value);
            SetDatePicker(DtpLastRenewDate, row.Cells["LastRenewDate"].Value);

            // Cover image
            byte[] cover = row.Cells["CoverBook"].Value as byte[];
            if (cover != null && cover.Length > 0)
            {
                selectedCoverBytes = cover;
                using (MemoryStream ms = new MemoryStream(cover))
                {
                    PBoxCoverBook.Image = new Bitmap(Image.FromStream(ms));
                }
            }
            else
            {
                selectedCoverBytes = null;
                PBoxCoverBook.Image = null;
            }
        }

        private void SetDatePicker(DateTimePicker dtp, object value)
        {
            if (value != null && value != DBNull.Value)
            {
                if (value is DateTime dt && dt > DateTimePicker.MinimumDateTime)
                    dtp.Value = dt;
                else if (DateTime.TryParse(value.ToString(),
                         System.Globalization.CultureInfo.InvariantCulture,
                         System.Globalization.DateTimeStyles.None,
                         out DateTime parsed) && parsed > DateTimePicker.MinimumDateTime)
                    dtp.Value = parsed;
                else
                    dtp.Value = DateTime.Today;
            }
            else
            {
                dtp.Value = DateTime.Today;
            }
        }

        private void ClearFields()
        {
            selectedBorrowedBookID = 0;
            selectedCoverBytes = null;
            TxtBorrowedBookID.Text = "";
            TxtBarcode.Text = "";
            TxtStudentID.Text = "";
            TxtMemberID.Text = "";
            TxtRenewedCount.Text = "";
            rdbNotReturned.Checked = false;
            rdbReturned.Checked = false;
            DtpBorrowedDate.Value = DateTime.Today;
            DtpDueDate.Value = DateTime.Today.AddDays(7);
            DtpLastRenewDate.Value = DateTime.Today;
            PBoxCoverBook.Image = null;
        }
    }
}