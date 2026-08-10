using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace LibraryManagementSystem_Project
{
    public partial class Librarians : UserControl
    {
        private string selectedLibrarianID = "";  // string now, not int
        private byte[] selectedPhotoBytes = null;

        DataAddLibrarian db = new DataAddLibrarian();

        public Librarians()
        {
            InitializeComponent();
            DisplayLibrarians();

            DtpStartedDate.ValueChanged += DtpStartedDate_ValueChanged;
            Librarians_DGV.EnableHeadersVisualStyles = false;
            Librarians_DGV.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(37, 103, 30);
            Librarians_DGV.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            Librarians_DGV.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(37, 103, 30);
            Librarians_DGV.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
            Librarians_DGV.ColumnHeadersDefaultCellStyle.Font = new Font("Suwannaphum", 12F, FontStyle.Bold);
            Librarians_DGV.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            Librarians_DGV.DefaultCellStyle.BackColor = Color.FromArgb(188, 217, 162);
            Librarians_DGV.DefaultCellStyle.ForeColor = Color.White;
            Librarians_DGV.DefaultCellStyle.SelectionBackColor = Color.FromArgb(37, 103, 30);
            Librarians_DGV.DefaultCellStyle.SelectionForeColor = Color.White;
            Librarians_DGV.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        private void DtpStartedDate_ValueChanged(object sender, EventArgs e)
        {
            DtpEndedDate.Value = DtpStartedDate.Value.AddYears(2);
        }

        private void DisplayLibrarians()
        {
            Librarians_DGV.DataSource = null;
            Librarians_DGV.DataSource = db.GetLibrarians();
        }

        private void BtnImport_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter = "Image Files (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png";

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    selectedPhotoBytes = File.ReadAllBytes(dialog.FileName);

                    using (MemoryStream ms = new MemoryStream(selectedPhotoBytes))
                    {
                        PBoxLibrarianPhoto.Image = new Bitmap(Image.FromStream(ms));
                    }
                }
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtLibrarianID.Text)
                || string.IsNullOrWhiteSpace(TxtKhmerName.Text)
                || string.IsNullOrWhiteSpace(TxtEnglishName.Text))
            {
                MessageBox.Show("Please fill in at least Librarian ID, Khmer Name and English Name.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(TxtExperience.Text, out int experience))
            {
                MessageBox.Show("Experience must be a number.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            LibrarianModel librarian = new LibrarianModel
            {
                LibrarianID = TxtLibrarianID.Text.Trim(),
                NationalID = TxtNationalID.Text.Trim(),
                KhmerName = TxtKhmerName.Text.Trim(),
                EnglishName = TxtEnglishName.Text.Trim(),
                Gender = radioMale.Checked,
                DOB = DtpDOB.Value,
                POB = TxtPOB.Text.Trim(),
                Address = TxtAddress.Text.Trim(),
                PhoneNumber = TxtPhonenumber.Text.Trim(),
                Email = TxtEmail.Text.Trim(),
                Position = CmbPosition.Text.Trim(),
                Department = TxtDepartment.Text.Trim(),
                Degree = CmbDegree.Text.Trim(),
                Specialization = TxtSpecialization.Text.Trim(),
                Experience = experience,
                StartedDate = DtpStartedDate.Value,
                EndedDate = DtpEndedDate.Value,
                Reason = TxtReason.Text.Trim(),
                LibrarianPhoto = selectedPhotoBytes
            };

            db.InsertLibrarian(librarian);
            MessageBox.Show("Librarian added successfully!", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            DisplayLibrarians();
            ClearFields();
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(selectedLibrarianID))
            {
                MessageBox.Show("Please select a librarian from the table first.",
                    "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(TxtExperience.Text, out int experience))
            {
                MessageBox.Show("Experience must be a number.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            LibrarianModel librarian = new LibrarianModel
            {
                LibrarianID = TxtLibrarianID.Text.Trim(),
                NationalID = TxtNationalID.Text.Trim(),
                KhmerName = TxtKhmerName.Text.Trim(),
                EnglishName = TxtEnglishName.Text.Trim(),
                Gender = radioMale.Checked,
                DOB = DtpDOB.Value,
                POB = TxtPOB.Text.Trim(),
                Address = TxtAddress.Text.Trim(),
                PhoneNumber = TxtPhonenumber.Text.Trim(),
                Email = TxtEmail.Text.Trim(),
                Position = CmbPosition.Text.Trim(),
                Department = TxtDepartment.Text.Trim(),
                Degree = CmbDegree.Text.Trim(),
                Specialization = TxtSpecialization.Text.Trim(),
                Experience = experience,
                StartedDate = DtpStartedDate.Value,
                EndedDate = DtpEndedDate.Value,
                Reason = TxtReason.Text.Trim(),
                LibrarianPhoto = selectedPhotoBytes
            };

            db.UpdateLibrarian(librarian);
            MessageBox.Show("Librarian updated successfully!", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            DisplayLibrarians();
            ClearFields();
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(selectedLibrarianID))
            {
                MessageBox.Show("Please select a librarian from the table first.",
                    "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this librarian?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                db.DeleteLibrarian(selectedLibrarianID);
                MessageBox.Show("Librarian deleted successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                DisplayLibrarians();
                ClearFields();
            }
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            string librarianID = TxtLibrarianID.Text.Trim();
            string nationalID = TxtNationalID.Text.Trim();
            string khmerName = TxtKhmerName.Text.Trim();
            string englishName = TxtEnglishName.Text.Trim();

            if (string.IsNullOrWhiteSpace(librarianID) &&
                string.IsNullOrWhiteSpace(nationalID) &&
                string.IsNullOrWhiteSpace(khmerName) &&
                string.IsNullOrWhiteSpace(englishName))
            {
                MessageBox.Show("Please fill in at least one field to search:\nLibrarian ID, National ID, Khmer Name, or English Name.",
                    "Search", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Librarians_DGV.DataSource = db.SearchLibrarians(librarianID, nationalID,
                                                             khmerName, englishName);

            if (Librarians_DGV.Rows.Count > 0)
            {
                Librarians_DGV.Rows[0].Selected = true;
                Librarians_DGV_CellClick(Librarians_DGV,
                    new DataGridViewCellEventArgs(0, 0));
            }
            else
            {
                MessageBox.Show("No librarians found matching your search.",
                    "Search", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
            }
        }

        private void Librarians_DGV_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = Librarians_DGV.Rows[e.RowIndex];

            if (row.Cells["LibrarianID"].Value == null) return;

            selectedLibrarianID = row.Cells["LibrarianID"].Value.ToString();

            // TextBoxes
            TxtLibrarianID.Text = row.Cells["LibrarianID"].Value?.ToString() ?? "";
            TxtNationalID.Text = row.Cells["NationalID"].Value?.ToString() ?? "";
            TxtKhmerName.Text = row.Cells["KhmerName"].Value?.ToString() ?? "";
            TxtEnglishName.Text = row.Cells["EnglishName"].Value?.ToString() ?? "";
            TxtPOB.Text = row.Cells["POB"].Value?.ToString() ?? "";
            TxtAddress.Text = row.Cells["Address"].Value?.ToString() ?? "";
            TxtPhonenumber.Text = row.Cells["PhoneNumber"].Value?.ToString() ?? "";
            TxtEmail.Text = row.Cells["Email"].Value?.ToString() ?? "";
            TxtDepartment.Text = row.Cells["Department"].Value?.ToString() ?? "";
            TxtSpecialization.Text = row.Cells["Specialization"].Value?.ToString() ?? "";
            TxtExperience.Text = row.Cells["Experience"].Value?.ToString() ?? "";
            TxtReason.Text = row.Cells["Reason"].Value?.ToString() ?? "";

            // Gender
            bool isMale = row.Cells["Gender"].Value != null
                              && Convert.ToBoolean(row.Cells["Gender"].Value);
            radioMale.Checked = isMale;
            radioFemale.Checked = !isMale;

            // ComboBoxes
            SetComboBox(CmbPosition, row.Cells["Position"].Value?.ToString());
            SetComboBox(CmbDegree, row.Cells["Degree"].Value?.ToString());

            // DateTimePickers
            SetDatePicker(DtpDOB, row.Cells["DOB"].Value);
            SetDatePicker(DtpStartedDate, row.Cells["StartedDate"].Value);
            SetDatePicker(DtpEndedDate, row.Cells["EndedDate"].Value);

            // Photo
            byte[] photo = row.Cells["LibrarianPhoto"].Value as byte[];
            if (photo != null && photo.Length > 0)
            {
                selectedPhotoBytes = photo;
                using (MemoryStream ms = new MemoryStream(photo))
                {
                    PBoxLibrarianPhoto.Image = new Bitmap(Image.FromStream(ms));
                }
            }
            else
            {
                selectedPhotoBytes = null;
                PBoxLibrarianPhoto.Image = null;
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

        private void SetComboBox(ComboBox cmb, string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                cmb.SelectedIndex = -1;
                return;
            }

            int index = cmb.FindStringExact(value);
            if (index >= 0)
                cmb.SelectedIndex = index;
            else
                cmb.Text = value;
        }

        private void ClearFields()
        {
            selectedLibrarianID = "";
            selectedPhotoBytes = null;

            TxtLibrarianID.Text = "";
            TxtNationalID.Text = "";
            TxtKhmerName.Text = "";
            TxtEnglishName.Text = "";
            TxtPOB.Text = "";
            TxtAddress.Text = "";
            TxtPhonenumber.Text = "";
            TxtEmail.Text = "";
            TxtDepartment.Text = "";
            TxtSpecialization.Text = "";
            TxtExperience.Text = "";
            TxtReason.Text = "";

            // FIX: set Male as default instead of both false
            radioMale.Checked = true;
            radioFemale.Checked = false;

            DtpDOB.Value = DateTime.Today;
            DtpStartedDate.Value = DateTime.Today;
            DtpEndedDate.Value = DateTime.Today.AddYears(2);

            // FIX: explicitly clear all comboboxes
            CmbPosition.SelectedIndex = -1;
            CmbPosition.Text = "";
            CmbDegree.SelectedIndex = -1;
            CmbDegree.Text = "";

            PBoxLibrarianPhoto.Image = null;
        }
    }
}