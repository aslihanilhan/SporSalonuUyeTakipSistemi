using GymManagementSystem.DataAccess;
using GymManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace GymManagementSystem.Forms
{
    public class FrmMeasurements : Form
    {
        private ComboBox cmbUye = null!;
        private DateTimePicker dtpTarih = null!;
        private NumericUpDown nudKilo = null!;
        private NumericUpDown nudYagOrani = null!;
        private NumericUpDown nudKasKutlesi = null!;
        private NumericUpDown nudBel = null!;
        private DataGridView dgvOlcumler = null!;
        private int seciliId = 0;

        public FrmMeasurements()
        {
            ArayuzuOlustur();
            UyeleriDoldur();
            OlcumleriListele();
        }

        private void ArayuzuOlustur()
        {
            this.Text = "Vücut Ölçümleri Takibi";
            this.Size = new Size(1180, 680);
            this.StartPosition = FormStartPosition.CenterParent;
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.FromArgb(245, 247, 250);

            // Sol Form Paneli (Yüksek DPI'da kesilme olmaması için geniş)
            var pnlSol = new Panel
            {
                Dock = DockStyle.Left,
                Width = 400,
                BackColor = Color.White,
                Padding = new Padding(22)
            };

            var lblBaslik = new Label
            {
                Text = "Ölçüm Bilgileri",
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

            formLayout.Controls.Add(EtiketOlustur("Üye Seçiniz:"));
            cmbUye = new ComboBox
            {
                Width = 340,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10F),
                Margin = new Padding(0, 0, 0, 12)
            };
            formLayout.Controls.Add(cmbUye);

            formLayout.Controls.Add(EtiketOlustur("Ölçüm Tarihi:"));
            dtpTarih = new DateTimePicker
            {
                Width = 340,
                Format = DateTimePickerFormat.Short,
                Font = new Font("Segoe UI", 10F),
                Margin = new Padding(0, 0, 0, 12)
            };
            formLayout.Controls.Add(dtpTarih);

            formLayout.Controls.Add(EtiketOlustur("Kilo (kg):"));
            nudKilo = SayisalAlanOlustur(0, 350, 1, 70);
            formLayout.Controls.Add(nudKilo);

            formLayout.Controls.Add(EtiketOlustur("Yağ Oranı (%):"));
            nudYagOrani = SayisalAlanOlustur(0, 80, 1, 18);
            formLayout.Controls.Add(nudYagOrani);

            formLayout.Controls.Add(EtiketOlustur("Kas Kütlesi (kg):"));
            nudKasKutlesi = SayisalAlanOlustur(0, 200, 1, 35);
            formLayout.Controls.Add(nudKasKutlesi);

            formLayout.Controls.Add(EtiketOlustur("Bel Çevresi (cm):"));
            nudBel = SayisalAlanOlustur(0, 250, 1, 80);
            formLayout.Controls.Add(nudBel);

            // Butonlar (2x2)
            var pnlButonlar = new TableLayoutPanel
            {
                Width = 340,
                Height = 96,
                ColumnCount = 2,
                RowCount = 2,
                Margin = new Padding(0, 10, 0, 0)
            };
            pnlButonlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            pnlButonlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            pnlButonlar.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            pnlButonlar.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));

            var btnEkle = ButonOlustur("Ekle", Color.FromArgb(22, 163, 74));
            btnEkle.Click += BtnEkle_Click;

            var btnGuncelle = ButonOlustur("Güncelle", Color.FromArgb(30, 58, 138));
            btnGuncelle.Click += BtnGuncelle_Click;

            var btnSil = ButonOlustur("Sil", Color.FromArgb(220, 38, 38));
            btnSil.Click += BtnSil_Click;

            var btnTemizle = ButonOlustur("Temizle", Color.FromArgb(107, 114, 128));
            btnTemizle.Click += (s, e) => FormuTemizle();

            pnlButonlar.Controls.Add(btnEkle, 0, 0);
            pnlButonlar.Controls.Add(btnGuncelle, 1, 0);
            pnlButonlar.Controls.Add(btnSil, 0, 1);
            pnlButonlar.Controls.Add(btnTemizle, 1, 1);
            formLayout.Controls.Add(pnlButonlar);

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
                Text = "Kayıtlı Vücut Ölçümleri",
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                ForeColor = Color.FromArgb(55, 65, 81),
                Dock = DockStyle.Top,
                Height = 42
            };

            dgvOlcumler = new DataGridView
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
            dgvOlcumler.CellClick += DgvOlcumler_CellClick;

            pnlSag.Controls.Add(dgvOlcumler);
            pnlSag.Controls.Add(lblTabloBaslik);

            this.Controls.Add(pnlSag);
            this.Controls.Add(pnlSol);
        }

        private Label EtiketOlustur(string text)
        {
            return new Label
            {
                Text = text,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(55, 65, 81),
                AutoSize = true,
                Margin = new Padding(0, 0, 0, 4)
            };
        }

        private NumericUpDown SayisalAlanOlustur(decimal min, decimal max, int decimalPlaces, decimal varsayilan)
        {
            return new NumericUpDown
            {
                Width = 340,
                Minimum = min,
                Maximum = max,
                DecimalPlaces = decimalPlaces,
                Value = varsayilan,
                Font = new Font("Segoe UI", 10F),
                Margin = new Padding(0, 0, 0, 12)
            };
        }

        private Button ButonOlustur(string text, Color renk)
        {
            var btn = new Button
            {
                Text = text,
                Dock = DockStyle.Fill,
                Margin = new Padding(3),
                BackColor = renk,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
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

        private void OlcumleriListele()
        {
            using var db = new GymDbContext();
            var liste = db.Measurements
                .Include(m => m.Member)
                .OrderByDescending(m => m.Tarih)
                .Select(m => new
                {
                    m.Id,
                    Uye = m.Member.AdSoyad,
                    Tarih = m.Tarih.ToString("dd.MM.yyyy"),
                    Kilo_kg = m.Kilo,
                    YagOrani_Yuzde = m.YagOrani,
                    KasKutlesi_kg = m.KasKutlesi,
                    Bel_cm = m.Bel
                })
                .ToList();

            dgvOlcumler.DataSource = liste;
        }

        private void BtnEkle_Click(object? sender, EventArgs e)
        {
            if (cmbUye.SelectedValue == null)
            {
                MessageBox.Show("Lütfen önce en az bir üye tanımlayın.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var db = new GymDbContext();
            var olcum = new Measurement
            {
                MemberId = (int)cmbUye.SelectedValue,
                Tarih = dtpTarih.Value.Date,
                Kilo = (double)nudKilo.Value,
                YagOrani = (double)nudYagOrani.Value,
                KasKutlesi = (double)nudKasKutlesi.Value,
                Bel = (double)nudBel.Value
            };

            db.Measurements.Add(olcum);
            db.SaveChanges();

            MessageBox.Show("Ölçüm kaydı eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            FormuTemizle();
            OlcumleriListele();
        }

        private void BtnGuncelle_Click(object? sender, EventArgs e)
        {
            if (seciliId == 0)
            {
                MessageBox.Show("Lütfen tablodan güncellenecek bir kayıt seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var db = new GymDbContext();
            var olcum = db.Measurements.Find(seciliId);
            if (olcum == null) return;

            if (cmbUye.SelectedValue != null) olcum.MemberId = (int)cmbUye.SelectedValue;
            olcum.Tarih = dtpTarih.Value.Date;
            olcum.Kilo = (double)nudKilo.Value;
            olcum.YagOrani = (double)nudYagOrani.Value;
            olcum.KasKutlesi = (double)nudKasKutlesi.Value;
            olcum.Bel = (double)nudBel.Value;

            db.SaveChanges();

            MessageBox.Show("Ölçüm kaydı güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            FormuTemizle();
            OlcumleriListele();
        }

        private void BtnSil_Click(object? sender, EventArgs e)
        {
            if (seciliId == 0)
            {
                MessageBox.Show("Lütfen tablodan silinecek bir kayıt seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var onay = MessageBox.Show("Seçili ölçüm kaydını silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (onay != DialogResult.Yes) return;

            using var db = new GymDbContext();
            var olcum = db.Measurements.Find(seciliId);
            if (olcum != null)
            {
                db.Measurements.Remove(olcum);
                db.SaveChanges();
            }

            FormuTemizle();
            OlcumleriListele();
        }

        private void DgvOlcumler_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvOlcumler.Rows[e.RowIndex];
            seciliId = Convert.ToInt32(row.Cells["Id"].Value);

            using var db = new GymDbContext();
            var olcum = db.Measurements.Find(seciliId);
            if (olcum == null) return;

            cmbUye.SelectedValue = olcum.MemberId;
            dtpTarih.Value = olcum.Tarih;
            nudKilo.Value = (decimal)Math.Clamp(olcum.Kilo, 0, 350);
            nudYagOrani.Value = (decimal)Math.Clamp(olcum.YagOrani, 0, 80);
            nudKasKutlesi.Value = (decimal)Math.Clamp(olcum.KasKutlesi, 0, 200);
            nudBel.Value = (decimal)Math.Clamp(olcum.Bel, 0, 250);
        }

        private void FormuTemizle()
        {
            seciliId = 0;
            dtpTarih.Value = DateTime.Now;
            nudKilo.Value = 70;
            nudYagOrani.Value = 18;
            nudKasKutlesi.Value = 35;
            nudBel.Value = 80;
        }
    }
}