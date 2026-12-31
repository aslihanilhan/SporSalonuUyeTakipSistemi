namespace GymManagementSystem.Entities
{
    public class MembershipPlan
    {
        public int Id { get; set; }
        public string PaketAdi { get; set; } = string.Empty;
        public int SureGun { get; set; }
        public decimal Fiyat { get; set; }
        public string Aciklama { get; set; } = string.Empty;

        public virtual decimal FiyatHesapla(bool ogrenciMi)
        {
            return ogrenciMi ? Fiyat * 0.80m : Fiyat;
        }
    }
}