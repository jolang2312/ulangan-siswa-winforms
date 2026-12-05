
namespace ulangan
{
    public class Siswa
    {
        public string Nama { get; set; }
        public string Kelas { get; set; }
        public string Jurusan { get; set; }
        public string Email { get; set; }

        public Siswa(string nama, string kelas, string jurusan, string email)
        {
            Nama = nama;
            Kelas = kelas;
            Jurusan = jurusan;
            Email = email;
        }
    }

    
}
