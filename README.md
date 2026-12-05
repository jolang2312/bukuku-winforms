# Bukuku WinForms

Aplikasi desktop sederhana berbasis C# WinForms (.NET 10 Windows) untuk pengelolaan dan tampilan daftar buku antar-form.

## Fitur Utama
- **Navigasi Multi-Form:** Perpindahan antara Form1 dan Form2 untuk pengelolaan buku.
- **Antarmuka Windows Forms:** Layout desktop sederhana berbasis .NET 10.

## Tech Stack
- **Bahasa & Framework:** C#, .NET 10 Windows Forms
- **Database / Backend:** In-Memory / Local UI
- **Autentikasi & Tools:** Visual Studio

## Struktur Projek
```text
bukuku/
├── Form1.cs / Form2.cs
├── Program.cs
└── bukuku.csproj
```

## Cara Menjalankan / Build
1. Buka file `.sln` / `.slnx` atau `.csproj` menggunakan **Visual Studio** (dengan workload *.NET Desktop Development*).
2. Jika projek terhubung ke SQL Server, siapkan database lokal dan sesuaikan connection string di `App.config` atau kelas koneksi.
3. Jalankan **Restore NuGet Packages** jika diperlukan, lalu tekan **F5** atau klik **Start** untuk mem-build dan menjalankan aplikasi.
