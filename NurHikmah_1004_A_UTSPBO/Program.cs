using System.Reflection.Metadata.Ecma335;
using System.Runtime.InteropServices.Marshalling;

internal
    class Program
{
    public static void Main(string[] args)
    {
     
    }
}

namespace uts
{
    abstract class PesananKopi
    {
        private string namaPelanggan { get; set; }
        private string nomorAntrian { get; set; }
        private string menuKopi { get; set; }

        public void tampilkanInfo()
        {
            Console.WriteLine($"Nama pelanggan : {namaPelanggan}";
            Console.WriteLine($"Nomor antrian : {nomorAntrian}");
            Console.WriteLine($"Menu Kopi : {menuKopi}");
        }

        public abstract double hitungTotalBayar();

    }

    class PesananDineIn : PesananKopi
    {
        public double hargaPerCup;
        public int jumlahCup;

        public PesananDineIn(double hargaPerCup, int jumlahCup) : base()
        {
            this.hargaPerCup = hargaPerCup;
            this.jumlahCup = jumlahCup;
        }

        public override double hitungTotalBayar()
        {
            return jumlahCup * hargaPerCup;
        }
    }

    class PesananTakeAway : PesananKopi
    {
        public double hargaPerCup;
        public double biayaKemasan;
        public int jumlahCup;

        public PesananTakeAway(double hargaPerCup, double biayaKemasan, int jumlahCup) : base()
        {
            this.hargaPerCup = hargaPerCup;
            this.biayaKemasan = biayaKemasan;
            this.jumlahCup = jumlahCup;
        }

        public override double hitungTotalBayar()
        {
            return (jumlahCup * hargaPerCup) + biayaKemasan;
            
        }
    }

}

