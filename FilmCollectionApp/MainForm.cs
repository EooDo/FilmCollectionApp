using System;
using System.Data;
using System.IO;
using System.Windows.Forms;

namespace FilmCollectionApp
{
    public partial class MainForm : Form
    {
        private DataTable dt = new DataTable("Films");
        private string file;

        public MainForm()
        {
            InitializeComponent();
            file = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "films.xml");

            // Инициализация колонок
            dt.Columns.Add("Название");
            dt.Columns.Add("Год");
            dt.Columns.Add("Автор");
            dt.Columns.Add("Режиссер");

            // Загрузка данных, если файл существует
            if (File.Exists(file))
            {
                dt.ReadXml(file);
            }

            dgvFilms.DataSource = dt;
        }

        // Кнопка "Добавить"
        private void btnAdd_Click(object sender, EventArgs e)
        {
            dt.Rows.Add(txtTitle.Text, txtYear.Text, txtAuthor.Text, txtDirector.Text);
            dt.WriteXml(file);
        }

        // Кнопка "Изменить"
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvFilms.CurrentRow != null)
            {
                int index = dgvFilms.CurrentRow.Index;
                dt.Rows[index]["Название"] = txtTitle.Text;
                dt.Rows[index]["Год"] = txtYear.Text;
                dt.Rows[index]["Автор"] = txtAuthor.Text;
                dt.Rows[index]["Режиссер"] = txtDirector.Text;
                dt.WriteXml(file);
            }
        }

        // Кнопка "Удалить"
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvFilms.CurrentRow != null)
            {
                dt.Rows.RemoveAt(dgvFilms.CurrentRow.Index);
                dt.WriteXml(file);
            }
        }

        // Поиск (фильтрация)
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            dt.DefaultView.RowFilter = string.Format("Название LIKE '%{0}%' OR Автор LIKE '%{0}%'", txtSearch.Text);
        }

        // Клик по ячейке для выбора данных
        private void dgvFilms_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            FillInputs();
        }

        private void dgvFilms_SelectionChanged(object sender, EventArgs e)
        {
            FillInputs();
        }

        // Кнопка сброса поиска
        private void btnResetSearch_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            dt.DefaultView.RowFilter = "";
        }

        // Кнопка очистки полей ввода
        private void btnClear_Click(object sender, EventArgs e)
        {
            txtTitle.Clear();
            txtYear.Clear();
            txtAuthor.Clear();
            txtDirector.Clear();
        }

        // Вспомогательный метод для заполнения полей
        private void FillInputs()
        {
            if (dgvFilms.CurrentRow != null && dgvFilms.CurrentRow.Index < dt.Rows.Count)
            {
                var row = dgvFilms.CurrentRow;
                txtTitle.Text = row.Cells["Название"].Value.ToString();
                txtYear.Text = row.Cells["Год"].Value.ToString();
                txtAuthor.Text = row.Cells["Автор"].Value.ToString();
                txtDirector.Text = row.Cells["Режиссер"].Value.ToString();
            }
        }
    }
}