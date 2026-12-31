using System;

namespace GymManagementSystem.Entities
{
    public class Measurement
    {
        public int Id { get; set; }
        public int MemberId { get; set; }
        public Member Member { get; set; } = null!;
        public DateTime Tarih { get; set; } = DateTime.Now;
        public double Kilo { get; set; }
        public double YagOrani { get; set; }
        public double KasKutlesi { get; set; }
        public double Bel { get; set; }
    }
}