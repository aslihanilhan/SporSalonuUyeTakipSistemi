using System;
using System.Collections.Generic;

namespace GymManagementSystem.Entities
{
    public class Member : Person
    {
        private string _tcNo = string.Empty;
        private double _kilo;
        private double _boy;

        public string TCNo
        {
            get => _tcNo;
            set
            {
                if (string.IsNullOrWhiteSpace(value) || value.Length != 11)
                    throw new ArgumentException("TC Kimlik Numarası 11 haneli olmalıdır.");
                _tcNo = value;
            }
        }

        public double Kilo
        {
            get => _kilo;
            set
            {
                if (value <= 0 || value > 350)
                    throw new ArgumentException("Kilo 1 ile 350 kg arasında olmalıdır.");
                _kilo = value;
            }
        }

        public double Boy
        {
            get => _boy;
            set
            {
                if (value <= 0 || value > 250)
                    throw new ArgumentException("Boy 1 ile 250 cm arasında olmalıdır.");
                _boy = value;
            }
        }

        public DateTime DogumTarihi { get; set; }
        public string KanGrubu { get; set; } = string.Empty;
        public DateTime KayitTarihi { get; set; } = DateTime.Now;
        public bool AktifMi { get; set; } = true;

        public ICollection<Subscription> Abonelikler { get; set; } = new List<Subscription>();
        public ICollection<CheckIn> GirisCikislar { get; set; } = new List<CheckIn>();
        public ICollection<Measurement> Olcumler { get; set; } = new List<Measurement>();

        public override string BilgiGoster()
        {
            return $"Üye: {AdSoyad} | Tel: {Telefon} | Durum: {(AktifMi ? "Aktif" : "Pasif")}";
        }
    }
}