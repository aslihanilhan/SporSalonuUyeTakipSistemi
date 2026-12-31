using GymManagementSystem.DataAccess;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace GymManagementSystem.Forms
{
    public partial class FrmLogin : Form
    {
        private TextBox txtKullaniciAdi = null!;
        private TextBox txtSifre = null!;
        private Button btnGiris = null!;
        private CheckBox chkSifreGoster = null!;

        public FrmLogin()
        {
            InitializeComponent();
            ArayuzuOlustur();
        }

        private void ArayuzuOlustur()
        {
            this.Text = "Giriş Yap";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = true;
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.ClientSize = new Size(560, 520);
            this.Padding = new Padding(48, 36, 48, 36);

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 8,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

            var lblBaslik = new Label
            {
                Text = "GYM MANAGEMENT",
                Font = new Font("Segoe UI", 15F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 58, 138),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                AutoSize = true,
                Margin = new Padding(0, 0, 0, 4)
            };

            var lblAltBaslik = new Label
            {
                Text = "Yönetici / Resepsiyon Girişi",
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = Color.Gray,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                AutoSize = true,
                Margin = new Padding(0, 0, 0, 26)
            };

            var lblKullanici = new Label
            {
                Text = "Kullanıcı Adı",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(55, 65, 81),
                AutoSize = true,
                Margin = new Padding(0, 0, 0, 4)
            };

            txtKullaniciAdi = new TextBox
            {
                Font = new Font("Segoe UI", 11F),
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 0, 16)
            };

            var lblSifre = new Label
            {
                Text = "Şifre",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(55, 65, 81),
                AutoSize = true,
                Margin = new Padding(0, 0, 0, 4)
            };

            txtSifre = new TextBox
            {
                Font = new Font("Segoe UI", 11F),
                Dock = DockStyle.Fill,
                PasswordChar = '●',
                Margin = new Padding(0, 0, 0, 10)
            };

            chkSifreGoster = new CheckBox
            {
                Text = "Şifreyi göster",
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.FromArgb(75, 85, 99),
                AutoSize = true,
                Margin = new Padding(0, 0, 0, 24),
                Cursor = Cursors.Hand
            };
            chkSifreGoster.CheckedChanged += (s, e) =>
            {
                txtSifre.PasswordChar = chkSifreGoster.Checked ? '\0' : '●';
            };

            btnGiris = new Button
            {
                Text = "Giriş Yap",
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                BackColor = Color.FromArgb(30, 58, 138),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Dock = DockStyle.Fill,
                Height = 46,
                Margin = new Padding(0),
                Cursor = Cursors.Hand
            };
            btnGiris.FlatAppearance.BorderSize = 0;
            btnGiris.Click += btnGiris_Click;

            layout.Controls.Add(lblBaslik, 0, 0);
            layout.Controls.Add(lblAltBaslik, 0, 1);
            layout.Controls.Add(lblKullanici, 0, 2);
            layout.Controls.Add(txtKullaniciAdi, 0, 3);
            layout.Controls.Add(lblSifre, 0, 4);
            layout.Controls.Add(txtSifre, 0, 5);
            layout.Controls.Add(chkSifreGoster, 0, 6);
            layout.Controls.Add(btnGiris, 0, 7);

            this.Controls.Add(layout);
            this.AcceptButton = btnGiris;
        }

        private void btnGiris_Click(object? sender, EventArgs e)
        {
            string kullaniciAdi = txtKullaniciAdi.Text.Trim();
            string sifre = txtSifre.Text.Trim();

            if (string.IsNullOrEmpty(kullaniciAdi) || string.IsNullOrEmpty(sifre))
            {
                MessageBox.Show("Lütfen kullanıcı adı ve şifre girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var db = new GymDbContext())
                {
                    var user = db.Users.FirstOrDefault(u => u.KullaniciAdi == kullaniciAdi && u.SifreHash == sifre);

                    if (user != null)
                    {
                        MessageBox.Show($"Hoş geldiniz, {user.KullaniciAdi} ({user.Rol})!", "Giriş Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        Form1 anaForm = new Form1();
                        anaForm.FormClosed += (s, args) => this.Close();
                        anaForm.Show();
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("Hatalı kullanıcı adı veya şifre!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanı bağlantı hatası:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}