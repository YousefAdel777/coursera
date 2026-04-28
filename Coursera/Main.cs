using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Coursera
{
    public partial class Main : Form
    {
        public Main()
        {
            InitializeComponent();
        }

        private void manageEnrollmentBtn_Click(object sender, EventArgs e)
        {
            Form form = new ManageCourses();
            form.Show();
            Hide();
        }

        private void enrollmentReportBtn_Click(object sender, EventArgs e)
        {
            Form form = new EnrollmentReportForm();
            form.Show();
            Hide();
        }

        private void coursesReportBtn_Click(object sender, EventArgs e)
        {
            Form form = new CoursesReportFrom();
            form.Show();
            Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form form = new ManageUsers();
            form.Show();
            Hide();
        }

        private void Main_Load(object sender, EventArgs e)
        {
            button1.BackColor = Color.FromArgb(0, 86, 210);
            manageEnrollmentBtn.BackColor = Color.FromArgb(0, 86, 210);
            enrollmentReportBtn.BackColor = Color.FromArgb(0, 86, 210);
            coursesReportBtn.BackColor = Color.FromArgb(0, 86, 210);
            label1.ForeColor = Color.FromArgb(0, 86, 210);
        }
    }
}
