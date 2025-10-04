using System;

namespace InheritancePratik
{
    public class Ogrenci : BaseKisi
    {
        // Additional property for student number
        public string OgrenciNumarasi { get; set; }

        // Constructor
        public Ogrenci(string ad, string soyad, string ogrenciNumarasi) : base(ad, soyad)
        {
            OgrenciNumarasi = ogrenciNumarasi;
        }

        // Override method to display student number, name and surname
        public override void BilgileriYazdir()
        {
            Console.WriteLine($"Öğrenci Numarası: {OgrenciNumarasi}, Ad: {Ad}, Soyad: {Soyad}");
        }
    }
}
