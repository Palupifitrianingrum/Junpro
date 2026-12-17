using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Junpro
{
    internal class Developer
    {

        public int IdDev
        {
            get => _idDev;
            set => _idDev = value;
        }

        public int IdProyek
        {
            get => _idProyek;
            set
            {
                if (value <= 0) throw new ArgumentException("Proyek harus dipilih.");
                _idProyek = value;
            }
        }

        public string NamaDev
        {
            get => _namaDev;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Nama developer tidak boleh kosong.");
                _namaDev = value.Trim();
            }
        }

        public int FiturSelesai
        {
            get => _fiturSelesai;
            set
            {
                if (value < 0) throw new ArgumentException("Fitur selesai tidak boleh negatif.");
                _fiturSelesai = value;
            }
        }

        public int JumlahBug
        {
            get => _jumlahBug;
            set
            {
                if (value < 0) throw new ArgumentException("Jumlah bug tidak boleh negatif.");
                _jumlahBug = value;
            }
        }

        public abstract string StatusKontrak { get; }
        public abstract decimal GajiPokok { get; }
        public abstract double HitungSkor();
        public abstract decimal HitungTotalGaji();
        public static Developer Create(string status)
        {
            return status.Trim().ToLower() == "full time"
                ? new FullTimeDeveloper()
                : new FreelanceDeveloper();
        }
    }

    public class FreelanceDeveloper : Developer
    {
        public override string StatusKontrak => "freelance";
        public override decimal GajiPokok => 0m;  


        public override double HitungSkor()
        {
            if (FiturSelesai == 0) return 0;  
            double skor = 100.0 * (1.0 - (2.0 * JumlahBug) / (3.0 * FiturSelesai));
            return Math.Max(0, skor);
        }

        public override decimal HitungTotalGaji()
        {
            double skor = HitungSkor();
            decimal tarif;
            if (skor >= 80) tarif = 500_000m;
            else if (skor >= 50) tarif = 400_000m;
            else tarif = 250_000m;
            return tarif * FiturSelesai;
        }
    }
    public class FulltimeDeveloper : Developer
    {
        public override string StatusKontrak => "full time";
        public override decimal GajiPokok()
        {
            
        }


        public override double HitungSkor()
        {
            if (FiturSelesai == 0) return 0;
            double skor = 100.0 * (1.0 - (2.0 * JumlahBug) / (3.0 * FiturSelesai));
            return Math.Max(0, skor);
        }

        public override decimal HitungTotalGaji()
        {
            double skor = HitungSkor();
            decimal tarif;
            if (skor >= 80) tarif = 500_000m;
            else if (skor >= 50) tarif = 400_000m;
            else tarif = 250_000m;
            return tarif * FiturSelesai;
        }
    }
}
}
