using FORM.Controller;
using FORM.View;
using MySqlConnector;

namespace FORM
{
    public partial class Form1 : Form
    {
        BarangController barangController;
        public Form1()
        {
            barangController = new BarangController();
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            showTable(); //dipanggil di sini supaya saat form tampil, langsung muncul data barang di tabel
        }

        bool showTable()
        {
            dataGridView1.DataSource = barangController.tampilkanBarang(
                new MySqlConnector.MySqlCommand("SELECT * FROM Barang")
            );

            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            DataGridViewImageColumn imageColumn =
                (DataGridViewImageColumn)dataGridView1.Columns[3];

            imageColumn.ImageLayout = DataGridViewImageCellLayout.Zoom;

            // Tinggi baris agar gambar jelas
            dataGridView1.RowTemplate.Height = 120;

            // Atur semua row
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                row.Height = 120;
            }

            // Lebar kolom gambar
            dataGridView1.Columns[3].Width = 150;

            return true;
        }


        private void btn_add_Click(object sender, EventArgs e) //disebut Event Handler, fungsi yang dijalankan otomatis ketika suatu aksi terjadi 
        {
            AddBarang addBarang = new AddBarang();
            addBarang.Show();
            this.Hide();
        }

        private void btn_update_Click(object sender, EventArgs e)
        {
            UpdateBarang update = new UpdateBarang();

            update.txt_id.Text = this.dataGridView1.CurrentRow.Cells[0].Value.ToString();
            update.txt_nama.Text = this.dataGridView1.CurrentRow.Cells[1].Value.ToString();
            update.txt_jml.Text = this.dataGridView1.CurrentRow.Cells[2].Value.ToString();

            byte[] imageData = (byte[])dataGridView1.CurrentRow.Cells[3].Value;
            MemoryStream ms = new MemoryStream(imageData);
            update.pictureBox_barang.Image = Image.FromStream(ms);

            update.ShowDialog();
            this.Hide();
        }

        private void btn_delete_Click(object sender, EventArgs e)
        {
            string Delete = this.dataGridView1.CurrentRow.Cells[0].Value.ToString();
            barangController.DeleteBarang(Delete);
            showTable();

            MessageBox.Show("Data berhasil dihapus");
        }

        private void txt_search_TextChanged(object sender, EventArgs e)
        {
            dataGridView1.DataSource = barangController.Search(txt_search.Text);
        }
    }
}
