using System;                  // Konsol işlemleri için gerekli kütüphane
using System.Threading;        // Bekleme işlemleri için (Thread.Sleep)

namespace Otomat_Makinesi
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Ürünler, Fiyatlar ve Bakiye
            // Ürünlerin isimleri dizilerde tutuluyor
            string[] icecekler = { "Fanta", "Kola", "Su", "Meyve Suyu", "Enerji İçeceği" };
            string[] atistirmaliklar = { "Çikolata", "Cips", "Kuru Yemiş", "Bisküvi", "Kek" };
            string[] kisiselBakim = { "Islak Mendil", "Mendil", "Dezenfektan", "Maske", "Eldiven" };

            // Fiyat dizileri
            double[] fiyatIcecek = { 40, 40, 15, 25, 50 };
            double[] fiyatAtistirmalik = { 30, 50, 25, 35, 20 };
            double[] fiyatKisisel = { 25, 15, 30, 35, 35 };

            // Kullanıcının mevcut parası
            double bakiye = 0;

            // Gün boyunca yapılan satışların toplamı
            double toplamSatis = 0;
            #endregion
            #region İşlemler
            // Sürekli çalışan ana döngü
            while (true)
            {
                #region Ana Menü
                //Kullanıcıya gösterilen temel menü
                Console.WriteLine("=== OTOMAT MAKİNESİ ===");
                Console.WriteLine("1 - İçecekler");
                Console.WriteLine("2 - Atıştırmalıklar");
                Console.WriteLine("3 - Kişisel Bakım");
                Console.WriteLine("9 - Admin Paneli");
                Console.WriteLine("0 - Çıkış");
                Console.Write("Seçiminiz: ");

                //Girilen değerin sayı olup olmadığını kontrol eder
                if (!int.TryParse(Console.ReadLine(), out int anaSecim))
                {
                    Console.WriteLine("Lütfen geçerli bir sayı giriniz!\n");
                    continue;
                }

                //0 girilirse çıkış yapılır
                if (anaSecim == 0)
                {
                    Console.WriteLine("Çıkış yapılıyor...");
                    break;
                }
                #endregion

                #region Admin Paneli
                // 9 seçilirse admin paneline geçilir
                if (anaSecim == 9)
                {
                    Console.Write("Admin şifresini giriniz: ");
                    string sifre = Console.ReadLine();

                    // Şifre yanlışsa ana menüye geri döner
                    if (sifre != "ab18")
                    {
                        Console.WriteLine("Hatalı şifre!\n");
                        continue;
                    }

                    // Şifre doğruysa admin menüsünü gösterir
                    while (true)
                    {
                        Console.Clear();
                        Console.WriteLine("=== ADMIN PANELİ ===");
                        Console.WriteLine("1 - Yeni Ürün Ekle");
                        Console.WriteLine("2 - Ürün Güncelle");
                        Console.WriteLine("3 - Ürün Sil");
                        Console.WriteLine("4 - Ürünleri Listele");
                        Console.WriteLine("5 - Gün Sonu Toplam Satış");
                        Console.WriteLine("0 - Ana Menüye Dön");
                        Console.Write("Seçiminiz: ");

                        if (!int.TryParse(Console.ReadLine(), out int adminSecim))
                        {
                            Console.WriteLine("Geçersiz giriş!");
                            continue;
                        }

                        // 0 seçilirse admin panelinden çıkılır
                        if (adminSecim == 0)
                            break;

                        // Kategori seçimi yapılır
                        string[] kategori;
                        double[] fiyatlar;
                        string kategoriAdi = "";

                        Console.WriteLine("Kategori Seçin: 1-İçecekler  2-Atıştırmalıklar  3-Kişisel Bakım");
                        string kategoriSecim = Console.ReadLine();

                        // Girilen kategoriye göre ilgili diziler atanır
                        switch (kategoriSecim)
                        {
                            case "1":
                                kategori = icecekler;
                                fiyatlar = fiyatIcecek;
                                kategoriAdi = "İçecekler";
                                break;
                            case "2":
                                kategori = atistirmaliklar;
                                fiyatlar = fiyatAtistirmalik;
                                kategoriAdi = "Atıştırmalıklar";
                                break;
                            case "3":
                                kategori = kisiselBakim;
                                fiyatlar = fiyatKisisel;
                                kategoriAdi = "Kişisel Bakım";
                                break;
                            default:
                                Console.WriteLine("Geçersiz kategori!");
                                Thread.Sleep(2000);
                                continue;
                        }

                        #region Admin İşlemleri
                        // === 1. Yeni Ürün Ekle ===
                        if (adminSecim == 1)
                        {
                            Console.Write("Yeni ürün adı: ");
                            string yeniUrun = Console.ReadLine();
                            Console.Write("Ürün fiyatı: ");

                            // Girilen fiyatın sayı olup olmadığını kontrol eder
                            if (!double.TryParse(Console.ReadLine(), out double yeniFiyat))
                            {
                                Console.WriteLine("Geçersiz fiyat!");
                                continue;
                            }

                            // Dizi boyutu artırılır
                            Array.Resize(ref kategori, kategori.Length + 1);
                            Array.Resize(ref fiyatlar, fiyatlar.Length + 1);

                            // Yeni ürün sona eklenir
                            kategori[^1] = yeniUrun;
                            fiyatlar[^1] = yeniFiyat;

                            // Hangi kategori seçildiyse o dizi güncellenir
                            if (kategoriAdi == "İçecekler") { icecekler = kategori; fiyatIcecek = fiyatlar; }
                            else if (kategoriAdi == "Atıştırmalıklar") { atistirmaliklar = kategori; fiyatAtistirmalik = fiyatlar; }
                            else { kisiselBakim = kategori; fiyatKisisel = fiyatlar; }

                            Console.WriteLine("Yeni ürün eklendi!\n");
                        }

                        // === 2. Ürün Güncelle ===
                        else if (adminSecim == 2)
                        {
                            for (int i = 0; i < kategori.Length; i++)
                                Console.WriteLine($"{i} - {kategori[i]} : {fiyatlar[i]} TL");

                            Console.Write("Güncellenecek ürün numarası: ");
                            if (!int.TryParse(Console.ReadLine(), out int index) || index < 0 || index >= kategori.Length)
                            {
                                Console.WriteLine("Geçersiz numara!");
                                continue;
                            }

                            Console.Write("Yeni ürün adı: ");
                            kategori[index] = Console.ReadLine();
                            Console.Write("Yeni fiyat: ");
                            if (double.TryParse(Console.ReadLine(), out double yeniFiyat))
                                fiyatlar[index] = yeniFiyat;

                            Console.WriteLine("Ürün güncellendi!\n");
                        }

                        // === 3. Ürün Sil ===
                        else if (adminSecim == 3)
                        {
                            for (int i = 0; i < kategori.Length; i++)
                                Console.WriteLine($"{i} - {kategori[i]} : {fiyatlar[i]} TL");

                            Console.Write("Silinecek ürün numarası: ");
                            if (!int.TryParse(Console.ReadLine(), out int index) || index < 0 || index >= kategori.Length)
                            {
                                Console.WriteLine("Geçersiz numara!");
                                continue;
                            }

                            // Yeni diziler oluşturulur (silinen ürün hariç)
                            string[] yeniKategori = new string[kategori.Length - 1];
                            double[] yeniFiyatlar = new double[fiyatlar.Length - 1];

                            for (int i = 0, j = 0; i < kategori.Length; i++)
                            {
                                if (i == index) continue;
                                yeniKategori[j] = kategori[i];
                                yeniFiyatlar[j] = fiyatlar[i];
                                j++;
                            }

                            // Yeni diziler ana dizilere aktarılır
                            if (kategoriAdi == "İçecekler") { icecekler = yeniKategori; fiyatIcecek = yeniFiyatlar; }
                            else if (kategoriAdi == "Atıştırmalıklar") { atistirmaliklar = yeniKategori; fiyatAtistirmalik = yeniFiyatlar; }
                            else { kisiselBakim = yeniKategori; fiyatKisisel = yeniFiyatlar; }

                            Console.WriteLine("Ürün silindi!\n");
                        }

                        // === 4. Ürünleri Listele ===
                        else if (adminSecim == 4)
                        {
                            Console.WriteLine($"\n--- {kategoriAdi} ---");
                            for (int i = 0; i < kategori.Length; i++)
                                Console.WriteLine($"{i} - {kategori[i]} : {fiyatlar[i]} TL");
                            Console.WriteLine();
                        }

                        // === 5. Gün Sonu Toplam Satış ===
                        else if (adminSecim == 5)
                        {
                            Console.WriteLine($"Gün Sonu Toplam Satış: {toplamSatis} TL\n");
                        }
                        #endregion

                        Thread.Sleep(2000); // Ekranı bir süre bekletir
                    }

                    Console.Clear(); // Admin panelinden çıkınca ekranı temizler
                    continue;
                }
                #endregion

                #region Kullanıcı Ürün Seçimi
                // Kullanıcının seçtiği kategoriye göre dizi atanır
                string[] secilenKategori;
                double[] secilenFiyat;

                switch (anaSecim)
                {
                    case 1:
                        secilenKategori = icecekler;
                        secilenFiyat = fiyatIcecek;
                        break;
                    case 2:
                        secilenKategori = atistirmaliklar;
                        secilenFiyat = fiyatAtistirmalik;
                        break;
                    case 3:
                        secilenKategori = kisiselBakim;
                        secilenFiyat = fiyatKisisel;
                        break;
                    default:
                        Console.WriteLine("Geçersiz seçim!\n");
                        continue;
                }

                // Seçilen ürünleri ekrana yazar
                Console.Clear();
                Console.WriteLine("Ürün Listesi:");
                for (int i = 0; i < secilenKategori.Length; i++)
                    Console.WriteLine($"{i} - {secilenKategori[i]} : {secilenFiyat[i]} TL");
                #endregion

                #region Satın Alma İşlemi
                // Kullanıcıdan ürün seçimi alınır
                Console.Write("Ürün numarasını giriniz: ");
                if (!int.TryParse(Console.ReadLine(), out int numara) || numara < 0 || numara >= secilenKategori.Length)
                {
                    Console.WriteLine("Geçersiz ürün numarası!\n");
                    continue;
                }

                // Para girişi yapılır
                Console.Write("Para giriniz (TL): ");
                if (!double.TryParse(Console.ReadLine(), out double girilenPara))
                {
                    Console.WriteLine("Geçersiz miktar!\n");
                    continue;
                }

                bakiye += girilenPara; // Bakiye güncellenir

                // Eğer bakiye yeterliyse ürünü verir
                if (bakiye >= secilenFiyat[numara])
                {
                    bakiye -= secilenFiyat[numara];
                    toplamSatis += secilenFiyat[numara];
                    Console.WriteLine($"{secilenKategori[numara]} ürünü alındı. Afiyet olsun!");
                    Console.WriteLine($"Para üstü: {bakiye} TL\n");
                    bakiye = 0;
                    Thread.Sleep(3000);
                    Console.Clear();
                }
                else
                {
                    // Yetersiz bakiye durumunda kullanıcıya seçenek sunulur
                    Console.WriteLine("Yetersiz bakiye!");
                    Console.WriteLine("1 - Para ekle");
                    Console.WriteLine("2 - Para iade");
                    string secim = Console.ReadLine();

                    if (secim == "1")
                    {
                        Console.Write("Ek para giriniz: ");
                        if (double.TryParse(Console.ReadLine(), out double ekPara))
                        {
                            bakiye += ekPara;

                            if (bakiye >= secilenFiyat[numara])
                            {
                                bakiye -= secilenFiyat[numara];
                                toplamSatis += secilenFiyat[numara];
                                Console.WriteLine($"{secilenKategori[numara]} ürünü alındı. Afiyet olsun!");
                                Console.WriteLine($"Para üstü: {bakiye} TL\n");
                            }
                            else
                            {
                                Console.WriteLine("Hâlâ yetersiz bakiye. Para iade edildi: " + bakiye + " TL");
                            }
                        }
                    }
                    else
                    {
                        // Para iade edilir
                        Console.WriteLine("Paranız iade edildi: " + bakiye + " TL");
                    }

                    bakiye = 0;
                    Thread.Sleep(3000);
                    Console.Clear();
                }
                #endregion
            }
            #endregion
        }
    }
}