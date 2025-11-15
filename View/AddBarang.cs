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
    public partial class AddBarang : Form
    {
        BarangController barangController;
        public AddBarang()
        {
            barangController = new BarangController();
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            barangController.AddBarang(txt_id.Text, txt_nama.Text, txt_jml.Text); //mengirim data dari form ke controller untuk disimpan ke database
            this.Controls.Clear(); //Digunakan untuk membersihkan form setelah data disimpan.
            txt_id.Focus(); //Mengarahkan kursor kembali ke kolom id
            MessageBox.Show("Data Berhasil Disimpan!");

            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {

            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void AddBarang_Load(object sender, EventArgs e)
        {

        }

        //private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    comboProdi.Items.Clear(); // Bersihkan prodi

        //    if (comboFakultas.Text == "Teknik")
        //    {
        //        comboProdi.Items.Add("Teknik Informatika");
        //        comboProdi.Items.Add("Sistem Informasi");
        //        comboProdi.Items.Add("Teknik Industri");
        //    }
        //    else if (comboFakultas.Text == "Ekonomi")
        //    {
        //        comboProdi.Items.Add("Manajemen");
        //        comboProdi.Items.Add("Akuntansi");
        //        comboProdi.Items.Add("Ekonomi Pembangunan");
        //    }
        //    else if (comboFakultas.Text == "Hukum")
        //    {
        //        comboProdi.Items.Add("Ilmu Hukum");
        //    }
        //    else if (comboFakultas.Text == "Kedokteran")
        //    {
        //        comboProdi.Items.Add("Kedokteran Umum");
        //        comboProdi.Items.Add("Kedokteran Gigi");
        //        comboProdi.Items.Add("Farmasi");
        //    }

        //    comboProdi.SelectedIndex = 0; // Tentukan pilihan pertama
        //}

        //private void btnSave_Click(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        MemoryStream memori = new MemoryStream();
        //        barangController.AddBarang(textBox1.Text, textBox2.Text, textBox3.Text);

        //        MessageBox.Show("Penambahan data baru berhasil", "Simpan data",
        //            MessageBoxButtons.OK, MessageBoxIcon.Information);
        //        textBox1.Focus();

        //        Form1 form1 = new Form1();
        //        form1.Show();
        //        this.Hide();
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //    }
        //}
    }
}
