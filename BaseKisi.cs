using System;

namespace InheritancePratik
{
    public class BaseKisi
    {
        // Properties
        public string Ad { get; set; }
        public string Soyad { get; set; }

        // Constructor
        public BaseKisi(string ad, string soyad)
        {
            Ad = ad;
            Soyad = soyad;
        }

        // Method to display name and surname
        public virtual void BilgileriYazdir()
        {
            Console.WriteLine($"Ad: {Ad}, Soyad: {Soyad}");
        }
    }
}
