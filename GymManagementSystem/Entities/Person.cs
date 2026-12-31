namespace GymManagementSystem.Entities
{
    public abstract class Person
    {
        public int Id { get; set; }
        public string AdSoyad { get; set; } = string.Empty;
        public string Telefon { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        public abstract string BilgiGoster();
    }
}