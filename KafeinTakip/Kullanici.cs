using System;
using System.Globalization;

public class Kullanici
{
    private double _boy;
    private double _kilo;
    private int _yas;
    private string _uykuSaati = "";

    public int Id { get; set; }
    public double Boy
    {
        get { return _boy; }
        set
        {
            if (double.IsFinite(value) && value > 0)
                _boy = value;
            else
                throw new ArgumentException("Boy gecersiz.");

        }

    }

    public double Kilo
    {
        get
        {
            return _kilo;
        }
        set
        {
            if (double.IsFinite(value) && value > 0)
                _kilo = value;
            else
                throw new ArgumentException("Kilo gecersiz.");
        }
    }

    public int Yas
    {
        get { return _yas; }
        set
        {
            if (value > 0)
                _yas = value;
            else
                throw new ArgumentException("Yas gecersiz.");
        }
    }
    public string UykuSaati
    {
        get { return _uykuSaati; }
        set
        {
            if (TimeOnly.TryParseExact(value, "HH:mm",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None, out _))
                _uykuSaati = value;
            else
                throw new ArgumentException("Uyku saati HH:mm olmalidir.");

        }
    }

    public bool Cinsiyet { get; set; }
    public bool Sigara { get; set; }
    public bool HamileHormon { get; set; }
    public bool Hassasiyet { get; set; }

    public Kullanici(double boy, double kilo, int yas, bool cinsiyet, string uykuSaati, bool sigara, bool hamileHormon, bool hassasiyet)

    {
        Boy = boy;
        Kilo = kilo;
        Yas = yas;
        Cinsiyet = cinsiyet;
        UykuSaati = uykuSaati;
        Sigara = sigara;
        HamileHormon = hamileHormon;
        Hassasiyet = hassasiyet;
    }
}