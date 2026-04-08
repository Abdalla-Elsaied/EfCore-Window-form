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
    public partial class CourseSessionForm : Form
    {
        public CourseSessionForm()
        {
            InitializeComponent();
        }
        AppDbContext db = new AppDbContext();
        private void CourseSessionForm_Load(object sender, EventArgs e)
        {
            LoadData();
            LoadCourses();
            LoadInstructors();
        }

        void LoadData()
        {
            dgvSessions.DataSource = db.CourseSessions
                .Select(s => new
                {
                    s.Id,
                    s.Title,
                    s.Date,
                    Course = s.Course.Name,
                    Instructor = s.Instructor.FirstName
                })
                .ToList();
        }

        void LoadCourses()
        {
            cmbCourse.DataSource = db.Courses.ToList();
            cmbCourse.DisplayMember = "Name";
            cmbCourse.ValueMember = "Id";
        }

        void LoadInstructors()
        {
            cmbInstructor.DataSource = db.Instructors.ToList();
            cmbInstructor.DisplayMember = "FirstName";
            cmbInstructor.ValueMember = "Id";
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var session = new CourseSession
            {
                Title = txtTitle.Text,
                Date = dtpDate.Value,
                CourseId = (int)cmbCourse.SelectedValue,
                InstructorId = (int)cmbInstructor.SelectedValue
            };

            db.CourseSessions.Add(session);
            db.SaveChanges();

            LoadData();

            MessageBox.Show("Session Added");
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvSessions.CurrentRow == null)
            {
                MessageBox.Show("Please select a row first");
                return;
            }

            int id = (int)dgvSessions.CurrentRow.Cells["Id"].Value;

            var session = db.CourseSessions.Find(id);

            if (session == null)
            {
                MessageBox.Show("Session not found");
                return;
            }

            // Update values
            session.Title = txtTitle.Text;
            session.Date = dtpDate.Value;
            session.CourseId = (int)cmbCourse.SelectedValue;
            session.InstructorId = (int)cmbInstructor.SelectedValue;

            db.SaveChanges();

            LoadData();

            MessageBox.Show("Updated Successfully");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {

            if (dgvSessions.CurrentRow == null)
            {
                MessageBox.Show("Please select a row first");
                return;
            }

            int id = (int)dgvSessions.CurrentRow.Cells["Id"].Value;

            var session = db.CourseSessions.Find(id);

            if (session == null)
            {
                MessageBox.Show("Session not found");
                return;
            }

            // ⚠️ IMPORTANT: Check attendance before delete
            bool hasAttendance = db.CourseSessionAttendances
                .Any(a => a.CourseSessionId == id);

            if (hasAttendance)
            {
                MessageBox.Show("Cannot delete session with attendance records");
                return;
            }

            db.CourseSessions.Remove(session);
            db.SaveChanges();

            LoadData();

            MessageBox.Show("Deleted Successfully");
        }

        private void btnAttendance_Click(object sender, EventArgs e)
        {
            int sessionId = (int)dgvSessions.CurrentRow.Cells["Id"].Value;

            AttendanceForm form = new AttendanceForm(sessionId);
            form.ShowDialog();
        }

        private void dgvSessions_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvSessions.CurrentRow == null) return;

            int id = (int)dgvSessions.CurrentRow.Cells["Id"].Value;

            var session = db.CourseSessions.Find(id);

            txtTitle.Text = session.Title;
            dtpDate.Value = session.Date;

            cmbCourse.SelectedValue = session.CourseId;
            cmbInstructor.SelectedValue = session.InstructorId;
        }
    }
}
