using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using FORM.Controller;

namespace FORM.View
{
    public partial class UpdateBarang : Form
    {
        BarangController barangController;
        ValidationController validationController;
        public UpdateBarang()
        {
            barangController = new BarangController();
            validationController = new ValidationController();
            InitializeComponent(); //bawaan dr c#
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnSave_update_Click(object sender, EventArgs e) // ga berguna tapi harus ada, sender tu pemicu
        {
            if (validationController.ValidationID(txt_id.Text) && validationController.ValidationNama(txt_nama.Text)
                && validationController.ValidationJumlah(txt_jml.Text))
            {
                MemoryStream memori = new MemoryStream();
                pictureBox_barang.Image.Save(memori, pictureBox_barang.Image.RawFormat);
                byte[] img = memori.ToArray();
                barangController.UpdateBarang(txt_id.Text, txt_nama.Text, txt_jml.Text, img);
                txt_id.Text = " ";
                txt_nama.Text = " ";
                txt_jml.Text = " ";
                pictureBox_barang.Image = null;
                txt_id.Focus();
                //MessageBox.Show("Data Berhasil Disimpan");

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

        private void btn_upload_Click(object sender, EventArgs e)
        {
            OpenFileDialog opf = new OpenFileDialog();
            opf.Filter = "Select Photo (*.jpg;*.jpeg;*.png;*.gif)|*.jpg;*.jpeg;*.png;*.gif";

            if (opf.ShowDialog() == DialogResult.OK)
            {
                pictureBox_barang.Image = Image.FromFile(opf.FileName);
            }
        }

        private void UpdateBarang_Load(object sender, EventArgs e)
        {
            txt_id.MaxLength = 3;
            txt_nama.MaxLength = 20;
            txt_jml.MaxLength = 9;
        }
    }
}

