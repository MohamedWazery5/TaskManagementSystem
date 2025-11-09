namespace TaskManagementSystem
{
    partial class CustomerDashboard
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CustomerDashboard));
            panel1 = new Panel();
            nightControlBox1 = new ReaLTaiizor.Controls.NightControlBox();
            label1 = new Label();
            btnHam = new PictureBox();
            sidebar = new FlowLayoutPanel();
            pnDashboard = new Panel();
            btnDashboard = new Button();
            menuContainer = new FlowLayoutPanel();
            pnTasks = new Panel();
            btnTasks = new Button();
            panel3 = new Panel();
            addTask = new Button();
            pnOverdue = new Panel();
            btnOverdue = new Button();
            pnLogout = new Panel();
            btnLogout = new Button();
            menuTransition = new System.Windows.Forms.Timer(components);
            sidebarTransition = new System.Windows.Forms.Timer(components);
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)btnHam).BeginInit();
            sidebar.SuspendLayout();
            pnDashboard.SuspendLayout();
            menuContainer.SuspendLayout();
            pnTasks.SuspendLayout();
            panel3.SuspendLayout();
            pnOverdue.SuspendLayout();
            pnLogout.SuspendLayout();
            SuspendLayout();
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
            panel1.Size = new Size(1010, 42);
            panel1.TabIndex = 1;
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
            nightControlBox1.Location = new Point(871, 0);
            nightControlBox1.MaximizeHoverColor = Color.FromArgb(15, 255, 255, 255);
            nightControlBox1.MaximizeHoverForeColor = Color.White;
            nightControlBox1.MinimizeHoverColor = Color.FromArgb(15, 255, 255, 255);
            nightControlBox1.MinimizeHoverForeColor = Color.White;
            nightControlBox1.Name = "nightControlBox1";
            nightControlBox1.Size = new Size(139, 31);
            nightControlBox1.TabIndex = 3;
            nightControlBox1.Click += nightControlBox1_Click;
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
            btnHam.Click += btnHam_Click;
            // 
            // sidebar
            // 
            sidebar.BackColor = Color.FromArgb(23, 24, 29);
            sidebar.Controls.Add(pnDashboard);
            sidebar.Controls.Add(menuContainer);
            sidebar.Controls.Add(pnOverdue);
            sidebar.Controls.Add(pnLogout);
            sidebar.Dock = DockStyle.Left;
            sidebar.Location = new Point(0, 42);
            sidebar.Name = "sidebar";
            sidebar.Size = new Size(218, 519);
            sidebar.TabIndex = 2;
            // 
            // pnDashboard
            // 
            pnDashboard.Controls.Add(btnDashboard);
            pnDashboard.Location = new Point(3, 3);
            pnDashboard.Name = "pnDashboard";
            pnDashboard.Size = new Size(195, 76);
            pnDashboard.TabIndex = 5;
            // 
            // btnDashboard
            // 
            btnDashboard.BackColor = Color.FromArgb(23, 24, 29);
            btnDashboard.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDashboard.ForeColor = Color.White;
            btnDashboard.Image = (Image)resources.GetObject("btnDashboard.Image");
            btnDashboard.ImageAlign = ContentAlignment.MiddleLeft;
            btnDashboard.Location = new Point(-21, -11);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Padding = new Padding(45, 0, 0, 0);
            btnDashboard.Size = new Size(289, 119);
            btnDashboard.TabIndex = 0;
            btnDashboard.Text = "             Dashboard";
            btnDashboard.TextAlign = ContentAlignment.MiddleLeft;
            btnDashboard.UseVisualStyleBackColor = false;
            btnDashboard.Click += btnDashboard_Click;
            // 
            // menuContainer
            // 
            menuContainer.BackColor = Color.FromArgb(32, 33, 36);
            menuContainer.Controls.Add(pnTasks);
            menuContainer.Controls.Add(panel3);
            menuContainer.Location = new Point(0, 82);
            menuContainer.Margin = new Padding(0);
            menuContainer.Name = "menuContainer";
            menuContainer.Size = new Size(195, 81);
            menuContainer.TabIndex = 6;
            // 
            // pnTasks
            // 
            pnTasks.Controls.Add(btnTasks);
            pnTasks.Location = new Point(3, 3);
            pnTasks.Name = "pnTasks";
            pnTasks.Size = new Size(195, 76);
            pnTasks.TabIndex = 3;
            pnTasks.Paint += panel2_Paint;
            // 
            // btnTasks
            // 
            btnTasks.BackColor = Color.FromArgb(23, 24, 29);
            btnTasks.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnTasks.ForeColor = Color.White;
            btnTasks.Image = (Image)resources.GetObject("btnTasks.Image");
            btnTasks.ImageAlign = ContentAlignment.MiddleLeft;
            btnTasks.Location = new Point(-12, -12);
            btnTasks.Margin = new Padding(0);
            btnTasks.Name = "btnTasks";
            btnTasks.Padding = new Padding(30, 0, 0, 0);
            btnTasks.Size = new Size(289, 119);
            btnTasks.TabIndex = 0;
            btnTasks.Text = "             Tasks";
            btnTasks.TextAlign = ContentAlignment.MiddleLeft;
            btnTasks.UseVisualStyleBackColor = false;
            btnTasks.Click += button1_Click;
            // 
            // panel3
            // 
            panel3.Controls.Add(addTask);
            panel3.Location = new Point(3, 85);
            panel3.Name = "panel3";
            panel3.Size = new Size(195, 76);
            panel3.TabIndex = 4;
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
            addTask.Click += addTask_Click;
            // 
            // pnOverdue
            // 
            pnOverdue.Controls.Add(btnOverdue);
            pnOverdue.Location = new Point(3, 166);
            pnOverdue.Name = "pnOverdue";
            pnOverdue.Size = new Size(195, 76);
            pnOverdue.TabIndex = 5;
            // 
            // btnOverdue
            // 
            btnOverdue.BackColor = Color.FromArgb(23, 24, 29);
            btnOverdue.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnOverdue.ForeColor = Color.White;
            btnOverdue.Image = (Image)resources.GetObject("btnOverdue.Image");
            btnOverdue.ImageAlign = ContentAlignment.MiddleLeft;
            btnOverdue.Location = new Point(-21, -16);
            btnOverdue.Name = "btnOverdue";
            btnOverdue.Padding = new Padding(45, 0, 0, 0);
            btnOverdue.Size = new Size(289, 119);
            btnOverdue.TabIndex = 0;
            btnOverdue.Text = "            Overdue";
            btnOverdue.TextAlign = ContentAlignment.MiddleLeft;
            btnOverdue.UseVisualStyleBackColor = false;
            btnOverdue.Click += btnOverdue_Click;
            // 
            // pnLogout
            // 
            pnLogout.Controls.Add(btnLogout);
            pnLogout.Location = new Point(3, 248);
            pnLogout.Name = "pnLogout";
            pnLogout.Size = new Size(195, 76);
            pnLogout.TabIndex = 5;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.FromArgb(23, 24, 29);
            btnLogout.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnLogout.ForeColor = Color.White;
            btnLogout.Image = (Image)resources.GetObject("btnLogout.Image");
            btnLogout.ImageAlign = ContentAlignment.MiddleLeft;
            btnLogout.Location = new Point(-21, -11);
            btnLogout.Name = "btnLogout";
            btnLogout.Padding = new Padding(45, 0, 0, 0);
            btnLogout.Size = new Size(289, 119);
            btnLogout.TabIndex = 0;
            btnLogout.Text = "             Log Out";
            btnLogout.TextAlign = ContentAlignment.MiddleLeft;
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // menuTransition
            // 
            menuTransition.Interval = 20;
            menuTransition.Tick += menuTransition_Tick;
            // 
            // sidebarTransition
            // 
            sidebarTransition.Interval = 10;
            sidebarTransition.Tick += sidebarTransition_Tick;
            // 
            // CustomerDashboard
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1010, 561);
            Controls.Add(sidebar);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "CustomerDashboard";
            Text = "CustomerDashboard";
            Load += CustomerDashboard_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)btnHam).EndInit();
            sidebar.ResumeLayout(false);
            pnDashboard.ResumeLayout(false);
            menuContainer.ResumeLayout(false);
            pnTasks.ResumeLayout(false);
            panel3.ResumeLayout(false);
            pnOverdue.ResumeLayout(false);
            pnLogout.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private Panel panel1;
        private PictureBox btnHam;
        private Label label1;
        private ReaLTaiizor.Controls.NightControlBox nightControlBox1;
        private FlowLayoutPanel sidebar;
        private Panel pnTasks;
        private Button btnTasks;
        private Panel pnOverdue;
        private Button btnOverdue;
        private Panel panel3;
        private Button addTask;
        private Panel pnLogout;
        private Button btnLogout;
        private FlowLayoutPanel menuContainer;
        private Panel pnDashboard;
        private Button btnDashboard;
        private System.Windows.Forms.Timer menuTransition;
        private System.Windows.Forms.Timer sidebarTransition;
    }
}