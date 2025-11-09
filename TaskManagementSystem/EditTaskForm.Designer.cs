namespace TaskManagementSystem
{
    partial class EditTaskForm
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
            button1 = new Button();
            dateTimePicker1 = new DateTimePicker();
            comboBoxCategory = new ComboBox();
            comboBoxStatus = new ComboBox();
            comboBoxPriority = new ComboBox();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            textBoxDesc = new TextBox();
            label3 = new Label();
            textBoxTitle = new TextBox();
            label2 = new Label();
            label1 = new Label();
            SuspendLayout();
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(62, 180, 137);
            button1.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.White;
            button1.Location = new Point(193, 399);
            button1.Margin = new Padding(5, 4, 5, 4);
            button1.Name = "button1";
            button1.Size = new Size(463, 69);
            button1.TabIndex = 31;
            button1.Text = "Save";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.CalendarFont = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dateTimePicker1.CalendarForeColor = Color.White;
            dateTimePicker1.CalendarMonthBackground = SystemColors.ScrollBar;
            dateTimePicker1.CalendarTitleBackColor = Color.FromArgb(62, 180, 137);
            dateTimePicker1.CalendarTrailingForeColor = Color.FromArgb(62, 180, 137);
            dateTimePicker1.Location = new Point(14, 333);
            dateTimePicker1.Margin = new Padding(5, 4, 5, 4);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(368, 27);
            dateTimePicker1.TabIndex = 30;
            // 
            // comboBoxCategory
            // 
            comboBoxCategory.BackColor = SystemColors.Menu;
            comboBoxCategory.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            comboBoxCategory.ForeColor = Color.FromArgb(62, 180, 137);
            comboBoxCategory.FormattingEnabled = true;
            comboBoxCategory.Location = new Point(426, 327);
            comboBoxCategory.Margin = new Padding(5, 4, 5, 4);
            comboBoxCategory.Name = "comboBoxCategory";
            comboBoxCategory.Size = new Size(281, 33);
            comboBoxCategory.TabIndex = 29;
            // 
            // comboBoxStatus
            // 
            comboBoxStatus.BackColor = SystemColors.Menu;
            comboBoxStatus.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            comboBoxStatus.ForeColor = Color.FromArgb(62, 180, 137);
            comboBoxStatus.FormattingEnabled = true;
            comboBoxStatus.Location = new Point(426, 228);
            comboBoxStatus.Margin = new Padding(5, 4, 5, 4);
            comboBoxStatus.Name = "comboBoxStatus";
            comboBoxStatus.Size = new Size(281, 33);
            comboBoxStatus.TabIndex = 28;
            // 
            // comboBoxPriority
            // 
            comboBoxPriority.BackColor = SystemColors.Menu;
            comboBoxPriority.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            comboBoxPriority.ForeColor = Color.FromArgb(62, 180, 137);
            comboBoxPriority.FormattingEnabled = true;
            comboBoxPriority.Location = new Point(426, 127);
            comboBoxPriority.Margin = new Padding(5, 4, 5, 4);
            comboBoxPriority.Name = "comboBoxPriority";
            comboBoxPriority.Size = new Size(281, 33);
            comboBoxPriority.TabIndex = 27;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.DarkGray;
            label7.Location = new Point(426, 302);
            label7.Margin = new Padding(5, 0, 5, 0);
            label7.Name = "label7";
            label7.Size = new Size(84, 20);
            label7.TabIndex = 26;
            label7.Text = "Category";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.DarkGray;
            label6.Location = new Point(426, 95);
            label6.Margin = new Padding(5, 0, 5, 0);
            label6.Name = "label6";
            label6.Size = new Size(70, 20);
            label6.TabIndex = 25;
            label6.Text = "Priority";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.DarkGray;
            label5.Location = new Point(426, 197);
            label5.Margin = new Padding(5, 0, 5, 0);
            label5.Name = "label5";
            label5.Size = new Size(63, 20);
            label5.TabIndex = 24;
            label5.Text = "Status";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.DarkGray;
            label4.Location = new Point(14, 296);
            label4.Margin = new Padding(5, 0, 5, 0);
            label4.Name = "label4";
            label4.Size = new Size(89, 20);
            label4.TabIndex = 23;
            label4.Text = "Due Date";
            // 
            // textBoxDesc
            // 
            textBoxDesc.BackColor = SystemColors.Menu;
            textBoxDesc.BorderStyle = BorderStyle.None;
            textBoxDesc.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxDesc.ForeColor = Color.FromArgb(62, 180, 137);
            textBoxDesc.Location = new Point(14, 219);
            textBoxDesc.Margin = new Padding(5, 4, 5, 4);
            textBoxDesc.Multiline = true;
            textBoxDesc.Name = "textBoxDesc";
            textBoxDesc.Size = new Size(370, 42);
            textBoxDesc.TabIndex = 22;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.DarkGray;
            label3.Location = new Point(14, 191);
            label3.Margin = new Padding(5, 0, 5, 0);
            label3.Name = "label3";
            label3.Size = new Size(106, 20);
            label3.TabIndex = 21;
            label3.Text = "Description";
            // 
            // textBoxTitle
            // 
            textBoxTitle.BackColor = SystemColors.Menu;
            textBoxTitle.BorderStyle = BorderStyle.None;
            textBoxTitle.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxTitle.ForeColor = Color.FromArgb(62, 180, 137);
            textBoxTitle.Location = new Point(14, 118);
            textBoxTitle.Margin = new Padding(5, 4, 5, 4);
            textBoxTitle.Multiline = true;
            textBoxTitle.Name = "textBoxTitle";
            textBoxTitle.Size = new Size(370, 42);
            textBoxTitle.TabIndex = 20;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.DarkGray;
            label2.Location = new Point(14, 89);
            label2.Margin = new Padding(5, 0, 5, 0);
            label2.Name = "label2";
            label2.Size = new Size(46, 20);
            label2.TabIndex = 19;
            label2.Text = "Title";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Nirmala UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(62, 180, 137);
            label1.Location = new Point(309, -8);
            label1.Margin = new Padding(5, 0, 5, 0);
            label1.Name = "label1";
            label1.Size = new Size(188, 54);
            label1.TabIndex = 18;
            label1.Text = "Edit Task";
            // 
            // EditTaskForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(870, 494);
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
            FormBorderStyle = FormBorderStyle.None;
            Name = "EditTaskForm";
            Text = "EditTaskForm";
            Load += EditTaskForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private DateTimePicker dateTimePicker1;
        private ComboBox comboBoxCategory;
        private ComboBox comboBoxStatus;
        private ComboBox comboBoxPriority;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private TextBox textBoxDesc;
        private Label label3;
        private TextBox textBoxTitle;
        private Label label2;
        private Label label1;
    }
}