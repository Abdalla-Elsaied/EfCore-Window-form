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
    public partial class DepartmentForm : Form
    {
        public DepartmentForm()
        {
            InitializeComponent();
        }

        AppDbContext db = new AppDbContext();
        private void DepartmentForm_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        void LoadData()
        {
            dgvDepartments.DataSource = db.Departments.ToList();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var dept = new Department
            {
                Name = txtName.Text,
                Location = txtLocation.Text
            };

            db.Departments.Add(dept);
            db.SaveChanges();

            LoadData();

            MessageBox.Show("Added Successfully");
        }

        private void dgvDepartments_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            txtName.Text = dgvDepartments.CurrentRow.Cells["Name"].Value.ToString();
            txtLocation.Text = dgvDepartments.CurrentRow.Cells["Location"].Value.ToString();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            int id = (int)dgvDepartments.CurrentRow.Cells["DepartmentId"].Value;

            var dept = db.Departments.Find(id);

            dept.Name = txtName.Text;
            dept.Location = txtLocation.Text;

            db.SaveChanges();

            LoadData();

            MessageBox.Show("Updated Successfully");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int id = (int)dgvDepartments.CurrentRow.Cells["DepartmentId"].Value;

            var dept = db.Departments.Find(id);

            db.Departments.Remove(dept);
            db.SaveChanges();

            LoadData();

            MessageBox.Show("Deleted Successfully");
        }
    }
}
