namespace TaskManagementSystem
{
    partial class TasksForm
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TasksForm));
            dataGridView1 = new DataGridView();
            textBoxSearch = new TextBox();
            btnSearch = new Button();
            panel1 = new Panel();
            btnPriority = new Button();
            comboBox1 = new ComboBox();
            comboBoxPag = new ComboBox();
            label1 = new Label();
            panel2 = new Panel();
            pictureBoxNext = new PictureBox();
            pictureBoxPrev = new PictureBox();
            panel3 = new Panel();
            pageNum = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxNext).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxPrev).BeginInit();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.Font = new Font("Microsoft Sans Serif", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.Black;
            dataGridViewCellStyle1.NullValue = null;
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(62, 180, 137);
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dataGridView1.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dataGridView1.BackgroundColor = SystemColors.ButtonHighlight;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = SystemColors.Control;
            dataGridViewCellStyle2.Font = new Font("Microsoft Sans Serif", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(62, 180, 137);
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = SystemColors.Window;
            dataGridViewCellStyle3.Font = new Font("Microsoft Sans Serif", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(62, 180, 137);
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dataGridView1.DefaultCellStyle = dataGridViewCellStyle3;
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.Location = new Point(0, 0);
            dataGridView1.Name = "dataGridView1";
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle4.BackColor = SystemColors.Control;
            dataGridViewCellStyle4.Font = new Font("Microsoft Sans Serif", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle4.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(62, 180, 137);
            dataGridViewCellStyle4.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
            dataGridView1.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            dataGridView1.RowHeadersWidth = 51;
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle5.Font = new Font("Microsoft Sans Serif", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle5.SelectionBackColor = Color.FromArgb(62, 180, 137);
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.True;
            dataGridView1.RowsDefaultCellStyle = dataGridViewCellStyle5;
            dataGridView1.Size = new Size(890, 358);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // textBoxSearch
            // 
            textBoxSearch.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            textBoxSearch.BackColor = SystemColors.Menu;
            textBoxSearch.BorderStyle = BorderStyle.None;
            textBoxSearch.Font = new Font("Nirmala UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textBoxSearch.Location = new Point(21, 103);
            textBoxSearch.Multiline = true;
            textBoxSearch.Name = "textBoxSearch";
            textBoxSearch.Size = new Size(185, 50);
            textBoxSearch.TabIndex = 1;
            textBoxSearch.TextChanged += textBoxSearch_TextChanged;
            // 
            // btnSearch
            // 
            btnSearch.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnSearch.Font = new Font("Nirmala UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSearch.Image = (Image)resources.GetObject("btnSearch.Image");
            btnSearch.ImageAlign = ContentAlignment.MiddleLeft;
            btnSearch.Location = new Point(223, 103);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(135, 50);
            btnSearch.TabIndex = 2;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // panel1
            // 
            panel1.Controls.Add(btnPriority);
            panel1.Controls.Add(comboBox1);
            panel1.Controls.Add(comboBoxPag);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(textBoxSearch);
            panel1.Controls.Add(btnSearch);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(890, 153);
            panel1.TabIndex = 3;
            panel1.Paint += panel1_Paint;
            // 
            // btnPriority
            // 
            btnPriority.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnPriority.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnPriority.Location = new Point(508, 120);
            btnPriority.Name = "btnPriority";
            btnPriority.Size = new Size(134, 33);
            btnPriority.TabIndex = 6;
            btnPriority.Text = "Priority Filter";
            btnPriority.UseVisualStyleBackColor = true;
            btnPriority.Click += btnPriority_Click;
            // 
            // comboBox1
            // 
            comboBox1.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            comboBox1.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(648, 120);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(168, 33);
            comboBox1.TabIndex = 5;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // comboBoxPag
            // 
            comboBoxPag.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            comboBoxPag.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            comboBoxPag.FormattingEnabled = true;
            comboBoxPag.Location = new Point(836, 120);
            comboBoxPag.Name = "comboBoxPag";
            comboBoxPag.Size = new Size(54, 33);
            comboBoxPag.TabIndex = 4;
            comboBoxPag.SelectedIndexChanged += comboBoxPag_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top;
            label1.AutoSize = true;
            label1.Font = new Font("Nirmala UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(62, 180, 137);
            label1.Location = new Point(355, 9);
            label1.Name = "label1";
            label1.Size = new Size(151, 41);
            label1.TabIndex = 3;
            label1.Text = "ALL Tasks";
            // 
            // panel2
            // 
            panel2.Controls.Add(dataGridView1);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(0, 153);
            panel2.Name = "panel2";
            panel2.Size = new Size(890, 358);
            panel2.TabIndex = 4;
            // 
            // pictureBoxNext
            // 
            pictureBoxNext.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            pictureBoxNext.Image = (Image)resources.GetObject("pictureBoxNext.Image");
            pictureBoxNext.Location = new Point(825, 60);
            pictureBoxNext.Name = "pictureBoxNext";
            pictureBoxNext.Size = new Size(65, 65);
            pictureBoxNext.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxNext.TabIndex = 5;
            pictureBoxNext.TabStop = false;
            pictureBoxNext.Click += pictureBox1_Click;
            // 
            // pictureBoxPrev
            // 
            pictureBoxPrev.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            pictureBoxPrev.Image = (Image)resources.GetObject("pictureBoxPrev.Image");
            pictureBoxPrev.Location = new Point(0, 60);
            pictureBoxPrev.Name = "pictureBoxPrev";
            pictureBoxPrev.Size = new Size(65, 65);
            pictureBoxPrev.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxPrev.TabIndex = 6;
            pictureBoxPrev.TabStop = false;
            pictureBoxPrev.Click += pictureBox2_Click;
            // 
            // panel3
            // 
            panel3.Controls.Add(pageNum);
            panel3.Controls.Add(pictureBoxNext);
            panel3.Controls.Add(pictureBoxPrev);
            panel3.Dock = DockStyle.Bottom;
            panel3.Location = new Point(0, 386);
            panel3.Name = "panel3";
            panel3.Size = new Size(890, 125);
            panel3.TabIndex = 7;
            panel3.Resize += panel3_Resize;
            // 
            // pageNum
            // 
            pageNum.AutoSize = true;
            pageNum.Font = new Font("Nirmala UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            pageNum.ForeColor = Color.FromArgb(62, 180, 137);
            pageNum.Location = new Point(347, 94);
            pageNum.Name = "pageNum";
            pageNum.Size = new Size(140, 28);
            pageNum.TabIndex = 7;
            pageNum.Text = "Page Number";
            // 
            // TasksForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(890, 511);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "TasksForm";
            Text = "TasksForm";
            Load += TasksForm_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBoxNext).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxPrev).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridView1;
        private TextBox textBoxSearch;
        private Button btnSearch;
        private Panel panel1;
        private Label label1;
        private Panel panel2;
        private ComboBox comboBoxPag;
        private PictureBox pictureBoxNext;
        private PictureBox pictureBoxPrev;
        private Panel panel3;
        private Label pageNum;
        private ComboBox comboBox1;
        private Button btnPriority;
    }
}