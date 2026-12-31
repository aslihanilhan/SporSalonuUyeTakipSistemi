using System;

namespace GymManagementSystem.Entities
{
    public class Subscription
    {
        public int Id { get; set; }
        public int MemberId { get; set; }
        public Member Member { get; set; } = null!;
        public int PlanId { get; set; }
        public MembershipPlan Plan { get; set; } = null!;
        public DateTime BaslangicTarihi { get; set; }
        public DateTime BitisTarihi { get; set; }
        public decimal OdenenTutar { get; set; }
        public string OdemeDurumu { get; set; } = "Ödendi";
    }
}