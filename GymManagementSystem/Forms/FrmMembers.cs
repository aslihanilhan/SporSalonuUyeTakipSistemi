using GymManagementSystem.DataAccess;
using GymManagementSystem.Entities;
using System;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Windows.Forms;

namespace GymManagementSystem.Forms
{
    public class FrmMembers : Form
    {
        private DataGridView dgvMembers = null!;
        private TextBox txtAdSoyad = null!;
        private TextBox txtTCNo = null!;
        private TextBox txtTelefon = null!;
        private TextBox txtEmail = null!;
        private NumericUpDown numKilo = null!;
        private NumericUpDown numBoy = null!;
        private DateTimePicker dtpDogumTarihi = null!;
        private ComboBox cmbKanGrubu = null!;
        private CheckBox chkAktifMi = null!;
        private TextBox txtAra = null!;
        private int? seciliMemberId = null;

        // PDF yazdırma için satır sayacı
        private int pdfSatirIndex = 0;

        public FrmMembers()
        {
            ArayuzuOlustur();
            UyeleriListele();
        }

        private void ArayuzuOlustur()
        {
            this.Text = "Üye Yönetimi";
            this.Size = new Size(1180, 680);
            this.StartPosition = FormStartPosition.CenterParent;
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.FromArgb(245, 247, 250);

            // Sol Panel (Kaydırılabilir Form)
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
                Text = "Üye Bilgileri",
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
            txtTCNo = TextBoxEkle(formLayout, "TC Kimlik No (11 hane)");
            txtTCNo.MaxLength = 11;
            txtTelefon = TextBoxEkle(formLayout, "Telefon");
            txtEmail = TextBoxEkle(formLayout, "E-posta");

            // Kilo
            EtiketEkle(formLayout, "Kilo (kg)");
            numKilo = new NumericUpDown
            {
                Minimum = 1,
                Maximum = 350,
                DecimalPlaces = 1,
                Value = 70,
                Font = new Font("Segoe UI", 10F),
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 0, 4)
            };
            formLayout.Controls.Add(numKilo);

            // Boy
            EtiketEkle(formLayout, "Boy (cm)");
            numBoy = new NumericUpDown
            {
                Minimum = 1,
                Maximum = 250,
                DecimalPlaces = 1,
                Value = 175,
                Font = new Font("Segoe UI", 10F),
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 0, 4)
            };
            formLayout.Controls.Add(numBoy);

