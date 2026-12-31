using GymManagementSystem.DataAccess;
using GymManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace GymManagementSystem.Forms
{
    public class FrmCheckIns : Form
    {
        private ComboBox cmbUye = null!;
        private CheckBox chkSadeceIceridekiler = null!;
        private DataGridView dgvYoklama = null!;
        private Label lblOzet = null!;
        private int seciliId = 0;

        public FrmCheckIns()
        {
            ArayuzuOlustur();
            UyeleriDoldur();
            YoklamalariListele();
        }

        private void ArayuzuOlustur()
        {
            this.Text = "Yoklama / Giriş-Çıkış Takibi";
            this.Size = new Size(1180, 680);
            this.StartPosition = FormStartPosition.CenterParent;
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.FromArgb(245, 247, 250);

            // Sol Kontrol Paneli
            var pnlSol = new Panel
            {
                Dock = DockStyle.Left,
                Width = 420,
                BackColor = Color.White,
                Padding = new Padding(22)
            };

            var lblBaslik = new Label
            {
                Text = "Giriş / Çıkış İşlemleri",
                Font = new Font("Segoe UI", 13.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 58, 138),
                Dock = DockStyle.Top,
                Height = 42
            };

            var formLayout = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true,
                Padding = new Padding(0, 6, 0, 0)
            };

            formLayout.Controls.Add(new Label
            {
                Text = "Üye Seçiniz:",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(55, 65, 81),
                AutoSize = true,
                Margin = new Padding(0, 0, 0, 4)
            });

            cmbUye = new ComboBox
            {
                Width = 365,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10F),
                Margin = new Padding(0, 0, 0, 16)
            };
            formLayout.Controls.Add(cmbUye);

            var btnGirisYap = ButonOlustur("Giriş Kaydet", Color.FromArgb(22, 163, 74));
            btnGirisYap.Click += BtnGirisYap_Click;
            formLayout.Controls.Add(btnGirisYap);

            var btnCikisYap = ButonOlustur("Seçili Kayıttan Çıkış Yap", Color.FromArgb(30, 58, 138));
            btnCikisYap.Click += BtnCikisYap_Click;
            formLayout.Controls.Add(btnCikisYap);

            var btnSil = ButonOlustur("Seçili Kaydı Sil", Color.FromArgb(220, 38, 38));
            btnSil.Click += BtnSil_Click;
            formLayout.Controls.Add(btnSil);

            var btnYenile = ButonOlustur("Listeyi Yenile", Color.FromArgb(107, 114, 128));
            btnYenile.Click += (s, e) => YoklamalariListele();
            formLayout.Controls.Add(btnYenile);

            chkSadeceIceridekiler = new CheckBox
            {
                Text = "Sadece içeride olanları göster",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Regular),
                ForeColor = Color.FromArgb(55, 65, 81),
                AutoSize = true,
                Margin = new Padding(0, 16, 0, 12),
                Cursor = Cursors.Hand
            };
            chkSadeceIceridekiler.CheckedChanged += (s, e) => YoklamalariListele();
            formLayout.Controls.Add(chkSadeceIceridekiler);

            lblOzet = new Label
            {
                Text = "Şu an salonda: 0 üye",
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 118, 110),
                AutoSize = true,
                Margin = new Padding(0, 8, 0, 0)
            };
            formLayout.Controls.Add(lblOzet);

            pnlSol.Controls.Add(formLayout);
            pnlSol.Controls.Add(lblBaslik);

            // Sağ Tablo Paneli
            var pnlSag = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(20)
            };

            var lblTabloBaslik = new Label
            {
                Text = "Yoklama Geçmişi",
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                ForeColor = Color.FromArgb(55, 65, 81),
                Dock = DockStyle.Top,
                Height = 42
            };

            dgvYoklama = new DataGridView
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
            dgvYoklama.CellClick += (s, e) =>
            {
                if (e.RowIndex >= 0)
                    seciliId = Convert.ToInt32(dgvYoklama.Rows[e.RowIndex].Cells["Id"].Value);
            };

            pnlSag.Controls.Add(dgvYoklama);
            pnlSag.Controls.Add(lblTabloBaslik);

            this.Controls.Add(pnlSag);
            this.Controls.Add(pnlSol);
        }

        private Button ButonOlustur(string text, Color renk)
        {
            var btn = new Button
            {
                Text = text,
                Width = 365,
                Height = 42,
                Margin = new Padding(0, 0, 0, 10),
                BackColor = renk,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private void UyeleriDoldur()
        {
            using var db = new GymDbContext();
            var uyeler = db.Members
                .OrderBy(m => m.AdSoyad)
                .Select(m => new { m.Id, m.AdSoyad })
                .ToList();

            cmbUye.DataSource = uyeler;
            cmbUye.DisplayMember = "AdSoyad";
            cmbUye.ValueMember = "Id";
        }

        private void YoklamalariListele()
        {
            using var db = new GymDbContext();

            var query = db.CheckIns
                .Include(c => c.Member)
                .AsQueryable();

            if (chkSadeceIceridekiler.Checked)
                query = query.Where(c => c.CikisZamani == null);

            var liste = query
                .OrderByDescending(c => c.GirisZamani)
                .Select(c => new
                {
                    c.Id,
                    Uye = c.Member.AdSoyad,
                    GirisZamani = c.GirisZamani.ToString("dd.MM.yyyy HH:mm"),
                    CikisZamani = c.CikisZamani.HasValue ? c.CikisZamani.Value.ToString("dd.MM.yyyy HH:mm") : "İçeride",
                    Durum = c.CikisZamani == null ? "Aktif (Salonda)" : "Çıkış Yaptı"
                })
                .ToList();

            dgvYoklama.DataSource = liste;

            int iceridekiSayisi = db.CheckIns.Count(c => c.CikisZamani == null);
            lblOzet.Text = $"Şu an salonda: {iceridekiSayisi} üye";
        }

        private void BtnGirisYap_Click(object? sender, EventArgs e)
        {
            if (cmbUye.SelectedValue == null)
            {
                MessageBox.Show("Lütfen önce en az bir üye tanımlayın.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int memberId = (int)cmbUye.SelectedValue;

            using var db = new GymDbContext();
            bool zatenIceride = db.CheckIns.Any(c => c.MemberId == memberId && c.CikisZamani == null);
            if (zatenIceride)
            {
                MessageBox.Show("Bu üye zaten içeride görünüyor! Önce çıkış yapınız.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var kayit = new CheckIn
            {
                MemberId = memberId,
                GirisZamani = DateTime.Now,
                CikisZamani = null
            };

            db.CheckIns.Add(kayit);
            db.SaveChanges();

            seciliId = 0;
            YoklamalariListele();
        }

        private void BtnCikisYap_Click(object? sender, EventArgs e)
        {
            if (seciliId == 0)
            {
                MessageBox.Show("Lütfen tablodan çıkış yapacak bir kayıt seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var db = new GymDbContext();
            var kayit = db.CheckIns.Find(seciliId);
            if (kayit == null) return;

            if (kayit.CikisZamani != null)
            {
                MessageBox.Show("Bu kayıt için zaten çıkış yapılmış.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            kayit.CikisZamani = DateTime.Now;
            db.SaveChanges();

            seciliId = 0;
            YoklamalariListele();
        }

        private void BtnSil_Click(object? sender, EventArgs e)
        {
            if (seciliId == 0)
            {
                MessageBox.Show("Lütfen tablodan silinecek bir kayıt seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var onay = MessageBox.Show("Seçili yoklama kaydını silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (onay != DialogResult.Yes) return;

            using var db = new GymDbContext();
            var kayit = db.CheckIns.Find(seciliId);
            if (kayit != null)
            {
                db.CheckIns.Remove(kayit);
                db.SaveChanges();
            }

            seciliId = 0;
            YoklamalariListele();
        }
    }
}