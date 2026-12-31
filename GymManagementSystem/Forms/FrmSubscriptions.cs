using GymManagementSystem.DataAccess;
using GymManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace GymManagementSystem.Forms
{
    public class FrmSubscriptions : Form
    {
        private DataGridView dgvSubscriptions = null!;
        private ComboBox cmbMember = null!;
        private ComboBox cmbPlan = null!;
        private CheckBox chkOgrenci = null!;
        private DateTimePicker dtpBaslangic = null!;
        private DateTimePicker dtpBitis = null!;
        private NumericUpDown numTutar = null!;
        private ComboBox cmbOdemeDurumu = null!;
        private TextBox txtAra = null!;
        private int? seciliSubscriptionId = null;

        private List<MembershipPlan> planListesi = new();

        public FrmSubscriptions()
        {
            ArayuzuOlustur();
            ComboBoxlariDoldur();
            AbonelikleriListele();
        }

        private void ArayuzuOlustur()
        {
            this.Text = "Abonelik ve Ödeme Yönetimi";
            this.Size = new Size(1180, 680);
            this.StartPosition = FormStartPosition.CenterParent;
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.FromArgb(245, 247, 250);

            // Sol Panel (Form)
            var pnlSol = new Panel
            {
                Dock = DockStyle.Left,
                Width = 360,
                Padding = new Padding(18),
                BackColor = Color.White,
                AutoScroll = true
            };

            var lblBaslik = new Label
            {
                Text = "Abonelik Bilgileri",
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                ForeColor = Color.FromArgb(217, 119, 6),
                Dock = DockStyle.Top,
                Height = 44
            };

            var formLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                ColumnCount = 1,
                AutoSize = true,
                Padding = new Padding(0, 6, 0, 12)
            };

            // Üye Seçimi
            EtiketEkle(formLayout, "Üye");
            cmbMember = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10F),
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 0, 4)
            };
            formLayout.Controls.Add(cmbMember);

            // Paket Seçimi
            EtiketEkle(formLayout, "Üyelik Paketi");
            cmbPlan = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10F),
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 0, 4)
            };
            cmbPlan.SelectedIndexChanged += (s, e) => OtomatikHesapla();
            formLayout.Controls.Add(cmbPlan);

            // Öğrenci İndirimi
            chkOgrenci = new CheckBox
            {
                Text = "Öğrenci İndirimi (%20)",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(55, 65, 81),
                AutoSize = true,
                Margin = new Padding(0, 4, 0, 4)
            };
            chkOgrenci.CheckedChanged += (s, e) => OtomatikHesapla();
            formLayout.Controls.Add(chkOgrenci);

            // Başlangıç Tarihi
            EtiketEkle(formLayout, "Başlangıç Tarihi");
            dtpBaslangic = new DateTimePicker
            {
                Format = DateTimePickerFormat.Short,
                Value = DateTime.Today,
                Font = new Font("Segoe UI", 10F),
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 0, 4)
            };
            dtpBaslangic.ValueChanged += (s, e) => OtomatikHesapla();
            formLayout.Controls.Add(dtpBaslangic);

            // Bitiş Tarihi
            EtiketEkle(formLayout, "Bitiş Tarihi");
            dtpBitis = new DateTimePicker
            {
                Format = DateTimePickerFormat.Short,
                Value = DateTime.Today.AddDays(30),
                Font = new Font("Segoe UI", 10F),
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 0, 4)
            };
            formLayout.Controls.Add(dtpBitis);

            // Ödenen Tutar
            EtiketEkle(formLayout, "Ödenen Tutar (TL)");
            numTutar = new NumericUpDown
            {
                Minimum = 0,
                Maximum = 500000,
                DecimalPlaces = 2,
                Increment = 100,
                ThousandsSeparator = true,
                Font = new Font("Segoe UI", 10F),
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 0, 4)
            };
            formLayout.Controls.Add(numTutar);

            // Ödeme Durumu
            EtiketEkle(formLayout, "Ödeme Durumu");
            cmbOdemeDurumu = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10F),
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 0, 8)
            };
            cmbOdemeDurumu.Items.AddRange(new object[] { "Ödendi", "Beklemede", "Kısmi Ödeme", "İptal" });
            cmbOdemeDurumu.SelectedIndex = 0;
            formLayout.Controls.Add(cmbOdemeDurumu);

            // Butonlar
            var btnEkle = ButonOlustur("Ekle", Color.FromArgb(22, 163, 74));
            btnEkle.Click += BtnEkle_Click;

            var btnGuncelle = ButonOlustur("Güncelle", Color.FromArgb(30, 58, 138));
            btnGuncelle.Click += BtnGuncelle_Click;

            var btnSil = ButonOlustur("Sil", Color.FromArgb(220, 38, 38));
            btnSil.Click += BtnSil_Click;

            var btnTemizle = ButonOlustur("Temizle", Color.FromArgb(107, 114, 128));
            btnTemizle.Click += (s, e) => FormuTemizle();

            formLayout.Controls.Add(btnEkle);
            formLayout.Controls.Add(btnGuncelle);
            formLayout.Controls.Add(btnSil);
            formLayout.Controls.Add(btnTemizle);

            pnlSol.Controls.Add(formLayout);
            pnlSol.Controls.Add(lblBaslik);

            // Sağ Panel (Arama + Liste)
            var pnlSag = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(16)
            };

            var pnlUst = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 45,
                WrapContents = false,
                Padding = new Padding(0, 6, 0, 0)
            };

            var lblAra = new Label
            {
                Text = "Ara (Üye / Paket / Durum):",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                AutoSize = true,
                Margin = new Padding(0, 6, 8, 0)
            };

            txtAra = new TextBox
            {
                Font = new Font("Segoe UI", 10F),
                Width = 240
            };
            txtAra.TextChanged += (s, e) => AbonelikleriListele(txtAra.Text.Trim());

            pnlUst.Controls.Add(lblAra);
            pnlUst.Controls.Add(txtAra);

            dgvSubscriptions = new DataGridView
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
            dgvSubscriptions.CellClick += DgvSubscriptions_CellClick;

            pnlSag.Controls.Add(dgvSubscriptions);
            pnlSag.Controls.Add(pnlUst);

            this.Controls.Add(pnlSag);
            this.Controls.Add(pnlSol);
        }

        private void EtiketEkle(TableLayoutPanel layout, string etiket)
        {
            layout.Controls.Add(new Label
            {
                Text = etiket,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(55, 65, 81),
                AutoSize = true,
                Margin = new Padding(0, 6, 0, 2)
            });
        }

        private Button ButonOlustur(string text, Color renk)
        {
            var btn = new Button
            {
                Text = text,
                BackColor = renk,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Height = 42,
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 6, 0, 0),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private void ComboBoxlariDoldur()
        {
            using var db = new GymDbContext();

            var uyeler = db.Members.OrderBy(m => m.AdSoyad).ToList();
            cmbMember.DataSource = uyeler;
            cmbMember.DisplayMember = "AdSoyad";
            cmbMember.ValueMember = "Id";

            planListesi = db.MembershipPlans.OrderBy(p => p.SureGun).ToList();
            cmbPlan.DataSource = planListesi;
            cmbPlan.DisplayMember = "PaketAdi";
            cmbPlan.ValueMember = "Id";

            OtomatikHesapla();
        }

        private void OtomatikHesapla()
        {
            if (cmbPlan.SelectedItem is MembershipPlan seciliPlan)
            {
                dtpBitis.Value = dtpBaslangic.Value.Date.AddDays(seciliPlan.SureGun);
                decimal tutar = seciliPlan.FiyatHesapla(chkOgrenci.Checked);
                numTutar.Value = Math.Clamp(tutar, numTutar.Minimum, numTutar.Maximum);
            }
        }

        private void AbonelikleriListele(string arama = "")
        {
            using var db = new GymDbContext();
            var sorgu = db.Subscriptions
                .Include(s => s.Member)
                .Include(s => s.Plan)
                .AsQueryable();

            if (!string.IsNullOrEmpty(arama))
            {
                sorgu = sorgu.Where(s =>
                    s.Member.AdSoyad.Contains(arama) ||
                    s.Plan.PaketAdi.Contains(arama) ||
                    s.OdemeDurumu.Contains(arama));
            }

            dgvSubscriptions.DataSource = sorgu
                .Select(s => new
                {
                    s.Id,
                    s.MemberId,
                    UyeAdi = s.Member.AdSoyad,
                    s.PlanId,
                    PaketAdi = s.Plan.PaketAdi,
                    s.BaslangicTarihi,
                    s.BitisTarihi,
                    s.OdenenTutar,
                    s.OdemeDurumu
                })
                .ToList();

            if (dgvSubscriptions.Columns["MemberId"] != null)
                dgvSubscriptions.Columns["MemberId"].Visible = false;
            if (dgvSubscriptions.Columns["PlanId"] != null)
                dgvSubscriptions.Columns["PlanId"].Visible = false;
            if (dgvSubscriptions.Columns["OdenenTutar"] != null)
                dgvSubscriptions.Columns["OdenenTutar"].DefaultCellStyle.Format = "N2";
        }

        private void BtnEkle_Click(object? sender, EventArgs e)
        {
            if (cmbMember.SelectedValue == null || cmbPlan.SelectedValue == null)
            {
                MessageBox.Show("Lütfen üye ve paket seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using var db = new GymDbContext();
                var yeniAbonelik = new Subscription
                {
                    MemberId = Convert.ToInt32(cmbMember.SelectedValue),
                    PlanId = Convert.ToInt32(cmbPlan.SelectedValue),
                    BaslangicTarihi = dtpBaslangic.Value.Date,
                    BitisTarihi = dtpBitis.Value.Date,
                    OdenenTutar = numTutar.Value,
                    OdemeDurumu = cmbOdemeDurumu.SelectedItem?.ToString() ?? "Ödendi"
                };

                db.Subscriptions.Add(yeniAbonelik);
                db.SaveChanges();

                FormuTemizle();
                AbonelikleriListele(txtAra.Text.Trim());
                MessageBox.Show("Abonelik başarıyla oluşturuldu.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnGuncelle_Click(object? sender, EventArgs e)
        {
            if (seciliSubscriptionId == null)
            {
                MessageBox.Show("Lütfen tablodan güncellenecek aboneliği seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using var db = new GymDbContext();
                var abonelik = db.Subscriptions.Find(seciliSubscriptionId.Value);
                if (abonelik == null) return;

                abonelik.MemberId = Convert.ToInt32(cmbMember.SelectedValue);
                abonelik.PlanId = Convert.ToInt32(cmbPlan.SelectedValue);
                abonelik.BaslangicTarihi = dtpBaslangic.Value.Date;
                abonelik.BitisTarihi = dtpBitis.Value.Date;
                abonelik.OdenenTutar = numTutar.Value;
                abonelik.OdemeDurumu = cmbOdemeDurumu.SelectedItem?.ToString() ?? "Ödendi";

                db.SaveChanges();
                FormuTemizle();
                AbonelikleriListele(txtAra.Text.Trim());
                MessageBox.Show("Abonelik güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnSil_Click(object? sender, EventArgs e)
        {
            if (seciliSubscriptionId == null)
            {
                MessageBox.Show("Lütfen tablodan silinecek aboneliği seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var onay = MessageBox.Show("Seçili aboneliği silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (onay != DialogResult.Yes) return;

            using var db = new GymDbContext();
            var abonelik = db.Subscriptions.Find(seciliSubscriptionId.Value);
            if (abonelik != null)
            {
                db.Subscriptions.Remove(abonelik);
                db.SaveChanges();
            }

            FormuTemizle();
            AbonelikleriListele(txtAra.Text.Trim());
        }

        private void DgvSubscriptions_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvSubscriptions.Rows[e.RowIndex];
            seciliSubscriptionId = Convert.ToInt32(row.Cells["Id"].Value);

            if (row.Cells["MemberId"].Value != null)
                cmbMember.SelectedValue = Convert.ToInt32(row.Cells["MemberId"].Value);

            if (row.Cells["PlanId"].Value != null)
                cmbPlan.SelectedValue = Convert.ToInt32(row.Cells["PlanId"].Value);

            if (DateTime.TryParse(row.Cells["BaslangicTarihi"].Value?.ToString(), out var bas))
                dtpBaslangic.Value = bas;

            if (DateTime.TryParse(row.Cells["BitisTarihi"].Value?.ToString(), out var bit))
                dtpBitis.Value = bit;

            if (decimal.TryParse(row.Cells["OdenenTutar"].Value?.ToString(), out var tutar))
                numTutar.Value = Math.Clamp(tutar, numTutar.Minimum, numTutar.Maximum);

            var durum = row.Cells["OdemeDurumu"].Value?.ToString() ?? "Ödendi";
            if (cmbOdemeDurumu.Items.Contains(durum))
                cmbOdemeDurumu.SelectedItem = durum;
        }

        private void FormuTemizle()
        {
            seciliSubscriptionId = null;
            chkOgrenci.Checked = false;
            dtpBaslangic.Value = DateTime.Today;
            cmbOdemeDurumu.SelectedIndex = 0;
            OtomatikHesapla();
        }
    }
}