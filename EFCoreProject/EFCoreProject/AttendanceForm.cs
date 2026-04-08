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
    public partial class AttendanceForm : Form
    {
        int _sessionId;
        AppDbContext db = new AppDbContext();
        public AttendanceForm(int sessionId)
        {
            InitializeComponent();
            _sessionId = sessionId;
        }

        private void AttendanceForm_Load(object sender, EventArgs e)
        {
            LoadStudents();
            LoadAttendance();
        }

        void LoadStudents()
        {
            cmbStudent.DataSource = db.Students.ToList();
            cmbStudent.DisplayMember = "FirstName";
            cmbStudent.ValueMember = "Id";
        }

        void LoadAttendance()
        {
            dgvAttendance.DataSource = db.CourseSessionAttendances
                .Where(a => a.CourseSessionId == _sessionId)
                .Select(a => new
                {
                    a.Id,
                    Student = a.Student.FirstName + " " + a.Student.LastName,
                    a.Grade,
                    a.Notes
                })
                .ToList();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (cmbStudent.SelectedValue == null)
            {
                MessageBox.Show("Select a student");
                return;
            }

            // 🔥 prevent duplicate
            bool exists = db.CourseSessionAttendances
                .Any(a => a.CourseSessionId == _sessionId &&
                          a.StudentId == (int)cmbStudent.SelectedValue);

            if (exists)
            {
                MessageBox.Show("Student already added!");
                return;
            }

            int grade;
            int? finalGrade = null;

            if (int.TryParse(txtGrade.Text, out grade))
                finalGrade = grade;

            var attendance = new CourseSessionAttendance
            {
                CourseSessionId = _sessionId,
                StudentId = (int)cmbStudent.SelectedValue,
                Grade = finalGrade,
                Notes = txtNotes.Text
            };

            db.CourseSessionAttendances.Add(attendance);
            db.SaveChanges();

            LoadAttendance();

            MessageBox.Show("Added Successfully");
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvAttendance.CurrentRow == null)
            {
                MessageBox.Show("Select a row first");
                return;
            }

            int id = (int)dgvAttendance.CurrentRow.Cells["Id"].Value;

            var att = db.CourseSessionAttendances.Find(id);

            int grade;
            int? finalGrade = null;

            if (int.TryParse(txtGrade.Text, out grade))
                finalGrade = grade;

            att.StudentId = (int)cmbStudent.SelectedValue;
            att.Grade = finalGrade;
            att.Notes = txtNotes.Text;

            db.SaveChanges();

            LoadAttendance();

            MessageBox.Show("Updated Successfully");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvAttendance.CurrentRow == null)
            {
                MessageBox.Show("Select a row first");
                return;
            }

            int id = (int)dgvAttendance.CurrentRow.Cells["Id"].Value;

            var att = db.CourseSessionAttendances.Find(id);

            db.CourseSessionAttendances.Remove(att);
            db.SaveChanges();

            LoadAttendance();

            MessageBox.Show("Deleted Successfully");
        }

        private void dgvAttendance_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvAttendance.CurrentRow == null) return;

            int id = (int)dgvAttendance.CurrentRow.Cells["Id"].Value;

            var att = db.CourseSessionAttendances.Find(id);

            cmbStudent.SelectedValue = att.StudentId;
            txtGrade.Text = att.Grade?.ToString();
            txtNotes.Text = att.Notes;
        }
    }
}
