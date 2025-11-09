using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TaskManagementSystem.Helpers;
using TaskManagementSystem.Model;

namespace TaskManagementSystem
{
    public partial class AddTaskForm : Form
    {
        TMScontext context = new TMScontext();
        public event EventHandler TaskAdded;
        public AddTaskForm()
        {
            InitializeComponent();
        }

        private void AddTaskForm_Load(object sender, EventArgs e)
        {
            this.ControlBox = false;

            comboBoxPriority.DataSource = Enum.GetValues(typeof(PriorityLevel));


            comboBoxStatus.DataSource = Enum.GetValues(typeof(Model.TaskStatus));


            using (var context = new TMScontext())
            {
                var categories = context.Categories.ToList();

                comboBoxCategory.DataSource = categories;
                comboBoxCategory.DisplayMember = "Name";
                comboBoxCategory.ValueMember = "Id";
            }

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboBoxPriority_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comboBoxStatus_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comboBoxCategory_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textBoxDesc_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxTitle_TextChanged(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string title = textBoxTitle.Text.Trim();
            string description = textBoxDesc.Text.Trim();
            DateTime dueDate = dateTimePicker1.Value;

            if (string.IsNullOrWhiteSpace(title))
            {
                MessageBox.Show("Title is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxTitle.Focus();
                return;
            }


            if (string.IsNullOrWhiteSpace(description))
            {
                MessageBox.Show("Description is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxDesc.Focus();
                return;
            }

            
            if (comboBoxPriority.SelectedItem == null)
            {
                MessageBox.Show("Please select a priority.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            
            if (comboBoxStatus.SelectedItem == null)
            {
                MessageBox.Show("Please select a status.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

           
            if (comboBoxCategory.SelectedItem == null)
            {
                MessageBox.Show("Please select a category.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            
            using (var context = new TMScontext())
            {
                var newTask = new TaskItem
                {
                    Title = title,
                    Description = description,
                    DueDate = dueDate,
                    Priority = (PriorityLevel)comboBoxPriority.SelectedItem,
                    Status = (Model.TaskStatus)comboBoxStatus.SelectedItem,
                    CategoryId = (int)comboBoxCategory.SelectedValue,
                    UserId = AppHelper.LoggedInUserId 
                };

                context.TaskItems.Add(newTask);
                context.SaveChanges();
            }

            TaskAdded?.Invoke(this, EventArgs.Empty);
            MessageBox.Show("Task added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }
    }
}
