using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace BursaryTrackerApp
{
    public partial class Form1 : Form
    {
        private List<Student> studentList = new List<Student>();

        public Form1()
        {
            InitializeComponent();
        }

        private void btnSaveRecord_Click(object sender, EventArgs e)
        {
            // Validation
            if (string.IsNullOrWhiteSpace(txtFullName.Text) ||
                string.IsNullOrWhiteSpace(txtStudentNumber.Text))
            {
                MessageBox.Show("Please fill in all required fields.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            // Validate average
            if (!double.TryParse(txtAcademicAverage.Text, out double average) ||
                average < 0 || average > 100)
            {
                MessageBox.Show("Enter a valid average between 0 and 100.",
                    "Input Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            // Prevent duplicate student numbers
            if (studentList.Any(s => s.StudentNumber == txtStudentNumber.Text))
            {
                MessageBox.Show("Student number already exists.",
                    "Duplicate Record",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            // Create student
            Student student = new Student
            {
                FullName = txtFullName.Text.Trim(),
                StudentNumber = txtStudentNumber.Text.Trim(),
                AcademicAverage = average,
                IsEligibleForBursary = average >= 75
            };

            studentList.Add(student);

            MessageBox.Show("Student record saved successfully.",
                "Success",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            RefreshDisplayList();
            ClearInputFields();
        }

        private void btnSearchRecord_Click(object sender, EventArgs e)
        {
            string studentNumber = txtStudentNumber.Text.Trim();

            if (string.IsNullOrWhiteSpace(studentNumber))
            {
                MessageBox.Show("Enter a student number to search.");
                return;
            }

            Student student = studentList.Find(s => s.StudentNumber == studentNumber);

            if (student != null)
            {
                string status = student.IsEligibleForBursary
                    ? "Eligible"
                    : "Not Eligible";

                MessageBox.Show(
                    $"Name: {student.FullName}\n" +
                    $"Average: {student.AcademicAverage}%\n" +
                    $"Status: {status}",
                    "Student Found");

                txtFullName.Text = student.FullName;
                txtAcademicAverage.Text = student.AcademicAverage.ToString();
            }
            else
            {
                MessageBox.Show("Student not found.",
                    "Search Result",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        private void btnDeleteRecord_Click(object sender, EventArgs e)
        {
            string studentNumber = txtStudentNumber.Text.Trim();

            if (string.IsNullOrWhiteSpace(studentNumber))
            {
                MessageBox.Show("Enter a student number to delete.");
                return;
            }

            Student student = studentList.Find(s => s.StudentNumber == studentNumber);

            if (student != null)
            {
                studentList.Remove(student);

                MessageBox.Show("Student record deleted successfully.",
                    "Deleted",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                RefreshDisplayList();
                ClearInputFields();
            }
            else
            {
                MessageBox.Show("Student record not found.",
                    "Delete Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void RefreshDisplayList()
        {
            lstDisplay.Items.Clear();

            foreach (Student student in studentList)
            {
                string status = student.IsEligibleForBursary
                    ? "Eligible"
                    : "Not Eligible";

                lstDisplay.Items.Add(
                    $"{student.StudentNumber} - " +
                    $"{student.FullName} - " +
                    $"{student.AcademicAverage}% - {status}");
            }
        }

        private void ClearInputFields()
        {
            txtFullName.Clear();
            txtStudentNumber.Clear();
            txtAcademicAverage.Clear();
            txtFullName.Focus();
        }
    }

    public class Student
    {
        public string FullName { get; set; }
        public string StudentNumber { get; set; }
        public double AcademicAverage { get; set; }
        public bool IsEligibleForBursary { get; set; }
    }
}