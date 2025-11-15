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
        public UpdateBarang()
        {
            barangController = new BarangController();
            InitializeComponent(); //bawaan dr c#
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnSave_update_Click(object sender, EventArgs e) // ga berguna tapi harus ada, sender tu pemicu
        {
            barangController.UpdateBarang(txt_id.Text, txt_nama.Text, txt_jml.Text);
            //txt_id.Text = " ";
            //txt_nama.Text = " ";
            //txt_jml.Text = " ";

            //this.Controls.Clear();
            txt_id.Focus();
            //MessageBox.Show("Data Berhasil Diupdate");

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
         
        private void UpdateBarang_Load(object sender, EventArgs e)
        {

        }
    }
}
