using GymManagementSystem.DataAccess;
using GymManagementSystem.Entities;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace GymManagementSystem.Forms
{
    public class FrmUsers : Form
    {
        private TextBox txtKullaniciAdi = null!;
        private TextBox txtSifre = null!;
        private ComboBox cmbRol = null!;
        private DataGridView dgvKullanicilar = null!;
        private int seciliId = 0;

        public FrmUsers()
        {
            ArayuzuOlustur();
            KullanicilariListele();
        }

        private void ArayuzuOlustur()
        {
            this.Text = "Kullanıcı ve Şifre Yönetimi";
            this.Size = new Size(1180, 680);
            this.StartPosition = FormStartPosition.CenterParent;
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.FromArgb(245, 247, 250);

            // Sol Form Paneli (Yüksek DPI dostu)
            var pnlSol = new Panel
            {
                Dock = DockStyle.Left,
                Width = 400,
                BackColor = Color.White,
                Padding = new Padding(22)
            };

            var lblBaslik = new Label
            {
                Text = "Kullanıcı Bilgileri",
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

            formLayout.Controls.Add(EtiketOlustur("Kullanıcı Adı:"));
            txtKullaniciAdi = new TextBox
            {
                Width = 340,
                Font = new Font("Segoe UI", 10F),
                Margin = new Padding(0, 0, 0, 12)
            };
            formLayout.Controls.Add(txtKullaniciAdi);

            formLayout.Controls.Add(EtiketOlustur("Şifre:"));
            txtSifre = new TextBox
            {
                Width = 340,
                Font = new Font("Segoe UI", 10F),
                UseSystemPasswordChar = true,
                Margin = new Padding(0, 0, 0, 12)
            };
            formLayout.Controls.Add(txtSifre);

            formLayout.Controls.Add(EtiketOlustur("Rol:"));
            cmbRol = new ComboBox
            {
                Width = 340,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10F),
                Margin = new Padding(0, 0, 0, 16)
            };
            cmbRol.Items.AddRange(new object[] { "Admin", "Personel", "Antrenör" });
            cmbRol.SelectedIndex = 0;
            formLayout.Controls.Add(cmbRol);

            // Butonlar (2x2)
            var pnlButonlar = new TableLayoutPanel
            {
                Width = 340,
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
                Text = "Sistem Kullanıcıları",
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                ForeColor = Color.FromArgb(55, 65, 81),
                Dock = DockStyle.Top,
                Height = 42
            };

            dgvKullanicilar = new DataGridView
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
            dgvKullanicilar.CellClick += DgvKullanicilar_CellClick;

            pnlSag.Controls.Add(dgvKullanicilar);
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

        private void KullanicilariListele()
        {
            using var db = new GymDbContext();
            var liste = db.Users
                .OrderBy(u => u.Id)
                .Select(u => new
                {
                    u.Id,
                    u.KullaniciAdi,
                    u.Rol
                })
                .ToList();

            dgvKullanicilar.DataSource = liste;
        }

        private void BtnEkle_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtKullaniciAdi.Text) || string.IsNullOrWhiteSpace(txtSifre.Text))
            {
                MessageBox.Show("Kullanıcı adı ve şifre boş bırakılamaz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var db = new GymDbContext();
            string kad = txtKullaniciAdi.Text.Trim();
            if (db.Users.Any(u => u.KullaniciAdi == kad))
            {
                MessageBox.Show("Bu kullanıcı adı zaten kayıtlı.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var kullanici = new User
            {
                KullaniciAdi = kad,
                SifreHash = txtSifre.Text.Trim(),
                Rol = cmbRol.SelectedItem?.ToString() ?? "Personel"
            };

            db.Users.Add(kullanici);
            db.SaveChanges();

            MessageBox.Show("Kullanıcı eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            FormuTemizle();
            KullanicilariListele();
        }

        private void BtnGuncelle_Click(object? sender, EventArgs e)
        {
            if (seciliId == 0)
            {
                MessageBox.Show("Lütfen tablodan güncellenecek bir kullanıcı seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtKullaniciAdi.Text) || string.IsNullOrWhiteSpace(txtSifre.Text))
            {
                MessageBox.Show("Kullanıcı adı ve şifre boş bırakılamaz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var db = new GymDbContext();
            var kullanici = db.Users.Find(seciliId);
            if (kullanici == null) return;

            kullanici.KullaniciAdi = txtKullaniciAdi.Text.Trim();
            kullanici.SifreHash = txtSifre.Text.Trim();
            kullanici.Rol = cmbRol.SelectedItem?.ToString() ?? "Personel";

            db.SaveChanges();

            MessageBox.Show("Kullanıcı güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            FormuTemizle();
            KullanicilariListele();
        }

        private void BtnSil_Click(object? sender, EventArgs e)
        {
            if (seciliId == 0)
            {
                MessageBox.Show("Lütfen tablodan silinecek bir kullanıcı seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (seciliId == 1)
            {
                MessageBox.Show("Varsayılan Admin hesabı silinemez.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var onay = MessageBox.Show("Seçili kullanıcıyı silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (onay != DialogResult.Yes) return;

            using var db = new GymDbContext();
            var kullanici = db.Users.Find(seciliId);
            if (kullanici != null)
            {
                db.Users.Remove(kullanici);
                db.SaveChanges();
            }

            FormuTemizle();
            KullanicilariListele();
        }

        private void DgvKullanicilar_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            seciliId = Convert.ToInt32(dgvKullanicilar.Rows[e.RowIndex].Cells["Id"].Value);

            using var db = new GymDbContext();
            var kullanici = db.Users.Find(seciliId);
            if (kullanici == null) return;

            txtKullaniciAdi.Text = kullanici.KullaniciAdi;
            txtSifre.Text = kullanici.SifreHash;
            cmbRol.SelectedItem = kullanici.Rol;
        }

        private void FormuTemizle()
        {
            seciliId = 0;
            txtKullaniciAdi.Clear();
            txtSifre.Clear();
            if (cmbRol.Items.Count > 0) cmbRol.SelectedIndex = 0;
        }
    }
}