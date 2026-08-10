using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace LibraryManagementSystem_Project
{
    public partial class Members : UserControl
    {
        private string selectedMemberID = "";  
        private byte[] selectedPhotoBytes = null;
        private byte[] selectedPDFBytes = null;
        private string tempPDFPath = "";

        DataAddMembers db = new DataAddMembers();

        public Members()
        {
            InitializeComponent();
            DisplayMembers();

            DtpCreatedDate.ValueChanged += DtpCreatedDate_ValueChanged;
            Members_DGV.EnableHeadersVisualStyles = false;
            Members_DGV.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(37, 103, 30);
            Members_DGV.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            Members_DGV.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(37, 103, 30);
            Members_DGV.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
            Members_DGV.ColumnHeadersDefaultCellStyle.Font = new Font("Suwannaphum", 12F, FontStyle.Bold);
            Members_DGV.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            Members_DGV.DefaultCellStyle.BackColor = Color.FromArgb(188, 217, 162);
            Members_DGV.DefaultCellStyle.ForeColor = Color.White;
            Members_DGV.DefaultCellStyle.SelectionBackColor = Color.FromArgb(37, 103, 30);
            Members_DGV.DefaultCellStyle.SelectionForeColor = Color.White;
            Members_DGV.DataError += Members_DGV_DataError;
            Members_DGV.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        private void Members_DGV_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.Cancel = true; // Suppress the error dialog silently
        }

        private void DtpCreatedDate_ValueChanged(object sender, EventArgs e)
        {
            DtpStartedDate.Value = DtpCreatedDate.Value.AddDays(3);          // Auto-set activation date
            DtpEndedDate.Value = DtpCreatedDate.Value.AddDays(3).AddYears(1); // Auto-set expiry date
        }

        private void DisplayMembers()
        {
            Members_DGV.DataSource = null;
            Members_DGV.DataSource = db.GetMembers();

            // Hide binary columns — they're handled separately (PBox, PDF viewer)
            if (Members_DGV.Columns["Photo"] != null)
                Members_DGV.Columns["Photo"].Visible = false;

            if (Members_DGV.Columns["ApplicationForm"] != null)
                Members_DGV.Columns["ApplicationForm"].Visible = false;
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
                        PBoxMemberPhoto.Image = new Bitmap(Image.FromStream(ms));
                    }
                }
            }
        }

        private void BtnPDFUpload_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter = "PDF Files (*.pdf)|*.pdf";
                dialog.Title = "Select Application Form PDF";

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    selectedPDFBytes = File.ReadAllBytes(dialog.FileName);
                    tempPDFPath = dialog.FileName;

                    MessageBox.Show("PDF uploaded successfully!\nFile: " + Path.GetFileName(dialog.FileName),
                        "PDF Uploaded", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void BtnPDFView_Click(object sender, EventArgs e)
        {
            if (selectedPDFBytes == null || selectedPDFBytes.Length == 0)
            {
                MessageBox.Show("No PDF available to view. Please upload a PDF first.",
                    "No PDF", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            tempPDFPath = Path.Combine(Path.GetTempPath(), "MemberApplicationForm.pdf");
            File.WriteAllBytes(tempPDFPath, selectedPDFBytes);

            Process.Start(new ProcessStartInfo
            {
                FileName = tempPDFPath,
                UseShellExecute = true
            });
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtMemberID.Text)       // ✅ MemberID now required on save
                || string.IsNullOrWhiteSpace(TxtNationalID.Text)
                || string.IsNullOrWhiteSpace(TxtEnglishName.Text)
                || string.IsNullOrWhiteSpace(TxtKhmerName.Text))
            {
                MessageBox.Show("Please fill in at least Member ID, National ID, Khmer Name and English Name.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(TxtMemberFee.Text, out decimal memberFee))
            {
                MessageBox.Show("Member Fee must be a number.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MemberModel member = new MemberModel
            {
                MemberID = TxtMemberID.Text.Trim(),  
                NationalID = TxtNationalID.Text.Trim(),
                KhmerName = TxtKhmerName.Text.Trim(),
                EnglishName = TxtEnglishName.Text.Trim(),
                Gender = radioMale.Checked,
                DOB = DtpDOB.Value,
                POB = TxtPOB.Text.Trim(),
                PhoneNumber = TxtPhonenumber.Text.Trim(),
                Email = TxtEmail.Text.Trim(),
                Address = TxtAddress.Text.Trim(),
                Occupation = TxtOccupation.Text.Trim(),
                Organization = TxtOrganization.Text.Trim(),
                MembershipType = CmbMembershipType.Text.Trim(),
                MemberFee = memberFee,
                StartedDate = DtpCreatedDate.Value.AddDays(3),   
                EndedDate = DtpCreatedDate.Value.AddDays(3).AddYears(1),  
                ApplicationForm = selectedPDFBytes,
                Photo = selectedPhotoBytes,
                Status = CmbStatus.Text == "Active",
                CreatedDate = DtpCreatedDate.Value
            };

            db.InsertMember(member);
            MessageBox.Show("Member added successfully!", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            DisplayMembers();
            ClearFields();
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(selectedMemberID))  
            {
                MessageBox.Show("Please select a member from the table first.",
                    "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(TxtMemberFee.Text, out decimal memberFee))
            {
                MessageBox.Show("Member Fee must be a number.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MemberModel member = new MemberModel
            {
                MemberID = selectedMemberID,  // ✅ Now string
                NationalID = TxtNationalID.Text.Trim(),
                KhmerName = TxtKhmerName.Text.Trim(),
                EnglishName = TxtEnglishName.Text.Trim(),
                Gender = radioMale.Checked,
                DOB = DtpDOB.Value,
                POB = TxtPOB.Text.Trim(),
                PhoneNumber = TxtPhonenumber.Text.Trim(),
                Email = TxtEmail.Text.Trim(),
                Address = TxtAddress.Text.Trim(),
                Occupation = TxtOccupation.Text.Trim(),
                Organization = TxtOrganization.Text.Trim(),
                MembershipType = CmbMembershipType.Text.Trim(),
                MemberFee = memberFee,
                StartedDate = DtpStartedDate.Value,
                EndedDate = DtpEndedDate.Value,
                ApplicationForm = selectedPDFBytes,
                Photo = selectedPhotoBytes,
                Status = CmbStatus.Text == "Active",
                CreatedDate = DtpCreatedDate.Value
            };

            db.UpdateMember(member);
            MessageBox.Show("Member updated successfully!", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            DisplayMembers();
            ClearFields();
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(selectedMemberID))  // ✅ Changed from == 0
            {
                MessageBox.Show("Please select a member from the table first.",
                    "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this member?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                db.DeleteMember(selectedMemberID);  // ✅ Now passes string
                MessageBox.Show("Member deleted successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                DisplayMembers();
                ClearFields();
            }
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            DisplayMembers();
            ClearFields();
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            string memberID = TxtMemberID.Text.Trim();
            string nationalID = TxtNationalID.Text.Trim();
            string khmerName = TxtKhmerName.Text.Trim();
            string englishName = TxtEnglishName.Text.Trim();

            if (string.IsNullOrWhiteSpace(memberID) &&
                string.IsNullOrWhiteSpace(nationalID) &&
                string.IsNullOrWhiteSpace(khmerName) &&
                string.IsNullOrWhiteSpace(englishName))
            {
                MessageBox.Show("Please fill in at least one field to search:\nMember ID, National ID, Khmer Name, or English Name.",
                    "Search", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Members_DGV.DataSource = db.SearchMembers(memberID, nationalID,
                                                       khmerName, englishName);

            if (Members_DGV.Rows.Count > 0)
            {
                Members_DGV.Rows[0].Selected = true;
                Members_DGV_CellClick(Members_DGV,
                    new DataGridViewCellEventArgs(0, 0));
            }
            else
            {
                MessageBox.Show("No members found matching your search.",
                    "Search", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
            }
        }

        private void Members_DGV_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = Members_DGV.Rows[e.RowIndex];

            if (row.Cells["MemberID"].Value == null) return;

            selectedMemberID = row.Cells["MemberID"].Value.ToString();  // ✅ No Convert.ToInt32

            TxtMemberID.Text = row.Cells["MemberID"].Value?.ToString() ?? "";
            TxtNationalID.Text = row.Cells["NationalID"].Value?.ToString() ?? "";
            TxtKhmerName.Text = row.Cells["KhmerName"].Value?.ToString() ?? "";
            TxtEnglishName.Text = row.Cells["EnglishName"].Value?.ToString() ?? "";
            TxtPOB.Text = row.Cells["POB"].Value?.ToString() ?? "";
            TxtPhonenumber.Text = row.Cells["PhoneNumber"].Value?.ToString() ?? "";
            TxtEmail.Text = row.Cells["Email"].Value?.ToString() ?? "";
            TxtAddress.Text = row.Cells["Address"].Value?.ToString() ?? "";
            TxtOccupation.Text = row.Cells["Occupation"].Value?.ToString() ?? "";
            TxtOrganization.Text = row.Cells["Organization"].Value?.ToString() ?? "";
            TxtMemberFee.Text = row.Cells["MemberFee"].Value?.ToString() ?? "";

            bool isMale = row.Cells["Gender"].Value != null
                              && Convert.ToBoolean(row.Cells["Gender"].Value);
            radioMale.Checked = isMale;
            radioFemale.Checked = !isMale;

            SetComboBox(CmbMembershipType, row.Cells["MembershipType"].Value?.ToString());
            SetComboBox(CmbStatus, row.Cells["Status"].Value != null
                        && Convert.ToBoolean(row.Cells["Status"].Value) ? "Active" : "Inactive");

            SetDatePicker(DtpDOB, row.Cells["DOB"].Value);
            SetDatePicker(DtpStartedDate, row.Cells["StartedDate"].Value);
            SetDatePicker(DtpEndedDate, row.Cells["EndedDate"].Value);
            SetDatePicker(DtpCreatedDate, row.Cells["CreatedDate"].Value);

            selectedPDFBytes = row.Cells["ApplicationForm"].Value as byte[];

            byte[] photo = row.Cells["Photo"].Value as byte[];
            if (photo != null && photo.Length > 0)
            {
                selectedPhotoBytes = photo;
                using (MemoryStream ms = new MemoryStream(photo))
                {
                    PBoxMemberPhoto.Image = new Bitmap(Image.FromStream(ms));
                }
            }
            else
            {
                selectedPhotoBytes = null;
                PBoxMemberPhoto.Image = null;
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
            selectedMemberID = "";  
            selectedPhotoBytes = null;
            selectedPDFBytes = null;
            tempPDFPath = "";

            TxtMemberID.Text = "";
            TxtNationalID.Text = "";
            TxtKhmerName.Text = "";
            TxtEnglishName.Text = "";
            TxtPOB.Text = "";
            TxtPhonenumber.Text = "";
            TxtEmail.Text = "";
            TxtOccupation.Text = "";
            TxtAddress.Text = "";
            TxtOrganization.Text = "";
            TxtMemberFee.Text = "";
            radioFemale.Checked = false;
            radioMale.Checked = false;

            DtpDOB.Value = DateTime.Today;
            DtpStartedDate.Value = DateTime.Today;
            DtpCreatedDate.Value = DateTime.Today;
            DtpEndedDate.Value = DateTime.Today.AddYears(1);

            CmbMembershipType.SelectedIndex = -1;
            CmbStatus.SelectedIndex = -1;

            PBoxMemberPhoto.Image = null;
        }
    }
}