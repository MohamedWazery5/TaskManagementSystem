using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic.Devices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TaskManagementSystem.Helpers;
using TaskManagementSystem.Model;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TrackBar;

namespace TaskManagementSystem
{
    public partial class TasksForm : Form
    {
        TMScontext context = new TMScontext();
        private readonly Color MintGreen = Color.FromArgb(62, 180, 137);
        int currentPage = 1;
        int pageSize = 5;
        int totalRecords = 0;
        int totalPages = 0;
        private bool isGroupedByPriority = false;
        public TasksForm()
        {
            InitializeComponent();
            SetupGrid();
            LoadTasks();

        }

        private void TasksForm_Load(object sender, EventArgs e)
        {
            this.ControlBox = false;
            LoadTasks();
            dataGridView1.CellFormatting += dataGridView1_CellFormatting;
            comboBoxPag.Items.AddRange(new object[] { 5, 10, 15, 20, 25 });
            comboBoxPag.SelectedIndex = 0;
            pageNum.Text = $"{currentPage}/{totalPages}";
            comboBox1.Items.Add("All");

            comboBox1.Items.AddRange(Enum.GetNames(typeof(Model.TaskStatus)));
            comboBox1.SelectedIndex = 0;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var rowData = dataGridView1.Rows[e.RowIndex].DataBoundItem;
                int taskId = (int)rowData.GetType().GetProperty("Id").GetValue(rowData);


                if (e.ColumnIndex == dataGridView1.Columns.Count - 2)
                {

                    EditTaskForm editForm = new EditTaskForm(taskId);
                    editForm.MdiParent = this.MdiParent;
                    editForm.Dock = DockStyle.Fill;
                    editForm.TaskEdit += (s, args) =>
                    {
                        LoadTasks(); 
                    };
                    editForm.Show();
                }


                else if (e.ColumnIndex == dataGridView1.Columns.Count - 1)
                {
                    var confirm = MessageBox.Show("Are you sure you want to delete this task?",
                        "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                    if (confirm == DialogResult.Yes)
                    {
                        var task = context.TaskItems.Find(taskId);
                        if (task != null)
                        {
                            context.TaskItems.Remove(task);
                            context.SaveChanges();
                            LoadTasks();
                        }
                    }
                }
            }
        }

        private void textBoxSearch_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            currentPage = 1;
            LoadTasks();
        }
        private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dataGridView1.Columns[e.ColumnIndex].DataPropertyName == "Priority" && e.Value != null)
            {
                string priority = e.Value.ToString();

                switch (priority)
                {
                    case "Low":
                        e.CellStyle.BackColor = Color.LightGreen;
                        e.CellStyle.ForeColor = Color.Black;
                        break;

                    case "Medium":
                        e.CellStyle.BackColor = Color.Khaki;
                        e.CellStyle.ForeColor = Color.Black;
                        break;

                    case "High":
                        e.CellStyle.BackColor = Color.IndianRed;
                        e.CellStyle.ForeColor = Color.White;
                        break;
                }
            }
        }

        private void SetupGrid()
        {
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToResizeRows = false;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = MintGreen;
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 255, 250);

            dataGridView1.Columns.Clear();

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "#",
                Name = "RowNumber",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells,
                ReadOnly = true
            });

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Id",
                HeaderText = "Id",
                Visible = false
            });



            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Title",
                HeaderText = "Title",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Description",
                HeaderText = "Description",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "DueDate",
                HeaderText = "Due Date",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells,
                DefaultCellStyle = { Format = "yyyy-MM-dd" }
            });

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Priority",
                HeaderText = "Priority",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
            });

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Status",
                HeaderText = "Status",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
            });


            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Category",
                HeaderText = "Category",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
            });


            var editColumn = new DataGridViewImageColumn
            {
                HeaderText = "",
                Image = Properties.Resources.edit,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
            };
            dataGridView1.Columns.Add(editColumn);


            var deleteColumn = new DataGridViewImageColumn
            {
                HeaderText = "",
                Image = Properties.Resources.delete,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
            };
            dataGridView1.Columns.Add(deleteColumn);
        }

        public void LoadTasks()
        {
            string keyword = textBoxSearch.Text.Trim();
            var query = context.TaskItems
                .Include(t => t.Category)
                .Where(t => t.UserId == AppHelper.LoggedInUserId);

            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(t => t.Title.Contains(keyword));
            }

            if (comboBox1.SelectedItem != null && comboBox1.SelectedItem.ToString() != "All")
            {
                var selectedStatus = (Model.TaskStatus)Enum.Parse(
                    typeof(Model.TaskStatus),
                    comboBox1.SelectedItem.ToString()
                );

                query = query.Where(t => t.Status == selectedStatus);
            }

            totalRecords = query.Count();
            totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);

            if (currentPage > totalPages && totalPages > 0)
                currentPage = totalPages;

            if (isGroupedByPriority)
                query = query.OrderBy(t => t.Priority).ThenBy(t => t.DueDate);
            else
                query = query.OrderBy(t => t.Id);

            var tasks = query
                .Skip((currentPage - 1) * pageSize)
                .Take(pageSize)
                .Select(t => new
                {
                    t.Id,
                    t.Title,
                    t.Description,
                    t.DueDate,
                    t.Priority,
                    t.Status,
                    Category = t.Category.Name
                })
                .ToList();


            dataGridView1.DataSource = tasks;

            for (int i = 0; i < dataGridView1.Rows.Count; i++)
            {
                dataGridView1.Rows[i].Cells["RowNumber"].Value = (i + 1) + ((currentPage - 1) * pageSize);
            }


            pictureBoxPrev.Enabled = currentPage > 1;
            pictureBoxNext.Enabled = currentPage < totalPages;

            pageNum.Text = totalPages > 0 ? $"{currentPage}/{totalPages}" : "0/0";
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void comboBoxPag_SelectedIndexChanged(object sender, EventArgs e)
        {
            pageSize = Convert.ToInt32(comboBoxPag.SelectedItem);
            currentPage = 1;
            LoadTasks();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            if (currentPage < totalPages)
            {
                currentPage++;
                LoadTasks();
                pageNum.Text = $"{currentPage}/{totalPages}";
            }
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            if (currentPage > 1)
                currentPage--;
            LoadTasks();
            pageNum.Text = $"{currentPage}/{totalPages}";
        }

        private void panel3_Resize(object sender, EventArgs e)
        {
            if (pageNum != null)
            {
                pageNum.Location = new Point(
                    (panel3.Width - pageNum.Width) / 2,
                    (panel3.Height - pageNum.Height) / 2
                );
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            currentPage = 1;
            LoadTasks();
        }

        private void btnPriority_Click(object sender, EventArgs e)
        {
            isGroupedByPriority = !isGroupedByPriority; 
            LoadTasks();
            
            btnPriority.Text = isGroupedByPriority ? "Normal" : "PriorityGroup";
        }
    }
}
