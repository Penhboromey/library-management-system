namespace LibraryManagementSystem_Project
{
    partial class BorrowedBooksReport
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BorrowedBooksReport));
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            panel1 = new Panel();
            BtnReset = new FontAwesome.Sharp.IconButton();
            BtnSearch = new FontAwesome.Sharp.IconButton();
            panel6 = new Panel();
            panel2 = new Panel();
            CmbStatus = new ComboBox();
            label2 = new Label();
            TxtSearch = new TextBox();
            label3 = new Label();
            radioMember = new RadioButton();
            radioStudent = new RadioButton();
            label6 = new Label();
            panel3 = new Panel();
            BtnPrint = new Button();
            BtnExcelExport = new Button();
            BtnPDFExport = new Button();
            lblRecordCount = new Label();
            label1 = new Label();
            BorrowedBookReport_DGV = new DataGridView();
            panel1.SuspendLayout();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)BorrowedBookReport_DGV).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(BtnReset);
            panel1.Controls.Add(BtnSearch);
            panel1.Controls.Add(panel6);
            panel1.Controls.Add(panel2);
            panel1.Controls.Add(CmbStatus);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(TxtSearch);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(radioMember);
            panel1.Controls.Add(radioStudent);
            panel1.Controls.Add(label6);
            panel1.Location = new Point(13, 15);
            panel1.Margin = new Padding(4, 5, 4, 5);
            panel1.Name = "panel1";
            panel1.Size = new Size(1292, 120);
            panel1.TabIndex = 2;
            // 
            // BtnReset
            // 
            BtnReset.FlatAppearance.BorderSize = 0;
            BtnReset.FlatStyle = FlatStyle.Flat;
            BtnReset.ForeColor = Color.FromArgb(188, 217, 162);
            BtnReset.IconChar = FontAwesome.Sharp.IconChar.Refresh;
            BtnReset.IconColor = Color.FromArgb(37, 103, 30);
            BtnReset.IconFont = FontAwesome.Sharp.IconFont.Solid;
            BtnReset.IconSize = 50;
            BtnReset.Location = new Point(1228, 56);
            BtnReset.Margin = new Padding(4, 5, 4, 5);
            BtnReset.Name = "BtnReset";
            BtnReset.Size = new Size(41, 45);
            BtnReset.TabIndex = 79;
            BtnReset.UseVisualStyleBackColor = true;
            BtnReset.Click += BtnReset_Click;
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
            BtnSearch.Location = new Point(1179, 54);
            BtnSearch.Margin = new Padding(4, 5, 4, 5);
            BtnSearch.Name = "BtnSearch";
            BtnSearch.Size = new Size(41, 45);
            BtnSearch.TabIndex = 81;
            BtnSearch.UseVisualStyleBackColor = true;
            BtnSearch.Click += BtnSearch_Click;
            // 
            // panel6
            // 
            panel6.BackColor = Color.FromArgb(37, 103, 30);
            panel6.Location = new Point(501, 98);
            panel6.Name = "panel6";
            panel6.Size = new Size(250, 3);
            panel6.TabIndex = 83;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(37, 103, 30);
            panel2.Location = new Point(774, 100);
            panel2.Name = "panel2";
            panel2.Size = new Size(398, 3);
            panel2.TabIndex = 79;
            // 
            // CmbStatus
            // 
            CmbStatus.Font = new Font("Suwannaphum", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            CmbStatus.FormattingEnabled = true;
            CmbStatus.Items.AddRange(new object[] { "All", "Returned", "Not Returned" });
            CmbStatus.Location = new Point(501, 51);
            CmbStatus.Name = "CmbStatus";
            CmbStatus.Size = new Size(250, 50);
            CmbStatus.TabIndex = 82;
            CmbStatus.SelectedIndexChanged += CmbStatus_SelectedIndexChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.FlatStyle = FlatStyle.Flat;
            label2.Font = new Font("Suwannaphum", 13F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(37, 103, 30);
            label2.Location = new Point(398, 56);
            label2.Name = "label2";
            label2.Size = new Size(101, 40);
            label2.TabIndex = 84;
            label2.Text = "Status:";
            // 
            // TxtSearch
            // 
            TxtSearch.BackColor = Color.White;
            TxtSearch.BorderStyle = BorderStyle.FixedSingle;
            TxtSearch.Location = new Point(773, 51);
            TxtSearch.Margin = new Padding(4, 5, 4, 5);
            TxtSearch.Name = "TxtSearch";
            TxtSearch.PlaceholderText = "  Search";
            TxtSearch.Size = new Size(398, 51);
            TxtSearch.TabIndex = 78;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Suwannaphum", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.FromArgb(37, 103, 30);
            label3.Location = new Point(16, 6);
            label3.Margin = new Padding(4, 5, 4, 5);
            label3.Name = "label3";
            label3.Size = new Size(326, 42);
            label3.TabIndex = 38;
            label3.Text = "Borrowed Book Report";
            // 
            // radioMember
            // 
            radioMember.AutoSize = true;
            radioMember.Location = new Point(257, 56);
            radioMember.Name = "radioMember";
            radioMember.Size = new Size(135, 41);
            radioMember.TabIndex = 9;
            radioMember.TabStop = true;
            radioMember.Text = "Member";
            radioMember.UseVisualStyleBackColor = true;
            radioMember.CheckedChanged += radioMember_CheckedChanged;
            // 
            // radioStudent
            // 
            radioStudent.AutoSize = true;
            radioStudent.Location = new Point(120, 56);
            radioStudent.Name = "radioStudent";
            radioStudent.Size = new Size(131, 41);
            radioStudent.TabIndex = 8;
            radioStudent.TabStop = true;
            radioStudent.Text = "Student";
            radioStudent.UseVisualStyleBackColor = true;
            radioStudent.CheckedChanged += radioStudent_CheckedChanged;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.Transparent;
            label6.FlatStyle = FlatStyle.Flat;
            label6.Font = new Font("Suwannaphum", 13F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.FromArgb(37, 103, 30);
            label6.Location = new Point(16, 58);
            label6.Name = "label6";
            label6.Size = new Size(98, 40);
            label6.TabIndex = 98;
            label6.Text = "Select:";
            // 
            // panel3
            // 
            panel3.BackColor = Color.White;
            panel3.BorderStyle = BorderStyle.FixedSingle;
            panel3.Controls.Add(BtnPrint);
            panel3.Controls.Add(BtnExcelExport);
            panel3.Controls.Add(BtnPDFExport);
            panel3.Controls.Add(lblRecordCount);
            panel3.Controls.Add(label1);
            panel3.Controls.Add(BorrowedBookReport_DGV);
            panel3.Location = new Point(13, 146);
            panel3.Margin = new Padding(4, 5, 4, 5);
            panel3.Name = "panel3";
            panel3.Size = new Size(1292, 708);
            panel3.TabIndex = 97;
            // 
            // BtnPrint
            // 
            BtnPrint.BackColor = Color.FromArgb(188, 217, 162);
            BtnPrint.FlatAppearance.BorderSize = 0;
            BtnPrint.FlatStyle = FlatStyle.Flat;
            BtnPrint.Font = new Font("Suwannaphum", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnPrint.ForeColor = Color.FromArgb(37, 103, 30);
            BtnPrint.Image = (Image)resources.GetObject("BtnPrint.Image");
            BtnPrint.ImageAlign = ContentAlignment.MiddleLeft;
            BtnPrint.Location = new Point(537, 648);
            BtnPrint.Margin = new Padding(4, 5, 4, 5);
            BtnPrint.Name = "BtnPrint";
            BtnPrint.Size = new Size(169, 50);
            BtnPrint.TabIndex = 112;
            BtnPrint.Text = "PRINT";
            BtnPrint.TextAlign = ContentAlignment.MiddleRight;
            BtnPrint.UseVisualStyleBackColor = false;
            BtnPrint.Click += BtnPrint_Click;
            // 
            // BtnExcelExport
            // 
            BtnExcelExport.BackColor = Color.FromArgb(188, 217, 162);
            BtnExcelExport.FlatAppearance.BorderSize = 0;
            BtnExcelExport.FlatStyle = FlatStyle.Flat;
            BtnExcelExport.Font = new Font("Suwannaphum", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnExcelExport.ForeColor = Color.FromArgb(37, 103, 30);
            BtnExcelExport.Image = (Image)resources.GetObject("BtnExcelExport.Image");
            BtnExcelExport.ImageAlign = ContentAlignment.MiddleLeft;
            BtnExcelExport.Location = new Point(980, 648);
            BtnExcelExport.Margin = new Padding(4, 5, 4, 5);
            BtnExcelExport.Name = "BtnExcelExport";
            BtnExcelExport.Size = new Size(292, 50);
            BtnExcelExport.TabIndex = 111;
            BtnExcelExport.Text = "EXPORT EXCEL";
            BtnExcelExport.TextAlign = ContentAlignment.MiddleRight;
            BtnExcelExport.UseVisualStyleBackColor = false;
            BtnExcelExport.Click += BtnExcelExport_Click;
            // 
            // BtnPDFExport
            // 
            BtnPDFExport.BackColor = Color.FromArgb(188, 217, 162);
            BtnPDFExport.FlatAppearance.BorderSize = 0;
            BtnPDFExport.FlatStyle = FlatStyle.Flat;
            BtnPDFExport.Font = new Font("Suwannaphum", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnPDFExport.ForeColor = Color.FromArgb(37, 103, 30);
            BtnPDFExport.Image = (Image)resources.GetObject("BtnPDFExport.Image");
            BtnPDFExport.ImageAlign = ContentAlignment.MiddleLeft;
            BtnPDFExport.Location = new Point(714, 648);
            BtnPDFExport.Margin = new Padding(4, 5, 4, 5);
            BtnPDFExport.Name = "BtnPDFExport";
            BtnPDFExport.Size = new Size(258, 50);
            BtnPDFExport.TabIndex = 110;
            BtnPDFExport.Text = "EXPORT PDF";
            BtnPDFExport.TextAlign = ContentAlignment.MiddleRight;
            BtnPDFExport.UseVisualStyleBackColor = false;
            BtnPDFExport.Click += BtnPDFExport_Click;
            // 
            // lblRecordCount
            // 
            lblRecordCount.AutoSize = true;
            lblRecordCount.BackColor = Color.Transparent;
            lblRecordCount.FlatStyle = FlatStyle.Flat;
            lblRecordCount.Font = new Font("Suwannaphum", 13F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblRecordCount.ForeColor = Color.FromArgb(37, 103, 30);
            lblRecordCount.Location = new Point(204, 658);
            lblRecordCount.Name = "lblRecordCount";
            lblRecordCount.Size = new Size(32, 40);
            lblRecordCount.TabIndex = 109;
            lblRecordCount.Text = "0";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.FlatStyle = FlatStyle.Flat;
            label1.Font = new Font("Suwannaphum", 13F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(37, 103, 30);
            label1.Location = new Point(14, 658);
            label1.Name = "label1";
            label1.Size = new Size(184, 40);
            label1.TabIndex = 108;
            label1.Text = "Total Record:";
            // 
            // BorrowedBookReport_DGV
            // 
            BorrowedBookReport_DGV.AllowUserToAddRows = false;
            BorrowedBookReport_DGV.AllowUserToResizeColumns = false;
            BorrowedBookReport_DGV.AllowUserToResizeRows = false;
            BorrowedBookReport_DGV.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            BorrowedBookReport_DGV.BackgroundColor = Color.FromArgb(188, 217, 162);
            BorrowedBookReport_DGV.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(37, 103, 30);
            dataGridViewCellStyle1.Font = new Font("Suwannaphum", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(37, 103, 30);
            dataGridViewCellStyle1.SelectionForeColor = Color.White;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            BorrowedBookReport_DGV.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            BorrowedBookReport_DGV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(188, 217, 162);
            dataGridViewCellStyle2.Font = new Font("Suwannaphum", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(37, 103, 30);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            BorrowedBookReport_DGV.DefaultCellStyle = dataGridViewCellStyle2;
            BorrowedBookReport_DGV.GridColor = Color.FromArgb(188, 217, 162);
            BorrowedBookReport_DGV.Location = new Point(4, 5);
            BorrowedBookReport_DGV.Margin = new Padding(4, 5, 4, 5);
            BorrowedBookReport_DGV.Name = "BorrowedBookReport_DGV";
            BorrowedBookReport_DGV.ReadOnly = true;
            BorrowedBookReport_DGV.RowHeadersVisible = false;
            BorrowedBookReport_DGV.RowHeadersWidth = 62;
            BorrowedBookReport_DGV.ScrollBars = ScrollBars.Horizontal;
            BorrowedBookReport_DGV.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            BorrowedBookReport_DGV.Size = new Size(1282, 635);
            BorrowedBookReport_DGV.TabIndex = 39;
            // 
            // BorrowedBooksReport
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.FromArgb(220, 245, 210);
            Controls.Add(panel3);
            Controls.Add(panel1);
            Font = new Font("Suwannaphum", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ForeColor = Color.FromArgb(37, 103, 30);
            Margin = new Padding(4);
            Name = "BorrowedBooksReport";
            Size = new Size(1320, 869);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)BorrowedBookReport_DGV).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label3;
        private Label label6;
        private RadioButton radioMember;
        private RadioButton radioStudent;
        private Panel panel2;
        private TextBox TxtSearch;
        private Panel panel6;
        private ComboBox CmbStatus;
        private Label label2;
        private FontAwesome.Sharp.IconButton BtnSearch;
        private FontAwesome.Sharp.IconButton BtnReset;
        private Panel panel3;
        private DataGridView BorrowedBookReport_DGV;
        private Button BtnPrint;
        private Button BtnExcelExport;
        private Button BtnPDFExport;
        private Label lblRecordCount;
        private Label label1;
    }
}
