using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace EFCoreProject
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void btnDepartments_Click(object sender, EventArgs e)
        {
            DepartmentForm form = new DepartmentForm();
            form.ShowDialog();
        }

        private void btnInstructors_Click(object sender, EventArgs e)
        {
            new InstructorForm().ShowDialog();
        }

        private void btnCourses_Click(object sender, EventArgs e)
        {
            new CourseForm().ShowDialog();
        }

        private void btnStudents_Click(object sender, EventArgs e)
        {
            new StudentForm().ShowDialog();
        }

        private void btnSessions_Click(object sender, EventArgs e)
        {
            new CourseSessionForm().ShowDialog();
        }
    }
}
