using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FORM.View;
using MySqlConnector;

namespace FORM.Controller
{
    internal class BarangController : Model.Connection
    {
        /// ======================= MENAMPILKAN DATA ====================\\\
        public DataTable tampilkanBarang(MySqlCommand cmd) //mengemvalikan data dlm btk table
        {
            DataTable data = new DataTable();
            try
            {
                string show = "SELECT * FROM barang"; //query untuk menampilkan semua data dari tabel barang
                da = new MySqlConnector.MySqlDataAdapter(show, GetConn()); //menghubungkan query dengan koneksi database
                da.Fill(data); //mengisi data dengan hasil query
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            return data;
        }

        /// ======================= INPUT DATA ====================\\\

        public void AddBarang(string Id, string NamaBarang, string JumlahBarang, byte[] foto)
        {
            string addBrg = "INSERT INTO barang (Id, NamaBarang, JumlahBarang, foto) VALUES (@id, @namaBarang, @jumlahBarang, @foto)";
            try
            {
                cmd = new MySqlConnector.MySqlCommand(addBrg, GetConn());

                cmd.Parameters.Add("@id", MySqlConnector.MySqlDbType.Int32).Value = Id;
                cmd.Parameters.Add("@namaBarang", MySqlConnector.MySqlDbType.VarChar).Value = NamaBarang;
                cmd.Parameters.Add("@jumlahBarang", MySqlConnector.MySqlDbType.Int32).Value = JumlahBarang;
                cmd.Parameters.Add("@foto", MySqlConnector.MySqlDbType.LongBlob).Value = foto;

                cmd.ExecuteNonQuery(); //jalankan perintah SQL yang tidak mengembalikan data 
            }
            catch (Exception ex)
            {
                MessageBox.Show("Tambah Barang gagal : " + ex.Message);
            }
        }

        public void UpdateBarang(string id, string namaBrg, string jmlBrg, byte[] foto)
        {
            string update = "UPDATE Barang SET namaBarang=@nama_barang, JumlahBarang=@jumlah_barang, foto=@foto WHERE id=@id";
            MySqlConnection conn = GetConn();
            try
            {
                cmd = new MySqlConnector.MySqlCommand(update, conn);
                cmd.Parameters.Add("@id", MySqlConnector.MySqlDbType.VarChar).Value = id;
                cmd.Parameters.Add("@nama_barang", MySqlConnector.MySqlDbType.VarChar).Value = namaBrg;
                cmd.Parameters.Add("@jumlah_barang", MySqlConnector.MySqlDbType.VarChar).Value = jmlBrg;
                cmd.Parameters.Add("@foto", MySqlConnector.MySqlDbType.LongBlob).Value = foto;

                cmd.ExecuteNonQuery();
                //MessageBox.Show("Data Berhasil Diupdate");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Update Barang Gagal: " + ex.Message);
            }
        }

        public void DeleteBarang(string id)
        {
            string delete = "DELETE FROM Barang WHERE id=@id";
            try
            {
                cmd = new MySqlConnector.MySqlCommand(delete, GetConn());
                cmd.Parameters.Add("@id", MySqlConnector.MySqlDbType.VarChar).Value = id;
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Delete Data Barang Gagal" + ex.Message);
            }
        }

        public DataTable Search(string search)
        {
            DataTable data = new DataTable();
            string query = "SELECT * FROM Barang WHERE CONCAT(id, namaBarang, jumlahBarang) LIKE @search";
            try
            {
                cmd = new MySqlConnector.MySqlCommand(query, GetConn());
                cmd.Parameters.AddWithValue("@search", "%" + search + "%");

                da = new MySqlDataAdapter(cmd);
                da.Fill(data);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Terjadi kesalahan: " + ex.Message);
            }
            return data;
        }

    }
}
