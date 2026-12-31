using GymManagementSystem.DataAccess;
using GymManagementSystem.Entities;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace GymManagementSystem.Forms
{
    public class FrmTrainers : Form
    {
        private DataGridView dgvTrainers = null!;
        private TextBox txtAdSoyad = null!;
        private TextBox txtTelefon = null!;
        private TextBox txtEmail = null!;
        private TextBox txtUzmanlik = null!;
        private NumericUpDown numMaas = null!;
        private TextBox txtAra = null!;
        private int? seciliTrainerId = null;

        public FrmTrainers()
        {
            ArayuzuOlustur();
            AntrenorleriListele();
        }

        private void ArayuzuOlustur()
        {
            this.Text = "Antrenör Yönetimi";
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
                Text = "Antrenör Bilgileri",
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 58, 138),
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

            txtAdSoyad = TextBoxEkle(formLayout, "Ad Soyad");
            txtTelefon = TextBoxEkle(formLayout, "Telefon");
            txtEmail = TextBoxEkle(formLayout, "E-posta");
            txtUzmanlik = TextBoxEkle(formLayout, "Uzmanlık Alanı");

            // Maaş
            EtiketEkle(formLayout, "Maaş (TL)");
            numMaas = new NumericUpDown
            {
                Minimum = 0,
                Maximum = 500000,
                DecimalPlaces = 2,
                Increment = 1000,
                Value = 30000,
                ThousandsSeparator = true,
                Font = new Font("Segoe UI", 10F),
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 0, 8)
            };
            formLayout.Controls.Add(numMaas);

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
                Text = "Ara (Ad Soyad / Uzmanlık / Tel):",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                AutoSize = true,
                Margin = new Padding(0, 6, 8, 0)
            };

            txtAra = new TextBox
            {
                Font = new Font("Segoe UI", 10F),
                Width = 240
            };
            txtAra.TextChanged += (s, e) => AntrenorleriListele(txtAra.Text.Trim());

            pnlUst.Controls.Add(lblAra);
            pnlUst.Controls.Add(txtAra);

            dgvTrainers = new DataGridView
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
            dgvTrainers.CellClick += DgvTrainers_CellClick;

            pnlSag.Controls.Add(dgvTrainers);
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

        private void AntrenorleriListele(string arama = "")
        {
            using var db = new GymDbContext();
            var sorgu = db.Trainers.AsQueryable();

            if (!string.IsNullOrEmpty(arama))
            {
                sorgu = sorgu.Where(t =>
                    t.AdSoyad.Contains(arama) ||
                    t.UzmanlikAlani.Contains(arama) ||
                    t.Telefon.Contains(arama));
            }

            dgvTrainers.DataSource = sorgu
                .Select(t => new
                {
                    t.Id,
                    t.AdSoyad,
                    t.Telefon,
                    t.Email,
                    t.UzmanlikAlani,
                    t.Maas
                })
                .ToList();

            if (dgvTrainers.Columns["Maas"] != null)
                dgvTrainers.Columns["Maas"].DefaultCellStyle.Format = "N2";
        }

        private void BtnEkle_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAdSoyad.Text))
            {
                MessageBox.Show("Ad Soyad alanı zorunludur.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using var db = new GymDbContext();
                var yeniAntrenor = new Trainer
                {
                    AdSoyad = txtAdSoyad.Text.Trim(),
                    Telefon = txtTelefon.Text.Trim(),
                    Email = txtEmail.Text.Trim(),
                    UzmanlikAlani = txtUzmanlik.Text.Trim(),
                    Maas = numMaas.Value
                };

                db.Trainers.Add(yeniAntrenor);
                db.SaveChanges();

                FormuTemizle();
                AntrenorleriListele(txtAra.Text.Trim());
                MessageBox.Show("Antrenör başarıyla eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnGuncelle_Click(object? sender, EventArgs e)
        {
            if (seciliTrainerId == null)
            {
                MessageBox.Show("Lütfen tablodan güncellenecek antrenörü seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using var db = new GymDbContext();
                var antrenor = db.Trainers.Find(seciliTrainerId.Value);
                if (antrenor == null) return;

                antrenor.AdSoyad = txtAdSoyad.Text.Trim();
                antrenor.Telefon = txtTelefon.Text.Trim();
                antrenor.Email = txtEmail.Text.Trim();
                antrenor.UzmanlikAlani = txtUzmanlik.Text.Trim();
                antrenor.Maas = numMaas.Value;

                db.SaveChanges();
                FormuTemizle();
                AntrenorleriListele(txtAra.Text.Trim());
                MessageBox.Show("Antrenör bilgileri güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnSil_Click(object? sender, EventArgs e)
        {
            if (seciliTrainerId == null)
            {
                MessageBox.Show("Lütfen tablodan silinecek antrenörü seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var onay = MessageBox.Show("Seçili antrenörü silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (onay != DialogResult.Yes) return;

            using var db = new GymDbContext();
            var antrenor = db.Trainers.Find(seciliTrainerId.Value);
            if (antrenor != null)
            {
                db.Trainers.Remove(antrenor);
                db.SaveChanges();
            }

            FormuTemizle();
            AntrenorleriListele(txtAra.Text.Trim());
        }

        private void DgvTrainers_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvTrainers.Rows[e.RowIndex];
            seciliTrainerId = Convert.ToInt32(row.Cells["Id"].Value);
            txtAdSoyad.Text = row.Cells["AdSoyad"].Value?.ToString() ?? "";
            txtTelefon.Text = row.Cells["Telefon"].Value?.ToString() ?? "";
            txtEmail.Text = row.Cells["Email"].Value?.ToString() ?? "";
            txtUzmanlik.Text = row.Cells["UzmanlikAlani"].Value?.ToString() ?? "";

            if (decimal.TryParse(row.Cells["Maas"].Value?.ToString(), out var maas))
                numMaas.Value = Math.Clamp(maas, numMaas.Minimum, numMaas.Maximum);
        }

        private void FormuTemizle()
        {
            seciliTrainerId = null;
            txtAdSoyad.Clear();
            txtTelefon.Clear();
            txtEmail.Clear();
            txtUzmanlik.Clear();
            numMaas.Value = 30000;
        }
    }
}