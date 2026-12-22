using System;
using System.Data;
using System.IO;
using System.Windows.Forms;

namespace FilmCollectionApp
{
    public partial class MainForm : Form
    {
        private readonly DataTable films = new DataTable("Films");
        private readonly string file = Path.Combine(Application.StartupPath, "Data", "films.xml");

        public MainForm()
        {
            InitializeComponent();
            Directory.CreateDirectory(Path.GetDirectoryName(file));
            string sample = Path.Combine(Application.StartupPath, "films.xml");
            if (!File.Exists(file) && File.Exists(sample))
            {
                File.Copy(sample, file);
            }

            DataColumn id = films.Columns.Add("Id", typeof(int));
            id.AutoIncrement = true;
            id.AutoIncrementSeed = 1;
            films.PrimaryKey = new DataColumn[] { id };
            films.Columns.Add("Название");
            films.Columns.Add("Год", typeof(int));
            films.Columns.Add("Автор");
            films.Columns.Add("Режиссер");

            if (File.Exists(file))
            {
                DataSet collection = new DataSet("FilmCollectionDataSet");
                collection.Tables.Add(films);
                collection.ReadXml(file, XmlReadMode.IgnoreSchema);
                films.AcceptChanges();
            }

            dgvFilms.DataSource = films;
            dgvFilms.Columns["Id"].Visible = false;
            dgvFilms.Columns["Год"].FillWeight = 40;
        }

        private DataRow SelectedFilm()
        {
            if (dgvFilms.CurrentRow == null)
                return null;

            // После поиска номер строки на экране может измениться.
            DataRowView selected = (DataRowView)dgvFilms.CurrentRow.DataBoundItem;
            return selected.Row;
        }

        private bool CheckInput()
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Не указано название фильма.", "Название");
                txtTitle.Focus();
                return false;
            }

            int year;
            if (!int.TryParse(txtYear.Text, out year) || year < 1000 || year > 9999)
            {
                MessageBox.Show("Год должен состоять из четырёх цифр.", "Год выпуска");
                txtYear.Focus();
                return false;
            }
            return true;
        }

        private void SaveFilms()
        {
            string temp = file + ".tmp";
            try
            {
                films.WriteXml(temp, XmlWriteMode.WriteSchema);
                if (File.Exists(file))
                    File.Replace(temp, file, null);
                else
                    File.Move(temp, file);

                films.AcceptChanges();
            }
            catch (Exception ex)
            {
                films.RejectChanges();
                MessageBox.Show(ex.Message, "Не удалось сохранить коллекцию");
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!CheckInput())
                return;

            films.Rows.Add(null, txtTitle.Text.Trim(), int.Parse(txtYear.Text),
                txtAuthor.Text.Trim(), txtDirector.Text.Trim());
            SaveFilms();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            DataRow row = SelectedFilm();
            if (row == null || !CheckInput())
                return;

            row.BeginEdit();
            row["Название"] = txtTitle.Text.Trim();
            row["Год"] = int.Parse(txtYear.Text);
            row["Автор"] = txtAuthor.Text.Trim();
            row["Режиссер"] = txtDirector.Text.Trim();
            row.EndEdit();
            SaveFilms();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            DataRow row = SelectedFilm();
            if (row == null)
                return;

            string question = "Удалить фильм «" + row["Название"] + "»?";
            if (MessageBox.Show(question, "Удаление", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                row.Delete();
                SaveFilms();
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string search = txtSearch.Text.Trim();
            if (search.Length == 0)
            {
                films.DefaultView.RowFilter = "";
                return;
            }

            // В фильтре скобки и знаки подстановки имеют особый смысл.
            string text = "";
            foreach (char symbol in search)
            {
                if (symbol == '\'')
                    text += "''";
                else if (symbol == '[' || symbol == ']' || symbol == '*' || symbol == '%')
                    text += "[" + symbol + "]";
                else
                    text += symbol;
            }
            string pattern = " LIKE '%" + text + "%'";
            films.DefaultView.RowFilter = "Название" + pattern + " OR Автор" + pattern
                + " OR Режиссер" + pattern + " OR Convert(Год, 'System.String')" + pattern;
        }

        private void dgvFilms_SelectionChanged(object sender, EventArgs e)
        {
            DataRow row = SelectedFilm();
            if (row == null)
            {
                ClearFields();
                return;
            }
            txtTitle.Text = row["Название"].ToString();
            txtYear.Text = row["Год"].ToString();
            txtAuthor.Text = row["Автор"].ToString();
            txtDirector.Text = row["Режиссер"].ToString();
        }

        private void btnResetSearch_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
            txtTitle.Focus();
        }

        private void ClearFields()
        {
            txtTitle.Clear();
            txtYear.Clear();
            txtAuthor.Clear();
            txtDirector.Clear();
        }
    }
}
