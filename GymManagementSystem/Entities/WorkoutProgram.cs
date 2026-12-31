using System;

namespace GymManagementSystem.Entities
{
    public class WorkoutProgram
    {
        public int Id { get; set; }

        public int MemberId { get; set; }
        public Member Member { get; set; } = null!;

        public int TrainerId { get; set; }
        public Trainer Trainer { get; set; } = null!;

        public string ProgramAdi { get; set; } = string.Empty;
        public string Gun { get; set; } = string.Empty; // Pazartesi, Salı vb.
        public string Hareketler { get; set; } = string.Empty;
        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;
    }
}