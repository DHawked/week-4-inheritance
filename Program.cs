using System;

namespace InheritancePratik
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== C# Inheritance Pratik Örneği ===\n");

            // Create example student object
            Ogrenci ogrenci1 = new Ogrenci("Ahmet", "Yılmaz", "2024001");
            
            // Create example teacher object
            Ogretmen ogretmen1 = new Ogretmen("Ayşe", "Demir", 8500.50m);

            Console.WriteLine("Öğrenci Bilgileri:");
            ogrenci1.BilgileriYazdir();
            
            Console.WriteLine("\nÖğretmen Bilgileri:");
            ogretmen1.BilgileriYazdir();

            Console.WriteLine("\n=== BaseKisi sınıfından doğrudan nesne oluşturma ===");
            BaseKisi kisi1 = new BaseKisi("Mehmet", "Kaya");
            Console.WriteLine("Kişi Bilgileri:");
            kisi1.BilgileriYazdir();

            Console.WriteLine("\nProgram tamamlandı. Çıkmak için bir tuşa basın...");
            Console.ReadKey();
        }
    }
}
