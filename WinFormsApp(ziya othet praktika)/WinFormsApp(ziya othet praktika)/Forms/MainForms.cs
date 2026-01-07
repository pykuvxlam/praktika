using System;
using System.Linq;
using System.Windows.Forms;
using WinFormsApp_ziya_othet_praktika_.Models;

namespace WinFormsApp_ziya_othet_praktika_
{
    public partial class MainForm : Form
    {
        StudentManager manager = new StudentManager();
        private const string FileName = "students.json";

        public MainForm()
        {
            InitializeComponent();
            dataGridView1.AutoGenerateColumns = true;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ReadOnly = true;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;

            manager.LoadFromFile(FileName);
            RefreshTable();
        }

        private void RefreshTable()
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = manager.Students;

            // Подсветка строк
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.DataBoundItem is Student s)
                {
                    if (s.Grade < 3.0)
                        row.DefaultCellStyle.BackColor = System.Drawing.Color.LightCoral;
                    else if (s.Grade >= 4.5)
                        row.DefaultCellStyle.BackColor = System.Drawing.Color.LightGreen;
                    else
                        row.DefaultCellStyle.BackColor = System.Drawing.Color.White;
                }
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите ФИО");
                return;
            }

            if (!int.TryParse(txtAge.Text, out int age))
            {
                MessageBox.Show("Возраст должен быть числом");
                return;
            }

            if (!double.TryParse(txtGrade.Text, out double grade))
            {
                MessageBox.Show("Оценка должна быть числом");
                return;
            }

            Student s = new Student
            {
                FullName = txtName.Text,
                Group = txtGroup.Text,
                Age = age,
                Grade = grade
            };

            manager.AddStudent(s);
            manager.SaveToFile(FileName);
            RefreshTable();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) return;

            Student s = (Student)dataGridView1.CurrentRow.DataBoundItem;
            manager.RemoveStudent(s);
            manager.SaveToFile(FileName);
            RefreshTable();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = manager.FindByName(txtSearch.Text);
        }

        private void btnAverage_Click(object sender, EventArgs e)
        {
            double avg = manager.GetAverageGrade();
            MessageBox.Show($"Средний балл: {avg:F2}");
        }

        private void btnSort_Click(object sender, EventArgs e)
        {
            manager.Students = manager.Students.OrderByDescending(s => s.Grade).ToList();
            RefreshTable();
        }
    }
}

