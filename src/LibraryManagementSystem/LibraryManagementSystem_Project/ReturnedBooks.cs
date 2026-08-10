using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace LibraryManagementSystem_Project
{
    public partial class ReturnedBooks : UserControl
    {
        private int selectedReturnedBookID = 0;
        private byte[] selectedCoverBytes = null;
        private DateTime? loadedDueDate = null;
        private const decimal FINE_PER_DAY = 500m;
        private bool _isLoading = false;

        DataReturnedBooks db = new DataReturnedBooks();

        public ReturnedBooks()
        {
            InitializeComponent();

            TxtReturnedBookID.ReadOnly = true;
            TxtReturnedBookID.BackColor = Color.FromArgb(220, 245, 210);
            TxtLateDay.ReadOnly = true;
            TxtLateDay.BackColor = Color.FromArgb(220, 245, 210);
            TxtFineAmount.ReadOnly = true;
            TxtFineAmount.BackColor = Color.FromArgb(220, 245, 210);

            ReturnedBooks_DGV.EnableHeadersVisualStyles = false;
            ReturnedBooks_DGV.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(37, 103, 30);
            ReturnedBooks_DGV.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            ReturnedBooks_DGV.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(37, 103, 30);
            ReturnedBooks_DGV.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
            ReturnedBooks_DGV.ColumnHeadersDefaultCellStyle.Font = new Font("Suwannaphum", 12F, FontStyle.Bold);
            ReturnedBooks_DGV.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            ReturnedBooks_DGV.DefaultCellStyle.BackColor = Color.FromArgb(188, 217, 162);
            ReturnedBooks_DGV.DefaultCellStyle.ForeColor = Color.White;
            ReturnedBooks_DGV.DefaultCellStyle.SelectionBackColor = Color.FromArgb(37, 103, 30);
            ReturnedBooks_DGV.DefaultCellStyle.SelectionForeColor = Color.White;
            ReturnedBooks_DGV.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // ── Subscribe events FIRST ────────────────────────────────
            ReturnedBooks_DGV.SelectionChanged += ReturnedBooks_DGV_SelectionChanged;
            DtpReturnedDate.ValueChanged += RecalculateFine;

            // ── Load data (flag blocks events during load) ────────────
            DisplayReturnedBooks();

            // ── Clear fields so form starts blank ─────────────────────
            ClearFields();
        }

        private void DisplayReturnedBooks()
        {
            _isLoading = true;                              // ← BLOCK
            ReturnedBooks_DGV.DataSource = null;
            ReturnedBooks_DGV.DataSource = db.GetReturnedBooks();
            ReturnedBooks_DGV.ClearSelection();             // ← deselect all rows
            _isLoading = false;                             // ← UNBLOCK
        }

        private void BtnBringData_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtBorrowedBookID.Text)
                || !int.TryParse(TxtBorrowedBookID.Text, out int borrowedID))
            {
                MessageBox.Show("Please enter a valid Borrowed Book ID.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var (dueDate, coverBook) = db.GetBorrowedBookInfo(borrowedID);

            if (dueDate == null && coverBook == null)
            {
                MessageBox.Show("No borrowed book record found for this ID.",
                    "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            loadedDueDate = dueDate;

            if (coverBook != null && coverBook.Length > 0)
            {
                selectedCoverBytes = coverBook;
                using (MemoryStream ms = new MemoryStream(coverBook))
                    PBoxCoverBook.Image = new Bitmap(Image.FromStream(ms));
            }
            else
            {
                selectedCoverBytes = null;
                PBoxCoverBook.Image = null;
            }

            DtpReturnedDate.Value = dueDate.HasValue
                                    ? dueDate.Value.AddDays(-7)
                                    : DateTime.Today;

            RecalculateFine(null, null);
        }

        private void RecalculateFine(object sender, EventArgs e)
        {
            if (loadedDueDate == null)
            {
                TxtLateDay.Text = "0";
                TxtFineAmount.Text = "0 រៀល";
                return;
            }

            int lateDay = (DtpReturnedDate.Value.Date - loadedDueDate.Value.Date).Days;
            if (lateDay < 0) lateDay = 0;

            decimal fineAmount = lateDay * FINE_PER_DAY;
            TxtLateDay.Text = lateDay.ToString();
            TxtFineAmount.Text = fineAmount.ToString("N0") + " រៀល";
        }

        private void BtnInsert_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtBorrowedBookID.Text)
                || !int.TryParse(TxtBorrowedBookID.Text, out int borrowedID))
            {
                MessageBox.Show("Please enter a valid Borrowed Book ID.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (loadedDueDate == null)
            {
                MessageBox.Show("Please click BtnBringData first to load the borrowed book info.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int lateDay = int.TryParse(TxtLateDay.Text, out int ld) ? ld : 0;
            decimal fineAmount = lateDay * FINE_PER_DAY;

            ReturnedBookModel r = new ReturnedBookModel
            {
                BorrowedBookID = borrowedID,
                ReturnedDate = DtpReturnedDate.Value,
                LateDay = lateDay,
                FineAmount = fineAmount
            };

            db.InsertReturnedBook(r);
            db.MarkAsReturned(borrowedID);

            MessageBox.Show("Book returned successfully!", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            DisplayReturnedBooks();
            ClearFields();
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedReturnedBookID == 0)
            {
                MessageBox.Show("Please select a record from the table first.",
                    "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(TxtBorrowedBookID.Text, out int borrowedID))
            {
                MessageBox.Show("Please enter a valid Borrowed Book ID.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int lateDay = int.TryParse(TxtLateDay.Text, out int ld) ? ld : 0;
            decimal fineAmount = lateDay * FINE_PER_DAY;

            ReturnedBookModel r = new ReturnedBookModel
            {
                ReturnedBookID = selectedReturnedBookID,
                BorrowedBookID = borrowedID,
                ReturnedDate = DtpReturnedDate.Value,
                LateDay = lateDay,
                FineAmount = fineAmount
            };

            db.UpdateReturnedBook(r);
            MessageBox.Show("Record updated successfully!", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            DisplayReturnedBooks();
            ClearFields();
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (selectedReturnedBookID == 0)
            {
                MessageBox.Show("Please select a record from the table first.",
                    "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this returned book record?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                db.DeleteReturnedBook(selectedReturnedBookID);
                MessageBox.Show("Record deleted successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                DisplayReturnedBooks();
                ClearFields();
            }
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            DisplayReturnedBooks();
            ClearFields();
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            string returnedBookID = TxtReturnedBookID.Text.Trim();
            string borrowedBookID = TxtBorrowedBookID.Text.Trim();

            if (string.IsNullOrWhiteSpace(returnedBookID) &&
                string.IsNullOrWhiteSpace(borrowedBookID))
            {
                MessageBox.Show("Please fill in at least one field to search:\nReturned Book ID or Borrowed Book ID.",
                    "Search", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            _isLoading = true;                              // ← BLOCK during search load
            ReturnedBooks_DGV.DataSource = db.SearchReturnedBooks(returnedBookID, borrowedBookID);
            ReturnedBooks_DGV.ClearSelection();
            _isLoading = false;                             // ← UNBLOCK

            if (ReturnedBooks_DGV.Rows.Count > 0)
            {
                // Manually load first row AFTER flag is unblocked
                ReturnedBooks_DGV.Rows[0].Selected = true;
                LoadRowIntoFields(ReturnedBooks_DGV.Rows[0]);
            }
            else
            {
                MessageBox.Show("No records found matching your search.",
                    "Search", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
            }
        }

        private void ReturnedBooks_DGV_SelectionChanged(object sender, EventArgs e)
        {
            if (_isLoading) return;                         // ← BLOCK if loading
            if (ReturnedBooks_DGV.SelectedRows.Count == 0) return;

            LoadRowIntoFields(ReturnedBooks_DGV.SelectedRows[0]);
        }

        private void ReturnedBooks_DGV_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (_isLoading) return;                         // ← BLOCK if loading
            if (e.RowIndex < 0) return;

            LoadRowIntoFields(ReturnedBooks_DGV.Rows[e.RowIndex]);
        }

        // ── Single method that populates all fields from a DGV row ────
        private void LoadRowIntoFields(DataGridViewRow row)
        {
            try
            {
                if (row.Cells["ReturnedBookID"].Value == null ||
                    row.Cells["ReturnedBookID"].Value == DBNull.Value) return;

                selectedReturnedBookID = Convert.ToInt32(row.Cells["ReturnedBookID"].Value);

                TxtReturnedBookID.Text = row.Cells["ReturnedBookID"].Value?.ToString() ?? "";
                TxtBorrowedBookID.Text = row.Cells["BorrowedBookID"].Value?.ToString() ?? "";

                TxtLateDay.Text = (row.Cells["LateDay"].Value != null &&
                                   row.Cells["LateDay"].Value != DBNull.Value)
                                   ? row.Cells["LateDay"].Value.ToString() : "0";

                if (row.Cells["FineAmount"].Value != null &&
                    row.Cells["FineAmount"].Value != DBNull.Value &&
                    decimal.TryParse(row.Cells["FineAmount"].Value.ToString(), out decimal fine))
                    TxtFineAmount.Text = fine.ToString("N0") + " រៀល";
                else
                    TxtFineAmount.Text = "0 រៀល";

                SetDatePicker(DtpReturnedDate, row.Cells["ReturnedDate"].Value);

                if (int.TryParse(TxtBorrowedBookID.Text, out int borrowedID))
                {
                    var (dueDate, coverBook) = db.GetBorrowedBookInfo(borrowedID);
                    loadedDueDate = dueDate;

                    if (coverBook != null && coverBook.Length > 0)
                    {
                        selectedCoverBytes = coverBook;
                        using (MemoryStream ms = new MemoryStream(coverBook))
                            PBoxCoverBook.Image = new Bitmap(Image.FromStream(ms));
                    }
                    else
                    {
                        selectedCoverBytes = null;
                        PBoxCoverBook.Image = null;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading returned book data: " + ex.Message);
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
            selectedReturnedBookID = 0;
            selectedCoverBytes = null;
            loadedDueDate = null;

            TxtReturnedBookID.Text = "";
            TxtBorrowedBookID.Text = "";
            TxtLateDay.Text = "0";
            TxtFineAmount.Text = "0 រៀល";

            DtpReturnedDate.Value = DateTime.Today;

            PBoxCoverBook.Image = null;
        }
    }
}