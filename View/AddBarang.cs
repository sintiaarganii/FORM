using FORM.Controller;

namespace FORM.View
{
    public partial class AddBarang : Form
    {
        BarangController barangController;
        ValidationController validationController;
        public AddBarang()
        {
            barangController = new BarangController();
            validationController = new ValidationController();
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (validationController.ValidationID(txt_id.Text) && validationController.ValidationNama(txt_nama.Text)
                && validationController.ValidationJumlah(txt_jml.Text))
            {
                MemoryStream memori = new MemoryStream();
                pictureBox_barang.Image.Save(memori, pictureBox_barang.Image.RawFormat);
                byte[] img = memori.ToArray();
                barangController.AddBarang(txt_id.Text, txt_nama.Text, txt_jml.Text, img);

                txt_id.Text = " ";
                txt_nama.Text = " ";
                txt_jml.Text = " ";
                pictureBox_barang.Image = pictureBox_barang.Image;
                txt_id.Focus();
                MessageBox.Show("Data Berhasil Disimpan");

                Form1 form1 = new Form1();
                form1.Show();
                this.Hide();
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();
        }

        private void AddBarang_Load(object sender, EventArgs e)
        {
            txt_id.MaxLength = 3;
            txt_nama.MaxLength = 20;
            txt_jml.MaxLength = 20;
        }

        private void btn_upload_Click(object sender, EventArgs e)
        {
            OpenFileDialog opf = new OpenFileDialog();
            opf.Filter = "Select Photo (*.jpg;*.jpeg;*.png;*.gif)|" +
                "*.jpg;*.jpeg;*.png;*.gif";
            if (opf.ShowDialog() == DialogResult.OK)
                pictureBox_barang.Image = Image.FromFile(opf.FileName);
        }
    }
}
