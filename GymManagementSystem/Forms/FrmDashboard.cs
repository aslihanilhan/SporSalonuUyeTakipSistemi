using GymManagementSystem.DataAccess;
using Microsoft.EntityFrameworkCore;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace GymManagementSystem.Forms
{
    public class FrmDashboard : Form
    {
        private Label lblToplamUye = null!;
        private Label lblAktifAbonelik = null!;
        private Label lblToplamAntrenor = null!;
        private Label lblToplamCiro = null!;
        private DataGridView dgvYaklasanlar = null!;

        public FrmDashboard()
        {
            ArayuzuOlustur();
            VerileriYukle();
        }

        private void ArayuzuOlustur()
        {
            this.Text = "Genel Bakış / Raporlama (Dashboard)";
            this.Size = new Size(1180, 680);
            this.StartPosition = FormStartPosition.CenterParent;
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.Padding = new Padding(20);

            // Üst Başlık ve Yenile Butonu
            var pnlUst = new Panel
            {
                Dock = DockStyle.Top,
                Height = 70
            };

            var lblBaslik = new Label
            {
                Text = "Spor Salonu Özet Raporu",
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 58, 138),
                AutoSize = true,
                Location = new Point(0, 14)
            };

            var btnYenile = new Button
            {
                Text = "Yenile",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                BackColor = Color.FromArgb(30, 58, 138),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(110, 38),
                Dock = DockStyle.Right,
                Cursor = Cursors.Hand
            };
            btnYenile.FlatAppearance.BorderSize = 0;
            btnYenile.Click += (s, e) => VerileriYukle();

            pnlUst.Controls.Add(lblBaslik);
            pnlUst.Controls.Add(btnYenile);

            // Kartlar Paneli (4 Sütun)
            var kartLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 175,
                ColumnCount = 4,
                RowCount = 1,
                Margin = new Padding(0, 10, 0, 20)
            };
            for (int i = 0; i < 4; i++)
                kartLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));

            kartLayout.Controls.Add(KartOlustur("Toplam Üye", out lblToplamUye, Color.FromArgb(30, 58, 138)), 0, 0);
            kartLayout.Controls.Add(KartOlustur("Aktif Abonelik", out lblAktifAbonelik, Color.FromArgb(22, 163, 74)), 1, 0);
            kartLayout.Controls.Add(KartOlustur("Antrenör Sayısı", out lblToplamAntrenor, Color.FromArgb(15, 118, 110)), 2, 0);
            kartLayout.Controls.Add(KartOlustur("Toplam Ciro (TL)", out lblToplamCiro, Color.FromArgb(217, 119, 6)), 3, 0);

            // Alt Bölüm: Süresi Yaklaşan Abonelikler Tablosu
            var pnlAlt = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(0, 20, 0, 0)
            };

            var lblTabloBaslik = new Label
            {
                Text = "Süresi Yaklaşan Abonelikler (Önümüzdeki 15 Gün)",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = Color.FromArgb(55, 65, 81),
                Dock = DockStyle.Top,
                Height = 46
            };

            dgvYaklasanlar = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None
            };

            pnlAlt.Controls.Add(dgvYaklasanlar);
            pnlAlt.Controls.Add(lblTabloBaslik);

            this.Controls.Add(pnlAlt);
            this.Controls.Add(kartLayout);
            this.Controls.Add(pnlUst);
        }

        private Panel KartOlustur(string baslik, out Label lblDeger, Color renk)
        {
            var pnl = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = renk,
                Margin = new Padding(8),
                Padding = new Padding(16)
            };

            var lblBaslik = new Label
            {
                Text = baslik,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                ForeColor = Color.White,
                Dock = DockStyle.Top,
                Height = 38
            };

            lblDeger = new Label
            {
                Text = "0",
                Font = new Font("Segoe UI", 22F, FontStyle.Bold),
                ForeColor = Color.White,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };

            pnl.Controls.Add(lblDeger);
            pnl.Controls.Add(lblBaslik);
            return pnl;
        }

        private void VerileriYukle()
        {
            using var db = new GymDbContext();
            var bugun = DateTime.Today;
            var sinirTarih = bugun.AddDays(15);

            int toplamUye = db.Members.Count();
            int aktifAbonelik = db.Subscriptions.Count(s => s.BitisTarihi >= bugun && s.OdemeDurumu != "İptal");
            int toplamAntrenor = db.Trainers.Count();
            decimal toplamCiro = db.Subscriptions
                .Where(s => s.OdemeDurumu == "Ödendi")
                .Sum(s => (decimal?)s.OdenenTutar) ?? 0m;

            lblToplamUye.Text = toplamUye.ToString();
            lblAktifAbonelik.Text = aktifAbonelik.ToString();
            lblToplamAntrenor.Text = toplamAntrenor.ToString();
            lblToplamCiro.Text = toplamCiro.ToString("N2") + " ₺";

            var yaklasanlar = db.Subscriptions
                .Include(s => s.Member)
                .Include(s => s.Plan)
                .Where(s => s.BitisTarihi >= bugun && s.BitisTarihi <= sinirTarih && s.OdemeDurumu != "İptal")
                .OrderBy(s => s.BitisTarihi)
                .Select(s => new
                {
                    s.Id,
                    UyeAdi = s.Member.AdSoyad,
                    Telefon = s.Member.Telefon,
                    PaketAdi = s.Plan.PaketAdi,
                    s.BaslangicTarihi,
                    s.BitisTarihi,
                    KalanGun = (s.BitisTarihi - bugun).Days,
                    s.OdemeDurumu
                })
                .ToList();

            dgvYaklasanlar.DataSource = yaklasanlar;
        }
    }
}