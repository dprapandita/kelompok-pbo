using System;
using System.Collections.Generic;
using System.Text;

namespace kelompok_pbo
{
    internal class Mobil_sedan
    {
        // Private fields
        private string merk;
        private string warna;
        private int tahun;
        private bool mesinHidup;

        /// <summary>
        /// Constructor untuk inisialisasi properti mobil dengan nilai default
        /// </summary>
        public Mobil_sedan(string merk = "Tidak diketahui", string warna = "Putih", int tahun = 2024)
        {
            this.merk = merk;
            this.warna = warna;
            this.tahun = tahun;
            this.mesinHidup = false;
        }

        // Method boolean - nyalakan/matikan mesin
        public void NyalakanMesin()
        {
            mesinHidup = true;
            Console.WriteLine("Mesin dinyalakan!");
        }

        public void MatikanMesin()
        {
            mesinHidup = false;
            Console.WriteLine("Mesin dimatikan!");
        }

        // Method GET
        public void TampilkanInfo()
        {
            Console.WriteLine("Merk        : " + merk);
            Console.WriteLine("Warna       : " + warna);
            Console.WriteLine("Tahun       : " + tahun);
            Console.WriteLine("Status Mesin: " + (mesinHidup ? "Menyala" : "Mati"));
        }
    }

}
