namespace BursaryTrackerApp
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();

            // Create controls
            System.Windows.Forms.Label lblFullName = new System.Windows.Forms.Label();
            System.Windows.Forms.Label lblStudentNumber = new System.Windows.Forms.Label();
            System.Windows.Forms.Label lblAcademicAverage = new System.Windows.Forms.Label();
            System.Windows.Forms.Label lblDisplay = new System.Windows.Forms.Label();

            txtFullName = new System.Windows.Forms.TextBox();
            txtStudentNumber = new System.Windows.Forms.TextBox();
            txtAcademicAverage = new System.Windows.Forms.TextBox();

            btnSaveRecord = new System.Windows.Forms.Button();
            btnSearchRecord = new System.Windows.Forms.Button();
            btnDeleteRecord = new System.Windows.Forms.Button();

            lstDisplay = new System.Windows.Forms.ListBox();

            // Set properties for labels
            lblFullName.Text = "Full Name:";
            lblFullName.Location = new System.Drawing.Point(20, 20);
            lblFullName.AutoSize = true;

            lblStudentNumber.Text = "Student Number:";
            lblStudentNumber.Location = new System.Drawing.Point(20, 60);
            lblStudentNumber.AutoSize = true;

            lblAcademicAverage.Text = "Academic Average:";
            lblAcademicAverage.Location = new System.Drawing.Point(20, 100);
            lblAcademicAverage.AutoSize = true;

            lblDisplay.Text = "Student Records:";
            lblDisplay.Location = new System.Drawing.Point(420, 20);
            lblDisplay.AutoSize = true;

            // Set properties for text boxes
            txtFullName.Location = new System.Drawing.Point(150, 20);
            txtFullName.Width = 200;

            txtStudentNumber.Location = new System.Drawing.Point(150, 60);
            txtStudentNumber.Width = 200;

            txtAcademicAverage.Location = new System.Drawing.Point(150, 100);
            txtAcademicAverage.Width = 200;

            // Set properties for buttons
            btnSaveRecord.Text = "Save Record";
            btnSaveRecord.Location = new System.Drawing.Point(20, 150);
            btnSaveRecord.Width = 100;
            btnSaveRecord.Height = 40;
            btnSaveRecord.Click += btnSaveRecord_Click;

            btnSearchRecord.Text = "Search Record";
            btnSearchRecord.Location = new System.Drawing.Point(130, 150);
            btnSearchRecord.Width = 100;
            btnSearchRecord.Height = 40;
            btnSearchRecord.Click += btnSearchRecord_Click;

            btnDeleteRecord.Text = "Delete Record";
            btnDeleteRecord.Location = new System.Drawing.Point(240, 150);
            btnDeleteRecord.Width = 100;
            btnDeleteRecord.Height = 40;
            btnDeleteRecord.Click += btnDeleteRecord_Click;

            // Set properties for list box
            lstDisplay.Location = new System.Drawing.Point(420, 50);
            lstDisplay.Width = 350;
            lstDisplay.Height = 380;

            // Add controls to form
            Controls.Add(lblFullName);
            Controls.Add(lblStudentNumber);
            Controls.Add(lblAcademicAverage);
            Controls.Add(lblDisplay);
            Controls.Add(txtFullName);
            Controls.Add(txtStudentNumber);
            Controls.Add(txtAcademicAverage);
            Controls.Add(btnSaveRecord);
            Controls.Add(btnSearchRecord);
            Controls.Add(btnDeleteRecord);
            Controls.Add(lstDisplay);

            // Set form properties
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(800, 450);
            Text = "Bursary Tracker";
            Name = "Form1";
        }

        #endregion

        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.TextBox txtStudentNumber;
        private System.Windows.Forms.TextBox txtAcademicAverage;
        private System.Windows.Forms.ListBox lstDisplay;
        private System.Windows.Forms.Button btnSaveRecord;
        private System.Windows.Forms.Button btnSearchRecord;
        private System.Windows.Forms.Button btnDeleteRecord;
    }
}
