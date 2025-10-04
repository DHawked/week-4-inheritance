using System;

namespace InheritancePratik
{
    public class Ogretmen : BaseKisi
    {
        // Additional property for salary
        public decimal Maas { get; set; }

        // Constructor
        public Ogretmen(string ad, string soyad, decimal maas) : base(ad, soyad)
        {
            Maas = maas;
        }

        // Override method to display salary, name and surname
        public override void BilgileriYazdir()
        {
            Console.WriteLine($"Maaş: {Maas:C}, Ad: {Ad}, Soyad: {Soyad}");
        }
    }
}
