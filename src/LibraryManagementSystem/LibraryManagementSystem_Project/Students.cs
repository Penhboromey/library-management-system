using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace LibraryManagementSystem_Project
{
    public partial class Students : UserControl
    {
        private string selectedStudentID = "";
        private byte[] selectedPhotoBytes = null;

        DataAddStudents db = new DataAddStudents();

        public Students()
        {
            InitializeComponent();
            DisplayStudents();
            Students_DGV.EnableHeadersVisualStyles = false;
            Students_DGV.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(37, 103, 30);
            Students_DGV.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            Students_DGV.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(37, 103, 30);
            Students_DGV.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
            Students_DGV.ColumnHeadersDefaultCellStyle.Font = new Font("Suwannaphum", 12F, FontStyle.Bold);
            Students_DGV.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            Students_DGV.DefaultCellStyle.BackColor = Color.FromArgb(188, 217, 162);
            Students_DGV.DefaultCellStyle.ForeColor = Color.White;
            Students_DGV.DefaultCellStyle.SelectionBackColor = Color.White;
            Students_DGV.DefaultCellStyle.SelectionForeColor = Color.FromArgb(188, 217, 162);
            Students_DGV.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            Students_DGV.AutoGenerateColumns = true;
        }

        private void DisplayStudents()
        {
            Students_DGV.DataSource = null;
            Students_DGV.DataSource = db.GetStudents();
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
                        PBoxStudentPhoto.Image = new Bitmap(Image.FromStream(ms));
                    }
                }
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtStudentID.Text)
                || string.IsNullOrWhiteSpace(TxtKhmerName.Text)
                || string.IsNullOrWhiteSpace(TxtEnglishName.Text)
                || string.IsNullOrWhiteSpace(TxtNationalID.Text))
            {
                MessageBox.Show("Please fill in at least Student ID, Khmer Name and English Name.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(TxtBatch.Text, out int batch))
            {
                MessageBox.Show("Batch must be a number.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            StudentModel student = new StudentModel
            {
                StudentID = TxtStudentID.Text.Trim(),
                NationalID = TxtNationalID.Text.Trim(),
                KhmerName = TxtKhmerName.Text.Trim(),
                EnglishName = TxtEnglishName.Text.Trim(),
                Gender = radioMale.Checked,
                DOB = DtpDOB.Value,
                POB = TxtPOB.Text.Trim(),
                Address = TxtAddress.Text.Trim(),
                PhoneNumber = TxtPhonenumber.Text.Trim(),
                Email = TxtEmail.Text.Trim(),
                Program = CmbProgram.Text.Trim(),
                Faculty = CmbFaculty.Text.Trim(),
                Major = CmbMajor.Text.Trim(),
                Batch = batch,
                YearOfStudy = GetStudyYear(),
                Shift = CmbShift.Text.Trim(),
                Room = TxtRoom.Text.Trim(),
                StudentPhoto = selectedPhotoBytes
            };

            db.InsertStudent(student);
            MessageBox.Show("Student added successfully!", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            DisplayStudents();
            ClearFields();
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(selectedStudentID))
            {
                MessageBox.Show("Please select a student from the table first.",
                    "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(TxtBatch.Text, out int batch))
            {
                MessageBox.Show("Batch must be a number.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            StudentModel student = new StudentModel
            {
                StudentID = TxtStudentID.Text.Trim(),
                NationalID = TxtNationalID.Text.Trim(),
                KhmerName = TxtKhmerName.Text.Trim(),
                EnglishName = TxtEnglishName.Text.Trim(),
                Gender = radioMale.Checked,
                DOB = DtpDOB.Value,
                POB = TxtPOB.Text.Trim(),
                Address = TxtAddress.Text.Trim(),
                PhoneNumber = TxtPhonenumber.Text.Trim(),
                Email = TxtEmail.Text.Trim(),
                Program = CmbProgram.Text.Trim(),
                Faculty = CmbFaculty.Text.Trim(),
                Major = CmbMajor.Text.Trim(),
                Batch = batch,
                YearOfStudy = GetStudyYear(),
                Shift = CmbShift.Text.Trim(),
                Room = TxtRoom.Text.Trim(),
                StudentPhoto = selectedPhotoBytes
            };

            db.UpdateStudent(student);
            MessageBox.Show("Student updated successfully!", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            DisplayStudents();
            ClearFields();
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(selectedStudentID))
            {
                MessageBox.Show("Please select a student from the table first.",
                    "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this student?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                db.DeleteStudent(selectedStudentID);
                MessageBox.Show("Student deleted successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                DisplayStudents();
                ClearFields();
            }
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            DisplayStudents();
            ClearFields();
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            string studentID = TxtStudentID.Text.Trim();
            string nationalID = TxtNationalID.Text.Trim();
            string khmerName = TxtKhmerName.Text.Trim();
            string englishName = TxtEnglishName.Text.Trim();

            if (string.IsNullOrWhiteSpace(studentID) &&
                string.IsNullOrWhiteSpace(nationalID) &&
                string.IsNullOrWhiteSpace(khmerName) &&
                string.IsNullOrWhiteSpace(englishName))
            {
                MessageBox.Show("Please fill in at least one field to search:\nStudent ID, National ID, Khmer Name, or English Name.",
                    "Search", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Students_DGV.DataSource = db.SearchStudents(studentID, nationalID,
                                                         khmerName, englishName);

            if (Students_DGV.Rows.Count > 0)
            {
                Students_DGV.Rows[0].Selected = true;
                Students_DGV_CellClick(Students_DGV,
                    new DataGridViewCellEventArgs(0, 0));
            }
            else
            {
                MessageBox.Show("No students found matching your search.",
                    "Search", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
            }
        }

        private void Students_DGV_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = Students_DGV.Rows[e.RowIndex];

            if (row.DataBoundItem is not StudentModel student) return;

            selectedStudentID = student.StudentID;

            TxtStudentID.Text = student.StudentID;
            TxtNationalID.Text = student.NationalID;
            TxtKhmerName.Text = student.KhmerName;
            TxtEnglishName.Text = student.EnglishName;
            TxtPOB.Text = student.POB;
            TxtAddress.Text = student.Address;
            TxtPhonenumber.Text = student.PhoneNumber;
            TxtEmail.Text = student.Email;
            TxtBatch.Text = student.Batch.ToString();
            TxtRoom.Text = student.Room;

            radioMale.Checked = student.Gender;
            radioFemale.Checked = !student.Gender;

            SetComboBox(CmbProgram, student.Program);
            SetComboBox(CmbFaculty, student.Faculty);
            SetComboBox(CmbMajor, student.Major);
            SetComboBox(CmbStudyYear, "Year " + student.YearOfStudy);
            SetComboBox(CmbShift, student.Shift);

            DtpDOB.Value = student.DOB > DateTimePicker.MinimumDateTime
                ? student.DOB
                : DateTime.Today;

            if (student.StudentPhoto != null && student.StudentPhoto.Length > 0)
            {
                selectedPhotoBytes = student.StudentPhoto;
                using (MemoryStream ms = new MemoryStream(student.StudentPhoto))
                {
                    PBoxStudentPhoto.Image = Image.FromStream(ms);
                }
            }
            else
            {
                selectedPhotoBytes = null;
                PBoxStudentPhoto.Image = null;
            }
        }

        private int GetStudyYear()
        {
            if (string.IsNullOrEmpty(CmbStudyYear.Text))
                return 0;

            string numberPart = CmbStudyYear.Text.Replace("Year", "").Trim();

            return int.TryParse(numberPart, out int year) ? year : 0;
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
            selectedStudentID = "";
            selectedPhotoBytes = null;

            TxtStudentID.Clear();
            TxtNationalID.Clear();
            TxtKhmerName.Clear();
            TxtEnglishName.Clear();
            TxtPOB.Clear();
            TxtAddress.Clear();
            TxtPhonenumber.Clear();
            TxtEmail.Clear();
            TxtBatch.Clear();
            TxtRoom.Clear();

            radioMale.Checked = false;
            radioFemale.Checked = false;
            DtpDOB.Value = DateTime.Today;

            CmbProgram.SelectedIndex = -1;
            CmbFaculty.SelectedIndex = -1;
            CmbMajor.SelectedIndex = -1;
            CmbStudyYear.SelectedIndex = -1;
            CmbShift.SelectedIndex = -1;

            CmbProgram.Text = "";
            CmbFaculty.Text = "";
            CmbMajor.Text = "";
            CmbStudyYear.Text = "";
            CmbShift.Text = "";

            PBoxStudentPhoto.Image = null;
        }
    }
}