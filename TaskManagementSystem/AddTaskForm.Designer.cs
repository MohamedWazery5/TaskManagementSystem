namespace TaskManagementSystem
{
    partial class AddTaskForm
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
            label1 = new Label();
            label2 = new Label();
            textBoxTitle = new TextBox();
            textBoxDesc = new TextBox();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            comboBoxPriority = new ComboBox();
            comboBoxStatus = new ComboBox();
            comboBoxCategory = new ComboBox();
            dateTimePicker1 = new DateTimePicker();
            button1 = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Nirmala UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(62, 180, 137);
            label1.Location = new Point(333, 29);
            label1.Margin = new Padding(5, 0, 5, 0);
            label1.Name = "label1";
            label1.Size = new Size(193, 54);
            label1.TabIndex = 0;
            label1.Text = "Add Task";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.DarkGray;
            label2.Location = new Point(25, 116);
            label2.Margin = new Padding(5, 0, 5, 0);
            label2.Name = "label2";
            label2.Size = new Size(46, 20);
            label2.TabIndex = 1;
            label2.Text = "Title";
            // 
            // textBoxTitle
            // 
            textBoxTitle.BackColor = SystemColors.Menu;
            textBoxTitle.BorderStyle = BorderStyle.None;
            textBoxTitle.ForeColor = Color.FromArgb(62, 180, 137);
            textBoxTitle.Location = new Point(25, 145);
            textBoxTitle.Margin = new Padding(5, 4, 5, 4);
            textBoxTitle.Multiline = true;
            textBoxTitle.Name = "textBoxTitle";
            textBoxTitle.Size = new Size(370, 42);
            textBoxTitle.TabIndex = 2;
            textBoxTitle.TextChanged += textBoxTitle_TextChanged;
            // 
            // textBoxDesc
            // 
            textBoxDesc.BackColor = SystemColors.Menu;
            textBoxDesc.BorderStyle = BorderStyle.None;
            textBoxDesc.ForeColor = Color.FromArgb(62, 180, 137);
            textBoxDesc.Location = new Point(25, 246);
            textBoxDesc.Margin = new Padding(5, 4, 5, 4);
            textBoxDesc.Multiline = true;
            textBoxDesc.Name = "textBoxDesc";
            textBoxDesc.Size = new Size(370, 42);
            textBoxDesc.TabIndex = 4;
            textBoxDesc.TextChanged += textBoxDesc_TextChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.DarkGray;
            label3.Location = new Point(25, 218);
            label3.Margin = new Padding(5, 0, 5, 0);
            label3.Name = "label3";
            label3.Size = new Size(106, 20);
            label3.TabIndex = 3;
            label3.Text = "Description";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.DarkGray;
            label4.Location = new Point(25, 323);
            label4.Margin = new Padding(5, 0, 5, 0);
            label4.Name = "label4";
            label4.Size = new Size(89, 20);
            label4.TabIndex = 5;
            label4.Text = "Due Date";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.DarkGray;
            label5.Location = new Point(442, 219);
            label5.Margin = new Padding(5, 0, 5, 0);
            label5.Name = "label5";
            label5.Size = new Size(63, 20);
            label5.TabIndex = 7;
            label5.Text = "Status";
            label5.Click += label5_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.DarkGray;
            label6.Location = new Point(442, 117);
            label6.Margin = new Padding(5, 0, 5, 0);
            label6.Name = "label6";
            label6.Size = new Size(70, 20);
            label6.TabIndex = 9;
            label6.Text = "Priority";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.DarkGray;
            label7.Location = new Point(442, 324);
            label7.Margin = new Padding(5, 0, 5, 0);
            label7.Name = "label7";
            label7.Size = new Size(84, 20);
            label7.TabIndex = 11;
            label7.Text = "Category";
            // 
            // comboBoxPriority
            // 
            comboBoxPriority.BackColor = SystemColors.Menu;
            comboBoxPriority.ForeColor = Color.FromArgb(62, 180, 137);
            comboBoxPriority.FormattingEnabled = true;
            comboBoxPriority.Location = new Point(442, 154);
            comboBoxPriority.Margin = new Padding(5, 4, 5, 4);
            comboBoxPriority.Name = "comboBoxPriority";
            comboBoxPriority.Size = new Size(280, 33);
            comboBoxPriority.TabIndex = 13;
            comboBoxPriority.SelectedIndexChanged += comboBoxPriority_SelectedIndexChanged;
            // 
            // comboBoxStatus
            // 
            comboBoxStatus.BackColor = SystemColors.Menu;
            comboBoxStatus.ForeColor = Color.FromArgb(62, 180, 137);
            comboBoxStatus.FormattingEnabled = true;
            comboBoxStatus.Location = new Point(442, 255);
            comboBoxStatus.Margin = new Padding(5, 4, 5, 4);
            comboBoxStatus.Name = "comboBoxStatus";
            comboBoxStatus.Size = new Size(280, 33);
            comboBoxStatus.TabIndex = 14;
            comboBoxStatus.SelectedIndexChanged += comboBoxStatus_SelectedIndexChanged;
            // 
            // comboBoxCategory
            // 
            comboBoxCategory.BackColor = SystemColors.Menu;
            comboBoxCategory.ForeColor = Color.FromArgb(62, 180, 137);
            comboBoxCategory.FormattingEnabled = true;
            comboBoxCategory.Location = new Point(442, 360);
            comboBoxCategory.Margin = new Padding(5, 4, 5, 4);
            comboBoxCategory.Name = "comboBoxCategory";
            comboBoxCategory.Size = new Size(280, 33);
            comboBoxCategory.TabIndex = 15;
            comboBoxCategory.SelectedIndexChanged += comboBoxCategory_SelectedIndexChanged;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.CalendarForeColor = Color.White;
            dateTimePicker1.CalendarMonthBackground = SystemColors.ScrollBar;
            dateTimePicker1.CalendarTitleBackColor = Color.FromArgb(62, 180, 137);
            dateTimePicker1.CalendarTrailingForeColor = Color.FromArgb(62, 180, 137);
            dateTimePicker1.Location = new Point(25, 360);
            dateTimePicker1.Margin = new Padding(5, 4, 5, 4);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(368, 30);
            dateTimePicker1.TabIndex = 16;
            dateTimePicker1.ValueChanged += dateTimePicker1_ValueChanged;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(62, 180, 137);
            button1.Location = new Point(218, 420);
            button1.Margin = new Padding(5, 4, 5, 4);
            button1.Name = "button1";
            button1.Size = new Size(463, 69);
            button1.TabIndex = 17;
            button1.Text = "ADD";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // AddTaskForm
            // 
            AutoScaleDimensions = new SizeF(13F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1029, 521);
            Controls.Add(button1);
            Controls.Add(dateTimePicker1);
            Controls.Add(comboBoxCategory);
            Controls.Add(comboBoxStatus);
            Controls.Add(comboBoxPriority);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(textBoxDesc);
            Controls.Add(label3);
            Controls.Add(textBoxTitle);
            Controls.Add(label2);
            Controls.Add(label1);
            Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ForeColor = SystemColors.ButtonHighlight;
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(5, 4, 5, 4);
            Name = "AddTaskForm";
            Text = "AddTaskForm";
            Load += AddTaskForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox textBoxTitle;
        private TextBox textBoxDesc;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private ComboBox comboBoxPriority;
        private ComboBox comboBoxStatus;
        private ComboBox comboBoxCategory;
        private DateTimePicker dateTimePicker1;
        private Button button1;
    }
}