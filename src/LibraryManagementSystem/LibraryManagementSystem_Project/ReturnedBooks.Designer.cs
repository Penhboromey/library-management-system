namespace LibraryManagementSystem_Project
{
    partial class ReturnedBooks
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ReturnedBooks));
            panel10 = new Panel();
            panel1 = new Panel();
            TxtFineAmount = new TextBox();
            panel12 = new Panel();
            label9 = new Label();
            TxtLateDay = new TextBox();
            panel17 = new Panel();
            panel13 = new Panel();
            DtpReturnedDate = new DateTimePicker();
            TxtReturnedBookID = new TextBox();
            panel16 = new Panel();
            TxtBorrowedBookID = new TextBox();
            PBoxCoverBook = new PictureBox();
            panel2 = new Panel();
            BtnBringData = new FontAwesome.Sharp.IconButton();
            BtnSearch = new FontAwesome.Sharp.IconButton();
            BtnDelete = new FontAwesome.Sharp.IconButton();
            BtnRefresh = new FontAwesome.Sharp.IconButton();
            BtnUpdate = new FontAwesome.Sharp.IconButton();
            BtnInsert = new FontAwesome.Sharp.IconButton();
            ReturnedBooks_DGV = new DataGridView();
            label3 = new Label();
            panel10.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)PBoxCoverBook).BeginInit();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)ReturnedBooks_DGV).BeginInit();
            SuspendLayout();
            // 
            // panel10
            // 
            panel10.BackColor = Color.White;
            panel10.BorderStyle = BorderStyle.FixedSingle;
            panel10.Controls.Add(panel1);
            panel10.Controls.Add(TxtFineAmount);
            panel10.Controls.Add(panel12);
            panel10.Controls.Add(label9);
            panel10.Controls.Add(TxtLateDay);
            panel10.Controls.Add(panel17);
            panel10.Controls.Add(panel13);
            panel10.Controls.Add(DtpReturnedDate);
            panel10.Controls.Add(TxtReturnedBookID);
            panel10.Controls.Add(panel16);
            panel10.Controls.Add(TxtBorrowedBookID);
            panel10.Controls.Add(PBoxCoverBook);
            panel10.Location = new Point(28, 26);
            panel10.Margin = new Padding(4, 5, 4, 5);
            panel10.Name = "panel10";
            panel10.Size = new Size(1266, 324);
            panel10.TabIndex = 95;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(37, 103, 30);
            panel1.Location = new Point(517, 272);
            panel1.Name = "panel1";
            panel1.Size = new Size(359, 3);
            panel1.TabIndex = 93;
            // 
            // TxtFineAmount
            // 
            TxtFineAmount.BackColor = Color.White;
            TxtFineAmount.BorderStyle = BorderStyle.FixedSingle;
            TxtFineAmount.Location = new Point(517, 224);
            TxtFineAmount.Margin = new Padding(4, 5, 4, 5);
            TxtFineAmount.Name = "TxtFineAmount";
            TxtFineAmount.PlaceholderText = "  Fine Amount";
            TxtFineAmount.Size = new Size(359, 51);
            TxtFineAmount.TabIndex = 5;
            // 
            // panel12
            // 
            panel12.BackColor = Color.FromArgb(37, 103, 30);
            panel12.Location = new Point(103, 272);
            panel12.Name = "panel12";
            panel12.Size = new Size(368, 3);
            panel12.TabIndex = 91;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.BackColor = Color.Transparent;
            label9.FlatStyle = FlatStyle.Flat;
            label9.Font = new Font("Suwannaphum", 13F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label9.ForeColor = Color.FromArgb(37, 103, 30);
            label9.Location = new Point(103, 140);
            label9.Name = "label9";
            label9.Size = new Size(196, 40);
            label9.TabIndex = 78;
            label9.Text = "Returned Date:";
            // 
            // TxtLateDay
            // 
            TxtLateDay.BackColor = Color.White;
            TxtLateDay.BorderStyle = BorderStyle.FixedSingle;
            TxtLateDay.Location = new Point(103, 224);
            TxtLateDay.Margin = new Padding(4, 5, 4, 5);
            TxtLateDay.Name = "TxtLateDay";
            TxtLateDay.PlaceholderText = "  Late Day";
            TxtLateDay.Size = new Size(368, 51);
            TxtLateDay.TabIndex = 4;
            // 
            // panel17
            // 
            panel17.BackColor = Color.FromArgb(37, 103, 30);
            panel17.Location = new Point(334, 184);
            panel17.Name = "panel17";
            panel17.Size = new Size(542, 3);
            panel17.TabIndex = 77;
            // 
            // panel13
            // 
            panel13.BackColor = Color.FromArgb(37, 103, 30);
            panel13.Location = new Point(103, 86);
            panel13.Name = "panel13";
            panel13.Size = new Size(368, 3);
            panel13.TabIndex = 89;
            // 
            // DtpReturnedDate
            // 
            DtpReturnedDate.CalendarMonthBackground = Color.FromArgb(220, 245, 210);
            DtpReturnedDate.CalendarTitleBackColor = Color.FromArgb(220, 245, 210);
            DtpReturnedDate.Format = DateTimePickerFormat.Short;
            DtpReturnedDate.Location = new Point(334, 133);
            DtpReturnedDate.Name = "DtpReturnedDate";
            DtpReturnedDate.Size = new Size(542, 51);
            DtpReturnedDate.TabIndex = 76;
            // 
            // TxtReturnedBookID
            // 
            TxtReturnedBookID.BackColor = Color.White;
            TxtReturnedBookID.BorderStyle = BorderStyle.FixedSingle;
            TxtReturnedBookID.Location = new Point(103, 36);
            TxtReturnedBookID.Margin = new Padding(4, 5, 4, 5);
            TxtReturnedBookID.Name = "TxtReturnedBookID";
            TxtReturnedBookID.PlaceholderText = "  Returned Book ID";
            TxtReturnedBookID.Size = new Size(368, 51);
            TxtReturnedBookID.TabIndex = 1;
            // 
            // panel16
            // 
            panel16.BackColor = Color.FromArgb(37, 103, 30);
            panel16.Location = new Point(517, 86);
            panel16.Name = "panel16";
            panel16.Size = new Size(359, 3);
            panel16.TabIndex = 45;
            // 
            // TxtBorrowedBookID
            // 
            TxtBorrowedBookID.BackColor = Color.White;
            TxtBorrowedBookID.BorderStyle = BorderStyle.FixedSingle;
            TxtBorrowedBookID.Location = new Point(517, 36);
            TxtBorrowedBookID.Margin = new Padding(4, 5, 4, 5);
            TxtBorrowedBookID.Name = "TxtBorrowedBookID";
            TxtBorrowedBookID.PlaceholderText = "  Borrowed Book ID";
            TxtBorrowedBookID.Size = new Size(359, 51);
            TxtBorrowedBookID.TabIndex = 2;
            // 
            // PBoxCoverBook
            // 
            PBoxCoverBook.BackColor = Color.White;
            PBoxCoverBook.BackgroundImage = (Image)resources.GetObject("PBoxCoverBook.BackgroundImage");
            PBoxCoverBook.BackgroundImageLayout = ImageLayout.Center;
            PBoxCoverBook.BorderStyle = BorderStyle.FixedSingle;
            PBoxCoverBook.Location = new Point(951, 36);
            PBoxCoverBook.Margin = new Padding(4, 5, 4, 5);
            PBoxCoverBook.Name = "PBoxCoverBook";
            PBoxCoverBook.Size = new Size(188, 239);
            PBoxCoverBook.SizeMode = PictureBoxSizeMode.StretchImage;
            PBoxCoverBook.TabIndex = 39;
            PBoxCoverBook.TabStop = false;
            // 
            // panel2
            // 
            panel2.BackColor = Color.White;
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Controls.Add(BtnBringData);
            panel2.Controls.Add(BtnSearch);
            panel2.Controls.Add(BtnDelete);
            panel2.Controls.Add(BtnRefresh);
            panel2.Controls.Add(BtnUpdate);
            panel2.Controls.Add(BtnInsert);
            panel2.Controls.Add(ReturnedBooks_DGV);
            panel2.Controls.Add(label3);
            panel2.Location = new Point(28, 372);
            panel2.Margin = new Padding(4, 5, 4, 5);
            panel2.Name = "panel2";
            panel2.Size = new Size(1266, 480);
            panel2.TabIndex = 96;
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
            BtnBringData.Location = new Point(1052, 25);
            BtnBringData.Margin = new Padding(4, 5, 4, 5);
            BtnBringData.Name = "BtnBringData";
            BtnBringData.Size = new Size(41, 45);
            BtnBringData.TabIndex = 87;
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
            BtnSearch.Location = new Point(1101, 25);
            BtnSearch.Margin = new Padding(4, 5, 4, 5);
            BtnSearch.Name = "BtnSearch";
            BtnSearch.Size = new Size(41, 45);
            BtnSearch.TabIndex = 86;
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
            BtnDelete.Location = new Point(1199, 25);
            BtnDelete.Margin = new Padding(4, 5, 4, 5);
            BtnDelete.Name = "BtnDelete";
            BtnDelete.Size = new Size(41, 45);
            BtnDelete.TabIndex = 85;
            BtnDelete.UseVisualStyleBackColor = true;
            BtnDelete.Click += BtnDelete_Click;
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
            BtnRefresh.Location = new Point(1150, 25);
            BtnRefresh.Margin = new Padding(4, 5, 4, 5);
            BtnRefresh.Name = "BtnRefresh";
            BtnRefresh.Size = new Size(41, 45);
            BtnRefresh.TabIndex = 84;
            BtnRefresh.UseVisualStyleBackColor = true;
            BtnRefresh.Click += BtnRefresh_Click;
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
            BtnUpdate.Location = new Point(1003, 25);
            BtnUpdate.Margin = new Padding(4, 5, 4, 5);
            BtnUpdate.Name = "BtnUpdate";
            BtnUpdate.Size = new Size(41, 45);
            BtnUpdate.TabIndex = 83;
            BtnUpdate.UseVisualStyleBackColor = true;
            BtnUpdate.Click += BtnUpdate_Click;
            // 
            // BtnInsert
            // 
            BtnInsert.FlatAppearance.BorderSize = 0;
            BtnInsert.FlatStyle = FlatStyle.Flat;
            BtnInsert.ForeColor = Color.FromArgb(188, 217, 162);
            BtnInsert.IconChar = FontAwesome.Sharp.IconChar.Save;
            BtnInsert.IconColor = Color.FromArgb(37, 103, 30);
            BtnInsert.IconFont = FontAwesome.Sharp.IconFont.Solid;
            BtnInsert.IconSize = 45;
            BtnInsert.Location = new Point(954, 25);
            BtnInsert.Margin = new Padding(4, 5, 4, 5);
            BtnInsert.Name = "BtnInsert";
            BtnInsert.Size = new Size(41, 45);
            BtnInsert.TabIndex = 82;
            BtnInsert.UseVisualStyleBackColor = true;
            BtnInsert.Click += BtnInsert_Click;
            // 
            // ReturnedBooks_DGV
            // 
            ReturnedBooks_DGV.AllowUserToAddRows = false;
            ReturnedBooks_DGV.AllowUserToResizeColumns = false;
            ReturnedBooks_DGV.AllowUserToResizeRows = false;
            ReturnedBooks_DGV.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            ReturnedBooks_DGV.BackgroundColor = Color.FromArgb(188, 217, 162);
            ReturnedBooks_DGV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            ReturnedBooks_DGV.GridColor = Color.FromArgb(37, 103, 30);
            ReturnedBooks_DGV.Location = new Point(21, 71);
            ReturnedBooks_DGV.Margin = new Padding(4, 5, 4, 5);
            ReturnedBooks_DGV.Name = "ReturnedBooks_DGV";
            ReturnedBooks_DGV.ReadOnly = true;
            ReturnedBooks_DGV.RowHeadersVisible = false;
            ReturnedBooks_DGV.RowHeadersWidth = 62;
            ReturnedBooks_DGV.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            ReturnedBooks_DGV.Size = new Size(1223, 385);
            ReturnedBooks_DGV.TabIndex = 39;
            ReturnedBooks_DGV.CellClick += ReturnedBooks_DGV_CellClick;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Suwannaphum", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.FromArgb(37, 103, 30);
            label3.Location = new Point(21, 14);
            label3.Margin = new Padding(4, 5, 4, 5);
            label3.Name = "label3";
            label3.Size = new Size(233, 42);
            label3.TabIndex = 38;
            label3.Text = "Returned Books";
            // 
            // ReturnedBooks
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.FromArgb(220, 245, 210);
            Controls.Add(panel2);
            Controls.Add(panel10);
            Font = new Font("Suwannaphum", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Name = "ReturnedBooks";
            Size = new Size(1320, 869);
            panel10.ResumeLayout(false);
            panel10.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)PBoxCoverBook).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)ReturnedBooks_DGV).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel10;
        private Panel panel12;
        private TextBox TxtLateDay;
        private Panel panel13;
        private TextBox TxtReturnedBookID;
        private Label label9;
        private Panel panel16;
        private DateTimePicker DtpReturnedDate;
        private Panel panel17;
        private TextBox TxtBorrowedBookID;
        private PictureBox PBoxCoverBook;
        private Panel panel1;
        private TextBox TxtFineAmount;
        private Panel panel2;
        private DataGridView ReturnedBooks_DGV;
        private Label label3;
        private FontAwesome.Sharp.IconButton BtnBringData;
        private FontAwesome.Sharp.IconButton BtnSearch;
        private FontAwesome.Sharp.IconButton BtnDelete;
        private FontAwesome.Sharp.IconButton BtnRefresh;
        private FontAwesome.Sharp.IconButton BtnUpdate;
        private FontAwesome.Sharp.IconButton BtnInsert;
    }
}
