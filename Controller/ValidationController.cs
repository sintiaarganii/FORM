/*using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FORM.Controller
{
    internal class ValidationController
    {
        public bool ValidationNameLength(string name)
        {
            if (name == null || name.Trim() == "")
            {
                MessageBox.Show("Nama Tidak boleh kosong!");
                return false;
            }
            else if (name.Length < 5)
            {
                MessageBox.Show("Nama Minimal 5 huruf!");
                return false;
            }
            return true;
        }
        public bool ValidationOnlyNumber(string id)
        {
            foreach (char c in id) // cek satu per satu karakter
            {
                if (!char.IsDigit(c)) // kalau bukan angka
                {
                    MessageBox.Show("Id hanya boleh berisi angka!");
                    return false; // tidak valid
                }
            }
            return true; // valid kalau semua angka
        }

        public bool ValidationOnlyLetter(string nama)
        {
            foreach (char c in nama)
            {
                if (!char.IsLetter(c) && c != ' ') // kalau bukan huruf dan bukan spasi
                {
                    MessageBox.Show("Nama hanya boleh berisi huruf dan spasi!");
                    return false; // tidak valid
                }
            }
            return true; // valid kalau semua huruf/spasi
        }
    }
}
*/

using System;
using System.Windows.Forms;

namespace FORM.Controller
{
    internal class ValidationController
    {
        // VALIDASI ID (angka saja, max 3 digit, tanpa spasi)
        public bool ValidationID(string id)
        {
            if (id == null || id.Trim() == "") //Trim() digunakan untuk menghapus spasi di awal dan akhir string.
            {
                MessageBox.Show("ID tidak boleh kosong!");
                return false;
            }

            if (id.Contains(" ")) //Contains() digunakan untuk mengecek apakah sebuah string mengandung (memiliki) karakter atau kata tertentu.
            {
                MessageBox.Show("ID tidak boleh mengandung spasi!");
                return false;
            }

            if (id.Length > 3)
            {
                MessageBox.Show("ID maksimal 3 digit!");
                return false;
            }

            foreach (char c in id)
            {
                if (!char.IsDigit(c)) //untuk memeriksa apakah karakter yg diinput adalah digit
                {
                    MessageBox.Show("ID hanya boleh berisi angka!");
                    return false;
                }
            }

            return true;
        }

        // VALIDASI NAMA (hanya huruf, min 2 karakter, tanpa angka & simbol)
        public bool ValidationNama(string nama)
        {
            if (nama == null || nama.Trim() == "")
            {
                MessageBox.Show("Nama Barang tidak boleh kosong!");
                return false;
            }

            if (nama.Length < 2)
            {
                MessageBox.Show("Nama Barang minimal 2 huruf!");
                return false;
            }

            foreach (char c in nama)
            {
                if (!char.IsLetter(c))
                {
                    MessageBox.Show("Nama hanya boleh berisi huruf!");
                    return false;
                }
            }

            return true;
        }

        // VALIDASI JUMLAH (angka saja, max 5 digit, tanpa spasi)
        public bool ValidationJumlah(string jumlah)
        {
            if (jumlah == null || jumlah.Trim() == "")
            {
                MessageBox.Show("Jumlah tidak boleh kosong!");
                return false;
            }

            if (jumlah.Contains(" "))
            {
                MessageBox.Show("Jumlah tidak boleh mengandung spasi!");
                return false;
            }

            if (jumlah.Length > 5)
            {
                MessageBox.Show("Jumlah maksimal 5 digit!");
                return false;
            }

            foreach (char c in jumlah)
            {
                if (!char.IsDigit(c))
                {
                    MessageBox.Show("Jumlah hanya boleh berisi angka!");
                    return false;
                }
            }

            return true;
        }
    }
}


/*IsDigit → apakah angka

IsAsciiDigit → hanya ASCII 0–9

IsLetter → apakah huruf

IsLetterOrDigit → huruf atau angka*/