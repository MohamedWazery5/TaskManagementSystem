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
    public partial class ReportForm : Form
    {
        private readonly TMScontext context = new TMScontext();
        public ReportForm()
        {
            InitializeComponent();
        }

        private void ReportForm_Load(object sender, EventArgs e)
        {
            this.ControlBox = false;

            RefreshReport();
        }
        public void RefreshReport()
        {
            var tasks = context.TaskItems
                .Where(t => t.UserId == AppHelper.LoggedInUserId)
                .ToList();

            AllTasksNum.Text = tasks.Count.ToString();
            PendingNum.Text = tasks.Count(t => t.Status == Model.TaskStatus.Pending).ToString();
            InProgressNum.Text = tasks.Count(t => t.Status == Model.TaskStatus.InProgress).ToString();
            CompletedNum.Text = tasks.Count(t => t.Status == Model.TaskStatus.Completed).ToString();

            LowNum.Text = tasks.Count(t => t.Priority == PriorityLevel.Low).ToString();
            MediumNum.Text = tasks.Count(t => t.Priority == PriorityLevel.Medium).ToString();
            HighNum.Text = tasks.Count(t => t.Priority == PriorityLevel.High).ToString();
        }

        private void PendingNum_Click(object sender, EventArgs e)
        {

        }

        private void InProgressNum_Click(object sender, EventArgs e)
        {

        }

        private void CompletedNum_Click(object sender, EventArgs e)
        {

        }

        private void LowNum_Click(object sender, EventArgs e)
        {

        }

        private void MediumNum_Click(object sender, EventArgs e)
        {

        }

        private void HighNum_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void AllTasksNum_Click(object sender, EventArgs e)
        {

        }
    }
}
