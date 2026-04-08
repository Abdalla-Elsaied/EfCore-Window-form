namespace EFCoreProject
{
    partial class MainForm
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
            btnDepartments = new Button();
            btnStudents = new Button();
            btnCourses = new Button();
            btnInstructors = new Button();
            btnSessions = new Button();
            SuspendLayout();
            // 
            // btnDepartments
            // 
            btnDepartments.Location = new Point(297, 45);
            btnDepartments.Name = "btnDepartments";
            btnDepartments.Size = new Size(220, 47);
            btnDepartments.TabIndex = 0;
            btnDepartments.Text = "Departments";
            btnDepartments.UseVisualStyleBackColor = true;
            btnDepartments.Click += btnDepartments_Click;
            // 
            // btnStudents
            // 
            btnStudents.Location = new Point(297, 288);
            btnStudents.Name = "btnStudents";
            btnStudents.Size = new Size(220, 47);
            btnStudents.TabIndex = 3;
            btnStudents.Text = "Students";
            btnStudents.UseVisualStyleBackColor = true;
            btnStudents.Click += btnStudents_Click;
            // 
            // btnCourses
            // 
            btnCourses.Location = new Point(297, 216);
            btnCourses.Name = "btnCourses";
            btnCourses.Size = new Size(220, 47);
            btnCourses.TabIndex = 4;
            btnCourses.Text = "Courses";
            btnCourses.UseVisualStyleBackColor = true;
            btnCourses.Click += btnCourses_Click;
            // 
            // btnInstructors
            // 
            btnInstructors.Location = new Point(297, 128);
            btnInstructors.Name = "btnInstructors";
            btnInstructors.Size = new Size(220, 47);
            btnInstructors.TabIndex = 5;
            btnInstructors.Text = "Instructors";
            btnInstructors.UseVisualStyleBackColor = true;
            btnInstructors.Click += btnInstructors_Click;
            // 
            // btnSessions
            // 
            btnSessions.Location = new Point(297, 361);
            btnSessions.Name = "btnSessions";
            btnSessions.Size = new Size(220, 47);
            btnSessions.TabIndex = 6;
            btnSessions.Text = "Session";
            btnSessions.UseVisualStyleBackColor = true;
            btnSessions.Click += btnSessions_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnSessions);
            Controls.Add(btnInstructors);
            Controls.Add(btnCourses);
            Controls.Add(btnStudents);
            Controls.Add(btnDepartments);
            Name = "MainForm";
            Text = "MainForm";
            ResumeLayout(false);
        }

        #endregion

        private Button btnDepartments;
        private Button button2;
        private Button button3;
        private Button btnStudents;
        private Button btnCourses;
        private Button btnInstructors;
        private Button btnSessions;
    }
}