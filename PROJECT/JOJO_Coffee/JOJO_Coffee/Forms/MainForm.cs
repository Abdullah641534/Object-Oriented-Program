using JOJO_Coffee.Forms;

namespace JOJO_Coffee
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }
        private void btnUserLogin_Click(object sender, EventArgs e)
        {
            UserForm userForm = new UserForm();
            this.Hide();
            userForm.ShowDialog();
            this.Show();
        }
        private void btnAdminLogin_Click(object sender, EventArgs e)
        {
            AdminForm adminForm = new AdminForm();
            this.Hide();
            adminForm.ShowDialog();
            this.Show();
        }
        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
