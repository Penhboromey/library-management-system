namespace LibraryManagementSystem_Project
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            timer1.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            panel2.Width += 8;

            if (panel2.Width >= 860)
            {
                timer1.Stop();

                LoginForm lForm = new LoginForm();
                lForm.Show(); 
                this.Hide(); 

            }
        }
    }
}