            // Doğum Tarihi
            EtiketEkle(formLayout, "Doğum Tarihi");
            dtpDogumTarihi = new DateTimePicker
            {
                Format = DateTimePickerFormat.Short,
                Value = DateTime.Now.AddYears(-22),
                Font = new Font("Segoe UI", 10F),
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 0, 4)
            };
            formLayout.Controls.Add(dtpDogumTarihi);

            // Kan Grubu
            EtiketEkle(formLayout, "Kan Grubu");
            cmbKanGrubu = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10F),
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 0, 6)
            };
            cmbKanGrubu.Items.AddRange(new object[] { "A Rh+", "A Rh-", "B Rh+", "B Rh-", "AB Rh+", "AB Rh-", "0 Rh+", "0 Rh-" });
            cmbKanGrubu.SelectedIndex = 0;
            formLayout.Controls.Add(cmbKanGrubu);

            // Aktif Mi
            chkAktifMi = new CheckBox
            {
                Text = "Aktif Üye",
                Checked = true,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(55, 65, 81),
                AutoSize = true,
                Margin = new Padding(0, 4, 0, 6)
            };
            formLayout.Controls.Add(chkAktifMi);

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

            // Sağ Panel (Arama + PDF + Liste)
            var pnlSag = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(16)
            };

            var pnlUst = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                WrapContents = false,
                Padding = new Padding(0, 6, 0, 12)
            };

            var lblAra = new Label
            {
                Text = "Ara (Ad Soyad / TC / Tel):",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                AutoSize = true,
                Margin = new Padding(0, 12, 8, 0)
            };

            txtAra = new TextBox
            {
                Font = new Font("Segoe UI", 10F),
                Width = 240,
                Margin = new Padding(0, 8, 16, 0)
            };
            txtAra.TextChanged += (s, e) => UyeleriListele(txtAra.Text.Trim());

            var btnPdf = new Button
            {
                Text = "📄 PDF Rapor Al",
                BackColor = Color.FromArgb(153, 27, 27),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                AutoSize = true,
                MinimumSize = new Size(190, 42),
                Padding = new Padding(14, 6, 14, 6),
                Margin = new Padding(0, 2, 0, 0),
                Cursor = Cursors.Hand
            };
            btnPdf.FlatAppearance.BorderSize = 0;
            btnPdf.Click += BtnPdf_Click;

            pnlUst.Controls.Add(lblAra);
            pnlUst.Controls.Add(txtAra);
            pnlUst.Controls.Add(btnPdf);

            dgvMembers = new DataGridView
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
            dgvMembers.CellClick += DgvMembers_CellClick;

            pnlSag.Controls.Add(dgvMembers);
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

        private void UyeleriListele(string arama = "")
        {
            using var db = new GymDbContext();
            var sorgu = db.Members.AsQueryable();

            if (!string.IsNullOrEmpty(arama))
            {
                sorgu = sorgu.Where(m =>
                    m.AdSoyad.Contains(arama) ||
                    m.TCNo.Contains(arama) ||
                    m.Telefon.Contains(arama));
            }

            dgvMembers.DataSource = sorgu
                .Select(m => new
                {
                    m.Id,
                    m.AdSoyad,
                    m.TCNo,
                    m.Telefon,
                    m.Email,
                    m.Kilo,
                    m.Boy,
                    m.DogumTarihi,
                    m.KanGrubu,
                    m.KayitTarihi,
                    m.AktifMi
                })
                .ToList();
        }

        private void BtnPdf_Click(object? sender, EventArgs e)
        {
            if (dgvMembers.Rows.Count == 0)
            {
                MessageBox.Show("PDF raporu oluşturmak için listede en az bir üye olmalıdır.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var sfd = new SaveFileDialog
            {
                Filter = "PDF Dosyası (*.pdf)|*.pdf",
                FileName = $"Uye_Listesi_Raporu_{DateTime.Now:yyyyMMdd_HHmm}.pdf",
                Title = "Üye Listesi PDF Raporunu Kaydet"
            };

            if (sfd.ShowDialog() != DialogResult.OK) return;

            try
            {
                pdfSatirIndex = 0;
                var pd = new PrintDocument();
                pd.DefaultPageSettings.Landscape = true;
                pd.PrinterSettings.PrinterName = "Microsoft Print to PDF";
                pd.PrinterSettings.PrintToFile = true;
                pd.PrinterSettings.PrintFileName = sfd.FileName;
                pd.PrintController = new StandardPrintController();

                pd.PrintPage += PdfSayfaCiz;
                pd.Print();

                MessageBox.Show($"PDF raporu başarıyla oluşturuldu!\n\nKonum: {sfd.FileName}", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("PDF oluşturulurken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PdfSayfaCiz(object sender, PrintPageEventArgs e)
        {
            var g = e.Graphics!;
            int sol = 40;
            int y = 40;
            int sayfaGenislik = e.PageBounds.Width - 80;

            using var fontBaslik = new Font("Segoe UI", 16F, FontStyle.Bold);
            using var fontAlt = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            using var fontSutun = new Font("Segoe UI", 9F, FontStyle.Bold);
            using var fontHucre = new Font("Segoe UI", 8.5F, FontStyle.Regular);
            using var penCizgi = new Pen(Color.FromArgb(203, 213, 225), 1f);
            using var brBaslik = new SolidBrush(Color.FromArgb(30, 58, 138));
            using var brYazi = new SolidBrush(Color.FromArgb(30, 41, 59));
            using var brAlternatif = new SolidBrush(Color.FromArgb(248, 250, 252));

            // Üst Başlık
            g.DrawString("SPOR SALONU & ÜYE TAKİP SİSTEMİ - ÜYE LİSTESİ RAPORU", fontBaslik, brBaslik, sol, y);
            y += 30;
            g.DrawString($"Rapor Tarihi: {DateTime.Now:dd.MM.yyyy HH:mm}   |   Toplam Üye: {dgvMembers.Rows.Count}", fontAlt, Brushes.DimGray, sol, y);
            y += 28;

            // Sütun Başlıkları ve Oranları
            string[] basliklar = { "ID", "Ad Soyad", "TC No", "Telefon", "E-posta", "Kilo", "Boy", "Kan Grubu", "Kayıt Tarihi", "Durum" };
            int[] genislikler = { 45, 165, 110, 115, 185, 55, 55, 75, 100, 65 };

            int x = sol;
            g.FillRectangle(brBaslik, sol, y, sayfaGenislik, 26);
            for (int i = 0; i < basliklar.Length; i++)
            {
                g.DrawString(basliklar[i], fontSutun, Brushes.White, new RectangleF(x + 4, y + 5, genislikler[i] - 6, 20));
                x += genislikler[i];
            }
            y += 26;

            // Satırlar
            int satirYukseklik = 24;
            while (pdfSatirIndex < dgvMembers.Rows.Count)
            {
                if (y + satirYukseklik > e.PageBounds.Height - 50)
                {
                    e.HasMorePages = true;
                    return;
                }

                var row = dgvMembers.Rows[pdfSatirIndex];
                if (pdfSatirIndex % 2 == 1)
                    g.FillRectangle(brAlternatif, sol, y, sayfaGenislik, satirYukseklik);

                string kayitTarihi = DateTime.TryParse(row.Cells["KayitTarihi"].Value?.ToString(), out var kt)
                    ? kt.ToString("dd.MM.yyyy")
                    : "";
                string durum = bool.TryParse(row.Cells["AktifMi"].Value?.ToString(), out var aktif) && aktif
                    ? "Aktif"
                    : "Pasif";

                string[] degerler =
                {
                    row.Cells["Id"].Value?.ToString() ?? "",
                    row.Cells["AdSoyad"].Value?.ToString() ?? "",
                    row.Cells["TCNo"].Value?.ToString() ?? "",
                    row.Cells["Telefon"].Value?.ToString() ?? "",
                    row.Cells["Email"].Value?.ToString() ?? "",
                    row.Cells["Kilo"].Value?.ToString() ?? "",
                    row.Cells["Boy"].Value?.ToString() ?? "",
                    row.Cells["KanGrubu"].Value?.ToString() ?? "",
                    kayitTarihi,
                    durum
                };

                x = sol;
                for (int i = 0; i < degerler.Length; i++)
                {
                    g.DrawString(degerler[i], fontHucre, brYazi, new RectangleF(x + 4, y + 4, genislikler[i] - 6, 18));
                    x += genislikler[i];
                }

                g.DrawLine(penCizgi, sol, y + satirYukseklik, sol + sayfaGenislik, y + satirYukseklik);
                y += satirYukseklik;
                pdfSatirIndex++;
            }

            e.HasMorePages = false;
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
                var yeniUye = new Member
                {
                    AdSoyad = txtAdSoyad.Text.Trim(),
                    TCNo = txtTCNo.Text.Trim(),
                    Telefon = txtTelefon.Text.Trim(),
                    Email = txtEmail.Text.Trim(),
                    Kilo = (double)numKilo.Value,
                    Boy = (double)numBoy.Value,
                    DogumTarihi = dtpDogumTarihi.Value.Date,
                    KanGrubu = cmbKanGrubu.SelectedItem?.ToString() ?? "",
                    KayitTarihi = DateTime.Now,
                    AktifMi = chkAktifMi.Checked
                };

                db.Members.Add(yeniUye);
                db.SaveChanges();

                FormuTemizle();
                UyeleriListele(txtAra.Text.Trim());
                MessageBox.Show("Üye başarıyla eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnGuncelle_Click(object? sender, EventArgs e)
        {
            if (seciliMemberId == null)
            {
                MessageBox.Show("Lütfen tablodan güncellenecek üyeyi seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using var db = new GymDbContext();
                var uye = db.Members.Find(seciliMemberId.Value);
                if (uye == null) return;

                uye.AdSoyad = txtAdSoyad.Text.Trim();
                uye.TCNo = txtTCNo.Text.Trim();
                uye.Telefon = txtTelefon.Text.Trim();
                uye.Email = txtEmail.Text.Trim();
                uye.Kilo = (double)numKilo.Value;
                uye.Boy = (double)numBoy.Value;
                uye.DogumTarihi = dtpDogumTarihi.Value.Date;
                uye.KanGrubu = cmbKanGrubu.SelectedItem?.ToString() ?? "";
                uye.AktifMi = chkAktifMi.Checked;

                db.SaveChanges();
                FormuTemizle();
                UyeleriListele(txtAra.Text.Trim());
                MessageBox.Show("Üye bilgileri güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnSil_Click(object? sender, EventArgs e)
        {
            if (seciliMemberId == null)
            {
                MessageBox.Show("Lütfen tablodan silinecek üyeyi seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var onay = MessageBox.Show("Seçili üyeyi silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (onay != DialogResult.Yes) return;

            using var db = new GymDbContext();
            var uye = db.Members.Find(seciliMemberId.Value);
            if (uye != null)
            {
                db.Members.Remove(uye);
                db.SaveChanges();
            }

            FormuTemizle();
            UyeleriListele(txtAra.Text.Trim());
        }

        private void DgvMembers_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvMembers.Rows[e.RowIndex];
            seciliMemberId = Convert.ToInt32(row.Cells["Id"].Value);
            txtAdSoyad.Text = row.Cells["AdSoyad"].Value?.ToString() ?? "";
            txtTCNo.Text = row.Cells["TCNo"].Value?.ToString() ?? "";
            txtTelefon.Text = row.Cells["Telefon"].Value?.ToString() ?? "";
            txtEmail.Text = row.Cells["Email"].Value?.ToString() ?? "";

            if (decimal.TryParse(row.Cells["Kilo"].Value?.ToString(), out var kilo))
                numKilo.Value = Math.Clamp(kilo, numKilo.Minimum, numKilo.Maximum);

            if (decimal.TryParse(row.Cells["Boy"].Value?.ToString(), out var boy))
                numBoy.Value = Math.Clamp(boy, numBoy.Minimum, numBoy.Maximum);

            if (DateTime.TryParse(row.Cells["DogumTarihi"].Value?.ToString(), out var dogum))
                dtpDogumTarihi.Value = dogum;

            var kanGrubu = row.Cells["KanGrubu"].Value?.ToString() ?? "";
            if (!string.IsNullOrEmpty(kanGrubu) && cmbKanGrubu.Items.Contains(kanGrubu))
                cmbKanGrubu.SelectedItem = kanGrubu;

            if (bool.TryParse(row.Cells["AktifMi"].Value?.ToString(), out var aktif))
                chkAktifMi.Checked = aktif;
        }

        private void FormuTemizle()
        {
            seciliMemberId = null;
            txtAdSoyad.Clear();
            txtTCNo.Clear();
            txtTelefon.Clear();
            txtEmail.Clear();
            numKilo.Value = 70;
            numBoy.Value = 175;
            dtpDogumTarihi.Value = DateTime.Now.AddYears(-22);
            cmbKanGrubu.SelectedIndex = 0;
            chkAktifMi.Checked = true;
        }
    }
}