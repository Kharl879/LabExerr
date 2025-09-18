namespace StudentInfoApplication
{
    partial class frmStudentInfo
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtFirstName = new TextBox();
            txtID = new TextBox();
            txtLastName = new TextBox();
            btnAddStudent = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            lstID = new ListBox();
            lstFirstName = new ListBox();
            lstLastName = new ListBox();
            SuspendLayout();
            // 
            // txtFirstName
            // 
            txtFirstName.Location = new Point(331, 70);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(135, 23);
            txtFirstName.TabIndex = 0;
            // 
            // txtID
            // 
            txtID.Location = new Point(27, 70);
            txtID.Name = "txtID";
            txtID.Size = new Size(135, 23);
            txtID.TabIndex = 1;
            // 
            // txtLastName
            // 
            txtLastName.Location = new Point(181, 70);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(135, 23);
            txtLastName.TabIndex = 2;
            // 
            // btnAddStudent
            // 
            btnAddStudent.Location = new Point(504, 70);
            btnAddStudent.Name = "btnAddStudent";
            btnAddStudent.Size = new Size(75, 23);
            btnAddStudent.TabIndex = 3;
            btnAddStudent.Text = "Submit";
            btnAddStudent.UseVisualStyleBackColor = true;
            btnAddStudent.Click += new EventHandler(this.btnAddStudent_Click);

            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(27, 42);
            label1.Name = "label1";
            label1.Size = new Size(67, 15);
            label1.TabIndex = 4;
            label1.Text = "Student ID*";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(181, 42);
            label2.Name = "label2";
            label2.Size = new Size(68, 15);
            label2.TabIndex = 5;
            label2.Text = "Last Name*";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(331, 42);
            label3.Name = "label3";
            label3.Size = new Size(69, 15);
            label3.TabIndex = 6;
            label3.Text = "First Name*";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(27, 161);
            label4.Name = "label4";
            label4.Size = new Size(83, 15);
            label4.TabIndex = 7;
            label4.Text = "Student ID List";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(181, 161);
            label5.Name = "label5";
            label5.Size = new Size(85, 15);
            label5.TabIndex = 8;
            label5.Text = "First Name List";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(331, 161);
            label6.Name = "label6";
            label6.Size = new Size(84, 15);
            label6.TabIndex = 9;
            label6.Text = "Last Name List";
            // 
            // lstID
            // 
            lstID.FormattingEnabled = true;
            lstID.ItemHeight = 15;
            lstID.Location = new Point(27, 188);
            lstID.Name = "lstID";
            lstID.Size = new Size(120, 139);
            lstID.TabIndex = 10;
            // 
            // lstFirstName
            // 
            lstFirstName.FormattingEnabled = true;
            lstFirstName.ItemHeight = 15;
            lstFirstName.Location = new Point(181, 188);
            lstFirstName.Name = "lstFirstName";
            lstFirstName.Size = new Size(120, 139);
            lstFirstName.TabIndex = 11;
            // 
            // lstLastName
            // 
            lstLastName.FormattingEnabled = true;
            lstLastName.ItemHeight = 15;
            lstLastName.Location = new Point(331, 188);
            lstLastName.Name = "lstLastName";
            lstLastName.Size = new Size(120, 139);
            lstLastName.TabIndex = 12;
            // 
            // frmStudentInfo
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(591, 450);
            Controls.Add(lstLastName);
            Controls.Add(lstFirstName);
            Controls.Add(lstID);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnAddStudent);
            Controls.Add(txtLastName);
            Controls.Add(txtID);
            Controls.Add(txtFirstName);
            Name = "frmStudentInfo";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtFirstName;
        private TextBox txtID;
        private TextBox txtLastName;
        private Button btnAddStudent;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private ListBox lstID;
        private ListBox lstFirstName;
        private ListBox lstLastName;
    }
}
