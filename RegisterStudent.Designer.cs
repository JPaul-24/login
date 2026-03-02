namespace project_ni_jp_C_
{
    partial class RegisterStudent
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
            lblFirstname = new Label();
            lblLastname = new Label();
            lblCourse = new Label();
            lblSection = new Label();
            lblAge = new Label();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            cbCourse = new ComboBox();
            cbSection = new ComboBox();
            txtAge = new TextBox();
            btnSaverecord = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(217, 44);
            label1.Name = "label1";
            label1.Size = new Size(327, 25);
            label1.TabIndex = 0;
            label1.Text = "REGISTER STUDENT INFORMATION";
            // 
            // lblFirstname
            // 
            lblFirstname.AutoSize = true;
            lblFirstname.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFirstname.Location = new Point(69, 72);
            lblFirstname.Name = "lblFirstname";
            lblFirstname.Size = new Size(89, 21);
            lblFirstname.TabIndex = 1;
            lblFirstname.Text = "Firstname:";
            // 
            // lblLastname
            // 
            lblLastname.AutoSize = true;
            lblLastname.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLastname.Location = new Point(71, 116);
            lblLastname.Name = "lblLastname";
            lblLastname.Size = new Size(87, 21);
            lblLastname.TabIndex = 2;
            lblLastname.Text = "Lastname:";
            lblLastname.Click += label3_Click;
            // 
            // lblCourse
            // 
            lblCourse.AutoSize = true;
            lblCourse.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCourse.Location = new Point(71, 172);
            lblCourse.Name = "lblCourse";
            lblCourse.Size = new Size(66, 21);
            lblCourse.TabIndex = 3;
            lblCourse.Text = "Course:";
            // 
            // lblSection
            // 
            lblSection.AutoSize = true;
            lblSection.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSection.Location = new Point(64, 239);
            lblSection.Name = "lblSection";
            lblSection.Size = new Size(71, 21);
            lblSection.TabIndex = 4;
            lblSection.Text = "Section:";
            lblSection.Click += label5_Click;
            // 
            // lblAge
            // 
            lblAge.AutoSize = true;
            lblAge.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAge.Location = new Point(69, 303);
            lblAge.Name = "lblAge";
            lblAge.Size = new Size(44, 21);
            lblAge.TabIndex = 5;
            lblAge.Text = "Age:";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(179, 72);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(418, 38);
            textBox1.TabIndex = 6;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(179, 116);
            textBox2.Multiline = true;
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(418, 38);
            textBox2.TabIndex = 7;
            // 
            // cbCourse
            // 
            cbCourse.FormattingEnabled = true;
            cbCourse.Location = new Point(179, 174);
            cbCourse.Name = "cbCourse";
            cbCourse.Size = new Size(418, 23);
            cbCourse.TabIndex = 8;
            // 
            // cbSection
            // 
            cbSection.FormattingEnabled = true;
            cbSection.Location = new Point(179, 241);
            cbSection.Name = "cbSection";
            cbSection.Size = new Size(418, 23);
            cbSection.TabIndex = 9;
            // 
            // txtAge
            // 
            txtAge.Location = new Point(179, 303);
            txtAge.Multiline = true;
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(418, 38);
            txtAge.TabIndex = 10;
            // 
            // btnSaverecord
            // 
            btnSaverecord.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSaverecord.Location = new Point(247, 347);
            btnSaverecord.Name = "btnSaverecord";
            btnSaverecord.Size = new Size(262, 59);
            btnSaverecord.TabIndex = 11;
            btnSaverecord.Text = "Login";
            btnSaverecord.UseVisualStyleBackColor = true;
            // 
            // RegisterStudent
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnSaverecord);
            Controls.Add(txtAge);
            Controls.Add(cbSection);
            Controls.Add(cbCourse);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(lblAge);
            Controls.Add(lblSection);
            Controls.Add(lblCourse);
            Controls.Add(lblLastname);
            Controls.Add(lblFirstname);
            Controls.Add(label1);
            Name = "RegisterStudent";
            Text = "RegisterStudent";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label lblFirstname;
        private Label lblLastname;
        private Label lblCourse;
        private Label lblSection;
        private Label lblAge;
        private TextBox textBox1;
        private TextBox textBox2;
        private ComboBox cbCourse;
        private ComboBox cbSection;
        private TextBox txtAge;
        private Button btnSaverecord;
    }
}