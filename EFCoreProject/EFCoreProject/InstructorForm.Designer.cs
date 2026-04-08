namespace EFCoreProject
{
    partial class InstructorForm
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
            dgvInstructors = new DataGridView();
            label2 = new Label();
            label3 = new Label();
            label1 = new Label();
            label4 = new Label();
            txtLastName = new TextBox();
            btnAdd = new Button();
            btnDelete = new Button();
            btnUpdate = new Button();
            cmbDepartment = new ComboBox();
            txtPhone = new TextBox();
            txtFirstName = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dgvInstructors).BeginInit();
            SuspendLayout();
            // 
            // dgvInstructors
            // 
            dgvInstructors.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvInstructors.Location = new Point(-2, -3);
            dgvInstructors.Name = "dgvInstructors";
            dgvInstructors.RowHeadersWidth = 51;
            dgvInstructors.Size = new Size(804, 215);
            dgvInstructors.TabIndex = 0;
            dgvInstructors.CellContentClick += dgvInstructors_CellContentClick;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(109, 318);
            label2.Name = "label2";
            label2.Size = new Size(50, 20);
            label2.TabIndex = 2;
            label2.Text = "Phone";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(109, 279);
            label3.Name = "label3";
            label3.Size = new Size(79, 20);
            label3.TabIndex = 3;
            label3.Text = "Last Name";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(108, 244);
            label1.Name = "label1";
            label1.Size = new Size(80, 20);
            label1.TabIndex = 4;
            label1.Text = "First Name";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(109, 356);
            label4.Name = "label4";
            label4.Size = new Size(89, 20);
            label4.TabIndex = 5;
            label4.Text = "Department";
            // 
            // txtLastName
            // 
            txtLastName.Location = new Point(285, 274);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(253, 27);
            txtLastName.TabIndex = 9;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(109, 409);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(94, 29);
            btnAdd.TabIndex = 12;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(589, 409);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(94, 29);
            btnDelete.TabIndex = 11;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(329, 409);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(94, 29);
            btnUpdate.TabIndex = 10;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // cmbDepartment
            // 
            cmbDepartment.FormattingEnabled = true;
            cmbDepartment.Location = new Point(285, 356);
            cmbDepartment.Name = "cmbDepartment";
            cmbDepartment.Size = new Size(253, 28);
            cmbDepartment.TabIndex = 13;
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(285, 315);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(253, 27);
            txtPhone.TabIndex = 14;
            // 
            // txtFirstName
            // 
            txtFirstName.Location = new Point(285, 237);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(253, 27);
            txtFirstName.TabIndex = 15;
            // 
            // InstructorForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(txtFirstName);
            Controls.Add(txtPhone);
            Controls.Add(cmbDepartment);
            Controls.Add(btnAdd);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(txtLastName);
            Controls.Add(label4);
            Controls.Add(label1);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(dgvInstructors);
            Name = "InstructorForm";
            Text = "InstructorForm";
            Load += InstructorForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvInstructors).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvInstructors;
        private Label label2;
        private Label label3;
        private Label label1;
        private Label label4;
        private TextBox textBox1;
        private TextBox textBox2;
        private TextBox textBox3;
        private TextBox txtLastName;
        private Button btnAdd;
        private Button btnDelete;
        private Button btnUpdate;
        private ComboBox cmbDepartment;
        private TextBox txtPhone;
        private TextBox txtFirstName;
    }
}