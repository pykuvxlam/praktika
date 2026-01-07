using System;
using System.Drawing;
using System.Windows.Forms;

namespace WinFormsApp_ziya_othet_praktika_
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        private DataGridView dataGridView1;
        private TextBox txtName, txtGroup, txtAge, txtGrade, txtSearch;
        private Label lblName, lblGroup, lblAge, lblGrade, lblSearch;
        private Button btnAdd, btnDelete, btnSearch, btnAverage, btnSort;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.dataGridView1 = new DataGridView();
            this.txtName = new TextBox();
            this.txtGroup = new TextBox();
            this.txtAge = new TextBox();
            this.txtGrade = new TextBox();
            this.txtSearch = new TextBox();

            this.lblName = new Label();
            this.lblGroup = new Label();
            this.lblAge = new Label();
            this.lblGrade = new Label();
            this.lblSearch = new Label();

            this.btnAdd = new Button();
            this.btnDelete = new Button();
            this.btnSearch = new Button();
            this.btnAverage = new Button();
            this.btnSort = new Button();

            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();

            // ===== Форма =====
            this.Text = "Учёт студентов";
            this.ClientSize = new Size(650, 480);
            this.Font = new Font("Segoe UI", 10F);
            this.BackColor = Color.FromArgb(25, 25, 25);
            this.ForeColor = Color.White;

            // ===== Таблица =====
            this.dataGridView1.Location = new Point(15, 15);
            this.dataGridView1.Size = new Size(610, 220);
            this.dataGridView1.BackgroundColor = Color.FromArgb(35, 35, 35);
            this.dataGridView1.ForeColor = Color.White;
            this.dataGridView1.GridColor = Color.Gray;
            this.dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // Цвета ячеек
            this.dataGridView1.DefaultCellStyle.BackColor = Color.FromArgb(45, 45, 45);
            this.dataGridView1.DefaultCellStyle.ForeColor = Color.White;
            this.dataGridView1.DefaultCellStyle.SelectionBackColor = Color.FromArgb(70, 70, 70);
            this.dataGridView1.DefaultCellStyle.SelectionForeColor = Color.White;

            // Заголовки столбцов
            this.dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.Gray;
            this.dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            this.dataGridView1.EnableHeadersVisualStyles = false;

            // Убираем белые квадраты слева (стрелку текущей строки) - сделаем фон той же темной
            this.dataGridView1.RowHeadersVisible = false;

            // ===== Лейблы =====
            this.lblName.Text = "Фамилия и имя:";
            this.lblName.Location = new Point(15, 250);
            this.lblName.Size = new Size(140, 25);

            this.lblGroup.Text = "Группа:";
            this.lblGroup.Location = new Point(15, 280);

            this.lblAge.Text = "Возраст:";
            this.lblAge.Location = new Point(15, 310);

            this.lblGrade.Text = "Оценка:";
            this.lblGrade.Location = new Point(15, 340);

            this.lblSearch.Text = "Поиск по фамилии:";
            this.lblSearch.Location = new Point(15, 380);
            this.lblSearch.Size = new Size(140, 25);


            // ===== TextBox =====
            this.txtName.Location = new Point(160, 247); this.txtName.Width = 200;
            this.txtGroup.Location = new Point(160, 277); this.txtGroup.Width = 200;
            this.txtAge.Location = new Point(160, 307); this.txtAge.Width = 200;
            this.txtGrade.Location = new Point(160, 337); this.txtGrade.Width = 200;
            this.txtSearch.Location = new Point(160, 377); this.txtSearch.Width = 200;

            Color textBoxColor = Color.FromArgb(50, 50, 50);
            this.txtName.BackColor = textBoxColor; this.txtName.ForeColor = Color.White;
            this.txtGroup.BackColor = textBoxColor; this.txtGroup.ForeColor = Color.White;
            this.txtAge.BackColor = textBoxColor; this.txtAge.ForeColor = Color.White;
            this.txtGrade.BackColor = textBoxColor; this.txtGrade.ForeColor = Color.White;
            this.txtSearch.BackColor = textBoxColor; this.txtSearch.ForeColor = Color.White;

            // ===== Кнопки =====
            Action<Button> styleButton = (btn) =>
            {
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
                btn.ForeColor = Color.White;
                btn.BackColor = Color.FromArgb(80, 80, 80);
                btn.MouseEnter += (s, e) => { btn.BackColor = Color.FromArgb(120, 120, 120); };
                btn.MouseLeave += (s, e) => { btn.BackColor = Color.FromArgb(80, 80, 80); };
                btn.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            };

            // Сократим расстояние между кнопками и сделаем их шире, чтобы кнопки выглядели лучше и текст не обрезался
            int btnWidth = 200;
            int btnHeight = 35;
            int btnLeft = 380;
            int btnTopStart = 245;
            int btnGap = 40;

            this.btnAdd.Text = "Добавить";
            this.btnAdd.Location = new Point(btnLeft, btnTopStart);
            this.btnAdd.Size = new Size(btnWidth, btnHeight);
            this.btnAdd.Click += new EventHandler(this.btnAdd_Click);
            styleButton(btnAdd);

            this.btnDelete.Text = "Удалить";
            this.btnDelete.Location = new Point(btnLeft, btnTopStart + btnGap);
            this.btnDelete.Size = new Size(btnWidth, btnHeight);
            this.btnDelete.Click += new EventHandler(this.btnDelete_Click);
            styleButton(btnDelete);

            this.btnAverage.Text = "Средний балл";
            this.btnAverage.Location = new Point(btnLeft, btnTopStart + btnGap * 2);
            this.btnAverage.Size = new Size(btnWidth, btnHeight);
            this.btnAverage.Click += new EventHandler(this.btnAverage_Click);
            styleButton(btnAverage);

            this.btnSort.Text = "Сортировка по оценке";
            this.btnSort.Location = new Point(btnLeft, btnTopStart + btnGap * 3);
            this.btnSort.Size = new Size(btnWidth, btnHeight);
            this.btnSort.Click += new EventHandler(this.btnSort_Click);
            styleButton(btnSort);

            this.btnSearch.Text = "Поиск";
            this.btnSearch.Location = new Point(btnLeft, btnTopStart + btnGap * 4);
            this.btnSearch.Size = new Size(btnWidth, btnHeight);
            this.btnSearch.Click += new EventHandler(this.btnSearch_Click);
            styleButton(btnSearch);

            // ===== Добавляем элементы =====
            this.Controls.AddRange(new Control[]
            {
        dataGridView1,
        lblName, txtName,
        lblGroup, txtGroup,
        lblAge, txtAge,
        lblGrade, txtGrade,
        lblSearch, txtSearch,
        btnAdd, btnDelete, btnAverage, btnSort, btnSearch
            });

            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
    }

