using System;

class RekeningBank
{
    // Field (private)
    private double _saldo;
    private string _noRekening;

    // Constructor
    public RekeningBank(string noRekening, double saldoAwal)
    {
        _noRekening = noRekening;

        if (saldoAwal >= 0)
            _saldo = saldoAwal;
        else
            _saldo = 0;
    }

    // Property Saldo (dengan validasi)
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

    // Property NoRekening (getter saja)
    public string NoRekening
    {
        get { return _noRekening; }
    }

    // Method TarikUang
    public void TarikUang(double jumlah)
    {
        if (jumlah <= _saldo)
        {
            _saldo -= jumlah;
            Console.WriteLine("Penarikan berhasil.");
        }
        else
        {
            Console.WriteLine("Saldo tidak cukup!");
        }
    }

    // Method SetorUang
    public void SetorUang(double jumlah)
    {
        _saldo += jumlah;
        Console.WriteLine("Setoran berhasil.");
    }

    // Method DisplayInfo
    public void DisplayInfo()
    {
        Console.WriteLine("No Rekening: " + _noRekening);
        Console.WriteLine("Saldo: " + _saldo);
    }
}