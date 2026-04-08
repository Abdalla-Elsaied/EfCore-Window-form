using EFCoreProject.Core;
using EFCoreProject.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace EFCoreProject
{
    public partial class CourseForm : Form
    {
        public CourseForm()
        {
            InitializeComponent();
        }
        AppDbContext db = new AppDbContext();
        private void CourseForm_Load(object sender, EventArgs e)
        {
            LoadData();
            LoadDepartments();
            LoadInstructors();
        }

        void LoadData()
        {
            dgvCourses.DataSource = db.Courses
                .Select(c => new
                {
                    c.Id,
                    c.Name,
                    c.Duration,
                    Department = c.Department.Name,
                    Instructor = c.Instructor.FirstName + " " + c.Instructor.LastName
                })
                .ToList();
        }

        void LoadDepartments()
        {
            cmbDepartment.DataSource = db.Departments.ToList();
            cmbDepartment.DisplayMember = "Name";
            cmbDepartment.ValueMember = "DepartmentId";
        }

        void LoadInstructors()
        {
            cmbInstructor.DataSource = db.Instructors.ToList();
            cmbInstructor.DisplayMember = "FirstName";
            cmbInstructor.ValueMember = "Id";
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var course = new Course
            {
                Name = txtName.Text,
                Duration = int.Parse(txtDuration.Text),
                DepartmentId = (int)cmbDepartment.SelectedValue,
                InstructorId = (int)cmbInstructor.SelectedValue
            };

            db.Courses.Add(course);
            db.SaveChanges();

            LoadData();

            MessageBox.Show("Added Successfully");
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            int id = (int)dgvCourses.CurrentRow.Cells["Id"].Value;

            var course = db.Courses.Find(id);

            course.Name = txtName.Text;
            course.Duration = int.Parse(txtDuration.Text);
            course.DepartmentId = (int)cmbDepartment.SelectedValue;
            course.InstructorId = (int)cmbInstructor.SelectedValue;

            db.SaveChanges();

            LoadData();

            MessageBox.Show("Updated Successfully");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int id = (int)dgvCourses.CurrentRow.Cells["Id"].Value;

            var course = db.Courses.Find(id);

            db.Courses.Remove(course);
            db.SaveChanges();

            LoadData();

            MessageBox.Show("Deleted Successfully");
        }

        private void dgvCourses_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            txtName.Text = dgvCourses.CurrentRow.Cells["Name"].Value.ToString();
            txtDuration.Text = dgvCourses.CurrentRow.Cells["Duration"].Value.ToString();
        }
    }
}
