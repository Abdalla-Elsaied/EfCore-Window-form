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
    public partial class InstructorForm : Form
    {
        public InstructorForm()
        {
            InitializeComponent();
        }

        AppDbContext db = new AppDbContext();
        private void InstructorForm_Load(object sender, EventArgs e)
        {
            LoadData();
            LoadDepartments();
        }
        void LoadData()
        {
            dgvInstructors.DataSource = db.Instructors
                .Select(i => new
                {
                    i.Id,
                    i.FirstName,
                    i.LastName,
                    i.Phone,
                    Department = i.Department.Name
                })
                .ToList();
        }

        void LoadDepartments()
        {
            cmbDepartment.DataSource = db.Departments.ToList();
            cmbDepartment.DisplayMember = "Name";        // what user sees
            cmbDepartment.ValueMember = "DepartmentId";  // actual value
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var instructor = new Instructor
            {
                FirstName = txtFirstName.Text,
                LastName = txtLastName.Text,
                Phone = txtPhone.Text,
                DepartmentId = (int)cmbDepartment.SelectedValue
            };

            db.Instructors.Add(instructor);
            db.SaveChanges();

            LoadData();

            MessageBox.Show("Added Successfully");
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            int id = (int)dgvInstructors.CurrentRow.Cells["Id"].Value;

            var instructor = db.Instructors.Find(id);

            instructor.FirstName = txtFirstName.Text;
            instructor.LastName = txtLastName.Text;
            instructor.Phone = txtPhone.Text;
            instructor.DepartmentId = (int)cmbDepartment.SelectedValue;

            db.SaveChanges();

            LoadData();

            MessageBox.Show("Updated Successfully");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int id = (int)dgvInstructors.CurrentRow.Cells["Id"].Value;

            var instructor = db.Instructors.Find(id);

            db.Instructors.Remove(instructor);
            db.SaveChanges();

            LoadData();

            MessageBox.Show("Deleted Successfully");
        }

        private void dgvInstructors_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            txtFirstName.Text = dgvInstructors.CurrentRow.Cells["FirstName"].Value.ToString();
            txtLastName.Text = dgvInstructors.CurrentRow.Cells["LastName"].Value.ToString();
            txtPhone.Text = dgvInstructors.CurrentRow.Cells["Phone"].Value.ToString();
        }
    }
}
