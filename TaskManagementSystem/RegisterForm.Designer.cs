namespace TaskManagementSystem
{
    partial class RegisterForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RegisterForm));
            label1 = new Label();
            textBoxName = new TextBox();
            button1 = new Button();
            label4 = new Label();
            textBoxEmail = new TextBox();
            label5 = new Label();
            textBoxPassword = new TextBox();
            label6 = new Label();
            button2 = new Button();
            label2 = new Label();
            label3 = new Label();
            picTogglePassword = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)picTogglePassword).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            resources.ApplyResources(label1, "label1");
            label1.BackColor = Color.White;
            label1.ForeColor = SystemColors.ControlDark;
            label1.Name = "label1";
            // 
            // textBoxName
            // 
            textBoxName.BackColor = Color.FromArgb(230, 231, 233);
            textBoxName.BorderStyle = BorderStyle.None;
            resources.ApplyResources(textBoxName, "textBoxName");
            textBoxName.ForeColor = Color.FromArgb(62, 180, 137);
            textBoxName.Name = "textBoxName";
            textBoxName.TextChanged += textBoxName_TextChanged;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(62, 180, 137);
            resources.ApplyResources(button1, "button1");
            button1.ForeColor = Color.White;
            button1.Name = "button1";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // label4
            // 
            resources.ApplyResources(label4, "label4");
            label4.ForeColor = Color.FromArgb(62, 180, 137);
            label4.Name = "label4";
            // 
            // textBoxEmail
            // 
            textBoxEmail.BackColor = Color.FromArgb(230, 231, 233);
            textBoxEmail.BorderStyle = BorderStyle.None;
            resources.ApplyResources(textBoxEmail, "textBoxEmail");
            textBoxEmail.ForeColor = Color.FromArgb(62, 180, 137);
            textBoxEmail.Name = "textBoxEmail";
            // 
            // label5
            // 
            resources.ApplyResources(label5, "label5");
            label5.BackColor = Color.White;
            label5.ForeColor = SystemColors.ControlDark;
            label5.Name = "label5";
            // 
            // textBoxPassword
            // 
            textBoxPassword.BackColor = Color.FromArgb(230, 231, 233);
            textBoxPassword.BorderStyle = BorderStyle.None;
            resources.ApplyResources(textBoxPassword, "textBoxPassword");
            textBoxPassword.ForeColor = Color.FromArgb(62, 180, 137);
            textBoxPassword.Name = "textBoxPassword";
            // 
            // label6
            // 
            resources.ApplyResources(label6, "label6");
            label6.BackColor = Color.White;
            label6.ForeColor = SystemColors.ControlDark;
            label6.Name = "label6";
            // 
            // button2
            // 
            button2.BackColor = Color.White;
            resources.ApplyResources(button2, "button2");
            button2.ForeColor = Color.FromArgb(62, 180, 137);
            button2.Name = "button2";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // label2
            // 
            resources.ApplyResources(label2, "label2");
            label2.ForeColor = SystemColors.ControlDark;
            label2.Name = "label2";
            label2.Click += label2_Click_1;
            // 
            // label3
            // 
            resources.ApplyResources(label3, "label3");
            label3.ForeColor = Color.FromArgb(62, 180, 137);
            label3.Name = "label3";
            label3.Click += label3_Click;
            // 
            // picTogglePassword
            // 
            picTogglePassword.Image = Properties.Resources.delete;
            resources.ApplyResources(picTogglePassword, "picTogglePassword");
            picTogglePassword.Name = "picTogglePassword";
            picTogglePassword.TabStop = false;
            picTogglePassword.Click += picTogglePassword_Click;
            // 
            // RegisterForm
            // 
            resources.ApplyResources(this, "$this");
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(picTogglePassword);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(button2);
            Controls.Add(textBoxPassword);
            Controls.Add(label6);
            Controls.Add(textBoxEmail);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(button1);
            Controls.Add(textBoxName);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "RegisterForm";
            Load += RegisterForm_Load;
            ((System.ComponentModel.ISupportInitialize)picTogglePassword).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox textBoxName;
        private Button button1;
        private Label label4;
        private TextBox textBoxEmail;
        private Label label5;
        private TextBox textBoxPassword;
        private Label label6;
        private Button button2;
        private Label label2;
        private Label label3;
        private PictureBox picTogglePassword;
    }
}