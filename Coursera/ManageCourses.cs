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
    public partial class ManageCourses : Form
    {
        private string conStr = "Data Source=ORCL; User Id=scott;Password=tiger;";
        private int instructorsCount = 0;

        public ManageCourses()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void loadInstructors()
        {
            using (OracleConnection conn = new OracleConnection(conStr))
            {
                conn.Open();
                string cmd = "SELECT id, username FROM users u WHERE u.role = 'INSTRUCTOR'";
                OracleCommand oracleCommand = new OracleCommand(cmd, conn);
                var reader = oracleCommand.ExecuteReader();

                List<KeyValuePair<int, string>> instructors = new List<KeyValuePair<int, string>>();

                while (reader.Read())
                {
                    instructors.Add(new KeyValuePair<int, string>(
                        Convert.ToInt32(reader["id"]),
                        reader["username"].ToString()
                    ));
                }

                instructorBox.DisplayMember = "Value";
                instructorBox.ValueMember = "Key";
                instructorBox.DataSource = instructors;
            }
        }

        private void loadEnrollments()
        {
            using (OracleConnection conn = new OracleConnection(conStr))
            {
                conn.Open();
                OracleCommand oracleCommand = new OracleCommand("get_all_enrollments", conn);
                oracleCommand.CommandType = CommandType.StoredProcedure;
                oracleCommand.Parameters.Add("cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                var reader = oracleCommand.ExecuteReader();

                DataTable dt = new DataTable();
                dt.Columns.Add("User ID");
                dt.Columns.Add("Username");
                dt.Columns.Add("Course");
                dt.Columns.Add("Enrollment Date");

                while (reader.Read())
                {
                    dt.Rows.Add(
                        reader["user_id"],
                        reader["username"],
                        reader["title"],
                        reader["enrollment_date"]
                    );
                }

                dataGridView1.DataSource = dt;
            }
        }

        private void loadCourses(string search = "")
        {
            using (OracleConnection conn = new OracleConnection(conStr))
            {
                conn.Open();
                string cmd;
                if (!string.IsNullOrWhiteSpace(search))
                {
                    cmd = @"SELECT c.id, c.title, c.description, c.price, c.created_at, u.username AS instructor
                    FROM courses c
                    JOIN users u ON c.instructor_id = u.id
                    WHERE LOWER(c.title) LIKE '%' || LOWER(:search) || '%'";
                }
                else
                {
                    cmd = @"SELECT c.id, c.title, c.description, c.price, c.created_at, u.username AS instructor
                    FROM courses c
                    JOIN users u ON c.instructor_id = u.id";
                }

                OracleCommand oracleCommand = new OracleCommand(cmd, conn);

                if (!string.IsNullOrWhiteSpace(search))
                {
                    oracleCommand.Parameters.Add("search", OracleDbType.Varchar2).Value = search;
                }

                var reader = oracleCommand.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Columns.Add("ID");
                dt.Columns.Add("Title");
                dt.Columns.Add("Description");
                dt.Columns.Add("Price");
                dt.Columns.Add("Created At");
                dt.Columns.Add("Instructor");

                while (reader.Read())
                {
                    dt.Rows.Add(
                        reader["id"],
                        reader["title"],
                        reader["description"],
                        reader["price"],
                        reader["created_at"],
                        reader["instructor"]
                    );
                }

                dataGridView1.DataSource = dt;
            }
        }

        private void ManageCourses_Load(object sender, EventArgs e)
        {
            homeBtn.BackColor = Color.FromArgb(0, 86, 210);
            button1.BackColor = Color.FromArgb(0, 86, 210);
            createCourseBtn.BackColor = Color.FromArgb(0, 86, 210);
            button2.BackColor = Color.FromArgb(0, 86, 210);
            createEnrollment.BackColor = Color.FromArgb(0, 86, 210);
            tablesBox.Items.Add("Courses");
            tablesBox.Items.Add("Enrollments");
            tablesBox.Items.Add("Stats");
            tablesBox.Text = "Courses";
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToDeleteRows = false;
            searchPanel.Visible = true;
            coursesPanel.Visible = true;
            enrollmentPanel.Visible = false;
            loadInstructors();
            loadCourses();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (tablesBox.Text == "Courses")
            {
                loadInstructors();
                loadCourses();
                searchPanel.Visible = true;
                coursesPanel.Visible = true;
                enrollmentPanel.Visible = false;
            }
            else if (tablesBox.Text == "Enrollments")
            {
                loadEnrollments();
                loadCoursesComboBox();
                loadStudentsComboBox();
                searchPanel.Visible = false;
                coursesPanel.Visible = false;
                enrollmentPanel.Visible = true;
            }
            else if (tablesBox.Text == "Stats")
            {
                searchPanel.Visible = false;
                coursesPanel.Visible = false;
                enrollmentPanel.Visible = false;
                loadStats();
            }
        }

        private void loadStudentsComboBox()
        {
            using (OracleConnection conn = new OracleConnection(conStr))
            {
                conn.Open();
                OracleCommand oracleCommand = new OracleCommand("get_all_students", conn);
                oracleCommand.CommandType = CommandType.StoredProcedure;
                oracleCommand.Parameters.Add("cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                var reader = oracleCommand.ExecuteReader();
                List<KeyValuePair<int, string>> students = new List<KeyValuePair<int, string>>();

                while (reader.Read())
                {
                    students.Add(new KeyValuePair<int, string>(
                        Convert.ToInt32(reader["id"]),
                        reader["username"].ToString()
                    ));
                }

                studentBox.DisplayMember = "Value";
                studentBox.ValueMember = "Key";
                studentBox.DataSource = students;
            }
        }

        private void loadCoursesComboBox()
        {
            using (OracleConnection conn = new OracleConnection(conStr))
            {
                conn.Open();
                string cmd = "SELECT id, title FROM courses";
                OracleCommand oracleCommand = new OracleCommand(cmd, conn);
                var reader = oracleCommand.ExecuteReader();

                List<KeyValuePair<int, string>> courses = new List<KeyValuePair<int, string>>();

                while (reader.Read())
                {
                    courses.Add(new KeyValuePair<int, string>(
                        Convert.ToInt32(reader["id"]),
                        reader["title"].ToString()
                    ));
                }

                coursesComboBox.DisplayMember = "Value";
                coursesComboBox.ValueMember = "Key";
                coursesComboBox.DataSource = courses;
            }
        }

        private bool isEnrolled(long userId, long courseId)
        {
            string cmd = "SELECT * FROM Enrollments WHERE user_id = :userId AND course_id = :courseId";
            using (OracleConnection conn = new OracleConnection(conStr))
            {
                conn.Open();
                OracleCommand oracleCommand = new OracleCommand(cmd, conn);
                oracleCommand.Parameters.Add("userId", userId);
                oracleCommand.Parameters.Add("courseId", courseId);
                var reader = oracleCommand.ExecuteReader();
                if (reader.Read()) return true;
            }
            return false;
        }

        private void loadStats()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Stat");
            dt.Columns.Add("ID");
            dt.Columns.Add("Name");
            dt.Columns.Add("Count");

            using (OracleConnection conn = new OracleConnection(conStr))
            {
                conn.Open();

                OracleCommand cmd1 = new OracleCommand("get_popular_course", conn);
                cmd1.CommandType = CommandType.StoredProcedure;
                cmd1.Parameters.Add("out_id", OracleDbType.Int32).Direction = ParameterDirection.Output;
                cmd1.Parameters.Add("out_title", OracleDbType.Varchar2, 255, "out_title").Direction = ParameterDirection.Output;
                cmd1.Parameters.Add("out_enrollment_count", OracleDbType.Int32).Direction = ParameterDirection.Output;
                cmd1.ExecuteNonQuery();
                dt.Rows.Add(
                    "Most Popular Course",
                    ((Oracle.DataAccess.Types.OracleDecimal)cmd1.Parameters["out_id"].Value).ToInt32(),
                    cmd1.Parameters["out_title"].Value.ToString(),
                    ((Oracle.DataAccess.Types.OracleDecimal)cmd1.Parameters["out_enrollment_count"].Value).ToInt32()
                );

                OracleCommand cmd2 = new OracleCommand("get_most_enrolled_student", conn);
                cmd2.CommandType = CommandType.StoredProcedure;
                cmd2.Parameters.Add("out_id", OracleDbType.Int32).Direction = ParameterDirection.Output;
                cmd2.Parameters.Add("out_username", OracleDbType.Varchar2, 255, "out_username").Direction = ParameterDirection.Output;
                cmd2.Parameters.Add("out_enroll_count", OracleDbType.Int32).Direction = ParameterDirection.Output;
                cmd2.ExecuteNonQuery();
                dt.Rows.Add(
                    "Most Enrolled Student",
                    ((Oracle.DataAccess.Types.OracleDecimal)cmd2.Parameters["out_id"].Value).ToInt32(),
                    cmd2.Parameters["out_username"].Value.ToString(),
                    ((Oracle.DataAccess.Types.OracleDecimal)cmd2.Parameters["out_enroll_count"].Value).ToInt32()
                );
            }

            dataGridView1.DataSource = dt;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            loadCourses(searchBox.Text);
        }

        private void createCourseBtn_Click_1(object sender, EventArgs e)
        {
            titleError.Text = "";
            descriptionError.Text = "";
            instructorError.Text = "";
            priceError.Text = "";

            string title = titleBox.Text;
            string desc = descriptionBox.Text;
            double price;
            bool error = false;

            if (string.IsNullOrWhiteSpace(title))
            {
                titleError.Text = "Title is required";
                error = true;
            }

            if (string.IsNullOrWhiteSpace(desc))
            {
                descriptionError.Text = "Description is required";
                error = true;
            }

            if (instructorBox.SelectedItem == null)
            {
                instructorError.Text = instructorsCount > 0 ? "Please select an instructor" : "Please create an instructor first";
                error = true;
            }

            if (string.IsNullOrWhiteSpace(priceBox.Text))
            {
                priceError.Text = "Price is required";
                error = true;
            }
            else
            {
                try
                {
                    price = Convert.ToDouble(priceBox.Text);
                    if (price < 0)
                    {
                        throw new Exception("Invalid Price");
                    }
                }
                catch (Exception)
                {
                    priceError.Text = "Invalid Price";
                    error = true;
                }
            }

            if (error) return;

            price = Convert.ToDouble(priceBox.Text);
            long instructorId = (int)instructorBox.SelectedValue;

            try
            {
                using (OracleConnection conn = new OracleConnection(conStr))
                {
                    conn.Open();
                    string cmd = "INSERT INTO courses (title, description, instructor_id, price) VALUES (:title, :description, :instructorId, :price)";
                    OracleCommand oracleCommand = new OracleCommand(cmd);
                    oracleCommand.Connection = conn;
                    oracleCommand.Parameters.Add("title", OracleDbType.Varchar2).Value = title;
                    oracleCommand.Parameters.Add("description", OracleDbType.Varchar2).Value = desc;
                    oracleCommand.Parameters.Add("instructorId", OracleDbType.Int64).Value = instructorId;
                    oracleCommand.Parameters.Add("price", OracleDbType.Double).Value = price;
                    oracleCommand.ExecuteNonQuery();
                }
                descriptionBox.Text = "";
                priceBox.Text = "";
                titleBox.Text = "";
                loadCourses();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void createEnrollment_Click_3(object sender, EventArgs e)
        {
            studentError.Text = "";
            coursesError.Text = "";

            bool error = false;

            if (studentBox.SelectedItem == null)
            {
                studentError.Text = "Please select a student";
                error = true;
            }

            if (coursesComboBox.SelectedItem == null)
            {
                coursesError.Text = "Please select a course";
                error = true;
            }

            if (error) return;

            long userId = (int)studentBox.SelectedValue;
            long courseId = (int)coursesComboBox.SelectedValue;

            if (isEnrolled(userId, courseId))
            {
                coursesError.Text = "Student is already enrolled in this course";
                return;
            }

            try
            {
                using (OracleConnection conn = new OracleConnection(conStr))
                {
                    conn.Open();
                    string cmd = "INSERT INTO enrollments (user_id, course_id) VALUES (:userId, :courseId)";
                    OracleCommand oracleCommand = new OracleCommand(cmd, conn);
                    oracleCommand.Parameters.Add("userId", OracleDbType.Int64).Value = userId;
                    oracleCommand.Parameters.Add("courseId", OracleDbType.Int64).Value = courseId;
                    oracleCommand.ExecuteNonQuery();
                }
                loadEnrollments();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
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
