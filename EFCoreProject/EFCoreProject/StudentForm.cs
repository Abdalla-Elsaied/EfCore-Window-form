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
    public partial class StudentForm : Form
    {
        public StudentForm()
        {
            InitializeComponent();
        }

        AppDbContext db = new AppDbContext();
        private void StudentForm_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        void LoadData()
        {
            dgvStudents.DataSource = db.Students.ToList();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {

            var student = new Student
            {
                FirstName = txtFirstName.Text,
                LastName = txtLastName.Text,
                Phone = txtPhone.Text
            };

            db.Students.Add(student);
            db.SaveChanges();

            LoadData();

            MessageBox.Show("Added Successfully");
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {

            int id = (int)dgvStudents.CurrentRow.Cells["Id"].Value;

            var student = db.Students.Find(id);

            student.FirstName = txtFirstName.Text;
            student.LastName = txtLastName.Text;
            student.Phone = txtPhone.Text;

            db.SaveChanges();

            LoadData();

            MessageBox.Show("Updated Successfully");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {

            int id = (int)dgvStudents.CurrentRow.Cells["Id"].Value;

            var student = db.Students.Find(id);

            student.FirstName = txtFirstName.Text;
            student.LastName = txtLastName.Text;
            student.Phone = txtPhone.Text;

            db.SaveChanges();

            LoadData();

            MessageBox.Show("Updated Successfully");
        }

        private void dgvStudents_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            txtFirstName.Text = dgvStudents.CurrentRow.Cells["FirstName"].Value.ToString();
            txtLastName.Text = dgvStudents.CurrentRow.Cells["LastName"].Value.ToString();
            txtPhone.Text = dgvStudents.CurrentRow.Cells["Phone"].Value.ToString();
        }
    }
    }

