using GymManagementSystem.DataAccess;
using GymManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace GymManagementSystem.Forms
{
    public class FrmWorkoutPrograms : Form
    {
        private ComboBox cmbUye = null!;
        private ComboBox cmbAntrenor = null!;
        private TextBox txtProgramAdi = null!;
        private ComboBox cmbGun = null!;
        private TextBox txtHareketler = null!;
        private DataGridView dgvProgramlar = null!;
        private int seciliId = 0;

        public FrmWorkoutPrograms()
        {
            ArayuzuOlustur();
            ListeleriDoldur();
            ProgramlariListele();
        }

        private void ArayuzuOlustur()
        {
            this.Text = "Antrenman Programı Yönetimi";
            this.Size = new Size(1180, 680);
            this.StartPosition = FormStartPosition.CenterParent;
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.FromArgb(245, 247, 250);

            // Sol Form Paneli
            var pnlSol = new Panel
            {
                Dock = DockStyle.Left,
                Width = 360,
                BackColor = Color.White,
                Padding = new Padding(22)
            };

            var lblBaslik = new Label
            {
                Text = "Program Bilgileri",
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
                Width = 305,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10F),
                Margin = new Padding(0, 0, 0, 12)
            };
            formLayout.Controls.Add(cmbUye);

            formLayout.Controls.Add(EtiketOlustur("Antrenör Seçiniz:"));
            cmbAntrenor = new ComboBox
            {
                Width = 305,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10F),
                Margin = new Padding(0, 0, 0, 12)
            };
            formLayout.Controls.Add(cmbAntrenor);

            formLayout.Controls.Add(EtiketOlustur("Program Adı:"));
            txtProgramAdi = new TextBox
            {
                Width = 305,
                Font = new Font("Segoe UI", 10F),
                Margin = new Padding(0, 0, 0, 12)
            };
            formLayout.Controls.Add(txtProgramAdi);

            formLayout.Controls.Add(EtiketOlustur("Gün:"));
            cmbGun = new ComboBox
            {
                Width = 305,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10F),
                Margin = new Padding(0, 0, 0, 12)
            };
            cmbGun.Items.AddRange(new object[]
            {
                "Pazartesi", "Salı", "Çarşamba", "Perşembe", "Cuma", "Cumartesi", "Pazar", "Tüm Hafta"
            });
            cmbGun.SelectedIndex = 0;
            formLayout.Controls.Add(cmbGun);

            formLayout.Controls.Add(EtiketOlustur("Hareketler / Detaylar:"));
            txtHareketler = new TextBox
            {
                Width = 305,
                Height = 120,
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                Font = new Font("Segoe UI", 9.5F),
                Margin = new Padding(0, 0, 0, 16)
            };
            formLayout.Controls.Add(txtHareketler);

            // Butonlar
            var pnlButonlar = new TableLayoutPanel
            {
                Width = 305,
                Height = 96,
                ColumnCount = 2,
                RowCount = 2,
                Margin = new Padding(0, 4, 0, 0)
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
                Text = "Kayıtlı Antrenman Programları",
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                ForeColor = Color.FromArgb(55, 65, 81),
                Dock = DockStyle.Top,
                Height = 42
            };

            dgvProgramlar = new DataGridView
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
            dgvProgramlar.CellClick += DgvProgramlar_CellClick;

            pnlSag.Controls.Add(dgvProgramlar);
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

        private void ListeleriDoldur()
        {
            using var db = new GymDbContext();

            var uyeler = db.Members
                .OrderBy(m => m.AdSoyad)
                .Select(m => new { m.Id, m.AdSoyad })
                .ToList();
            cmbUye.DataSource = uyeler;
            cmbUye.DisplayMember = "AdSoyad";
            cmbUye.ValueMember = "Id";

            var antrenorler = db.Trainers
                .OrderBy(t => t.AdSoyad)
                .Select(t => new { t.Id, t.AdSoyad })
                .ToList();
            cmbAntrenor.DataSource = antrenorler;
            cmbAntrenor.DisplayMember = "AdSoyad";
            cmbAntrenor.ValueMember = "Id";
        }

        private void ProgramlariListele()
        {
            using var db = new GymDbContext();
            var liste = db.WorkoutPrograms
                .Include(w => w.Member)
                .Include(w => w.Trainer)
                .OrderByDescending(w => w.OlusturmaTarihi)
                .Select(w => new
                {
                    w.Id,
                    Uye = w.Member.AdSoyad,
                    Antrenor = w.Trainer.AdSoyad,
                    w.ProgramAdi,
                    w.Gun,
                    w.Hareketler,
                    Tarih = w.OlusturmaTarihi.ToString("dd.MM.yyyy")
                })
                .ToList();

            dgvProgramlar.DataSource = liste;
        }

        private void BtnEkle_Click(object? sender, EventArgs e)
        {
            if (cmbUye.SelectedValue == null || cmbAntrenor.SelectedValue == null)
            {
                MessageBox.Show("Lütfen önce en az bir üye ve antrenör tanımlayın.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtProgramAdi.Text))
            {
                MessageBox.Show("Program adı boş bırakılamaz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var db = new GymDbContext();
            var program = new WorkoutProgram
            {
                MemberId = (int)cmbUye.SelectedValue,
                TrainerId = (int)cmbAntrenor.SelectedValue,
                ProgramAdi = txtProgramAdi.Text.Trim(),
                Gun = cmbGun.SelectedItem?.ToString() ?? "Pazartesi",
                Hareketler = txtHareketler.Text.Trim(),
                OlusturmaTarihi = DateTime.Now
            };

            db.WorkoutPrograms.Add(program);
            db.SaveChanges();

            MessageBox.Show("Antrenman programı eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            FormuTemizle();
            ProgramlariListele();
        }

        private void BtnGuncelle_Click(object? sender, EventArgs e)
        {
            if (seciliId == 0)
            {
                MessageBox.Show("Lütfen tablodan güncellenecek bir program seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var db = new GymDbContext();
            var program = db.WorkoutPrograms.Find(seciliId);
            if (program == null) return;

            if (cmbUye.SelectedValue != null) program.MemberId = (int)cmbUye.SelectedValue;
            if (cmbAntrenor.SelectedValue != null) program.TrainerId = (int)cmbAntrenor.SelectedValue;
            program.ProgramAdi = txtProgramAdi.Text.Trim();
            program.Gun = cmbGun.SelectedItem?.ToString() ?? "Pazartesi";
            program.Hareketler = txtHareketler.Text.Trim();

            db.SaveChanges();

            MessageBox.Show("Antrenman programı güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            FormuTemizle();
            ProgramlariListele();
        }

        private void BtnSil_Click(object? sender, EventArgs e)
        {
            if (seciliId == 0)
            {
                MessageBox.Show("Lütfen tablodan silinecek bir program seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var onay = MessageBox.Show("Seçili antrenman programını silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (onay != DialogResult.Yes) return;

            using var db = new GymDbContext();
            var program = db.WorkoutPrograms.Find(seciliId);
            if (program != null)
            {
                db.WorkoutPrograms.Remove(program);
                db.SaveChanges();
            }

            FormuTemizle();
            ProgramlariListele();
        }

        private void DgvProgramlar_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvProgramlar.Rows[e.RowIndex];
            seciliId = Convert.ToInt32(row.Cells["Id"].Value);

            using var db = new GymDbContext();
            var program = db.WorkoutPrograms.Find(seciliId);
            if (program == null) return;

            cmbUye.SelectedValue = program.MemberId;
            cmbAntrenor.SelectedValue = program.TrainerId;
            txtProgramAdi.Text = program.ProgramAdi;
            cmbGun.SelectedItem = program.Gun;
            txtHareketler.Text = program.Hareketler;
        }

        private void FormuTemizle()
        {
            seciliId = 0;
            txtProgramAdi.Clear();
            txtHareketler.Clear();
            if (cmbGun.Items.Count > 0) cmbGun.SelectedIndex = 0;
        }
    }
}