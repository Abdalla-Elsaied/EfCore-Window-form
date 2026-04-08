namespace EFCoreProject
{
    partial class CourseSessionForm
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
            dgvSessions = new DataGridView();
            btnAdd = new Button();
            btnDelete = new Button();
            btnUpdate = new Button();
            txtTitle = new TextBox();
            label1 = new Label();
            label3 = new Label();
            label2 = new Label();
            dtpDate = new DateTimePicker();
            cmbCourse = new ComboBox();
            cmbInstructor = new ComboBox();
            label4 = new Label();
            btnAttendance = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvSessions).BeginInit();
            SuspendLayout();
            // 
            // dgvSessions
            // 
            dgvSessions.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSessions.Location = new Point(-2, 1);
            dgvSessions.Name = "dgvSessions";
            dgvSessions.RowHeadersWidth = 51;
            dgvSessions.Size = new Size(804, 215);
            dgvSessions.TabIndex = 17;
            dgvSessions.CellContentClick += dgvSessions_CellContentClick;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(113, 409);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(94, 29);
            btnAdd.TabIndex = 28;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(478, 409);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(94, 29);
            btnDelete.TabIndex = 27;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(286, 409);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(94, 29);
            btnUpdate.TabIndex = 26;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // txtTitle
            // 
            txtTitle.Location = new Point(286, 222);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(250, 27);
            txtTitle.TabIndex = 34;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(109, 229);
            label1.Name = "label1";
            label1.Size = new Size(38, 20);
            label1.TabIndex = 31;
            label1.Text = "Title";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(110, 264);
            label3.Name = "label3";
            label3.Size = new Size(41, 20);
            label3.TabIndex = 30;
            label3.Text = "Date";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(110, 303);
            label2.Name = "label2";
            label2.Size = new Size(54, 20);
            label2.TabIndex = 29;
            label2.Text = "Course";
            // 
            // dtpDate
            // 
            dtpDate.Location = new Point(286, 259);
            dtpDate.Name = "dtpDate";
            dtpDate.Size = new Size(250, 27);
            dtpDate.TabIndex = 35;
            // 
            // cmbCourse
            // 
            cmbCourse.FormattingEnabled = true;
            cmbCourse.Location = new Point(286, 303);
            cmbCourse.Name = "cmbCourse";
            cmbCourse.Size = new Size(250, 28);
            cmbCourse.TabIndex = 36;
            // 
            // cmbInstructor
            // 
            cmbInstructor.FormattingEnabled = true;
            cmbInstructor.Location = new Point(286, 347);
            cmbInstructor.Name = "cmbInstructor";
            cmbInstructor.Size = new Size(250, 28);
            cmbInstructor.TabIndex = 37;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(113, 347);
            label4.Name = "label4";
            label4.Size = new Size(71, 20);
            label4.TabIndex = 38;
            label4.Text = "Instructor";
            // 
            // btnAttendance
            // 
            btnAttendance.Location = new Point(647, 409);
            btnAttendance.Name = "btnAttendance";
            btnAttendance.Size = new Size(94, 29);
            btnAttendance.TabIndex = 39;
            btnAttendance.Text = "Attendance";
            btnAttendance.UseVisualStyleBackColor = true;
            btnAttendance.Click += btnAttendance_Click;
            // 
            // CourseSessionForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnAttendance);
            Controls.Add(label4);
            Controls.Add(cmbInstructor);
            Controls.Add(cmbCourse);
            Controls.Add(dtpDate);
            Controls.Add(txtTitle);
            Controls.Add(label1);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(btnAdd);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(dgvSessions);
            Name = "CourseSessionForm";
            Text = "CourseSessionForm";
            Load += CourseSessionForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvSessions).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvSessions;
        private Button btnAdd;
        private Button btnDelete;
        private Button btnUpdate;
        private TextBox txtTitle;
        private Label label1;
        private Label label3;
        private Label label2;
        private DateTimePicker dtpDate;
        private ComboBox cmbCourse;
        private ComboBox cmbInstructor;
        private Label label4;
        private Button btnAttendance;
    }
}