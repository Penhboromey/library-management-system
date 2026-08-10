using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace LibraryManagementSystem_Project
{
    public partial class AddBooks : UserControl
    {
        private int selectedBookID = 0;
        private byte[] selectedImageBytes = null;

        DataAddBooks db = new DataAddBooks();

        public AddBooks()
        {
            InitializeComponent();
            AddBooks_DGV.EnableHeadersVisualStyles = false;
            AddBooks_DGV.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(37, 103, 30);
            AddBooks_DGV.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            AddBooks_DGV.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(37, 103, 30);
            AddBooks_DGV.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
            AddBooks_DGV.ColumnHeadersDefaultCellStyle.Font = new Font("Suwannaphum", 12F, FontStyle.Bold);
            AddBooks_DGV.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            AddBooks_DGV.DefaultCellStyle.BackColor = Color.FromArgb(188, 217, 162);
            AddBooks_DGV.DefaultCellStyle.ForeColor = Color.White;
            AddBooks_DGV.DefaultCellStyle.SelectionBackColor = Color.FromArgb(188, 217, 162);
            AddBooks_DGV.DefaultCellStyle.SelectionForeColor = Color.White;
            DisplayBooks();
        }

        private void DisplayBooks()
        {
            AddBooks_DGV.DataSource = null;
            AddBooks_DGV.DataSource = db.GetBooks();
        }

        private void BtnImport_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter = "Image Files (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png";

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    selectedImageBytes = File.ReadAllBytes(dialog.FileName);

                    using (MemoryStream ms = new MemoryStream(selectedImageBytes))
                    {
                        PBoxCoverBook.Image = new Bitmap(Image.FromStream(ms));
                    }
                }
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtBarcode.Text)
                || string.IsNullOrWhiteSpace(TxtBookTitle.Text))
            {
                MessageBox.Show("Please fill in at least Barcode and Title.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(TxtTotalQuantity.Text, out int totalQty) ||
                !int.TryParse(TxtAvailableQuantity.Text, out int availQty))
            {
                MessageBox.Show("Total Quantity and Available Quantity must be numbers.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            BookModel book = new BookModel
            {
                Barcode = TxtBarcode.Text.Trim(),
                Title = TxtBookTitle.Text.Trim(),
                ISBN = TxtISBN.Text.Trim(),
                Edition = TxtEdition.Text.Trim(),
                Author = TxtAuthor.Text.Trim(),
                Contributor = TxtContributor.Text.Trim(),
                Publisher = TxtPublisher.Text.Trim(),
                CountryOfPublication = TxtCountryOfPublication.Text.Trim(),
                PublicationDate = DtpPublicationDate.Value,
                Description = TxtDescription.Text.Trim(),
                Bookcase = TxtBookcase.Text.Trim(),
                Shelf = TxtShelf.Text.Trim(),
                TotalQuantity = totalQty,
                AvailableQuantity = availQty,
                CoverBook = selectedImageBytes
            };

            db.InsertBook(book);
            MessageBox.Show("Book added successfully!", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            DisplayBooks();
            ClearFields();
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedBookID == 0)
            {
                MessageBox.Show("Please select a book from the table first.",
                    "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(TxtTotalQuantity.Text, out int totalQty) ||
                !int.TryParse(TxtAvailableQuantity.Text, out int availQty))
            {
                MessageBox.Show("Total Quantity and Available Quantity must be numbers.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            BookModel book = new BookModel
            {
                BookID = selectedBookID,
                Barcode = TxtBarcode.Text.Trim(),
                Title = TxtBookTitle.Text.Trim(),
                ISBN = TxtISBN.Text.Trim(),
                Edition = TxtEdition.Text.Trim(),
                Author = TxtAuthor.Text.Trim(),
                Contributor = TxtContributor.Text.Trim(),
                Publisher = TxtPublisher.Text.Trim(),
                CountryOfPublication = TxtCountryOfPublication.Text.Trim(),
                PublicationDate = DtpPublicationDate.Value,
                Description = TxtDescription.Text.Trim(),
                Bookcase = TxtBookcase.Text.Trim(),
                Shelf = TxtShelf.Text.Trim(),
                TotalQuantity = totalQty,
                AvailableQuantity = availQty,
                CoverBook = selectedImageBytes
            };

            db.UpdateBook(book);
            MessageBox.Show("Book updated successfully!", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            DisplayBooks();
            ClearFields();
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            string keyword = TxtBarcode.Text.Trim();

            if (string.IsNullOrWhiteSpace(keyword))
            {
                MessageBox.Show("Please enter a value in the Barcode field to search.",
                    "Search", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            AddBooks_DGV.DataSource = db.SearchBooks(keyword);

            if (AddBooks_DGV.Rows.Count > 0)
            {
                AddBooks_DGV.Rows[0].Selected = true;
                AddBooks_DGV_CellClick(AddBooks_DGV,
                    new DataGridViewCellEventArgs(0, 0));
            }
            else
            {
                MessageBox.Show("No books found matching your search.",
                    "Search", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
            }
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            DisplayBooks();
            ClearFields();
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (selectedBookID == 0)
            {
                MessageBox.Show("Please select a book from the table first.",
                    "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this book?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                db.DeleteBook(selectedBookID);
                MessageBox.Show("Book deleted successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                DisplayBooks();
                ClearFields();
            }
        }

        private void AddBooks_DGV_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = AddBooks_DGV.Rows[e.RowIndex];

            if (row.Cells["BookID"].Value == null) return;

            selectedBookID = Convert.ToInt32(row.Cells["BookID"].Value);

            TxtBarcode.Text = row.Cells["Barcode"].Value?.ToString() ?? "";
            TxtBookTitle.Text = row.Cells["Title"].Value?.ToString() ?? "";
            TxtISBN.Text = row.Cells["ISBN"].Value?.ToString() ?? "";
            TxtEdition.Text = row.Cells["Edition"].Value?.ToString() ?? "";
            TxtAuthor.Text = row.Cells["Author"].Value?.ToString() ?? "";
            TxtContributor.Text = row.Cells["Contributor"].Value?.ToString() ?? "";
            TxtPublisher.Text = row.Cells["Publisher"].Value?.ToString() ?? "";
            TxtCountryOfPublication.Text = row.Cells["CountryOfPublication"].Value?.ToString() ?? "";
            TxtDescription.Text = row.Cells["Description"].Value?.ToString() ?? "";
            TxtBookcase.Text = row.Cells["Bookcase"].Value?.ToString() ?? "";
            TxtShelf.Text = row.Cells["Shelf"].Value?.ToString() ?? "";
            TxtTotalQuantity.Text = row.Cells["TotalQuantity"].Value?.ToString() ?? "0";
            TxtAvailableQuantity.Text = row.Cells["AvailableQuantity"].Value?.ToString() ?? "0";

            object pubDateValue = row.Cells["PublicationDate"].Value;

            if (pubDateValue != null && pubDateValue != DBNull.Value)
            {
                if (pubDateValue is DateTime dt && dt > DateTimePicker.MinimumDateTime)
                {
                    DtpPublicationDate.Value = dt;
                }
                else if (DateTime.TryParse(pubDateValue.ToString(),
                         System.Globalization.CultureInfo.InvariantCulture,
                         System.Globalization.DateTimeStyles.None,
                         out DateTime parsedDate) && parsedDate > DateTimePicker.MinimumDateTime)
                {
                    DtpPublicationDate.Value = parsedDate;
                }
                else
                {
                    DtpPublicationDate.Value = DateTime.Today;
                }
            }
            else
            {
                DtpPublicationDate.Value = DateTime.Today;
            }

            byte[] img = row.Cells["CoverBook"].Value as byte[];
            if (img != null && img.Length > 0)
            {
                selectedImageBytes = img;
                using (MemoryStream ms = new MemoryStream(img))
                {
                    PBoxCoverBook.Image = new Bitmap(Image.FromStream(ms));
                }
            }
            else
            {
                selectedImageBytes = null;
                PBoxCoverBook.Image = null;
            }
        }

        private void ClearFields()
        {
            selectedBookID = 0;
            selectedImageBytes = null;

            TxtBarcode.Text = "";
            TxtBookTitle.Text = "";
            TxtISBN.Text = "";
            TxtEdition.Text = "";
            TxtAuthor.Text = "";
            TxtContributor.Text = "";
            TxtPublisher.Text = "";
            TxtCountryOfPublication.Text = "";
            TxtDescription.Text = "";
            TxtBookcase.Text = "";
            TxtShelf.Text = "";
            TxtTotalQuantity.Text = "";
            TxtAvailableQuantity.Text = "";
            DtpPublicationDate.Value = DateTime.Today;
            PBoxCoverBook.Image = null;
        }
    }
}