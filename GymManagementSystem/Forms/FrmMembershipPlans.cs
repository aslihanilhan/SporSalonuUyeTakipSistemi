using GymManagementSystem.DataAccess;
using GymManagementSystem.Entities;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace GymManagementSystem.Forms
{
    public class FrmMembershipPlans : Form
    {
        private DataGridView dgvPlans = null!;
        private TextBox txtPaketAdi = null!;
        private NumericUpDown numSureGun = null!;
        private NumericUpDown numFiyat = null!;
        private TextBox txtAciklama = null!;
        private TextBox txtAra = null!;
        private int? seciliPlanId = null;

        public FrmMembershipPlans()
        {
            ArayuzuOlustur();
            PaketleriListele();
        }

        private void ArayuzuOlustur()
        {
            this.Text = "Üyelik Paketleri Yönetimi";
            this.Size = new Size(1180, 680);
            this.StartPosition = FormStartPosition.CenterParent;
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.FromArgb(245, 247, 250);

            // Sol Panel (Form)
            var pnlSol = new Panel
            {
                Dock = DockStyle.Left,
                Width = 330,
                Padding = new Padding(18),
                BackColor = Color.White,
                AutoScroll = true
            };

            var lblBaslik = new Label
            {
                Text = "Paket Bilgileri",
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                ForeColor = Color.FromArgb(124, 58, 237),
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

            txtPaketAdi = TextBoxEkle(formLayout, "Paket Adı");

            // Süre (Gün)
            EtiketEkle(formLayout, "Süre (Gün)");
            numSureGun = new NumericUpDown
            {
                Minimum = 1,
                Maximum = 3650,
                Value = 30,
                Increment = 30,
                Font = new Font("Segoe UI", 10F),
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 0, 4)
            };
            formLayout.Controls.Add(numSureGun);

            // Fiyat (TL)
            EtiketEkle(formLayout, "Fiyat (TL)");
            numFiyat = new NumericUpDown
            {
                Minimum = 0,
                Maximum = 500000,
                DecimalPlaces = 2,
                Increment = 100,
                Value = 1500,
                ThousandsSeparator = true,
                Font = new Font("Segoe UI", 10F),
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 0, 4)
            };
            formLayout.Controls.Add(numFiyat);

            // Açıklama
            EtiketEkle(formLayout, "Açıklama");
            txtAciklama = new TextBox
            {
                Font = new Font("Segoe UI", 10F),
                Multiline = true,
                Height = 80,
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 0, 8)
            };
            formLayout.Controls.Add(txtAciklama);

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
                Text = "Ara (Paket Adı / Açıklama):",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                AutoSize = true,
                Margin = new Padding(0, 6, 8, 0)
            };

            txtAra = new TextBox
            {
                Font = new Font("Segoe UI", 10F),
                Width = 240
            };
            txtAra.TextChanged += (s, e) => PaketleriListele(txtAra.Text.Trim());

            pnlUst.Controls.Add(lblAra);
            pnlUst.Controls.Add(txtAra);

            dgvPlans = new DataGridView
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
            dgvPlans.CellClick += DgvPlans_CellClick;

            pnlSag.Controls.Add(dgvPlans);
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

        private TextBox TextBoxEkle(TableLayoutPanel layout, string etiket)
        {
            EtiketEkle(layout, etiket);
            var txt = new TextBox
            {
                Font = new Font("Segoe UI", 10F),
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 0, 4)
            };
            layout.Controls.Add(txt);
            return txt;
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

        private void PaketleriListele(string arama = "")
        {
            using var db = new GymDbContext();
            var sorgu = db.MembershipPlans.AsQueryable();

            if (!string.IsNullOrEmpty(arama))
            {
                sorgu = sorgu.Where(p =>
                    p.PaketAdi.Contains(arama) ||
                    p.Aciklama.Contains(arama));
            }

            dgvPlans.DataSource = sorgu
                .AsEnumerable()
                .Select(p => new
                {
                    p.Id,
                    p.PaketAdi,
                    p.SureGun,
                    p.Fiyat,
                    OgrenciFiyati = p.FiyatHesapla(true),
                    p.Aciklama
                })
                .ToList();

            if (dgvPlans.Columns["Fiyat"] != null)
                dgvPlans.Columns["Fiyat"].DefaultCellStyle.Format = "N2";
            if (dgvPlans.Columns["OgrenciFiyati"] != null)
                dgvPlans.Columns["OgrenciFiyati"].DefaultCellStyle.Format = "N2";
        }

        private void BtnEkle_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPaketAdi.Text))
            {
                MessageBox.Show("Paket Adı alanı zorunludur.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using var db = new GymDbContext();
                var yeniPaket = new MembershipPlan
                {
                    PaketAdi = txtPaketAdi.Text.Trim(),
                    SureGun = (int)numSureGun.Value,
                    Fiyat = numFiyat.Value,
                    Aciklama = txtAciklama.Text.Trim()
                };

                db.MembershipPlans.Add(yeniPaket);
                db.SaveChanges();

                FormuTemizle();
                PaketleriListele(txtAra.Text.Trim());
                MessageBox.Show("Üyelik paketi başarıyla eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnGuncelle_Click(object? sender, EventArgs e)
        {
            if (seciliPlanId == null)
            {
                MessageBox.Show("Lütfen tablodan güncellenecek paketi seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using var db = new GymDbContext();
                var paket = db.MembershipPlans.Find(seciliPlanId.Value);
                if (paket == null) return;

                paket.PaketAdi = txtPaketAdi.Text.Trim();
                paket.SureGun = (int)numSureGun.Value;
                paket.Fiyat = numFiyat.Value;
                paket.Aciklama = txtAciklama.Text.Trim();

                db.SaveChanges();
                FormuTemizle();
                PaketleriListele(txtAra.Text.Trim());
                MessageBox.Show("Üyelik paketi güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnSil_Click(object? sender, EventArgs e)
        {
            if (seciliPlanId == null)
            {
                MessageBox.Show("Lütfen tablodan silinecek paketi seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var onay = MessageBox.Show("Seçili paketi silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (onay != DialogResult.Yes) return;

            using var db = new GymDbContext();
            var paket = db.MembershipPlans.Find(seciliPlanId.Value);
            if (paket != null)
            {
                db.MembershipPlans.Remove(paket);
                db.SaveChanges();
            }

            FormuTemizle();
            PaketleriListele(txtAra.Text.Trim());
        }

        private void DgvPlans_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvPlans.Rows[e.RowIndex];
            seciliPlanId = Convert.ToInt32(row.Cells["Id"].Value);
            txtPaketAdi.Text = row.Cells["PaketAdi"].Value?.ToString() ?? "";

            if (decimal.TryParse(row.Cells["SureGun"].Value?.ToString(), out var sure))
                numSureGun.Value = Math.Clamp(sure, numSureGun.Minimum, numSureGun.Maximum);

            if (decimal.TryParse(row.Cells["Fiyat"].Value?.ToString(), out var fiyat))
                numFiyat.Value = Math.Clamp(fiyat, numFiyat.Minimum, numFiyat.Maximum);

            txtAciklama.Text = row.Cells["Aciklama"].Value?.ToString() ?? "";
        }

        private void FormuTemizle()
        {
            seciliPlanId = null;
            txtPaketAdi.Clear();
            numSureGun.Value = 30;
            numFiyat.Value = 1500;
            txtAciklama.Clear();
        }
    }
}