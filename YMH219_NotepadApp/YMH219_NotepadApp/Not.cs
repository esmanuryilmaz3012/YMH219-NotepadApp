using System;

namespace YMH219_NotepadApp
{
    public class Not
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Baslik { get; set; } = "";
        public string Icerik { get; set; } = "";
        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;
        public DateTime DuzenlemeTarihi { get; set; } = DateTime.Now;

        public override string ToString()
        {
            return Baslik;
        }
    }
}