using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Oracle.DataAccess.Client;

namespace Coursera
{
    public partial class ManageUsers : Form
    {
        private OracleDataAdapter adapter;
        private DataSet ds;
        private OracleCommandBuilder builder;
        
        public ManageUsers()
        {
            InitializeComponent();
        }

        private void ManageUsers_Load(object sender, EventArgs e)
        {
            homeBtn.BackColor = Color.FromArgb(0, 86, 210);
            saveBtn.BackColor = Color.FromArgb(0, 86, 210);
            button1.BackColor = Color.FromArgb(0, 86, 210);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string cmd;
            string username = usernameTextBox.Text;
            if (!string.IsNullOrWhiteSpace(username))
            {
                cmd = "SELECT * FROM users u WHERE LOWER(u.username) LIKE '%' || LOWER(:username) || '%'";
            }
            else
            {
                cmd = "SELECT * FROM users";
            }
            string conStr = "Data Source=ORCL; User Id=scott;Password=tiger;";
            adapter = new OracleDataAdapter(cmd, conStr);
            if (!string.IsNullOrWhiteSpace(username))
            {
                adapter.SelectCommand.Parameters.Add("username", username);
            }
            ds = new DataSet();
            adapter.Fill(ds);
            dataGridView1.DataSource = ds.Tables[0];
        }

        private void saveBtn_Click(object sender, EventArgs e)
        {
            if (ds != null)
            {
                try
                {
                    builder = new OracleCommandBuilder(adapter);
                    adapter.Update(ds.Tables[0]);
                }
                catch (Exception ex)
                {
                    ds.Tables[0].RejectChanges();
                    MessageBox.Show("Database Exception: " + ex.Message);
                }
            }
        }

        private void homeBtn_Click(object sender, EventArgs e)
        {
            Form form = new Main();
            form.Show();
            Hide();
        }
    }
}
