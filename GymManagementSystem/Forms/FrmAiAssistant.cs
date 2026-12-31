using DevExpress.XtraBars.Ribbon;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GymManagementSystem.Forms
{
    public class FrmAiAssistant : RibbonForm
    {
        private TextBox txtApiKey;
        private TextBox txtAdSoyad;
        private NumericUpDown numYas;
        private NumericUpDown numBoy;
        private NumericUpDown numKilo;
        private ComboBox cmbHedef;
        private ComboBox cmbSeviye;
        private TextBox txtEkNot;
        private RichTextBox rtbSonuc;
        private Button btnOlustur;
        private Label lblDurum;

        public FrmAiAssistant()
        {
            ArayuzKur();
        }

        private void ArayuzKur()
        {
            if (this.Ribbon != null)
            {
                this.Ribbon.Visible = false;
                this.Ribbon.Minimized = true;
            }

            this.Text = "Yapay Zeka Antrenman & Beslenme Asistanı";
            this.StartPosition = FormStartPosition.CenterParent;
            this.ClientSize = new Size(1220, 870);
            this.MinimumSize = new Size(1040, 720);
            this.BackColor = Color.FromArgb(248, 250, 252);

            // Üst Pastel Başlık Bandı
            var pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 135,
                Padding = new Padding(28, 16, 28, 16),
                BackColor = Color.FromArgb(237, 233, 254)
            };
            pnlHeader.Paint += (s, e) =>
            {
                Rectangle r = pnlHeader.ClientRectangle;
                using var br = new LinearGradientBrush(r, Color.FromArgb(224, 242, 254), Color.FromArgb(237, 233, 254), LinearGradientMode.Horizontal);
                e.Graphics.FillRectangle(br, r);
                using var p = new Pen(Color.FromArgb(203, 213, 225), 1.5f);
                e.Graphics.DrawLine(p, 0, r.Height - 1, r.Width, r.Height - 1);
            };

            var headerTextFlow = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                BackColor = Color.Transparent
            };

            var lblBaslik = new Label
            {
                Text = "AI ANTRENMAN && BESLENME ASİSTANI",
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 23, 42),
                BackColor = Color.Transparent,
                AutoSize = true,
                Margin = new Padding(0, 0, 0, 6)
            };
            var lblAlt = new Label
            {
                Text = "Google Gemini API destekli kişiselleştirilmiş program üretici (Çevrimdışı akıllı yedekli)",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Regular),
                ForeColor = Color.FromArgb(71, 85, 105),
                BackColor = Color.Transparent,
                AutoSize = true,
                Margin = new Padding(0)
            };
            headerTextFlow.Controls.Add(lblBaslik);
            headerTextFlow.Controls.Add(lblAlt);

            // Sağ üst pastel Kapat butonu (ESC ile de kapanır)
            var btnKapat = new Button
            {
                Text = "✕  Kapat",
                Size = new Size(135, 48),
                Dock = DockStyle.Top,
                BackColor = Color.FromArgb(255, 228, 230),
                ForeColor = Color.FromArgb(136, 19, 55),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnKapat.FlatAppearance.BorderSize = 1;
            btnKapat.FlatAppearance.BorderColor = Color.FromArgb(253, 164, 175);
            btnKapat.Click += (s, e) => this.Close();
            this.CancelButton = btnKapat;

            var pnlBtnWrap = new Panel
            {
                Dock = DockStyle.Right,
                Width = 145,
                Padding = new Padding(0, 26, 0, 26),
                BackColor = Color.Transparent
            };
            pnlBtnWrap.Controls.Add(btnKapat);

            pnlHeader.Controls.Add(headerTextFlow);
            pnlHeader.Controls.Add(pnlBtnWrap);

            // Ana İçerik (Sol: Form, Sağ: Sonuç)
            var split = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(22),
                BackColor = Color.Transparent
            };
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38F));
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62F));
            split.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            // Sol Panel (AutoScroll ile her DPI'da alt kısım tamamen görünür)
            var pnlSol = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(16, 12, 16, 12),
                Margin = new Padding(0, 0, 16, 0)
            };
            pnlSol.Paint += (s, e) =>
            {
                using var pen = new Pen(Color.FromArgb(203, 213, 225), 1f);
                e.Graphics.DrawRectangle(pen, 0, 0, pnlSol.Width - 1, pnlSol.Height - 1);
            };

            var solScroll = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = Color.White
            };

            var solTable = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                ColumnCount = 1,
                Padding = new Padding(0, 0, 10, 16),
                BackColor = Color.White
            };
            solTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

            void SatirEkle(Control c)
            {
                c.Dock = DockStyle.Fill;
                solTable.RowCount++;
                solTable.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                solTable.Controls.Add(c, 0, solTable.RowCount - 1);
            }

            SatirEkle(Etiket("Gemini API Anahtarı (Boş ise çevrimdışı):"));
            txtApiKey = new TextBox
            {
                Font = new Font("Segoe UI", 9.5F),
                PasswordChar = '●',
                Margin = new Padding(0, 0, 0, 4),
                Text = Environment.GetEnvironmentVariable("GEMINI_API_KEY") ?? ""
            };
            SatirEkle(txtApiKey);

            SatirEkle(Etiket("Üye Adı Soyadı:"));
            txtAdSoyad = new TextBox { Font = new Font("Segoe UI", 9.5F), Margin = new Padding(0, 0, 0, 4), Text = "Örnek Üye" };
            SatirEkle(txtAdSoyad);

            // Yaş / Boy / Kilo yan yana (3 sütun)
            var olcuGrid = new TableLayoutPanel
            {
                ColumnCount = 3,
                RowCount = 2,
                AutoSize = true,
                Margin = new Padding(0, 2, 0, 4)
            };
            olcuGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            olcuGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            olcuGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            olcuGrid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            olcuGrid.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            olcuGrid.Controls.Add(Etiket("Yaş:"), 0, 0);
            olcuGrid.Controls.Add(Etiket("Boy (cm):"), 1, 0);
            olcuGrid.Controls.Add(Etiket("Kilo (kg):"), 2, 0);

            numYas = new NumericUpDown { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9.5F), Margin = new Padding(0, 0, 6, 0), Minimum = 12, Maximum = 90, Value = 22 };
            numBoy = new NumericUpDown { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9.5F), Margin = new Padding(3, 0, 3, 0), Minimum = 120, Maximum = 230, Value = 175 };
            numKilo = new NumericUpDown { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9.5F), Margin = new Padding(6, 0, 0, 0), Minimum = 35, Maximum = 220, Value = 72 };
            olcuGrid.Controls.Add(numYas, 0, 1);
            olcuGrid.Controls.Add(numBoy, 1, 1);
            olcuGrid.Controls.Add(numKilo, 2, 1);
            SatirEkle(olcuGrid);

            SatirEkle(Etiket("Hedef:"));
            cmbHedef = new ComboBox { Font = new Font("Segoe UI", 9.5F), Margin = new Padding(0, 0, 0, 4), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbHedef.Items.AddRange(new object[] { "Kilo Verme / Yağ Yakma", "Kas Kazanma (Hipertrofi)", "Form Koruma & Kondisyon", "Güç ve Dayanıklılık" });
            cmbHedef.SelectedIndex = 1;
            SatirEkle(cmbHedef);

            SatirEkle(Etiket("Seviye:"));
            cmbSeviye = new ComboBox { Font = new Font("Segoe UI", 9.5F), Margin = new Padding(0, 0, 0, 4), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbSeviye.Items.AddRange(new object[] { "Başlangıç", "Orta", "İleri" });
            cmbSeviye.SelectedIndex = 0;
            SatirEkle(cmbSeviye);

            SatirEkle(Etiket("Ek Not (Sakatlık, gün sayısı vb.):"));
            txtEkNot = new TextBox { Height = 72, Multiline = true, Font = new Font("Segoe UI", 9.5F), Margin = new Padding(0, 0, 0, 10), Text = "Haftada 3 gün spor yapabiliyorum." };
            SatirEkle(txtEkNot);

            btnOlustur = new Button
            {
                Text = "AI ile Program Oluştur",
                Height = 46,
                Margin = new Padding(0, 2, 0, 6),
                BackColor = Color.FromArgb(99, 102, 241),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnOlustur.FlatAppearance.BorderSize = 0;
            btnOlustur.Click += async (s, e) => await ProgramOlusturAsync();
            SatirEkle(btnOlustur);

            lblDurum = new Label
            {
                Text = "Hazır. Bilgileri girip butona tıklayın.",
                AutoSize = true,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Italic),
                ForeColor = Color.FromArgb(100, 116, 139),
                Margin = new Padding(0, 2, 0, 0)
            };
            SatirEkle(lblDurum);

            solScroll.Controls.Add(solTable);
            pnlSol.Controls.Add(solScroll);

            // Sağ Panel (AI Çıktısı)
            var pnlSag = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(20)
            };
            pnlSag.Paint += (s, e) =>
            {
                using var pen = new Pen(Color.FromArgb(203, 213, 225), 1f);
                e.Graphics.DrawRectangle(pen, 0, 0, pnlSag.Width - 1, pnlSag.Height - 1);
            };

            var lblCiktiBaslik = new Label
            {
                Text = "Önerilen Antrenman ve Beslenme Planı",
                Dock = DockStyle.Top,
                Height = 42,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 23, 42),
                TextAlign = ContentAlignment.MiddleLeft
            };

            var pnlRtbWrap = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(248, 250, 252),
                Padding = new Padding(14)
            };

            rtbSonuc = new RichTextBox
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                BorderStyle = BorderStyle.None,
                BackColor = Color.FromArgb(248, 250, 252),
                Font = new Font("Segoe UI", 10.5F, FontStyle.Regular),
                ForeColor = Color.FromArgb(30, 41, 59),
                Text = "Burada yapay zeka tarafından oluşturulan kişiye özel antrenman ve beslenme önerisi görüntülenecektir."
            };
            pnlRtbWrap.Controls.Add(rtbSonuc);

            pnlSag.Controls.Add(pnlRtbWrap);
            pnlSag.Controls.Add(lblCiktiBaslik);

            split.Controls.Add(pnlSol, 0, 0);
            split.Controls.Add(pnlSag, 1, 0);

            this.Controls.Add(split);
            this.Controls.Add(pnlHeader);
        }

        private Label Etiket(string metin) => new Label
        {
            Text = metin,
            AutoSize = true,
            Margin = new Padding(0, 4, 0, 1),
            Font = new Font("Segoe UI", 8.8F, FontStyle.Bold),
            ForeColor = Color.FromArgb(51, 65, 85)
        };

        private async Task ProgramOlusturAsync()
        {
            btnOlustur.Enabled = false;
            lblDurum.Text = "Plan hazırlanıyor, lütfen bekleyin...";
            rtbSonuc.Text = "Yapay zeka analizi çalışıyor...";

            double boyMetre = (double)numBoy.Value / 100.0;
            double vki = Math.Round((double)numKilo.Value / (boyMetre * boyMetre), 1);
            string apiKey = txtApiKey.Text.Trim();

            try
            {
                if (!string.IsNullOrWhiteSpace(apiKey))
                {
                    string prompt =
                        $"Sen profesyonel bir spor salonu antrenörü ve beslenme danışmanısın. " +
                        $"Üye: {txtAdSoyad.Text}, Yaş: {numYas.Value}, Boy: {numBoy.Value} cm, Kilo: {numKilo.Value} kg (VKİ: {vki}), " +
                        $"Hedef: {cmbHedef.SelectedItem}, Seviye: {cmbSeviye.SelectedItem}, Ek Not: {txtEkNot.Text}. " +
                        $"Türkçe olarak net, maddeler halinde 1) VKİ ve kısa değerlendirme, 2) Haftalık antrenman planı, 3) Temel beslenme önerileri ve 4) Kısa motivasyon notu yaz.";

                    string aiYanit = await GeminiCagirAsync(apiKey, prompt);
                    rtbSonuc.Text = aiYanit;
                    lblDurum.Text = "Tamamlandı (Kaynak: Google Gemini API).";
                }
                else
                {
                    rtbSonuc.Text = YerelAkilliOneriUret(vki);
                    lblDurum.Text = "Tamamlandı (Çevrimdışı Akıllı Analiz Modu).";
                }
            }
            catch (Exception ex)
            {
                rtbSonuc.Text = YerelAkilliOneriUret(vki) +
                    $"\n\n---\n[Bilgi: Gemini API çağrısı başarısız olduğu için çevrimdışı akıllı öneri kullanıldı. Detay: {ex.Message}]";
                lblDurum.Text = "Çevrimdışı yedek mod kullanıldı.";
            }
            finally
            {
                btnOlustur.Enabled = true;
            }
        }

        private async Task<string> GeminiCagirAsync(string apiKey, string prompt)
        {
            using var client = new HttpClient();
            string url = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent?key={apiKey}";

            var govde = new
            {
                contents = new[]
                {
                    new { parts = new[] { new { text = prompt } } }
                }
            };

            string json = JsonSerializer.Serialize(govde);
            using var content = new StringContent(json, Encoding.UTF8, "application/json");
            using var response = await client.PostAsync(url, content);

            string yanitJson = await response.Content.ReadAsStringAsync();
            if (!response.IsSuccessStatusCode)
                throw new Exception($"HTTP {(int)response.StatusCode} - {yanitJson}");

            using JsonDocument doc = JsonDocument.Parse(yanitJson);
            return doc.RootElement
                .GetProperty("candidates")[0]
                .GetProperty("content")
                .GetProperty("parts")[0]
                .GetProperty("text")
                .GetString() ?? "Yanıt alınamadı.";
        }

        private string YerelAkilliOneriUret(double vki)
        {
            string vkiDurum = vki < 18.5 ? "Zayıf" : vki < 25 ? "Normal" : vki < 30 ? "Fazla Kilolu" : "Yüksek";
            string hedef = cmbHedef.SelectedItem?.ToString() ?? "Form Koruma";

            var sb = new StringBuilder();
            sb.AppendLine($"ÜYE: {txtAdSoyad.Text}  |  YAŞ: {numYas.Value}  |  VKİ: {vki} ({vkiDurum})");
            sb.AppendLine($"HEDEF: {hedef}  |  SEVİYE: {cmbSeviye.SelectedItem}");
            sb.AppendLine("────────────────────────────────────────────\n");

            sb.AppendLine("1) HAFTALIK ANTRENMAN PLANI (ÖNERİ)");
            if (hedef.Contains("Kilo"))
            {
                sb.AppendLine("• 1. Gün (Tüm Vücut + Kardiyo): Squat 3x12, Şınav 3x10, Kürek 3x12, 20 dk tempolu yürüyüş");
                sb.AppendLine("• 2. Gün (Kardiyo & Core): 30 dk koşu bandı/bisiklet, Plank 3x30 sn, Mekik 3x15");
                sb.AppendLine("• 3. Gün (Alt & Üst Vücut): Lunge 3x10, Omuz Press 3x12, Lat Pulldown 3x12, 15 dk HIIT");
            }
            else if (hedef.Contains("Kas"))
            {
                sb.AppendLine("• 1. Gün (İtiş - Göğüs/Omuz/Triceps): Bench Press 4x10, Incline Dumbbell 3x10, Shoulder Press 3x12, Pushdown 3x12");
                sb.AppendLine("• 2. Gün (Çekiş - Sırt/Biceps): Lat Pulldown 4x10, Barbell Row 3x10, Face Pull 3x15, Dumbbell Curl 3x12");
                sb.AppendLine("• 3. Gün (Bacak & Core): Squat 4x10, Romanian Deadlift 3x10, Leg Press 3x12, Plank 3x45 sn");
            }
            else
            {
                sb.AppendLine("• 1. Gün: Tüm vücut orta tempo kuvvet çalışması (3x12) + 15 dk kardiyo");
                sb.AppendLine("• 2. Gün: 30 dk dayanıklılık koşusu / eliptik + esneme");
                sb.AppendLine("• 3. Gün: Fonksiyonel antrenman (Kettlebell, Plank, Lunge, Barfiks/Lat Pulldown)");
            }

            sb.AppendLine("\n2) BESLENME & SU ÖNERİLERİ");
            sb.AppendLine("• Günlük su tüketimi: En az " + Math.Round((double)numKilo.Value * 0.035, 1) + " litre.");
            sb.AppendLine("• Protein kaynağı: Yumurta, tavuk, balık, yoğurt, kuru baklagiller.");
            sb.AppendLine("• Antrenman öncesi 1-2 saat önce kompleks karbonhidrat (yulaf, tam buğday, muz).");

            sb.AppendLine("\n3) NOT");
            sb.AppendLine($"• Ek notunuz dikkate alındı: {txtEkNot.Text}");
            sb.AppendLine("• Düzenli uyku (7-8 saat) ve devamlılık başarının anahtarıdır!");
            return sb.ToString();
        }
    }
}