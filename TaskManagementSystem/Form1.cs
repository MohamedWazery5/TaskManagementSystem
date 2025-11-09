using Microsoft.EntityFrameworkCore;
using TaskManagementSystem.Helpers;
using TaskManagementSystem.Model;

namespace TaskManagementSystem
{
    public partial class Form1 : Form
    {
        bool isPasswordVisible = false;
        public Form1()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            textBoxPassword.PasswordChar = '*';
            picTogglePassword.Image = Properties.Resources.closed_eye; 
            picTogglePassword.SizeMode = PictureBoxSizeMode.StretchImage;
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string email = textBoxEmail.Text.Trim();
            string password = textBoxPassword.Text.Trim();

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter both email and password.",
                                "Validation Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            using (var context = new TMScontext())
            {
                var user = context.Users
                                  .Include(u => u.Role)
                                  .FirstOrDefault(u => u.Email == email && u.Password == AppHelper.HashPassword(password));

                if (user == null)
                {
                    MessageBox.Show("Invalid email or password.",
                                    "Login Failed",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error);
                    return;
                }
                AppHelper.LoggedInUserId = user.Id;
                if (user.RoleId == 1)
                {
                    DashboardForm adminDashboard = new DashboardForm();
                    adminDashboard.Show();
                    this.Hide();
                }
                else if (user.RoleId == 2)
                {
                    CustomerDashboard customerDashboard = new CustomerDashboard();
                    customerDashboard.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Unknown role. Please contact administrator.",
                                    "Error",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);
                }
            }

        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

            RegisterForm registerForm = new RegisterForm();
            registerForm.Show();
            this.Hide();
        }

        private void label1_Click_1(object sender, EventArgs e)
        {
            textBoxEmail.Clear();
            textBoxPassword.Clear();
        }

        private void label2_Click_1(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void label4_Click(object sender, EventArgs e)
        {
            RegisterForm registerForm = new RegisterForm();
            registerForm.Show();
            this.Hide();
        }

        private void textBoxPassword_TextChanged(object sender, EventArgs e)
        {

        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            if (isPasswordVisible)
            {

                textBoxPassword.PasswordChar = '*';
                picTogglePassword.Image = Properties.Resources.closed_eye;
                isPasswordVisible = false;
            }
            else
            {

                textBoxPassword.PasswordChar = '\0';
                picTogglePassword.Image = Properties.Resources.eye;
                isPasswordVisible = true;
            }
        }
    }
}
