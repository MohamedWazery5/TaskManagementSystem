namespace TaskManagementSystem
{
    partial class ReportForm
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
            PendingNum = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            InProgressNum = new Label();
            CompletedNum = new Label();
            LowNum = new Label();
            MediumNum = new Label();
            HighNum = new Label();
            label2 = new Label();
            AllTasksNum = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Nirmala UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(62, 180, 137);
            label1.Location = new Point(30, 12);
            label1.Name = "label1";
            label1.Size = new Size(178, 54);
            label1.TabIndex = 0;
            label1.Text = "Pending";
            label1.Click += label1_Click;
            // 
            // PendingNum
            // 
            PendingNum.AutoSize = true;
            PendingNum.Font = new Font("Microsoft Sans Serif", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            PendingNum.ForeColor = Color.FromArgb(255, 140, 66);
            PendingNum.Location = new Point(44, 103);
            PendingNum.Name = "PendingNum";
            PendingNum.Size = new Size(164, 29);
            PendingNum.TabIndex = 1;
            PendingNum.Text = "PendingNum";
            PendingNum.Click += PendingNum_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Nirmala UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.FromArgb(62, 180, 137);
            label3.Location = new Point(578, 12);
            label3.Name = "label3";
            label3.Size = new Size(230, 54);
            label3.TabIndex = 2;
            label3.Text = "Completed";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Nirmala UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.FromArgb(62, 180, 137);
            label4.Location = new Point(305, 12);
            label4.Name = "label4";
            label4.Size = new Size(222, 54);
            label4.TabIndex = 3;
            label4.Text = "InProgress";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Nirmala UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.FromArgb(62, 180, 137);
            label5.Location = new Point(49, 185);
            label5.Name = "label5";
            label5.Size = new Size(99, 54);
            label5.TabIndex = 4;
            label5.Text = "Low";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Nirmala UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.FromArgb(62, 180, 137);
            label6.Location = new Point(321, 185);
            label6.Name = "label6";
            label6.Size = new Size(180, 54);
            label6.TabIndex = 5;
            label6.Text = "Medium";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Nirmala UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.FromArgb(62, 180, 137);
            label7.Location = new Point(627, 185);
            label7.Name = "label7";
            label7.Size = new Size(114, 54);
            label7.TabIndex = 6;
            label7.Text = "High";
            // 
            // InProgressNum
            // 
            InProgressNum.AutoSize = true;
            InProgressNum.Font = new Font("Microsoft Sans Serif", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            InProgressNum.ForeColor = Color.FromArgb(0, 123, 255);
            InProgressNum.Location = new Point(333, 103);
            InProgressNum.Name = "InProgressNum";
            InProgressNum.Size = new Size(194, 29);
            InProgressNum.TabIndex = 7;
            InProgressNum.Text = "InProgressNum";
            InProgressNum.Click += InProgressNum_Click;
            // 
            // CompletedNum
            // 
            CompletedNum.AutoSize = true;
            CompletedNum.Font = new Font("Microsoft Sans Serif", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            CompletedNum.ForeColor = Color.FromArgb(40, 167, 69);
            CompletedNum.Location = new Point(613, 103);
            CompletedNum.Name = "CompletedNum";
            CompletedNum.Size = new Size(195, 29);
            CompletedNum.TabIndex = 8;
            CompletedNum.Text = "CompletedNum";
            CompletedNum.Click += CompletedNum_Click;
            // 
            // LowNum
            // 
            LowNum.AutoSize = true;
            LowNum.Font = new Font("Microsoft Sans Serif", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LowNum.ForeColor = Color.LightGreen;
            LowNum.Location = new Point(49, 290);
            LowNum.Name = "LowNum";
            LowNum.Size = new Size(115, 29);
            LowNum.TabIndex = 9;
            LowNum.Text = "LowNum";
            LowNum.Click += LowNum_Click;
            // 
            // MediumNum
            // 
            MediumNum.AutoSize = true;
            MediumNum.Font = new Font("Microsoft Sans Serif", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            MediumNum.ForeColor = Color.Gold;
            MediumNum.Location = new Point(344, 290);
            MediumNum.Name = "MediumNum";
            MediumNum.Size = new Size(160, 29);
            MediumNum.TabIndex = 10;
            MediumNum.Text = "MediumNum";
            MediumNum.Click += MediumNum_Click;
            // 
            // HighNum
            // 
            HighNum.AutoSize = true;
            HighNum.Font = new Font("Microsoft Sans Serif", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            HighNum.ForeColor = Color.FromArgb(220, 53, 69);
            HighNum.Location = new Point(637, 290);
            HighNum.Name = "HighNum";
            HighNum.Size = new Size(121, 29);
            HighNum.TabIndex = 11;
            HighNum.Text = "HighNum";
            HighNum.Click += HighNum_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Nirmala UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(62, 180, 137);
            label2.Location = new Point(321, 347);
            label2.Name = "label2";
            label2.Size = new Size(172, 54);
            label2.TabIndex = 12;
            label2.Text = "AllTasks";
            // 
            // AllTasksNum
            // 
            AllTasksNum.AutoSize = true;
            AllTasksNum.Font = new Font("Microsoft Sans Serif", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            AllTasksNum.ForeColor = Color.DimGray;
            AllTasksNum.Location = new Point(344, 423);
            AllTasksNum.Name = "AllTasksNum";
            AllTasksNum.Size = new Size(167, 29);
            AllTasksNum.TabIndex = 13;
            AllTasksNum.Text = "AllTasksNum";
            AllTasksNum.Click += AllTasksNum_Click;
            // 
            // ReportForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(939, 483);
            Controls.Add(AllTasksNum);
            Controls.Add(label2);
            Controls.Add(HighNum);
            Controls.Add(MediumNum);
            Controls.Add(LowNum);
            Controls.Add(CompletedNum);
            Controls.Add(InProgressNum);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(PendingNum);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "ReportForm";
            Text = "ReportForm";
            Load += ReportForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label PendingNum;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label InProgressNum;
        private Label CompletedNum;
        private Label LowNum;
        private Label MediumNum;
        private Label HighNum;
        private Label label2;
        private Label AllTasksNum;
    }
}