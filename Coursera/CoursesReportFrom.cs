using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CrystalDecisions.Shared;

namespace Coursera
{
    public partial class CoursesReportFrom : Form
    {

        CoursesReport coursesReport;

        public CoursesReportFrom()
        {
            InitializeComponent();
        }

        private void CoursesReportFrom_Load(object sender, EventArgs e)
        {
            button1.BackColor = Color.FromArgb(0, 86, 210);
            homeBtn.BackColor = Color.FromArgb(0, 86, 210);
            coursesReport = new CoursesReport();

            foreach(ParameterDiscreteValue v in coursesReport.ParameterFields[0].DefaultValues)
            {
                comboBox1.Items.Add(v.Value);
            }

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            DateTime startDate = string.IsNullOrWhiteSpace(textBox1.Text) ? DateTime.MinValue : Convert.ToDateTime(textBox1.Text);

            DateTime endDate = string.IsNullOrWhiteSpace(textBox2.Text)  ? DateTime.MaxValue : Convert.ToDateTime(textBox2.Text);
            string username = string.IsNullOrWhiteSpace(comboBox1.Text) ? "" : comboBox1.Text;

            coursesReport.SetParameterValue(0, username);
            coursesReport.SetParameterValue(1, startDate);
            coursesReport.SetParameterValue(2, endDate);
            crystalReportViewer1.ReportSource = coursesReport;

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void homeBtn_Click(object sender, EventArgs e)
        {
            Form form = new Main();
            form.Show();
            Hide();
        }
    }
}
