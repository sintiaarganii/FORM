using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySqlConnector;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace FORM.Model
{
    internal class Connection
    {
        public MySqlCommand cmd; //Untuk menjalankan perintah SQL (SELECT, INSERT, UPDATE, DELETE).
        public DataSet ds; //Wadah untuk menyimpan data hasil query dari database.
        public MySqlDataAdapter da; //penghubung antara database dan DataTable.

        public MySqlConnection GetConn() //membuat connection ke db
        {
            MySqlConnection conn = new MySqlConnection();
            conn.ConnectionString = "server=localhost;user=root;database=db_form"; //string pengaturan untuk koneksi ke database MySQL.
            try
            {
                conn.Open();
            }
            catch (Exception ex)
            {

                MessageBox.Show("Filed Connection" + ex.Message);
            }
            return conn;
        }
    }
}








/*Ringkasan Alur Sederhana :
1.Buat objek koneksi(MySqlConnection).
2.Isi alamat database lewat ConnectionString.
3.	Buka Koneksi atau Hubungkan Database = conn.Open();
4.Kalo terkoneksi maka database bisa di gunakan kalo tidak terkoneksi maka akan muncul pesan error
5.	Kembalikan objek koneksi supaya bisa dipakai di tempat lain.
*/