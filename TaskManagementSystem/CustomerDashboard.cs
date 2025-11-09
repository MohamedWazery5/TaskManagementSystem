using ReaLTaiizor.Forms;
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
    public partial class CustomerDashboard : Form
    {
        TasksForm TasksForm;
        OverdueForm OverdueForm;
        ReportForm Dashboard;
        AddTaskForm AddTaskForm;
        EditTaskForm EditTaskForm;
        TMScontext context = new TMScontext();
        public CustomerDashboard()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.IsMdiContainer = true;

        }
        bool menuExpand = false;
        bool sidebarExpand = true;

        private void CustomerDashboard_Load(object sender, EventArgs e)
        {
            if (Dashboard == null)
            {
                Dashboard = new ReportForm();
                Dashboard.FormClosed += Dashboard_FormClosed;
                Dashboard.MdiParent = this;
                Dashboard.Dock = DockStyle.Fill;
                Dashboard.FormBorderStyle = FormBorderStyle.None;
                Dashboard.Show();
            }
            else
            {
                Dashboard.Activate();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            menuTransition.Start();
            if (TasksForm == null)
            {
                TasksForm = new TasksForm();
                TasksForm.FormClosed += TasksForm_FormClosed;
                TasksForm.MdiParent = this;
                TasksForm.Dock = DockStyle.Fill;   
                TasksForm.FormBorderStyle = FormBorderStyle.None; 
                TasksForm.Show();
            }
            else
            {
                TasksForm.Activate();
            }

        }

        private void TasksForm_FormClosed(object? sender, FormClosedEventArgs e)
        {
            TasksForm = null;
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void menuTransition_Tick(object sender, EventArgs e)
        {
            if (menuExpand == false)
            {
                menuContainer.Height += 10;
                if (menuContainer.Height >= 163)
                {
                    menuTransition.Stop();
                    menuExpand = true;
                }
            }
            else
            {
                menuContainer.Height -= 10;
                if (menuContainer.Height <= 76)
                {
                    menuTransition.Stop();
                    menuExpand = false;
                }
            }
        }

        private void sidebarTransition_Tick(object sender, EventArgs e)
        {
            if (sidebarExpand)
            {
                sidebar.Width -= 10;
                if (sidebar.Width <= 66)
                {
                    sidebarExpand = false;
                    sidebarTransition.Stop();
                    pnDashboard.Width = sidebar.Width;
                    pnTasks.Width = sidebar.Width;
                    pnOverdue.Width = sidebar.Width;
                    pnLogout.Width = sidebar.Width;
                    menuContainer.Width = sidebar.Width;
                }
            }
            else
            {
                sidebar.Width += 10;
                if (sidebar.Width >= 231)
                {
                    sidebarExpand = true;
                    sidebarTransition.Stop();
                    pnDashboard.Width = sidebar.Width;
                    pnTasks.Width = sidebar.Width;
                    pnOverdue.Width = sidebar.Width;
                    pnLogout.Width = sidebar.Width;
                    menuContainer.Width = sidebar.Width;

                }
            }
        }

        private void btnHam_Click(object sender, EventArgs e)
        {
            sidebarTransition.Start();
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            if (Dashboard == null)
            {
                Dashboard = new ReportForm();
                Dashboard.FormClosed += Dashboard_FormClosed;
                Dashboard.MdiParent = this;
                Dashboard.Dock = DockStyle.Fill;   
                Dashboard.FormBorderStyle = FormBorderStyle.None; 
                Dashboard.Show();
            }
            else
            {
                Dashboard.Activate();
            }
        }

        private void Dashboard_FormClosed(object? sender, FormClosedEventArgs e)
        {
            Dashboard = null;
        }

        private void nightControlBox1_Click(object sender, EventArgs e)
        {

        }

        private void addTask_Click(object sender, EventArgs e)
        {
            if (AddTaskForm == null)
            {
                AddTaskForm = new AddTaskForm();
                AddTaskForm.FormClosed += AddTaskForm_FormClosed;
                AddTaskForm.MdiParent = this;
                AddTaskForm.Dock = DockStyle.Fill;
                AddTaskForm.FormBorderStyle = FormBorderStyle.None;
                AddTaskForm.TaskAdded += (s, args) =>
                {
                    if (TasksForm != null)
                    {
                        TasksForm.LoadTasks();
                    }
                    if (Dashboard != null)
                    {
                        Dashboard.RefreshReport();
                    }
                    if (OverdueForm != null)
                    {
                        OverdueForm.LoadOverdueTasks();
                    }
                };
                AddTaskForm.Show();
            }
            else
            {
                AddTaskForm.Activate();
            }
        }

        private void AddTaskForm_FormClosed(object? sender, FormClosedEventArgs e)
        {
            AddTaskForm = null;
        }

        private void btnOverdue_Click(object sender, EventArgs e)
        {
            if (OverdueForm == null)
            {
                OverdueForm = new OverdueForm();
                OverdueForm.FormClosed += OverdueForm_FormClosed;
                OverdueForm.MdiParent = this;
                OverdueForm.Dock = DockStyle.Fill;
                OverdueForm.Show();
            }
            else
            {
                OverdueForm.Activate();
            }
        }

        private void OverdueForm_FormClosed(object? sender, FormClosedEventArgs e)
        {
            OverdueForm = null;
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            AppHelper.LoggedInUserId = 0;
            this.Hide();
            var loginForm = new Form1();
            loginForm.Show();
        }



    }
}
