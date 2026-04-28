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
    public partial class EnrollmentReportForm : Form
    {

        EnrollmentReport enrollmentReport;

        public EnrollmentReportForm()
        {
            InitializeComponent();
        }

        private void EnrollmentReportForm_Load(object sender, EventArgs e)
        {
            homeBtn.BackColor = Color.FromArgb(0, 86, 210);
            button1.BackColor = Color.FromArgb(0, 86, 210);
            enrollmentReport = new EnrollmentReport();

            foreach (ParameterDiscreteValue v in enrollmentReport.ParameterFields[0].DefaultValues)
            {
                comboBox1.Items.Add(v.Value);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DateTime startDate = string.IsNullOrWhiteSpace(textBox1.Text) ? DateTime.MinValue : Convert.ToDateTime(textBox1.Text);

            DateTime endDate = string.IsNullOrWhiteSpace(textBox2.Text) ? DateTime.MaxValue : Convert.ToDateTime(textBox2.Text);
            string courseName = string.IsNullOrWhiteSpace(comboBox1.Text) ? "" : comboBox1.Text;

            enrollmentReport.SetParameterValue(0, courseName);
            enrollmentReport.SetParameterValue(1, startDate);
            enrollmentReport.SetParameterValue(2, endDate);
            crystalReportViewer1.ReportSource = enrollmentReport;
        }

        private void homeBtn_Click(object sender, EventArgs e)
        {
            Form form = new Main();
            form.Show();
            Hide();
        }
    }
}
