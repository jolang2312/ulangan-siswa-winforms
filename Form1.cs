using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ulangan
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtNama.Clear();
            txtKelas.Clear();
            txtJurusan.Clear();
            txtNama.Focus();
        }

        private void btnSimpan_Click(object sender, EventArgs e)
        {
            if (txtNama.Text.Trim() == "")
            {
                MessageBox.Show(
                    "Nama wajib di isi",
                    "peringatan",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning );
                txtNama.Focus ();
                return;
            }
            if (txtKelas.Text.Trim() == "")
            {
                MessageBox.Show(
                    "kelas Wajib di isi",
                    "Peringatan",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtKelas.Focus ();
                return ;
            }
            if (txtJurusan.Text.Trim() == "")
            {

                MessageBox.Show(
                    "jurusan wajbi di isi",
                    "Peringatan",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning  );
                txtJurusan .Focus ();
                return;
            }
            string email = txtEmail.Text.Trim();

            if (email == "")
            {
                MessageBox.Show("Email wajib diisi!");
                txtEmail.Focus();
                return;
            }

            if (!email.EndsWith("@gmail.com") ||
                email.Length <= "@gmail.com".Length)
            {
                MessageBox.Show(
                    "Masukkan email Gmail yang valid!\nContoh: nama123@gmail.com"
                );

                txtEmail.Focus();
                return;
            }
            Siswa siswa = new Siswa(
                txtNama.Text.Trim(),
                txtKelas.Text.Trim(),
                txtJurusan.Text.Trim(),
                txtEmail.Text.Trim()
                );

            MessageBox.Show(
                "Data siswa \n\n"+
                "Nama :  " + siswa.Nama + "\n" +
                "Kelas : "+siswa.Kelas + "\n"+
                "Jurusan : "+siswa.Jurusan+"\n"+
                "Email : "+siswa.Email,
                "Berhasil");
        }

        private void lblAbsen_Click(object sender, EventArgs e)
        {

        }
    }
}
