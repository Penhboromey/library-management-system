namespace LibraryManagementSystem_Project
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            Pb_Library = new PictureBox();
            lbl_MainTitle = new Label();
            timer1 = new System.Windows.Forms.Timer(components);
            label1 = new Label();
            panel2 = new Panel();
            panel1 = new Panel();
            ((System.ComponentModel.ISupportInitialize)Pb_Library).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // Pb_Library
            // 
            Pb_Library.Image = (Image)resources.GetObject("Pb_Library.Image");
            Pb_Library.Location = new Point(314, 70);
            Pb_Library.Margin = new Padding(4, 5, 4, 5);
            Pb_Library.Name = "Pb_Library";
            Pb_Library.Size = new Size(210, 188);
            Pb_Library.SizeMode = PictureBoxSizeMode.Zoom;
            Pb_Library.TabIndex = 15;
            Pb_Library.TabStop = false;
            // 
            // lbl_MainTitle
            // 
            lbl_MainTitle.Font = new Font("Suwannaphum", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl_MainTitle.ForeColor = Color.FromArgb(37, 103, 30);
            lbl_MainTitle.Location = new Point(113, 282);
            lbl_MainTitle.Margin = new Padding(4, 5, 4, 5);
            lbl_MainTitle.Name = "lbl_MainTitle";
            lbl_MainTitle.Size = new Size(619, 63);
            lbl_MainTitle.TabIndex = 16;
            lbl_MainTitle.Text = "Library Management System\r\n";
            lbl_MainTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // timer1
            // 
            timer1.Enabled = true;
            timer1.Interval = 20;
            timer1.Tick += timer1_Tick;
            // 
            // label1
            // 
            label1.Font = new Font("Suwannaphum", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(37, 103, 30);
            label1.Location = new Point(314, 345);
            label1.Margin = new Padding(4, 5, 4, 5);
            label1.Name = "label1";
            label1.Size = new Size(210, 63);
            label1.TabIndex = 17;
            label1.Text = "Group 3";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(37, 103, 30);
            panel2.Location = new Point(0, 0);
            panel2.Margin = new Padding(4, 5, 4, 5);
            panel2.Name = "panel2";
            panel2.Size = new Size(54, 50);
            panel2.TabIndex = 1;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(188, 217, 162);
            panel1.Controls.Add(panel2);
            panel1.Dock = DockStyle.Bottom;
            panel1.Location = new Point(0, 488);
            panel1.Margin = new Padding(4, 5, 4, 5);
            panel1.Name = "panel1";
            panel1.Size = new Size(862, 50);
            panel1.TabIndex = 0;
            // 
            // Form1
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.FromArgb(188, 217, 162);
            ClientSize = new Size(862, 538);
            Controls.Add(label1);
            Controls.Add(Pb_Library);
            Controls.Add(lbl_MainTitle);
            Controls.Add(panel1);
            Font = new Font("Suwannaphum", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)Pb_Library).EndInit();
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private PictureBox Pb_Library;
        private Label lbl_MainTitle;
        private System.Windows.Forms.Timer timer1;
        private Label label1;
        private Panel panel2;
        private Panel panel1;
    }
}
