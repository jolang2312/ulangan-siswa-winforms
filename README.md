# Aplikasi Data Siswa (Ulangan WinForms)

Projek latihan/ulangan C# WinForms untuk pengelolaan data siswa (nama, kelas, jurusan) berbasis pemrograman berorientasi objek.

## Fitur Utama
- **Pengelolaan Data Siswa:** Input data nama, kelas, dan jurusan siswa.
- **Struktur OOP:** Pemisahan entitas Siswa dari logika antarmuka.

## Tech Stack
- **Bahasa & Framework:** C#, .NET Framework WinForms
- **Database / Backend:** In-Memory List
- **Autentikasi & Tools:** Visual Studio

## Struktur Projek
```text
ulangan/
├── Class1.cs                   # Kelas Siswa
├── Form1.cs                    # Antarmuka pengelolaan siswa
├── Program.cs
└── ulangan.csproj
```

## Cara Menjalankan / Build
1. Buka file `.sln` / `.slnx` atau `.csproj` menggunakan **Visual Studio** (dengan workload *.NET Desktop Development*).
2. Jika projek terhubung ke SQL Server, siapkan database lokal dan sesuaikan connection string di `App.config` atau kelas koneksi.
3. Jalankan **Restore NuGet Packages** jika diperlukan, lalu tekan **F5** atau klik **Start** untuk mem-build dan menjalankan aplikasi.
