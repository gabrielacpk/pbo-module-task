using System;
using System.Collections.Generic;
using System.Runtime.InteropServices.Marshalling;

namespace pbo_module_task
{
    public class Orang
    {
        public string nama { get; set; }
        public int umur { get; set; }

        public Orang(string nama, int umur)
        {
            this.nama = nama;
            this.umur = umur;
        }

        public virtual void Aktivitas()
        {
            Console.WriteLine($"{nama} sedang beraktivitas umum.");
        }

        public void InfoOrang()
        {
            Console.WriteLine($"Nama: {nama}, Umur: {umur}");
        }
    }

    public class Pasien : Orang
    {
        public string keluhan { get; set; }
        public Pasien(string nama, int umur, string keluhan) : base(nama, umur)
        {
            this.keluhan = keluhan;
        }
        public void CekKeluhan()
        {
            Console.WriteLine($"Keluhan {nama}: {keluhan}");
        }
        public override void Aktivitas()
        {
            Console.WriteLine($"{nama} sedang menunggu giliran pemeriksaan.");
        }
    }

    public class TenagaMedis : Orang
    {
        public string spesialisasi { get; set; }
        public TenagaMedis(string nama, int umur, string spesialisasi) : base(nama, umur)
        {
            this.spesialisasi = spesialisasi;
        }
        public void CekSpesialis()
        {
            Console.WriteLine($"{nama} adalah spesialis {spesialisasi}");
        }
        public override void Aktivitas()
        {
            Console.WriteLine($"{nama} sedang bersiap melayani pasien.");
        }
    }

    public class Dokter : TenagaMedis
    {
        public Dokter(string nama, int umur, string spesialisasi) : base(nama, umur, spesialisasi) { }

        public void Diagnosa()
        {
            Console.WriteLine($"Dokter {nama} sedang mendiagnosa penyakit.");
        }
        public override void Aktivitas()
        {
            Console.WriteLine($"Dokter {nama} sedang melakukan pemeriksaan medis.");
        }
    }

    public class Perawat : TenagaMedis
    {
        public Perawat(string nama, int umur, string spesialisasi) : base(nama, umur, spesialisasi) { }
        public void CekPasien()
        {
            Console.WriteLine($"Perawat {nama} sedang mengecek kondisi pasien.");
        }

        public override void Aktivitas()
        {
            Console.WriteLine($"Perawat {nama} sedang memberikan obat ke pasien.");
        }
    }

    public class PasienAnak : Pasien
    {
        public PasienAnak(string nama, int umur, string keluhan) : base(nama, umur, keluhan) { }

        public void Menangis()
        {
            Console.WriteLine($"{nama} sedang menangis karena takut disuntik.");
        }
    }

    public class PasienDewasa : Pasien
    {
        public PasienDewasa(string nama, int umur, string keluhan) : base(nama, umur, keluhan) { }

        public void Konsultasi()
        {
            Console.WriteLine($"{nama} sedang berkonsultasi dengan dokter.");
        }

        public override void Aktivitas()
        {
            Console.WriteLine($"{nama} (Pasien Dewasa) sedang mengisi formulir.");
        }
    }

    public class RumahSakit
    {
        private List<Orang> daftarOrang = new List<Orang>();
        public void TambahOrang(Orang orang)
        {
            daftarOrang.Add(orang);
        }

        public void DaftarOrang()
        {
            Console.WriteLine("=== DAFTAR ORANG DI RUMAH SAKIT ===");
            foreach (var orang in daftarOrang)
            {
                orang.InfoOrang();
                orang.Aktivitas();
                Console.WriteLine("------------------------------");
            }
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            RumahSakit rs = new RumahSakit();

            Dokter dokter1 = new Dokter("Dr. Afwan", 20, "Hati");
            PasienAnak pasien1 = new PasienAnak("Ijlal", 18, "Demam");
            Perawat perawat1 = new Perawat("Suster Lai", 27, "Umum");

            rs.TambahOrang(dokter1);
            rs.TambahOrang(pasien1);
            rs.TambahOrang(perawat1);

            rs.DaftarOrang();

            Console.WriteLine("\n=== DEMONSTRASI TUGAS ===");

            dokter1.Diagnosa();
            pasien1.Menangis();

            Orang perawatDlmOrang = new Perawat("Siti", 28, "Bedah");
            perawatDlmOrang.Aktivitas();

            Console.WriteLine("\nTekan tombol apa saja untuk keluar...");
            Console.ReadKey();
        }
    }
}

