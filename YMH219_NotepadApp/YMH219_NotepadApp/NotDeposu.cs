using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace YMH219_NotepadApp
{
    public class NotDeposu
    {
        private readonly string dosyaYolu;
        public List<Not> Notlar { get; private set; } = new List<Not>();

        public NotDeposu(string dosyaYolu)
        {
            this.dosyaYolu = dosyaYolu;
        }

        public void Kaydet()
        {
            var secenekler = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(Notlar, secenekler);
            File.WriteAllText(dosyaYolu, json);
        }

        public void Yukle()
        {
            if (!File.Exists(dosyaYolu))
            {
                Notlar = new List<Not>();
                return;
            }

            string json = File.ReadAllText(dosyaYolu);
            Notlar = JsonSerializer.Deserialize<List<Not>>(json) ?? new List<Not>();
        }

        public void Ekle(string baslik, string icerik)
        {
            Notlar.Add(new Not { Baslik = baslik, Icerik = icerik });
        }

        public void Guncelle(Not not, string baslik, string icerik)
        {
            not.Baslik = baslik;
            not.Icerik = icerik;
            not.DuzenlemeTarihi = DateTime.Now;
        }

        public void Sil(Not not)
        {
            Notlar.Remove(not);
        }

        public void TxtDisaAktar(Not not, string hedefYol)
        {
            string icerik = $"{not.Baslik}{Environment.NewLine}" +
                            $"{new string('-', 20)}{Environment.NewLine}" +
                            not.Icerik;
            File.WriteAllText(hedefYol, icerik);
        }
    }
}