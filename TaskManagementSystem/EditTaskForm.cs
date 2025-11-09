using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TaskManagementSystem.Model;

namespace TaskManagementSystem
{
    public partial class EditTaskForm : Form
    {
        private int _taskId;
        private readonly TMScontext context = new TMScontext();
        public event EventHandler TaskEdit;
        public EditTaskForm()
        {
            InitializeComponent();
        }
        public EditTaskForm(int taskId)
        {
            InitializeComponent();
            _taskId = taskId;
            comboBoxPriority.DataSource = Enum.GetValues(typeof(PriorityLevel));


            comboBoxStatus.DataSource = Enum.GetValues(typeof(Model.TaskStatus));
            var categories = context.Categories.ToList();

            comboBoxCategory.DataSource = categories;
            comboBoxCategory.DisplayMember = "Name";
            comboBoxCategory.ValueMember = "Id";

        }
        private void EditTaskForm_Load(object sender, EventArgs e)
        {
            this.ControlBox = false;
            var task = context.TaskItems
                        .Include(t => t.Category)
                        .FirstOrDefault(t => t.Id == _taskId);

            if (task != null)
            {
                textBoxTitle.Text = task.Title;
                textBoxDesc.Text = task.Description;
                dateTimePicker1.Value = task.DueDate;
                comboBoxPriority.SelectedItem = task.Priority;
                comboBoxStatus.SelectedItem = task.Status;
                comboBoxCategory.SelectedValue = task.CategoryId;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var task = context.TaskItems.Find(_taskId);
            if (task != null)
            {
                task.Title = textBoxTitle.Text;
                task.Description = textBoxDesc.Text;
                task.DueDate = dateTimePicker1.Value;
                task.Priority = (PriorityLevel)comboBoxPriority.SelectedItem;
                task.Status = (Model.TaskStatus)comboBoxStatus.SelectedItem;
                task.CategoryId = (int)comboBoxCategory.SelectedValue;

                context.SaveChanges();

                TaskEdit?.Invoke(this, EventArgs.Empty);
                MessageBox.Show("Task updated successfully!");
                this.Close();
            }
        }
    }
}
