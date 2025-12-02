using System;
using System.Windows.Forms;

namespace task
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            SetupDataGrid();
        }

        private void SetupDataGrid()
        {
            dataGridView1.Columns.Clear();
            dataGridView1.AutoGenerateColumns = false;

            dataGridView1.Columns.Add("Title", "Ba?l?q");
            dataGridView1.Columns.Add("Description", "T?svir");
            dataGridView1.Columns.Add("Date", "Tarix");

            DataGridViewCheckBoxColumn checkColumn = new DataGridViewCheckBoxColumn
            {
                HeaderText = "Tamamlan?b?",
                Name = "Completed",
                TrueValue = true,
                FalseValue = false
            };

            dataGridView1.Columns.Add(checkColumn);
        }

        private void add_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text) ||
                string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("Z?hm?t olmasa bütün sah?l?ri doldurun.",
                    "X?b?rdarl?q",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            string title = textBox1.Text.Trim();
            string description = textBox2.Text.Trim();
            string date = dateTimePicker1.Value.ToString("dd MMMM yyyy");

            dataGridView1.Rows.Add(title, description, date, false);

            textBox1.Clear();
            textBox2.Clear();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dataGridView1.Columns[e.ColumnIndex] is DataGridViewCheckBoxColumn)
            {
                dataGridView1.EndEdit();
                DialogResult dialog = MessageBox.Show(
                    "Tap??r??? tamamlad???n?zdan ?minsiniz? Tap??r?q silin?c?k.",
                    "T?sdiql?m?",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (dialog == DialogResult.Yes)
                {
                    dataGridView1.Rows.RemoveAt(e.RowIndex);
                }
                else
                {
                    bool oldValue = !(bool)dataGridView1.Rows[e.RowIndex].Cells[e.ColumnIndex].Value;
                    dataGridView1.Rows[e.RowIndex].Cells[e.ColumnIndex].Value = oldValue;
                }
            }
        }

        private void info_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Xo? g?lmisiniz!\nYeni tap??r?q ?lav? etm?k üçün sah?l?ri doldurun v? '?lav? et' düym?sin? bas?n.\n" +
                "Tap??r?q tamamland?qda checkbox-u i?ar?l?yin – tap??r?q silin?c?k.\n" +
                "Redakt? üçün üz?rin? klik edib d?yi?? bil?rsiniz.",
                "T?limat",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }
}
