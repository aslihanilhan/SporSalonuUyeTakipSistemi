namespace GymManagementSystem.Entities
{
    public class Trainer : Person
    {
        public string UzmanlikAlani { get; set; } = string.Empty;
        public decimal Maas { get; set; }

        public override string BilgiGoster()
        {
            return $"Antrenör: {AdSoyad} | Uzmanlık: {UzmanlikAlani}";
        }
    }
}