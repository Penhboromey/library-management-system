namespace LibraryManagementSystem_Project
{
    partial class LoginForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoginForm));
            TxtUsername = new TextBox();
            panel2 = new Panel();
            label1 = new Label();
            label2 = new Label();
            panel3 = new Panel();
            TxtPasswordHash = new TextBox();
            CkbShowPassword = new CheckBox();
            BtnLogin = new Button();
            Pb_Library = new PictureBox();
            BtnClose = new FontAwesome.Sharp.IconButton();
            flowLayoutPanel1 = new FlowLayoutPanel();
            BtnRegister = new Button();
            label3 = new Label();
            ((System.ComponentModel.ISupportInitialize)Pb_Library).BeginInit();
            flowLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // TxtUsername
            // 
            TxtUsername.BackColor = Color.White;
            TxtUsername.BorderStyle = BorderStyle.None;
            TxtUsername.Location = new Point(27, 270);
            TxtUsername.Margin = new Padding(4, 5, 4, 5);
            TxtUsername.Name = "TxtUsername";
            TxtUsername.Size = new Size(521, 51);
            TxtUsername.TabIndex = 1;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(37, 103, 30);
            panel2.Location = new Point(27, 321);
            panel2.Margin = new Padding(4, 5, 4, 5);
            panel2.Name = "panel2";
            panel2.Size = new Size(521, 3);
            panel2.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Suwannaphum", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(37, 103, 30);
            label1.Location = new Point(27, 225);
            label1.Margin = new Padding(4, 5, 4, 5);
            label1.Name = "label1";
            label1.Size = new Size(161, 42);
            label1.TabIndex = 3;
            label1.Text = "Username:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Suwannaphum", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(37, 103, 30);
            label2.Location = new Point(27, 349);
            label2.Margin = new Padding(4, 5, 4, 5);
            label2.Name = "label2";
            label2.Size = new Size(156, 42);
            label2.TabIndex = 6;
            label2.Text = "Password:";
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(37, 103, 30);
            panel3.Location = new Point(27, 445);
            panel3.Margin = new Padding(4, 5, 4, 5);
            panel3.Name = "panel3";
            panel3.Size = new Size(521, 3);
            panel3.TabIndex = 5;
            // 
            // TxtPasswordHash
            // 
            TxtPasswordHash.BackColor = Color.White;
            TxtPasswordHash.BorderStyle = BorderStyle.None;
            TxtPasswordHash.Location = new Point(27, 394);
            TxtPasswordHash.Margin = new Padding(4, 5, 4, 5);
            TxtPasswordHash.Name = "TxtPasswordHash";
            TxtPasswordHash.PasswordChar = '*';
            TxtPasswordHash.Size = new Size(521, 51);
            TxtPasswordHash.TabIndex = 4;
            // 
            // CkbShowPassword
            // 
            CkbShowPassword.AutoSize = true;
            CkbShowPassword.Font = new Font("Suwannaphum", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            CkbShowPassword.Location = new Point(319, 464);
            CkbShowPassword.Margin = new Padding(4, 5, 4, 5);
            CkbShowPassword.Name = "CkbShowPassword";
            CkbShowPassword.Size = new Size(229, 41);
            CkbShowPassword.TabIndex = 7;
            CkbShowPassword.Text = "Show Password";
            CkbShowPassword.UseVisualStyleBackColor = true;
            CkbShowPassword.CheckedChanged += CkbShowPassword_CheckedChanged;
            // 
            // BtnLogin
            // 
            BtnLogin.BackColor = Color.FromArgb(37, 103, 30);
            BtnLogin.FlatAppearance.BorderSize = 0;
            BtnLogin.FlatStyle = FlatStyle.Flat;
            BtnLogin.Font = new Font("Suwannaphum", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnLogin.ForeColor = Color.White;
            BtnLogin.Location = new Point(120, 537);
            BtnLogin.Margin = new Padding(4, 5, 4, 5);
            BtnLogin.Name = "BtnLogin";
            BtnLogin.Size = new Size(321, 73);
            BtnLogin.TabIndex = 8;
            BtnLogin.Text = "Log In";
            BtnLogin.UseVisualStyleBackColor = false;
            BtnLogin.Click += BtnLogin_Click;
            // 
            // Pb_Library
            // 
            Pb_Library.Image = (Image)resources.GetObject("Pb_Library.Image");
            Pb_Library.Location = new Point(200, 66);
            Pb_Library.Margin = new Padding(4, 5, 4, 5);
            Pb_Library.Name = "Pb_Library";
            Pb_Library.Size = new Size(174, 155);
            Pb_Library.SizeMode = PictureBoxSizeMode.Zoom;
            Pb_Library.TabIndex = 17;
            Pb_Library.TabStop = false;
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
            flowLayoutPanel1.TabIndex = 21;
            // 
            // BtnRegister
            // 
            BtnRegister.BackColor = Color.Transparent;
            BtnRegister.FlatAppearance.BorderSize = 0;
            BtnRegister.FlatStyle = FlatStyle.Flat;
            BtnRegister.Font = new Font("Suwannaphum", 14F, FontStyle.Bold | FontStyle.Underline, GraphicsUnit.Point, 0);
            BtnRegister.ForeColor = Color.White;
            BtnRegister.Location = new Point(366, 635);
            BtnRegister.Margin = new Padding(4, 5, 4, 5);
            BtnRegister.Name = "BtnRegister";
            BtnRegister.Size = new Size(136, 49);
            BtnRegister.TabIndex = 23;
            BtnRegister.Text = "Register";
            BtnRegister.UseVisualStyleBackColor = false;
            BtnRegister.Click += BtnRegister_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Suwannaphum", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.FromArgb(37, 103, 30);
            label3.Location = new Point(72, 642);
            label3.Margin = new Padding(4, 5, 4, 5);
            label3.Name = "label3";
            label3.Size = new Size(292, 37);
            label3.TabIndex = 22;
            label3.Text = "Don't have an account?";
            // 
            // LoginForm
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.FromArgb(188, 217, 162);
            ClientSize = new Size(580, 711);
            Controls.Add(BtnRegister);
            Controls.Add(label3);
            Controls.Add(flowLayoutPanel1);
            Controls.Add(Pb_Library);
            Controls.Add(BtnLogin);
            Controls.Add(CkbShowPassword);
            Controls.Add(label2);
            Controls.Add(panel3);
            Controls.Add(TxtPasswordHash);
            Controls.Add(label1);
            Controls.Add(panel2);
            Controls.Add(TxtUsername);
            Font = new Font("Suwannaphum", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ForeColor = Color.FromArgb(37, 103, 30);
            FormBorderStyle = FormBorderStyle.None;
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "LoginForm";
            Load += LoginForm_Load;
            ((System.ComponentModel.ISupportInitialize)Pb_Library).EndInit();
            flowLayoutPanel1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox TxtUsername;
        private Panel panel2;
        private Label label1;
        private Label label2;
        private Panel panel3;
        private TextBox TxtPasswordHash;
        private CheckBox CkbShowPassword;
        private Button BtnLogin;
        private PictureBox Pb_Library;
        private FontAwesome.Sharp.IconButton BtnClose;
        private FlowLayoutPanel flowLayoutPanel1;
        private Button BtnRegister;
        private Label label3;
    }
}