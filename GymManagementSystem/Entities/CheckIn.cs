using System;

namespace GymManagementSystem.Entities
{
    public class CheckIn
    {
        public int Id { get; set; }
        public int MemberId { get; set; }
        public Member Member { get; set; } = null!;
        public DateTime GirisZamani { get; set; } = DateTime.Now;
        public DateTime? CikisZamani { get; set; }
    }
}