using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using TaskManagementSystem.Model;
using System.Security.Cryptography;
using TaskManagementSystem.Helpers;

namespace TaskManagementSystem
{
    public partial class RegisterForm : Form
    {
        bool isPasswordVisible = false;
        public RegisterForm()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void RegisterForm_Load(object sender, EventArgs e)
        {
            textBoxPassword.PasswordChar = '*';
            picTogglePassword.Image = Properties.Resources.closed_eye;
            picTogglePassword.SizeMode = PictureBoxSizeMode.StretchImage;
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBoxName_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxEmail_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxPassword_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string name = textBoxName.Text.Trim();
            string email = textBoxEmail.Text.Trim();
            string password = textBoxPassword.Text.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Name is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxName.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(email))
            {
                MessageBox.Show("Email is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxEmail.Focus();
                return;
            }

            var emailRegex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
            if (!emailRegex.IsMatch(email))
            {
                MessageBox.Show("Invalid email format.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxEmail.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Password is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxPassword.Focus();
                return;
            }

            if (password.Length < 6)
            {
                MessageBox.Show("Password must be at least 6 characters long.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxPassword.Focus();
                return;
            }

            var passwordRegex = new Regex(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).+$");
            if (!passwordRegex.IsMatch(password))
            {
                MessageBox.Show("Password must contain uppercase, lowercase, and a number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxPassword.Focus();
                return;
            }


            using (var context = new TMScontext())
            {

                bool emailExists = context.Users.Any(u => u.Email == email);
                if (emailExists)
                {
                    MessageBox.Show("This email is already registered.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }


                var newUser = new User
                {
                    Name = name,
                    Email = email,
                    Password = AppHelper.HashPassword(password),
                    RoleId = 2
                };

                context.Users.Add(newUser);
                context.SaveChanges();
            }

            MessageBox.Show("Registration successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

            this.Hide();
            var loginForm = new Form1();
            loginForm.Show();
        }

        private void label3_Click(object sender, EventArgs e)
        {
            this.Hide();
            var loginForm = new Form1();
            loginForm.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBoxName.Clear();
            textBoxPassword.Clear();
            textBoxEmail.Clear();
        }

        private void label2_Click_1(object sender, EventArgs e)
        {
            this.Hide();
            var loginForm = new Form1();
            loginForm.Show();
        }

        private void picTogglePassword_Click(object sender, EventArgs e)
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
