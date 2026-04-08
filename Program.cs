using System;

class RekeningBank
{
    private double _saldo;
    private string _noRekening;

    public RekeningBank(string noRekening, double saldoAwal)
    {
        _noRekening = noRekening;
        Saldo = saldoAwal;
    }

    public double Saldo
    {
        get { return _saldo; }
        set
        {
            if (value >= 0)
                _saldo = value;
            else
                Console.WriteLine("Saldo tidak boleh negatif!");
        }
    }

    public string NoRekening
    {
        get { return _noRekening; }
    }

    public void SetorUang(double jumlah)
    {
        _saldo += jumlah;
        Console.WriteLine("Setor berhasil!");
    }

    public void TarikUang(double jumlah)
    {
        if (jumlah <= _saldo)
        {
            _saldo -= jumlah;
            Console.WriteLine("Penarikan berhasil!");
        }
        else
        {
            Console.WriteLine("Saldo tidak cukup!");
        }
    }

    public void DisplayInfo()
    {
        Console.WriteLine("\n=== INFO REKENING ===");
        Console.WriteLine("No Rekening: " + _noRekening);
        Console.WriteLine("Saldo: " + _saldo);
    }
}

class Program
{
    static void Main()
    {
        RekeningBank rekening = new RekeningBank("123456", 1000);

        int pilihan;
        do
        {
            Console.WriteLine("\n=== MENU ATM ===");
            Console.WriteLine("1. Cek Saldo");
            Console.WriteLine("2. Setor Uang");
            Console.WriteLine("3. Tarik Uang");
            Console.WriteLine("4. Keluar");
            Console.Write("Pilih menu: ");
            pilihan = Convert.ToInt32(Console.ReadLine());

            switch (pilihan)
            {
                case 1:
                    rekening.DisplayInfo();
                    break;

                case 2:
                    Console.Write("Masukkan jumlah setor: ");
                    double setor = Convert.ToDouble(Console.ReadLine());
                    rekening.SetorUang(setor);
                    break;

                case 3:
                    Console.Write("Masukkan jumlah tarik: ");
                    double tarik = Convert.ToDouble(Console.ReadLine());
                    rekening.TarikUang(tarik);
                    break;

                case 4:
                    Console.WriteLine("Terima kasih!");
                    break;

                default:
                    Console.WriteLine("Pilihan tidak valid!");
                    break;
            }

        } while (pilihan != 4);
    }
}