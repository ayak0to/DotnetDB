using Npgsql;
using System.Data;


namespace DotnetDB
{
    public partial class Form1 : Form
    {

        string connectionString = "Host=localhost;Username=postgres;Password=postgres;Database=deanery";

        public Form1()
        {
            InitializeComponent();
            FillGroupList();
        }


        private void LoadData()
        {
            using (var connection = new NpgsqlConnection(connectionString))
            {
                try
                {
                    string sql = "SELECT * FROM students ORDER BY id ASC";
                    var da = new NpgsqlDataAdapter(sql, connection);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error loading data: {ex.Message}");
                }
            }
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (var connection = new NpgsqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string sql = "INSERT INTO students (fullname, birthdate, group_id) VALUES (@name, @date, @gid)";

                    using (var cmd = new NpgsqlCommand(sql, connection))
                    {
                        cmd.Parameters.AddWithValue("name", txtFullName.Text);
                        cmd.Parameters.AddWithValue("date", dtpBirthDate.Value);

                        // Отримуємо числовий ID вибраної групи
                        cmd.Parameters.AddWithValue("gid", cmbGroups.SelectedValue);

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Студента успішно додано до групи " + cmbGroups.Text);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Помилка при додаванні: {ex.Message}");
                }
            }
            LoadData();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            using (var connection = new NpgsqlConnection(connectionString))
            {
                string sql = "SELECT * FROM students WHERE fullname ILIKE @search";
                var da = new NpgsqlDataAdapter(sql, connection);
                da.SelectCommand.Parameters.AddWithValue("search", "%" + txtSearch.Text + "%");
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
            }
        }

        private void btnReportGrades_Click(object sender, EventArgs e)
        {
            string sql = @"SELECT s.fullname, ROUND(AVG(g.grade), 2) as avg_grade 
                           FROM students s 
                           JOIN grades g ON s.id = g.student_id 
                           GROUP BY s.fullname";
            ShowReport(sql);
        }

        private void btnReportGroups_Click(object sender, EventArgs e)
        {
            string sql = @"SELECT gr.name, COUNT(s.id) as student_count 
                           FROM groups gr 
                           LEFT JOIN students s ON gr.id = s.group_id 
                           GROUP BY gr.name";
            ShowReport(sql);
        }
        private void ShowReport(string sql)
        {
            using (var connection = new NpgsqlConnection(connectionString))
            {
                var da = new NpgsqlDataAdapter(sql, connection);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
            }
        }
        private void FillGroupList()
        {
            using (var connection = new NpgsqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string sql = "SELECT id, name FROM groups";
                    var da = new NpgsqlDataAdapter(sql, connection);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    cmbGroups.DataSource = dt;
                    cmbGroups.DisplayMember = "name";
                    cmbGroups.ValueMember = "id";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Помилка завантаження груп: " + ex.Message);
                }
            }
        }
    }
}
