namespace LibraryManagementSystem_Project
{
    partial class BorrowedBooks
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BorrowedBooks));
            panel1 = new Panel();
            BtnBringData = new FontAwesome.Sharp.IconButton();
            BtnSearch = new FontAwesome.Sharp.IconButton();
            BtnDelete = new FontAwesome.Sharp.IconButton();
            BorrowedBooks_DGV = new DataGridView();
            BtnRefresh = new FontAwesome.Sharp.IconButton();
            label3 = new Label();
            BtnUpdate = new FontAwesome.Sharp.IconButton();
            BtnSave = new FontAwesome.Sharp.IconButton();
            TxtStudentID = new TextBox();
            panel19 = new Panel();
            TxtMemberID = new TextBox();
            panel18 = new Panel();
            TxtBarcode = new TextBox();
            panel17 = new Panel();
            DtpBorrowedDate = new DateTimePicker();
            panel16 = new Panel();
            label9 = new Label();
            panel15 = new Panel();
            DtpDueDate = new DateTimePicker();
            label8 = new Label();
            panel14 = new Panel();
            DtpLastRenewDate = new DateTimePicker();
            label7 = new Label();
            TxtBorrowedBookID = new TextBox();
            panel13 = new Panel();
            TxtRenewedCount = new TextBox();
            panel12 = new Panel();
            label6 = new Label();
            rdbReturned = new RadioButton();
            rdbNotReturned = new RadioButton();
            panel10 = new Panel();
            PBoxCoverBook = new PictureBox();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)BorrowedBooks_DGV).BeginInit();
            panel10.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)PBoxCoverBook).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(BtnBringData);
            panel1.Controls.Add(BtnSearch);
            panel1.Controls.Add(BtnDelete);
            panel1.Controls.Add(BorrowedBooks_DGV);
            panel1.Controls.Add(BtnRefresh);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(BtnUpdate);
            panel1.Controls.Add(BtnSave);
            panel1.Location = new Point(15, 14);
            panel1.Margin = new Padding(4, 5, 4, 5);
            panel1.Name = "panel1";
            panel1.Size = new Size(1288, 482);
            panel1.TabIndex = 1;
            // 
            // BtnBringData
            // 
            BtnBringData.FlatAppearance.BorderSize = 0;
            BtnBringData.FlatStyle = FlatStyle.Flat;
            BtnBringData.ForeColor = Color.FromArgb(188, 217, 162);
            BtnBringData.IconChar = FontAwesome.Sharp.IconChar.Database;
            BtnBringData.IconColor = Color.FromArgb(37, 103, 30);
            BtnBringData.IconFont = FontAwesome.Sharp.IconFont.Solid;
            BtnBringData.IconSize = 45;
            BtnBringData.Location = new Point(1072, 16);
            BtnBringData.Margin = new Padding(4, 5, 4, 5);
            BtnBringData.Name = "BtnBringData";
            BtnBringData.Size = new Size(41, 45);
            BtnBringData.TabIndex = 81;
            BtnBringData.UseVisualStyleBackColor = true;
            BtnBringData.Click += BtnBringData_Click;
            // 
            // BtnSearch
            // 
            BtnSearch.FlatAppearance.BorderSize = 0;
            BtnSearch.FlatStyle = FlatStyle.Flat;
            BtnSearch.ForeColor = Color.FromArgb(188, 217, 162);
            BtnSearch.IconChar = FontAwesome.Sharp.IconChar.Search;
            BtnSearch.IconColor = Color.FromArgb(37, 103, 30);
            BtnSearch.IconFont = FontAwesome.Sharp.IconFont.Solid;
            BtnSearch.IconSize = 50;
            BtnSearch.Location = new Point(1121, 16);
            BtnSearch.Margin = new Padding(4, 5, 4, 5);
            BtnSearch.Name = "BtnSearch";
            BtnSearch.Size = new Size(41, 45);
            BtnSearch.TabIndex = 80;
            BtnSearch.UseVisualStyleBackColor = true;
            BtnSearch.Click += BtnSearch_Click;
            // 
            // BtnDelete
            // 
            BtnDelete.FlatAppearance.BorderSize = 0;
            BtnDelete.FlatStyle = FlatStyle.Flat;
            BtnDelete.ForeColor = Color.FromArgb(188, 217, 162);
            BtnDelete.IconChar = FontAwesome.Sharp.IconChar.TrashAlt;
            BtnDelete.IconColor = Color.FromArgb(37, 103, 30);
            BtnDelete.IconFont = FontAwesome.Sharp.IconFont.Solid;
            BtnDelete.IconSize = 45;
            BtnDelete.Location = new Point(1219, 16);
            BtnDelete.Margin = new Padding(4, 5, 4, 5);
            BtnDelete.Name = "BtnDelete";
            BtnDelete.Size = new Size(41, 45);
            BtnDelete.TabIndex = 79;
            BtnDelete.UseVisualStyleBackColor = true;
            BtnDelete.Click += BtnDelete_Click;
            // 
            // BorrowedBooks_DGV
            // 
            BorrowedBooks_DGV.BackgroundColor = Color.FromArgb(188, 217, 162);
            BorrowedBooks_DGV.BorderStyle = BorderStyle.None;
            BorrowedBooks_DGV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            BorrowedBooks_DGV.GridColor = Color.FromArgb(37, 103, 30);
            BorrowedBooks_DGV.Location = new Point(21, 65);
            BorrowedBooks_DGV.Margin = new Padding(4, 5, 4, 5);
            BorrowedBooks_DGV.Name = "BorrowedBooks_DGV";
            BorrowedBooks_DGV.RowHeadersVisible = false;
            BorrowedBooks_DGV.RowHeadersWidth = 62;
            BorrowedBooks_DGV.Size = new Size(1243, 395);
            BorrowedBooks_DGV.TabIndex = 39;
            BorrowedBooks_DGV.CellClick += BorrowedBooks_DGV_CellClick;
            // 
            // BtnRefresh
            // 
            BtnRefresh.FlatAppearance.BorderSize = 0;
            BtnRefresh.FlatStyle = FlatStyle.Flat;
            BtnRefresh.ForeColor = Color.FromArgb(188, 217, 162);
            BtnRefresh.IconChar = FontAwesome.Sharp.IconChar.Refresh;
            BtnRefresh.IconColor = Color.FromArgb(37, 103, 30);
            BtnRefresh.IconFont = FontAwesome.Sharp.IconFont.Solid;
            BtnRefresh.IconSize = 50;
            BtnRefresh.Location = new Point(1170, 16);
            BtnRefresh.Margin = new Padding(4, 5, 4, 5);
            BtnRefresh.Name = "BtnRefresh";
            BtnRefresh.Size = new Size(41, 45);
            BtnRefresh.TabIndex = 78;
            BtnRefresh.UseVisualStyleBackColor = true;
            BtnRefresh.Click += BtnRefresh_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Suwannaphum", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.FromArgb(37, 103, 30);
            label3.Location = new Point(21, 14);
            label3.Margin = new Padding(4, 5, 4, 5);
            label3.Name = "label3";
            label3.Size = new Size(241, 42);
            label3.TabIndex = 38;
            label3.Text = "Borrowed Books";
            // 
            // BtnUpdate
            // 
            BtnUpdate.FlatAppearance.BorderSize = 0;
            BtnUpdate.FlatStyle = FlatStyle.Flat;
            BtnUpdate.ForeColor = Color.FromArgb(188, 217, 162);
            BtnUpdate.IconChar = FontAwesome.Sharp.IconChar.Edit;
            BtnUpdate.IconColor = Color.FromArgb(37, 103, 30);
            BtnUpdate.IconFont = FontAwesome.Sharp.IconFont.Solid;
            BtnUpdate.IconSize = 50;
            BtnUpdate.Location = new Point(1023, 16);
            BtnUpdate.Margin = new Padding(4, 5, 4, 5);
            BtnUpdate.Name = "BtnUpdate";
            BtnUpdate.Size = new Size(41, 45);
            BtnUpdate.TabIndex = 77;
            BtnUpdate.UseVisualStyleBackColor = true;
            BtnUpdate.Click += BtnUpdate_Click;
            // 
            // BtnSave
            // 
            BtnSave.FlatAppearance.BorderSize = 0;
            BtnSave.FlatStyle = FlatStyle.Flat;
            BtnSave.ForeColor = Color.FromArgb(188, 217, 162);
            BtnSave.IconChar = FontAwesome.Sharp.IconChar.Save;
            BtnSave.IconColor = Color.FromArgb(37, 103, 30);
            BtnSave.IconFont = FontAwesome.Sharp.IconFont.Solid;
            BtnSave.IconSize = 45;
            BtnSave.Location = new Point(974, 16);
            BtnSave.Margin = new Padding(4, 5, 4, 5);
            BtnSave.Name = "BtnSave";
            BtnSave.Size = new Size(41, 45);
            BtnSave.TabIndex = 76;
            BtnSave.UseVisualStyleBackColor = true;
            BtnSave.Click += BtnSave_Click;
            // 
            // TxtStudentID
            // 
            TxtStudentID.BackColor = Color.White;
            TxtStudentID.BorderStyle = BorderStyle.FixedSingle;
            TxtStudentID.Location = new Point(58, 181);
            TxtStudentID.Margin = new Padding(4, 5, 4, 5);
            TxtStudentID.Name = "TxtStudentID";
            TxtStudentID.PlaceholderText = "  Student ID";
            TxtStudentID.Size = new Size(262, 51);
            TxtStudentID.TabIndex = 3;
            // 
            // panel19
            // 
            panel19.BackColor = Color.FromArgb(37, 103, 30);
            panel19.Location = new Point(58, 229);
            panel19.Name = "panel19";
            panel19.Size = new Size(262, 3);
            panel19.TabIndex = 41;
            // 
            // TxtMemberID
            // 
            TxtMemberID.BackColor = Color.White;
            TxtMemberID.BorderStyle = BorderStyle.FixedSingle;
            TxtMemberID.Location = new Point(58, 260);
            TxtMemberID.Margin = new Padding(4, 5, 4, 5);
            TxtMemberID.Name = "TxtMemberID";
            TxtMemberID.PlaceholderText = "  Member ID";
            TxtMemberID.Size = new Size(262, 51);
            TxtMemberID.TabIndex = 4;
            // 
            // panel18
            // 
            panel18.BackColor = Color.FromArgb(37, 103, 30);
            panel18.Location = new Point(58, 308);
            panel18.Name = "panel18";
            panel18.Size = new Size(262, 3);
            panel18.TabIndex = 43;
            // 
            // TxtBarcode
            // 
            TxtBarcode.BackColor = Color.White;
            TxtBarcode.BorderStyle = BorderStyle.FixedSingle;
            TxtBarcode.Location = new Point(58, 103);
            TxtBarcode.Margin = new Padding(4, 5, 4, 5);
            TxtBarcode.Name = "TxtBarcode";
            TxtBarcode.PlaceholderText = "  Barcode";
            TxtBarcode.Size = new Size(262, 51);
            TxtBarcode.TabIndex = 2;
            // 
            // panel17
            // 
            panel17.BackColor = Color.FromArgb(37, 103, 30);
            panel17.Location = new Point(583, 69);
            panel17.Name = "panel17";
            panel17.Size = new Size(196, 3);
            panel17.TabIndex = 77;
            // 
            // DtpBorrowedDate
            // 
            DtpBorrowedDate.CalendarMonthBackground = Color.FromArgb(220, 245, 210);
            DtpBorrowedDate.CalendarTitleBackColor = Color.FromArgb(220, 245, 210);
            DtpBorrowedDate.Format = DateTimePickerFormat.Short;
            DtpBorrowedDate.Location = new Point(583, 18);
            DtpBorrowedDate.Name = "DtpBorrowedDate";
            DtpBorrowedDate.Size = new Size(196, 51);
            DtpBorrowedDate.TabIndex = 76;
            // 
            // panel16
            // 
            panel16.BackColor = Color.FromArgb(37, 103, 30);
            panel16.Location = new Point(58, 153);
            panel16.Name = "panel16";
            panel16.Size = new Size(262, 3);
            panel16.TabIndex = 45;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.BackColor = Color.Transparent;
            label9.FlatStyle = FlatStyle.Flat;
            label9.Font = new Font("Suwannaphum", 13F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label9.ForeColor = Color.FromArgb(37, 103, 30);
            label9.Location = new Point(352, 25);
            label9.Name = "label9";
            label9.Size = new Size(202, 40);
            label9.TabIndex = 78;
            label9.Text = "Borrowed Date:";
            // 
            // panel15
            // 
            panel15.BackColor = Color.FromArgb(37, 103, 30);
            panel15.Location = new Point(583, 147);
            panel15.Name = "panel15";
            panel15.Size = new Size(196, 3);
            panel15.TabIndex = 80;
            // 
            // DtpDueDate
            // 
            DtpDueDate.CalendarMonthBackground = Color.FromArgb(220, 245, 210);
            DtpDueDate.CalendarTitleBackColor = Color.FromArgb(220, 245, 210);
            DtpDueDate.Format = DateTimePickerFormat.Short;
            DtpDueDate.Location = new Point(583, 96);
            DtpDueDate.Name = "DtpDueDate";
            DtpDueDate.Size = new Size(196, 51);
            DtpDueDate.TabIndex = 79;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.BackColor = Color.Transparent;
            label8.FlatStyle = FlatStyle.Flat;
            label8.Font = new Font("Suwannaphum", 13F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.ForeColor = Color.FromArgb(37, 103, 30);
            label8.Location = new Point(352, 103);
            label8.Name = "label8";
            label8.Size = new Size(130, 40);
            label8.TabIndex = 81;
            label8.Text = "Due Date:";
            // 
            // panel14
            // 
            panel14.BackColor = Color.FromArgb(37, 103, 30);
            panel14.Location = new Point(583, 304);
            panel14.Name = "panel14";
            panel14.Size = new Size(196, 3);
            panel14.TabIndex = 86;
            // 
            // DtpLastRenewDate
            // 
            DtpLastRenewDate.CalendarMonthBackground = Color.FromArgb(220, 245, 210);
            DtpLastRenewDate.CalendarTitleBackColor = Color.FromArgb(220, 245, 210);
            DtpLastRenewDate.Format = DateTimePickerFormat.Short;
            DtpLastRenewDate.Location = new Point(583, 253);
            DtpLastRenewDate.Name = "DtpLastRenewDate";
            DtpLastRenewDate.Size = new Size(196, 51);
            DtpLastRenewDate.TabIndex = 85;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.Transparent;
            label7.FlatStyle = FlatStyle.Flat;
            label7.Font = new Font("Suwannaphum", 13F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.FromArgb(37, 103, 30);
            label7.Location = new Point(352, 260);
            label7.Name = "label7";
            label7.Size = new Size(228, 40);
            label7.TabIndex = 87;
            label7.Text = "Last Renew Date:";
            // 
            // TxtBorrowedBookID
            // 
            TxtBorrowedBookID.BackColor = Color.White;
            TxtBorrowedBookID.BorderStyle = BorderStyle.FixedSingle;
            TxtBorrowedBookID.Location = new Point(58, 25);
            TxtBorrowedBookID.Margin = new Padding(4, 5, 4, 5);
            TxtBorrowedBookID.Name = "TxtBorrowedBookID";
            TxtBorrowedBookID.PlaceholderText = "  Borrowed Book ID";
            TxtBorrowedBookID.ReadOnly = true;
            TxtBorrowedBookID.Size = new Size(262, 51);
            TxtBorrowedBookID.TabIndex = 1;
            // 
            // panel13
            // 
            panel13.BackColor = Color.FromArgb(37, 103, 30);
            panel13.Location = new Point(58, 75);
            panel13.Name = "panel13";
            panel13.Size = new Size(262, 3);
            panel13.TabIndex = 89;
            // 
            // TxtRenewedCount
            // 
            TxtRenewedCount.BackColor = Color.White;
            TxtRenewedCount.BorderStyle = BorderStyle.FixedSingle;
            TxtRenewedCount.Location = new Point(352, 181);
            TxtRenewedCount.Margin = new Padding(4, 5, 4, 5);
            TxtRenewedCount.Name = "TxtRenewedCount";
            TxtRenewedCount.PlaceholderText = "  Renewed Count";
            TxtRenewedCount.Size = new Size(427, 51);
            TxtRenewedCount.TabIndex = 5;
            // 
            // panel12
            // 
            panel12.BackColor = Color.FromArgb(37, 103, 30);
            panel12.Location = new Point(352, 229);
            panel12.Name = "panel12";
            panel12.Size = new Size(427, 3);
            panel12.TabIndex = 91;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.Transparent;
            label6.FlatStyle = FlatStyle.Flat;
            label6.Font = new Font("Suwannaphum", 13F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.FromArgb(37, 103, 30);
            label6.Location = new Point(801, 25);
            label6.Name = "label6";
            label6.Size = new Size(98, 40);
            label6.TabIndex = 92;
            label6.Text = "Status:";
            // 
            // rdbReturned
            // 
            rdbReturned.AutoSize = true;
            rdbReturned.Font = new Font("Suwannaphum", 13F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rdbReturned.ForeColor = SystemColors.WindowFrame;
            rdbReturned.Location = new Point(817, 75);
            rdbReturned.Name = "rdbReturned";
            rdbReturned.Size = new Size(154, 44);
            rdbReturned.TabIndex = 93;
            rdbReturned.TabStop = true;
            rdbReturned.Text = "Returned";
            rdbReturned.UseVisualStyleBackColor = true;
            // 
            // rdbNotReturned
            // 
            rdbNotReturned.AutoSize = true;
            rdbNotReturned.Font = new Font("Suwannaphum", 13F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rdbNotReturned.ForeColor = SystemColors.WindowFrame;
            rdbNotReturned.Location = new Point(817, 134);
            rdbNotReturned.Name = "rdbNotReturned";
            rdbNotReturned.Size = new Size(206, 44);
            rdbNotReturned.TabIndex = 94;
            rdbNotReturned.TabStop = true;
            rdbNotReturned.Text = "Not Returned";
            rdbNotReturned.UseVisualStyleBackColor = true;
            // 
            // panel10
            // 
            panel10.BackColor = Color.White;
            panel10.BorderStyle = BorderStyle.FixedSingle;
            panel10.Controls.Add(rdbNotReturned);
            panel10.Controls.Add(rdbReturned);
            panel10.Controls.Add(label6);
            panel10.Controls.Add(panel12);
            panel10.Controls.Add(TxtRenewedCount);
            panel10.Controls.Add(panel13);
            panel10.Controls.Add(TxtBorrowedBookID);
            panel10.Controls.Add(label7);
            panel10.Controls.Add(DtpLastRenewDate);
            panel10.Controls.Add(panel14);
            panel10.Controls.Add(label8);
            panel10.Controls.Add(DtpDueDate);
            panel10.Controls.Add(panel15);
            panel10.Controls.Add(label9);
            panel10.Controls.Add(panel16);
            panel10.Controls.Add(DtpBorrowedDate);
            panel10.Controls.Add(panel17);
            panel10.Controls.Add(TxtBarcode);
            panel10.Controls.Add(panel18);
            panel10.Controls.Add(TxtMemberID);
            panel10.Controls.Add(PBoxCoverBook);
            panel10.Controls.Add(panel19);
            panel10.Controls.Add(TxtStudentID);
            panel10.Location = new Point(15, 515);
            panel10.Margin = new Padding(4, 5, 4, 5);
            panel10.Name = "panel10";
            panel10.Size = new Size(1288, 337);
            panel10.TabIndex = 94;
            // 
            // PBoxCoverBook
            // 
            PBoxCoverBook.BackColor = Color.White;
            PBoxCoverBook.BackgroundImage = (Image)resources.GetObject("PBoxCoverBook.BackgroundImage");
            PBoxCoverBook.BackgroundImageLayout = ImageLayout.Center;
            PBoxCoverBook.BorderStyle = BorderStyle.FixedSingle;
            PBoxCoverBook.Location = new Point(1038, 48);
            PBoxCoverBook.Margin = new Padding(4, 5, 4, 5);
            PBoxCoverBook.Name = "PBoxCoverBook";
            PBoxCoverBook.Size = new Size(188, 246);
            PBoxCoverBook.SizeMode = PictureBoxSizeMode.StretchImage;
            PBoxCoverBook.TabIndex = 39;
            PBoxCoverBook.TabStop = false;
            // 
            // BorrowedBooks
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.FromArgb(220, 245, 210);
            Controls.Add(panel10);
            Controls.Add(panel1);
            Font = new Font("Suwannaphum", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ForeColor = Color.White;
            Name = "BorrowedBooks";
            Size = new Size(1320, 869);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)BorrowedBooks_DGV).EndInit();
            panel10.ResumeLayout(false);
            panel10.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)PBoxCoverBook).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private DataGridView BorrowedBooks_DGV;
        private Label label3;
        private FontAwesome.Sharp.IconButton BtnSearch;
        private FontAwesome.Sharp.IconButton BtnDelete;
        private FontAwesome.Sharp.IconButton BtnRefresh;
        private FontAwesome.Sharp.IconButton BtnUpdate;
        private FontAwesome.Sharp.IconButton BtnSave;
        private TextBox TxtStudentID;
        private Panel panel19;
        private TextBox TxtMemberID;
        private Panel panel18;
        private TextBox TxtBarcode;
        private Panel panel17;
        private DateTimePicker DtpBorrowedDate;
        private Panel panel16;
        private Label label9;
        private Panel panel15;
        private DateTimePicker DtpDueDate;
        private Label label8;
        private Panel panel14;
        private DateTimePicker DtpLastRenewDate;
        private Label label7;
        private TextBox TxtBorrowedBookID;
        private Panel panel13;
        private TextBox TxtRenewedCount;
        private Panel panel12;
        private Label label6;
        private RadioButton rdbReturned;
        private RadioButton rdbNotReturned;
        private Panel panel10;
        private PictureBox PBoxCoverBook;
        private FontAwesome.Sharp.IconButton BtnBringData;
    }
}
