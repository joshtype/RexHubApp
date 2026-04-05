namespace RexHubApp
{
    public partial class Form1_Login : Form
    {
        public Form1_Login()
        {
            InitializeComponent();
        }

        private void btn_clear_Click(object sender, EventArgs e)
        {
            text_user.Clear();
            text_pass.Clear();
        }

        private void btn_login_Click(object sender, EventArgs e)
        {
            Form2_Overview overview = new Form2_Overview();
            overview.Show();
            this.Hide();
        }
    }
}
