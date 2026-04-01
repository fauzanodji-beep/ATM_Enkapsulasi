class Program
{
    static void Main()
    {
        RekeningBank rek = new RekeningBank("12345", 100000);

        rek.DisplayInfo();

        rek.SetorUang(50000);
        rek.TarikUang(30000);

        rek.DisplayInfo();
    }
}


class RekeningBank
{
    // Field (private)
    private double _saldo;
    private string _noRekening;

    // Property Saldo (dengan validasi)
    public double Saldo
    {
        get { return _saldo; }
        set
        {
            if (value >= 0)
                _saldo = value;
        }
    }

    // Property NoRekening (getter saja / read-only)
    public string NoRekening
    {
        get { return _noRekening; }
    }

    // Constructor
    public RekeningBank(string noRekening, double saldoAwal)
    {
        _noRekening = noRekening;
        Saldo = saldoAwal; // pakai property (sesuai konsep)
    }

    // Method TarikUang
    public void TarikUang(double jumlah)
    {
        if (jumlah <= _saldo)
        {
            _saldo -= jumlah;
        }
    }

    // Method SetorUang
    public void SetorUang(double jumlah)
    {
        _saldo += jumlah;
    }

    // Method DisplayInfo
    public void DisplayInfo()
    {
        Console.WriteLine("No Rekening: " + _noRekening);
        Console.WriteLine("Saldo: " + _saldo);
    }
}