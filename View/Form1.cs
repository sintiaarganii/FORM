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

        bool showTable() //ambil dr db and show in dgv
        {
            dataGridView1.DataSource = barangController.tampilkanBarang(new MySqlCommand("SELECT * FROM barang"));
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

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
            UpdateBarang updateBarang = new UpdateBarang();

            updateBarang.txt_id.Text = this.dataGridView1.CurrentRow.Cells[0].Value.ToString();
            updateBarang.txt_nama.Text = this.dataGridView1.CurrentRow.Cells[1].Value.ToString();
            updateBarang.txt_jml.Text = this.dataGridView1.CurrentRow.Cells[2].Value.ToString();

            updateBarang.ShowDialog();
            this.Hide();
        }

        private void btn_delete_Click(object sender, EventArgs e)
        {
            string Delete = this.dataGridView1.CurrentRow.Cells[0].Value.ToString();
            barangController.DeleteBarang(Delete);
            showTable();

            MessageBox.Show("Data berhasil dihapus");
        }
    }
}
