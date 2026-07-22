using System;
using System.Collections.Generic;
using System.Runtime.Serialization.Formatters;

class Ogrenci
{
    public int Id;
    public string No;
    public string Ad;
    public string Soyad;
    public string Bolum;
}

class Program
{
    static List<Ogrenci> ogrenciler = new List<Ogrenci>();
    static int sonrakiId = 1;

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        bool cikis = false;

        while (cikis == false)
        {
            Console.Clear();
            Console.WriteLine("===== ÖĞRENCİ OTOMASYONU =====");
            Console.WriteLine("1) Öğrenci Ekle");
            Console.WriteLine("2) Ögrenci Sil");
            Console.WriteLine("3) Ögrenci Guncelle");
            Console.WriteLine("4) Tüm Öğrencileri Listele");
            Console.WriteLine("0) Çkıkş");
            Console.Write("Seçiminiz: ");
            string secim = Console.ReadLine();

            if (secim == "1")
            {
                OgrenciEkle();
            }
            else if (secim == "2")
            {
                OgrenciSil();
            }
            else if (secim == "3")
            {
                OgrenciGuncelle();
            }
            else if (secim == "4")
            {
                TumOgrencileriListele();
            }
            else if (secim == "0")
            {
                cikis = true;
            }
            else
            {
                Console.WriteLine("Geçersiz İşlem");
                Console.ReadKey();
            }
        }
    }
    static void OgrenciEkle()
    {
        Console.Clear();
        Console.WriteLine("===== ÖĞRENCİ EKLE =====");
        Ogrenci YeniOgrenci = new Ogrenci();
        YeniOgrenci.Id = sonrakiId;
        Console.WriteLine("Öğrenci no");
        YeniOgrenci.No = Console.ReadLine();
        Console.WriteLine("Ad");
        YeniOgrenci.Ad = Console.ReadLine();
        Console.WriteLine("Soyad");
        YeniOgrenci.Soyad = Console.ReadLine();
        Console.WriteLine("Bölüm");
        YeniOgrenci.Bolum = Console.ReadLine();
        ogrenciler.Add(YeniOgrenci);
        sonrakiId = sonrakiId + 1;
        Console.WriteLine("Öğrenci eklendi");
        Console.ReadKey();
    }
    static void OgrenciSil()
    {
        Console.Clear();
        Console.WriteLine("===== Öğrenci Sil =====");
        TumOgrencileriYazdir();
        Console.Write("Silinecek Öğrencinin ID numarası");
        int id = Convert.ToInt32(Console.ReadLine());
        Ogrenci silinecekOgrenci = null;
        for (int i = 0; i < ogrenciler.Count; i++)
        {
            if (ogrenciler[i].Id == id)
            {
                silinecekOgrenci = ogrenciler[i];
            }
        }
        if (silinecekOgrenci == null)
        {
            Console.WriteLine("öğrenci bulunamadı");
        }
        else
        {
            ogrenciler.Remove(silinecekOgrenci);
            Console.WriteLine("öğrenci silindi");
        }
        Console.ReadKey();
    }
    static void OgrenciGuncelle()
    {
        Console.Clear();
        Console.WriteLine("=====Öğrenci güncelle=====");
        TumOgrencileriYazdir();
        Console.WriteLine("Güncellenecek öğrenci ID numarası");
        int ıd = Convert.ToInt32(Console.ReadLine());
        Ogrenci bulunanogrenci = null;
        for (int i = 0; i < ogrenciler.Count; i++)
        {
            if (ogrenciler[i].Id == ıd)
            {
                bulunanogrenci = ogrenciler[i];
            }
        }
        if (bulunanogrenci == null)
        {
            Console.WriteLine("öğrenci bulunamadı");
            Console.ReadKey();
            return;
        }
        Console.WriteLine("Yeni ad");
        bulunanogrenci.Ad = Console.ReadLine();
        Console.WriteLine("yeni soyad");
        bulunanogrenci.Soyad = Console.ReadLine();
        Console.WriteLine("Yeni Bölum");
        bulunanogrenci.Bolum = Console.ReadLine();
        Console.WriteLine("öğrenci güncellendi");
        Console.ReadKey();
    }
    static void TumOgrencileriListele()
    {
        Console.Clear();
        Console.WriteLine("===== Tüm Öğrenciler");
        TumOgrencileriYazdir();
        Console.ReadKey();
    }
    static void TumOgrencileriYazdir()
    {
        if (ogrenciler.Count == 0)
        {
            Console.WriteLine("Kayıtlı öğrenci yok.");
        }
        else
        {
            for (int i = 0; i < ogrenciler.Count; i++)
            {
                Ogrenci o = ogrenciler[i];
                Console.WriteLine("[" + o.Id + "] " + o.No + " - " + o.Ad + " " + o.Soyad + " (" + o.Bolum + ")");
            }
        }
    }
}