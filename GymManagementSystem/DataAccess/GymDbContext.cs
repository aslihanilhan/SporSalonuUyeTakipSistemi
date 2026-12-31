using GymManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.DataAccess
{
    public class GymDbContext : DbContext
    {
        public DbSet<Person> People { get; set; }
        public DbSet<Member> Members { get; set; }
        public DbSet<Trainer> Trainers { get; set; }
        public DbSet<MembershipPlan> MembershipPlans { get; set; }
        public DbSet<Subscription> Subscriptions { get; set; }
        public DbSet<CheckIn> CheckIns { get; set; }
        public DbSet<Measurement> Measurements { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<WorkoutProgram> WorkoutPrograms { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // SQL Server LocalDB bağlantısı (Visual Studio ile otomatik gelir, ekstra kurulum gerekmez)
            optionsBuilder.UseSqlServer(
                @"Server=(localdb)\mssqllocaldb;Database=GymManagementDb;Trusted_Connection=True;TrustServerCertificate=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // TCNo alanı benzersiz (unique) olsun
            modelBuilder.Entity<Member>()
                .HasIndex(m => m.TCNo)
                .IsUnique();

            // Fiyat ve Maaş için ondalık hassasiyeti
            modelBuilder.Entity<MembershipPlan>()
                .Property(p => p.Fiyat)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Subscription>()
                .Property(s => s.OdenenTutar)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Trainer>()
                .Property(t => t.Maas)
                .HasColumnType("decimal(18,2)");

            // WorkoutProgram ilişkilerinde multiple cascade paths hatasını önle
            modelBuilder.Entity<WorkoutProgram>()
                .HasOne(w => w.Member)
                .WithMany()
                .HasForeignKey(w => w.MemberId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<WorkoutProgram>()
                .HasOne(w => w.Trainer)
                .WithMany()
                .HasForeignKey(w => w.TrainerId)
                .OnDelete(DeleteBehavior.Restrict);

            // Varsayılan Admin kullanıcısı
            modelBuilder.Entity<User>().HasData(
                new User { Id = 1, KullaniciAdi = "admin", SifreHash = "1234", Rol = "Admin" }
            );

            // Varsayılan Üyelik Paketleri
            modelBuilder.Entity<MembershipPlan>().HasData(
                new MembershipPlan { Id = 1, PaketAdi = "Aylık Standart", SureGun = 30, Fiyat = 1200, Aciklama = "30 günlük tam erişim" },
                new MembershipPlan { Id = 2, PaketAdi = "3 Aylık Avantaj", SureGun = 90, Fiyat = 3200, Aciklama = "90 günlük tam erişim" },
                new MembershipPlan { Id = 3, PaketAdi = "Yıllık VIP", SureGun = 365, Fiyat = 11000, Aciklama = "1 yıllık tam erişim + ölçüm takibi" }
            );
        }
    }
}