namespace LibraryManagementSystem_Project
{
    partial class RegisterForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RegisterForm));
            flowLayoutPanel1 = new FlowLayoutPanel();
            BtnClose = new FontAwesome.Sharp.IconButton();
            BtnLogin = new Button();
            label3 = new Label();
            BtnRegister = new Button();
            CkbShowPassword = new CheckBox();
            label2 = new Label();
            panel3 = new Panel();
            TxtPasswordHash = new TextBox();
            label1 = new Label();
            panel2 = new Panel();
            TxtUsername = new TextBox();
            panel1 = new Panel();
            TxtEmail = new TextBox();
            label4 = new Label();
            Pb_Library = new PictureBox();
            flowLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)Pb_Library).BeginInit();
            SuspendLayout();
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.BackColor = Color.FromArgb(37, 103, 30);
            flowLayoutPanel1.Controls.Add(BtnClose);
            flowLayoutPanel1.Dock = DockStyle.Top;
            flowLayoutPanel1.FlowDirection = FlowDirection.RightToLeft;
            flowLayoutPanel1.Location = new Point(0, 0);
            flowLayoutPanel1.Margin = new Padding(4, 5, 4, 5);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(580, 50);
            flowLayoutPanel1.TabIndex = 22;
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
            BtnClose.Location = new Point(531, 5);
            BtnClose.Margin = new Padding(4, 5, 4, 5);
            BtnClose.Name = "BtnClose";
            BtnClose.Size = new Size(45, 45);
            BtnClose.TabIndex = 1;
            BtnClose.UseVisualStyleBackColor = true;
            BtnClose.Click += BtnClose_Click;
            // 
            // BtnLogin
            // 
            BtnLogin.BackColor = Color.Transparent;
            BtnLogin.FlatAppearance.BorderSize = 0;
            BtnLogin.FlatStyle = FlatStyle.Flat;
            BtnLogin.Font = new Font("Suwannaphum", 14F, FontStyle.Bold | FontStyle.Underline, GraphicsUnit.Point, 0);
            BtnLogin.ForeColor = Color.White;
            BtnLogin.Location = new Point(386, 649);
            BtnLogin.Margin = new Padding(4, 5, 4, 5);
            BtnLogin.Name = "BtnLogin";
            BtnLogin.Size = new Size(112, 49);
            BtnLogin.TabIndex = 34;
            BtnLogin.Text = "Log In";
            BtnLogin.UseVisualStyleBackColor = false;
            BtnLogin.Click += BtnLogin_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Suwannaphum", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.FromArgb(37, 103, 30);
            label3.Location = new Point(60, 656);
            label3.Margin = new Padding(4, 5, 4, 5);
            label3.Name = "label3";
            label3.Size = new Size(324, 37);
            label3.TabIndex = 33;
            label3.Text = "Already have an account?";
            // 
            // BtnRegister
            // 
            BtnRegister.BackColor = Color.FromArgb(37, 103, 30);
            BtnRegister.FlatAppearance.BorderSize = 0;
            BtnRegister.FlatStyle = FlatStyle.Flat;
            BtnRegister.Font = new Font("Suwannaphum", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnRegister.ForeColor = Color.White;
            BtnRegister.Location = new Point(124, 570);
            BtnRegister.Margin = new Padding(4, 5, 4, 5);
            BtnRegister.Name = "BtnRegister";
            BtnRegister.Size = new Size(321, 73);
            BtnRegister.TabIndex = 31;
            BtnRegister.Text = "Register";
            BtnRegister.UseVisualStyleBackColor = false;
            BtnRegister.Click += BtnRegister_Click;
            // 
            // CkbShowPassword
            // 
            CkbShowPassword.AutoSize = true;
            CkbShowPassword.Font = new Font("Suwannaphum", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            CkbShowPassword.ForeColor = Color.FromArgb(37, 103, 30);
            CkbShowPassword.Location = new Point(319, 512);
            CkbShowPassword.Margin = new Padding(4, 5, 4, 5);
            CkbShowPassword.Name = "CkbShowPassword";
            CkbShowPassword.Size = new Size(229, 41);
            CkbShowPassword.TabIndex = 30;
            CkbShowPassword.Text = "Show Password";
            CkbShowPassword.UseVisualStyleBackColor = true;
            CkbShowPassword.CheckedChanged += CkbShowPassword_CheckedChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Suwannaphum", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(37, 103, 30);
            label2.Location = new Point(27, 410);
            label2.Margin = new Padding(4, 5, 4, 5);
            label2.Name = "label2";
            label2.Size = new Size(156, 42);
            label2.TabIndex = 29;
            label2.Text = "Password:";
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(37, 103, 30);
            panel3.Location = new Point(27, 506);
            panel3.Margin = new Padding(4, 5, 4, 5);
            panel3.Name = "panel3";
            panel3.Size = new Size(521, 3);
            panel3.TabIndex = 28;
            // 
            // TxtPasswordHash
            // 
            TxtPasswordHash.BackColor = Color.White;
            TxtPasswordHash.BorderStyle = BorderStyle.None;
            TxtPasswordHash.Location = new Point(27, 455);
            TxtPasswordHash.Margin = new Padding(4, 5, 4, 5);
            TxtPasswordHash.Name = "TxtPasswordHash";
            TxtPasswordHash.PasswordChar = '*';
            TxtPasswordHash.Size = new Size(521, 51);
            TxtPasswordHash.TabIndex = 27;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Suwannaphum", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(37, 103, 30);
            label1.Location = new Point(27, 305);
            label1.Margin = new Padding(4, 5, 4, 5);
            label1.Name = "label1";
            label1.Size = new Size(161, 42);
            label1.TabIndex = 26;
            label1.Text = "Username:";
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(37, 103, 30);
            panel2.Location = new Point(27, 401);
            panel2.Margin = new Padding(4, 5, 4, 5);
            panel2.Name = "panel2";
            panel2.Size = new Size(521, 3);
            panel2.TabIndex = 25;
            // 
            // TxtUsername
            // 
            TxtUsername.BackColor = Color.White;
            TxtUsername.BorderStyle = BorderStyle.None;
            TxtUsername.Location = new Point(27, 350);
            TxtUsername.Margin = new Padding(4, 5, 4, 5);
            TxtUsername.Name = "TxtUsername";
            TxtUsername.Size = new Size(521, 51);
            TxtUsername.TabIndex = 24;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(37, 103, 30);
            panel1.Location = new Point(27, 295);
            panel1.Margin = new Padding(4, 5, 4, 5);
            panel1.Name = "panel1";
            panel1.Size = new Size(521, 3);
            panel1.TabIndex = 36;
            // 
            // TxtEmail
            // 
            TxtEmail.BackColor = Color.White;
            TxtEmail.BorderStyle = BorderStyle.None;
            TxtEmail.Location = new Point(27, 244);
            TxtEmail.Margin = new Padding(4, 5, 4, 5);
            TxtEmail.Name = "TxtEmail";
            TxtEmail.Size = new Size(521, 51);
            TxtEmail.TabIndex = 35;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Suwannaphum", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.FromArgb(37, 103, 30);
            label4.Location = new Point(27, 199);
            label4.Margin = new Padding(4, 5, 4, 5);
            label4.Name = "label4";
            label4.Size = new Size(102, 42);
            label4.TabIndex = 37;
            label4.Text = "Email:";
            // 
            // Pb_Library
            // 
            Pb_Library.Image = (Image)resources.GetObject("Pb_Library.Image");
            Pb_Library.Location = new Point(212, 65);
            Pb_Library.Margin = new Padding(4, 5, 4, 5);
            Pb_Library.Name = "Pb_Library";
            Pb_Library.Size = new Size(140, 140);
            Pb_Library.SizeMode = PictureBoxSizeMode.Zoom;
            Pb_Library.TabIndex = 38;
            Pb_Library.TabStop = false;
            // 
            // RegisterForm
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.FromArgb(188, 217, 162);
            ClientSize = new Size(580, 711);
            Controls.Add(label3);
            Controls.Add(Pb_Library);
            Controls.Add(label4);
            Controls.Add(panel1);
            Controls.Add(TxtEmail);
            Controls.Add(BtnLogin);
            Controls.Add(BtnRegister);
            Controls.Add(CkbShowPassword);
            Controls.Add(label2);
            Controls.Add(panel3);
            Controls.Add(TxtPasswordHash);
            Controls.Add(label1);
            Controls.Add(panel2);
            Controls.Add(TxtUsername);
            Controls.Add(flowLayoutPanel1);
            Font = new Font("Suwannaphum", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.None;
            Name = "RegisterForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "RegisterForm";
            Load += RegisterForm_Load;
            flowLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)Pb_Library).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private FlowLayoutPanel flowLayoutPanel1;
        private FontAwesome.Sharp.IconButton BtnClose;
        private Button BtnLogin;
        private Label label3;
        private Button BtnRegister;
        private CheckBox CkbShowPassword;
        private Label label2;
        private Panel panel3;
        private TextBox TxtPasswordHash;
        private Label label1;
        private Panel panel2;
        private TextBox TxtUsername;
        private Panel panel1;
        private TextBox TxtEmail;
        private Label label4;
        private PictureBox Pb_Library;
    }
}