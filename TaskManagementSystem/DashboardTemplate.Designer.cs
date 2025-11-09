namespace TaskManagementSystem
{
    partial class DashboardTemplate
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DashboardTemplate));
            sidebarTransition = new System.Windows.Forms.Timer(components);
            button3 = new Button();
            panel4 = new Panel();
            button4 = new Button();
            panel5 = new Panel();
            addTask = new Button();
            tasks = new Button();
            menuTransition = new System.Windows.Forms.Timer(components);
            panel2 = new Panel();
            button5 = new Button();
            panel6 = new Panel();
            panel3 = new Panel();
            sidebar = new FlowLayoutPanel();
            menuContainer = new FlowLayoutPanel();
            nightControlBox1 = new ReaLTaiizor.Controls.NightControlBox();
            label1 = new Label();
            btnHam = new PictureBox();
            panel1 = new Panel();
            dataGridView1 = new DataGridView();
            panel4.SuspendLayout();
            panel5.SuspendLayout();
            panel2.SuspendLayout();
            panel6.SuspendLayout();
            panel3.SuspendLayout();
            sidebar.SuspendLayout();
            menuContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)btnHam).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // sidebarTransition
            // 
            sidebarTransition.Interval = 10;
            // 
            // button3
            // 
            button3.BackColor = Color.FromArgb(23, 24, 29);
            button3.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button3.ForeColor = Color.White;
            button3.Image = (Image)resources.GetObject("button3.Image");
            button3.ImageAlign = ContentAlignment.MiddleLeft;
            button3.Location = new Point(-21, -11);
            button3.Name = "button3";
            button3.Padding = new Padding(45, 0, 0, 0);
            button3.Size = new Size(289, 119);
            button3.TabIndex = 0;
            button3.Text = "             Log Out";
            button3.TextAlign = ContentAlignment.MiddleLeft;
            button3.UseVisualStyleBackColor = false;
            // 
            // panel4
            // 
            panel4.Controls.Add(button3);
            panel4.Location = new Point(3, 243);
            panel4.Name = "panel4";
            panel4.Size = new Size(195, 76);
            panel4.TabIndex = 5;
            // 
            // button4
            // 
            button4.BackColor = Color.FromArgb(23, 24, 29);
            button4.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button4.ForeColor = Color.White;
            button4.Image = (Image)resources.GetObject("button4.Image");
            button4.ImageAlign = ContentAlignment.MiddleLeft;
            button4.Location = new Point(-21, -16);
            button4.Name = "button4";
            button4.Padding = new Padding(45, 0, 0, 0);
            button4.Size = new Size(289, 119);
            button4.TabIndex = 0;
            button4.Text = "            Overdue";
            button4.TextAlign = ContentAlignment.MiddleLeft;
            button4.UseVisualStyleBackColor = false;
            // 
            // panel5
            // 
            panel5.Controls.Add(button4);
            panel5.Location = new Point(3, 161);
            panel5.Name = "panel5";
            panel5.Size = new Size(195, 76);
            panel5.TabIndex = 5;
            // 
            // addTask
            // 
            addTask.BackColor = Color.FromArgb(32, 33, 36);
            addTask.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            addTask.ForeColor = Color.White;
            addTask.Image = (Image)resources.GetObject("addTask.Image");
            addTask.ImageAlign = ContentAlignment.MiddleLeft;
            addTask.Location = new Point(-9, -8);
            addTask.Name = "addTask";
            addTask.Padding = new Padding(45, 0, 0, 0);
            addTask.Size = new Size(289, 95);
            addTask.TabIndex = 0;
            addTask.Text = "             Add Task";
            addTask.TextAlign = ContentAlignment.MiddleLeft;
            addTask.UseVisualStyleBackColor = false;
            // 
            // tasks
            // 
            tasks.BackColor = Color.FromArgb(23, 24, 29);
            tasks.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tasks.ForeColor = Color.White;
            tasks.Image = (Image)resources.GetObject("tasks.Image");
            tasks.ImageAlign = ContentAlignment.MiddleLeft;
            tasks.Location = new Point(-12, -12);
            tasks.Margin = new Padding(0);
            tasks.Name = "tasks";
            tasks.Padding = new Padding(30, 0, 0, 0);
            tasks.Size = new Size(289, 119);
            tasks.TabIndex = 0;
            tasks.Text = "             Tasks";
            tasks.TextAlign = ContentAlignment.MiddleLeft;
            tasks.UseVisualStyleBackColor = false;
            // 
            // menuTransition
            // 
            menuTransition.Interval = 30;
            // 
            // panel2
            // 
            panel2.Controls.Add(tasks);
            panel2.Location = new Point(3, 3);
            panel2.Name = "panel2";
            panel2.Size = new Size(195, 76);
            panel2.TabIndex = 3;
            // 
            // button5
            // 
            button5.BackColor = Color.FromArgb(23, 24, 29);
            button5.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button5.ForeColor = Color.White;
            button5.Image = (Image)resources.GetObject("button5.Image");
            button5.ImageAlign = ContentAlignment.MiddleLeft;
            button5.Location = new Point(-21, -11);
            button5.Name = "button5";
            button5.Padding = new Padding(45, 0, 0, 0);
            button5.Size = new Size(289, 119);
            button5.TabIndex = 0;
            button5.Text = "             Dashboard";
            button5.TextAlign = ContentAlignment.MiddleLeft;
            button5.UseVisualStyleBackColor = false;
            // 
            // panel6
            // 
            panel6.Controls.Add(button5);
            panel6.Location = new Point(3, 3);
            panel6.Name = "panel6";
            panel6.Size = new Size(195, 76);
            panel6.TabIndex = 5;
            // 
            // panel3
            // 
            panel3.Controls.Add(addTask);
            panel3.Location = new Point(3, 85);
            panel3.Name = "panel3";
            panel3.Size = new Size(195, 76);
            panel3.TabIndex = 4;
            // 
            // sidebar
            // 
            sidebar.BackColor = Color.FromArgb(23, 24, 29);
            sidebar.Controls.Add(panel6);
            sidebar.Controls.Add(menuContainer);
            sidebar.Controls.Add(panel5);
            sidebar.Controls.Add(panel4);
            sidebar.Dock = DockStyle.Left;
            sidebar.Location = new Point(0, 42);
            sidebar.Name = "sidebar";
            sidebar.Size = new Size(231, 408);
            sidebar.TabIndex = 5;
            // 
            // menuContainer
            // 
            menuContainer.BackColor = Color.FromArgb(32, 33, 36);
            menuContainer.Controls.Add(panel2);
            menuContainer.Controls.Add(panel3);
            menuContainer.Location = new Point(0, 82);
            menuContainer.Margin = new Padding(0);
            menuContainer.Name = "menuContainer";
            menuContainer.Size = new Size(195, 76);
            menuContainer.TabIndex = 6;
            // 
            // nightControlBox1
            // 
            nightControlBox1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            nightControlBox1.BackColor = Color.Transparent;
            nightControlBox1.CloseHoverColor = Color.FromArgb(199, 80, 80);
            nightControlBox1.CloseHoverForeColor = Color.White;
            nightControlBox1.DefaultLocation = true;
            nightControlBox1.DisableMaximizeColor = Color.FromArgb(105, 105, 105);
            nightControlBox1.DisableMinimizeColor = Color.FromArgb(105, 105, 105);
            nightControlBox1.EnableCloseColor = Color.FromArgb(160, 160, 160);
            nightControlBox1.EnableMaximizeButton = true;
            nightControlBox1.EnableMaximizeColor = Color.FromArgb(160, 160, 160);
            nightControlBox1.EnableMinimizeButton = true;
            nightControlBox1.EnableMinimizeColor = Color.FromArgb(160, 160, 160);
            nightControlBox1.Location = new Point(661, 0);
            nightControlBox1.MaximizeHoverColor = Color.FromArgb(15, 255, 255, 255);
            nightControlBox1.MaximizeHoverForeColor = Color.White;
            nightControlBox1.MinimizeHoverColor = Color.FromArgb(15, 255, 255, 255);
            nightControlBox1.MinimizeHoverForeColor = Color.White;
            nightControlBox1.Name = "nightControlBox1";
            nightControlBox1.Size = new Size(139, 31);
            nightControlBox1.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(62, 9);
            label1.Name = "label1";
            label1.Size = new Size(93, 23);
            label1.TabIndex = 2;
            label1.Text = "Dashboard";
            // 
            // btnHam
            // 
            btnHam.Image = (Image)resources.GetObject("btnHam.Image");
            btnHam.Location = new Point(11, 9);
            btnHam.Name = "btnHam";
            btnHam.Size = new Size(45, 23);
            btnHam.SizeMode = PictureBoxSizeMode.CenterImage;
            btnHam.TabIndex = 2;
            btnHam.TabStop = false;
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(nightControlBox1);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(btnHam);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(800, 42);
            panel1.TabIndex = 4;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(250, 128);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(550, 265);
            dataGridView1.TabIndex = 3;
            // 
            // DashboardTemplate
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(sidebar);
            Controls.Add(panel1);
            Controls.Add(dataGridView1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "DashboardTemplate";
            Text = "DashboardTemplate";
            Load += DashboardTemplate_Load;
            panel4.ResumeLayout(false);
            panel5.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel6.ResumeLayout(false);
            panel3.ResumeLayout(false);
            sidebar.ResumeLayout(false);
            menuContainer.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)btnHam).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Timer sidebarTransition;
        private Button button3;
        private Panel panel4;
        private Button button4;
        private Panel panel5;
        private Button addTask;
        private Button tasks;
        private System.Windows.Forms.Timer menuTransition;
        private Panel panel2;
        private Button button5;
        private Panel panel6;
        private Panel panel3;
        private FlowLayoutPanel sidebar;
        private FlowLayoutPanel menuContainer;
        private ReaLTaiizor.Controls.NightControlBox nightControlBox1;
        private Label label1;
        private PictureBox btnHam;
        private Panel panel1;
        private DataGridView dataGridView1;
    }
}