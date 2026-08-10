namespace LibraryManagementSystem_Project
{
    partial class MainForm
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            flowLayoutPanel1 = new FlowLayoutPanel();
            panel2 = new Panel();
            lblTitle = new Label();
            BtnClose = new FontAwesome.Sharp.IconButton();
            returnReportUC1 = new ReturnedBooksReport();
            dashboard1 = new Dashboard();
            panel1 = new Panel();
            BtnLibrarians = new Button();
            BtnMembers = new Button();
            lblWelcome = new Label();
            BtnStudents = new Button();
            BtnReturned = new Button();
            BtnBorrowed = new Button();
            BtnAddBooks = new Button();
            BtnDashboard = new Button();
            PbLibrary = new PictureBox();
            panel3 = new Panel();
            lblLogout = new Label();
            BtnLogout = new FontAwesome.Sharp.IconButton();
            addBooks1 = new AddBooks();
            borrowedBooks1 = new BorrowedBooks();
            returnedBooks1 = new ReturnedBooks();
            members1 = new Members();
            students1 = new Students();
            librarians1 = new Librarians();
            borrowReportUC1 = new BorrowedBooksReport();
            flowLayoutPanel1.SuspendLayout();
            panel2.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)PbLibrary).BeginInit();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.BackColor = Color.FromArgb(37, 103, 30);
            flowLayoutPanel1.Controls.Add(panel2);
            flowLayoutPanel1.Controls.Add(BtnClose);
            flowLayoutPanel1.Dock = DockStyle.Top;
            flowLayoutPanel1.Location = new Point(0, 0);
            flowLayoutPanel1.Margin = new Padding(4, 5, 4, 5);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(1650, 50);
            flowLayoutPanel1.TabIndex = 23;
            // 
            // panel2
            // 
            panel2.Controls.Add(lblTitle);
            panel2.Location = new Point(4, 5);
            panel2.Margin = new Padding(4, 5, 4, 5);
            panel2.Name = "panel2";
            panel2.Size = new Size(1588, 45);
            panel2.TabIndex = 25;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Suwannaphum", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.FromArgb(188, 217, 162);
            lblTitle.Location = new Point(0, -1);
            lblTitle.Margin = new Padding(4, 5, 4, 5);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(593, 42);
            lblTitle.TabIndex = 2;
            lblTitle.Text = "Library Management System | Main Form";
            // 
            // BtnClose
            // 
            BtnClose.FlatAppearance.BorderSize = 0;
            BtnClose.FlatStyle = FlatStyle.Flat;
            BtnClose.ForeColor = Color.FromArgb(188, 217, 162);
            BtnClose.IconChar = FontAwesome.Sharp.IconChar.X;
            BtnClose.IconColor = Color.FromArgb(188, 217, 162);
            BtnClose.IconFont = FontAwesome.Sharp.IconFont.Solid;
            BtnClose.IconSize = 40;
            BtnClose.Location = new Point(1600, 5);
            BtnClose.Margin = new Padding(4, 5, 4, 5);
            BtnClose.Name = "BtnClose";
            BtnClose.Size = new Size(41, 45);
            BtnClose.TabIndex = 1;
            BtnClose.UseVisualStyleBackColor = true;
            BtnClose.Click += BtnClose_Click;
            // 
            // returnReportUC1
            // 
            returnReportUC1.BackColor = Color.FromArgb(220, 245, 210);
            returnReportUC1.Font = new Font("Suwannaphum", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            returnReportUC1.ForeColor = Color.FromArgb(37, 103, 30);
            returnReportUC1.Location = new Point(326, 50);
            returnReportUC1.Name = "returnReportUC1";
            returnReportUC1.Size = new Size(1327, 886);
            returnReportUC1.TabIndex = 3;
            returnReportUC1.Visible = false;
            // 
            // dashboard1
            // 
            dashboard1.BackColor = Color.FromArgb(220, 245, 210);
            dashboard1.Font = new Font("Suwannaphum", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dashboard1.ForeColor = Color.White;
            dashboard1.Location = new Point(329, 52);
            dashboard1.Margin = new Padding(6, 8, 6, 8);
            dashboard1.Name = "dashboard1";
            dashboard1.Size = new Size(1320, 869);
            dashboard1.TabIndex = 25;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(37, 103, 30);
            panel1.Controls.Add(BtnLibrarians);
            panel1.Controls.Add(BtnMembers);
            panel1.Controls.Add(lblWelcome);
            panel1.Controls.Add(BtnStudents);
            panel1.Controls.Add(BtnReturned);
            panel1.Controls.Add(BtnBorrowed);
            panel1.Controls.Add(BtnAddBooks);
            panel1.Controls.Add(BtnDashboard);
            panel1.Controls.Add(PbLibrary);
            panel1.Controls.Add(panel3);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 50);
            panel1.Margin = new Padding(4, 5, 4, 5);
            panel1.Name = "panel1";
            panel1.Size = new Size(329, 873);
            panel1.TabIndex = 24;
            // 
            // BtnLibrarians
            // 
            BtnLibrarians.FlatAppearance.BorderSize = 0;
            BtnLibrarians.FlatStyle = FlatStyle.Flat;
            BtnLibrarians.Font = new Font("Suwannaphum", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnLibrarians.ForeColor = Color.FromArgb(188, 217, 162);
            BtnLibrarians.Image = (Image)resources.GetObject("BtnLibrarians.Image");
            BtnLibrarians.ImageAlign = ContentAlignment.MiddleLeft;
            BtnLibrarians.Location = new Point(13, 689);
            BtnLibrarians.Margin = new Padding(4, 5, 4, 5);
            BtnLibrarians.Name = "BtnLibrarians";
            BtnLibrarians.Size = new Size(300, 69);
            BtnLibrarians.TabIndex = 41;
            BtnLibrarians.Text = "Librarians";
            BtnLibrarians.UseVisualStyleBackColor = true;
            BtnLibrarians.Click += BtnLibrarians_Click;
            // 
            // BtnMembers
            // 
            BtnMembers.FlatAppearance.BorderSize = 0;
            BtnMembers.FlatStyle = FlatStyle.Flat;
            BtnMembers.Font = new Font("Suwannaphum", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnMembers.ForeColor = Color.FromArgb(188, 217, 162);
            BtnMembers.Image = (Image)resources.GetObject("BtnMembers.Image");
            BtnMembers.ImageAlign = ContentAlignment.MiddleLeft;
            BtnMembers.Location = new Point(13, 614);
            BtnMembers.Margin = new Padding(4, 5, 4, 5);
            BtnMembers.Name = "BtnMembers";
            BtnMembers.Size = new Size(300, 69);
            BtnMembers.TabIndex = 40;
            BtnMembers.Text = "Members";
            BtnMembers.UseVisualStyleBackColor = true;
            BtnMembers.Click += BtnMembers_Click;
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Suwannaphum", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblWelcome.ForeColor = Color.FromArgb(188, 217, 162);
            lblWelcome.Location = new Point(84, 5);
            lblWelcome.Margin = new Padding(4, 5, 4, 5);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(151, 42);
            lblWelcome.TabIndex = 34;
            lblWelcome.Text = "Welcome!";
            // 
            // BtnStudents
            // 
            BtnStudents.FlatAppearance.BorderSize = 0;
            BtnStudents.FlatStyle = FlatStyle.Flat;
            BtnStudents.Font = new Font("Suwannaphum", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnStudents.ForeColor = Color.FromArgb(188, 217, 162);
            BtnStudents.Image = (Image)resources.GetObject("BtnStudents.Image");
            BtnStudents.ImageAlign = ContentAlignment.MiddleLeft;
            BtnStudents.Location = new Point(13, 539);
            BtnStudents.Margin = new Padding(4, 5, 4, 5);
            BtnStudents.Name = "BtnStudents";
            BtnStudents.Size = new Size(300, 69);
            BtnStudents.TabIndex = 39;
            BtnStudents.Text = "Students";
            BtnStudents.UseVisualStyleBackColor = true;
            BtnStudents.Click += BtnStudents_Click;
            // 
            // BtnReturned
            // 
            BtnReturned.FlatAppearance.BorderSize = 0;
            BtnReturned.FlatStyle = FlatStyle.Flat;
            BtnReturned.Font = new Font("Suwannaphum", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnReturned.ForeColor = Color.FromArgb(188, 217, 162);
            BtnReturned.Image = (Image)resources.GetObject("BtnReturned.Image");
            BtnReturned.ImageAlign = ContentAlignment.MiddleLeft;
            BtnReturned.Location = new Point(13, 464);
            BtnReturned.Margin = new Padding(4, 5, 4, 5);
            BtnReturned.Name = "BtnReturned";
            BtnReturned.Size = new Size(300, 69);
            BtnReturned.TabIndex = 38;
            BtnReturned.Text = "Returned";
            BtnReturned.UseVisualStyleBackColor = true;
            BtnReturned.Click += BtnReturned_Click;
            // 
            // BtnBorrowed
            // 
            BtnBorrowed.FlatAppearance.BorderSize = 0;
            BtnBorrowed.FlatStyle = FlatStyle.Flat;
            BtnBorrowed.Font = new Font("Suwannaphum", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnBorrowed.ForeColor = Color.FromArgb(188, 217, 162);
            BtnBorrowed.Image = (Image)resources.GetObject("BtnBorrowed.Image");
            BtnBorrowed.ImageAlign = ContentAlignment.MiddleLeft;
            BtnBorrowed.Location = new Point(13, 389);
            BtnBorrowed.Margin = new Padding(4, 5, 4, 5);
            BtnBorrowed.Name = "BtnBorrowed";
            BtnBorrowed.Size = new Size(300, 69);
            BtnBorrowed.TabIndex = 37;
            BtnBorrowed.Text = "Borrowed";
            BtnBorrowed.UseVisualStyleBackColor = true;
            BtnBorrowed.Click += BtnBorrowed_Click;
            // 
            // BtnAddBooks
            // 
            BtnAddBooks.FlatAppearance.BorderSize = 0;
            BtnAddBooks.FlatStyle = FlatStyle.Flat;
            BtnAddBooks.Font = new Font("Suwannaphum", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnAddBooks.ForeColor = Color.FromArgb(188, 217, 162);
            BtnAddBooks.Image = (Image)resources.GetObject("BtnAddBooks.Image");
            BtnAddBooks.ImageAlign = ContentAlignment.MiddleLeft;
            BtnAddBooks.Location = new Point(13, 314);
            BtnAddBooks.Margin = new Padding(4, 5, 4, 5);
            BtnAddBooks.Name = "BtnAddBooks";
            BtnAddBooks.Size = new Size(316, 69);
            BtnAddBooks.TabIndex = 36;
            BtnAddBooks.Text = "Add Books ";
            BtnAddBooks.UseVisualStyleBackColor = true;
            BtnAddBooks.Click += BtnAddBooks_Click;
            // 
            // BtnDashboard
            // 
            BtnDashboard.FlatAppearance.BorderSize = 0;
            BtnDashboard.FlatStyle = FlatStyle.Flat;
            BtnDashboard.Font = new Font("Suwannaphum", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnDashboard.ForeColor = Color.FromArgb(188, 217, 162);
            BtnDashboard.Image = (Image)resources.GetObject("BtnDashboard.Image");
            BtnDashboard.ImageAlign = ContentAlignment.MiddleLeft;
            BtnDashboard.Location = new Point(13, 239);
            BtnDashboard.Margin = new Padding(4, 5, 4, 5);
            BtnDashboard.Name = "BtnDashboard";
            BtnDashboard.Size = new Size(300, 69);
            BtnDashboard.TabIndex = 35;
            BtnDashboard.Text = "Dashboard";
            BtnDashboard.UseVisualStyleBackColor = true;
            BtnDashboard.Click += BtnDashboard_Click;
            // 
            // PbLibrary
            // 
            PbLibrary.Image = (Image)resources.GetObject("PbLibrary.Image");
            PbLibrary.Location = new Point(72, 52);
            PbLibrary.Margin = new Padding(4, 5, 4, 5);
            PbLibrary.Name = "PbLibrary";
            PbLibrary.Size = new Size(174, 155);
            PbLibrary.SizeMode = PictureBoxSizeMode.Zoom;
            PbLibrary.TabIndex = 25;
            PbLibrary.TabStop = false;
            // 
            // panel3
            // 
            panel3.Controls.Add(lblLogout);
            panel3.Controls.Add(BtnLogout);
            panel3.Dock = DockStyle.Bottom;
            panel3.Location = new Point(0, 827);
            panel3.Margin = new Padding(4, 5, 4, 5);
            panel3.Name = "panel3";
            panel3.Size = new Size(329, 46);
            panel3.TabIndex = 0;
            // 
            // lblLogout
            // 
            lblLogout.AutoSize = true;
            lblLogout.Font = new Font("Suwannaphum", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLogout.ForeColor = Color.FromArgb(188, 217, 162);
            lblLogout.Location = new Point(52, 0);
            lblLogout.Margin = new Padding(4, 5, 4, 5);
            lblLogout.Name = "lblLogout";
            lblLogout.Size = new Size(123, 42);
            lblLogout.TabIndex = 25;
            lblLogout.Text = "Log Out";
            lblLogout.Click += lblLogout_Click;
            // 
            // BtnLogout
            // 
            BtnLogout.FlatAppearance.BorderSize = 0;
            BtnLogout.FlatStyle = FlatStyle.Flat;
            BtnLogout.IconChar = FontAwesome.Sharp.IconChar.SignOut;
            BtnLogout.IconColor = Color.FromArgb(188, 217, 162);
            BtnLogout.IconFont = FontAwesome.Sharp.IconFont.Solid;
            BtnLogout.Location = new Point(8, 0);
            BtnLogout.Margin = new Padding(4, 5, 4, 5);
            BtnLogout.Name = "BtnLogout";
            BtnLogout.Size = new Size(47, 46);
            BtnLogout.TabIndex = 25;
            BtnLogout.UseVisualStyleBackColor = true;
            BtnLogout.Click += BtnLogout_Click;
            // 
            // addBooks1
            // 
            addBooks1.BackColor = Color.FromArgb(220, 245, 210);
            addBooks1.Font = new Font("Suwannaphum", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            addBooks1.ForeColor = Color.White;
            addBooks1.Location = new Point(329, 52);
            addBooks1.Name = "addBooks1";
            addBooks1.Size = new Size(1320, 886);
            addBooks1.TabIndex = 26;
            addBooks1.Visible = false;
            // 
            // borrowedBooks1
            // 
            borrowedBooks1.BackColor = Color.FromArgb(220, 245, 210);
            borrowedBooks1.Font = new Font("Suwannaphum", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            borrowedBooks1.ForeColor = Color.White;
            borrowedBooks1.Location = new Point(329, 52);
            borrowedBooks1.Name = "borrowedBooks1";
            borrowedBooks1.Size = new Size(1320, 869);
            borrowedBooks1.TabIndex = 27;
            borrowedBooks1.Visible = false;
            // 
            // returnedBooks1
            // 
            returnedBooks1.BackColor = Color.FromArgb(220, 245, 210);
            returnedBooks1.Font = new Font("Suwannaphum", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            returnedBooks1.Location = new Point(329, 52);
            returnedBooks1.Name = "returnedBooks1";
            returnedBooks1.Size = new Size(1320, 869);
            returnedBooks1.TabIndex = 28;
            returnedBooks1.Visible = false;
            // 
            // members1
            // 
            members1.BackColor = Color.FromArgb(220, 245, 210);
            members1.Font = new Font("Suwannaphum", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            members1.Location = new Point(329, 52);
            members1.Name = "members1";
            members1.Size = new Size(1320, 869);
            members1.TabIndex = 42;
            members1.Visible = false;
            // 
            // students1
            // 
            students1.BackColor = Color.FromArgb(220, 245, 210);
            students1.Font = new Font("Suwannaphum", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            students1.Location = new Point(329, 52);
            students1.Name = "students1";
            students1.Size = new Size(1320, 869);
            students1.TabIndex = 42;
            students1.Visible = false;
            // 
            // librarians1
            // 
            librarians1.BackColor = Color.FromArgb(220, 245, 210);
            librarians1.Font = new Font("Suwannaphum", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            librarians1.Location = new Point(331, 52);
            librarians1.Name = "librarians1";
            librarians1.Size = new Size(1320, 886);
            librarians1.TabIndex = 42;
            librarians1.Visible = false;
            // 
            // borrowReportUC1
            // 
            borrowReportUC1.BackColor = Color.FromArgb(220, 245, 210);
            borrowReportUC1.Font = new Font("Suwannaphum", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            borrowReportUC1.ForeColor = Color.FromArgb(37, 103, 30);
            borrowReportUC1.Location = new Point(330, 50);
            borrowReportUC1.Margin = new Padding(4);
            borrowReportUC1.Name = "borrowReportUC1";
            borrowReportUC1.Size = new Size(1320, 886);
            borrowReportUC1.TabIndex = 42;
            borrowReportUC1.Visible = false;
            // 
            // MainForm
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.FromArgb(188, 217, 162);
            ClientSize = new Size(1650, 923);
            Controls.Add(returnReportUC1);
            Controls.Add(panel1);
            Controls.Add(flowLayoutPanel1);
            Controls.Add(addBooks1);
            Controls.Add(borrowedBooks1);
            Controls.Add(returnedBooks1);
            Controls.Add(members1);
            Controls.Add(students1);
            Controls.Add(librarians1);
            Controls.Add(dashboard1);
            Controls.Add(borrowReportUC1);
            Font = new Font("Suwannaphum", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ForeColor = Color.White;
            FormBorderStyle = FormBorderStyle.None;
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "MainForm";
            flowLayoutPanel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)PbLibrary).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private FlowLayoutPanel flowLayoutPanel1;
        private FontAwesome.Sharp.IconButton BtnClose;
        private Panel panel1;
        private Panel panel2;
        private Label lblTitle;
        private FontAwesome.Sharp.IconButton BtnLogout;
        private Panel panel3;
        private Label lblLogout;
        private PictureBox PbLibrary;
        private Button BtnDashboard;
        private Label lblWelcome;
        private Button BtnAddBooks;
        private Button BtnLibrarians;
        private Button BtnMembers;
        private Button BtnStudents;
        private Button BtnReturned;
        private Button BtnBorrowed;
        private Dashboard dashboard1;
        private AddBooks addBooks1;
        private BorrowedBooks borrowedBooks1;
        private ReturnedBooks returnedBooks1;
        private Members members1;
        private Students students1;
        private Librarians librarians1;
        private BorrowedBooksReport borrowReportUC1;
        private ReturnedBooksReport returnReportUC1;
    }
}