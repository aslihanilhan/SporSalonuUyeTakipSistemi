using DevExpress.XtraBars.Ribbon;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace GymManagementSystem
{
    public partial class Form1 : RibbonForm
    {
        public Form1()
        {
            InitializeComponent();
            MenuKur();
        }

        private void MenuKur()
        {
            if (this.Ribbon != null)
            {
                this.Ribbon.Visible = false;
                this.Ribbon.Minimized = true;
            }

            this.Text = "Spor Salonu & Üye Takip Sistemi - Ana Menü";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.FromArgb(248, 250, 252);

            // Yüksek DPI'da hiç kesilmeyen, ferah pastel cam yansımalı Üst Başlık Bandı
            var pnlHeader = new PastelHeaderPanel
            {
                Dock = DockStyle.Top,
                Height = 180,
                Padding = new Padding(48, 16, 48, 16)
            };

            var headerGrid = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = Color.Transparent
            };
            headerGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            headerGrid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            headerGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            var pnlHeaderText = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoSize = true,
                BackColor = Color.Transparent,
                Anchor = AnchorStyles.Left,
                Margin = new Padding(0)
            };

            var lblBaslik = new Label
            {
                Text = "SPOR SALONU && ÜYE TAKİP SİSTEMİ",
                Font = new Font("Segoe UI", 19F, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 23, 42),
                BackColor = Color.Transparent,
                AutoSize = true,
                Margin = new Padding(0, 0, 0, 8)
            };

            var lblAltBaslik = new Label
            {
                Text = "Yönetim Paneli — Lütfen işlem yapmak istediğiniz modülü seçiniz",
                Font = new Font("Segoe UI", 10.5F, FontStyle.Regular),
                ForeColor = Color.FromArgb(71, 85, 105),
                BackColor = Color.Transparent,
                AutoSize = true,
                Margin = new Padding(0)
            };

            pnlHeaderText.Controls.Add(lblBaslik);
            pnlHeaderText.Controls.Add(lblAltBaslik);

            // Sağ üst buton grubu: Alta Al (—) + Küçült/Büyüt (❐/□) + Çıkış Yap
            var pnlSagButonlar = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                AutoSize = true,
                BackColor = Color.Transparent,
                Anchor = AnchorStyles.Right,
                Margin = new Padding(0)
            };

            var btnAltaAl = new PastelPencereButonu
            {
                Simge = "—",
                Size = new Size(58, 58),
                Margin = new Padding(0, 0, 10, 0),
                RenkUst = Color.FromArgb(224, 242, 254),
                RenkAlt = Color.FromArgb(147, 197, 253),
                RenkHoverUst = Color.FromArgb(209, 232, 255),
                RenkHoverAlt = Color.FromArgb(96, 165, 250),
                RenkKenar = Color.FromArgb(59, 130, 246),
                RenkYazi = Color.FromArgb(30, 58, 138),
                Cursor = Cursors.Hand
            };
            btnAltaAl.Click += (s, e) => this.WindowState = FormWindowState.Minimized;

            var btnBoyut = new PastelPencereButonu
            {
                Simge = "❐",
                Size = new Size(58, 58),
                Margin = new Padding(0, 0, 14, 0),
                RenkUst = Color.FromArgb(237, 233, 254),
                RenkAlt = Color.FromArgb(196, 181, 253),
                RenkHoverUst = Color.FromArgb(224, 218, 254),
                RenkHoverAlt = Color.FromArgb(167, 139, 250),
                RenkKenar = Color.FromArgb(124, 58, 237),
                RenkYazi = Color.FromArgb(76, 29, 149),
                Cursor = Cursors.Hand
            };
            btnBoyut.Click += (s, e) =>
            {
                if (this.WindowState == FormWindowState.Maximized)
                {
                    this.WindowState = FormWindowState.Normal;
                    btnBoyut.Simge = "□";
                }
                else
                {
                    this.WindowState = FormWindowState.Maximized;
                    btnBoyut.Simge = "❐";
                }
                btnBoyut.Invalidate();
            };

            // Kartlarla birebir uyumlu, yuvarlatılmış, pastel gradyanlı ve cam yansımalı Çıkış Yap butonu
            var btnCikis = new PastelCikisButonu
            {
                Size = new Size(165, 58),
                Margin = new Padding(0),
                Cursor = Cursors.Hand
            };
            btnCikis.Click += (s, e) =>
            {
                var onay = MessageBox.Show("Uygulamadan çıkmak istediğinize emin misiniz?", "Çıkış Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (onay == DialogResult.Yes)
                    Application.Exit();
            };

            pnlSagButonlar.Controls.Add(btnAltaAl);
            pnlSagButonlar.Controls.Add(btnBoyut);
            pnlSagButonlar.Controls.Add(btnCikis);

            headerGrid.Controls.Add(pnlHeaderText, 0, 0);
            headerGrid.Controls.Add(pnlSagButonlar, 1, 0);
            pnlHeader.Controls.Add(headerGrid);

            // Orta Menü Alanı
            var pnlCenter = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(36),
                BackColor = Color.FromArgb(248, 250, 252)
            };

            // Daha büyük ve ferah 3x3 ızgara
            var grid = new TableLayoutPanel
            {
                ColumnCount = 3,
                RowCount = 3,
                Size = new Size(1380, 600),
                BackColor = Color.Transparent
            };
            for (int c = 0; c < 3; c++)
                grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.333F));
            for (int r = 0; r < 3; r++)
                grid.RowStyles.Add(new RowStyle(SizeType.Percent, 33.333F));

            // Pastel ve yansımalı (gradyanlı) renk çiftleri (Açık Ton -> Koyu Pastel Ton)
            grid.Controls.Add(MenuButonuOlustur("Üye Yönetimi", "Üye ekle, güncelle ve ara", Color.FromArgb(219, 234, 254), Color.FromArgb(147, 197, 253), () => new Forms.FrmMembers().ShowDialog(this)), 0, 0);
            grid.Controls.Add(MenuButonuOlustur("Antrenör Yönetimi", "Eğitmen ve maaş bilgileri", Color.FromArgb(224, 231, 255), Color.FromArgb(165, 180, 252), () => new Forms.FrmTrainers().ShowDialog(this)), 1, 0);
            grid.Controls.Add(MenuButonuOlustur("Üyelik Paketleri", "Süre ve fiyat tanımları", Color.FromArgb(237, 233, 254), Color.FromArgb(196, 181, 253), () => new Forms.FrmMembershipPlans().ShowDialog(this)), 2, 0);

            grid.Controls.Add(MenuButonuOlustur("Abonelikler", "Kayıt, tarih ve ödeme takibi", Color.FromArgb(209, 250, 229), Color.FromArgb(110, 231, 183), () => new Forms.FrmSubscriptions().ShowDialog(this)), 0, 1);
            grid.Controls.Add(MenuButonuOlustur("Özet Rapor", "Dashboard ve süresi yaklaşanlar", Color.FromArgb(204, 251, 241), Color.FromArgb(94, 234, 212), () => new Forms.FrmDashboard().ShowDialog(this)), 1, 1);
            grid.Controls.Add(MenuButonuOlustur("Antrenman Programları", "Üyeye özel gün ve hareket planı", Color.FromArgb(255, 228, 230), Color.FromArgb(253, 164, 175), () => new Forms.FrmWorkoutPrograms().ShowDialog(this)), 2, 1);

            grid.Controls.Add(MenuButonuOlustur("Yoklama / Giriş-Çıkış", "Anlık salon giriş ve çıkış takibi", Color.FromArgb(254, 243, 199), Color.FromArgb(252, 211, 77), () => new Forms.FrmCheckIns().ShowDialog(this)), 0, 2);
            grid.Controls.Add(MenuButonuOlustur("Vücut Ölçümleri", "Kilo, yağ oranı ve kas gelişimi", Color.FromArgb(224, 242, 254), Color.FromArgb(125, 211, 252), () => new Forms.FrmMeasurements().ShowDialog(this)), 1, 2);
            grid.Controls.Add(MenuButonuOlustur("Kullanıcı Yönetimi", "Yetki, hesap ve şifre işlemleri", Color.FromArgb(241, 245, 249), Color.FromArgb(203, 213, 225), () => new Forms.FrmUsers().ShowDialog(this)), 2, 2);

            pnlCenter.Controls.Add(grid);

            // Sağ alt köşeye ekranın pastel cam temasıyla uyumlu, biraz daha büyük AI Asistan butonu
            var btnAi = new PastelAiButonu
            {
                Size = new Size(280, 86),
                Cursor = Cursors.Hand
            };
            btnAi.Click += (s, e) => new Forms.FrmAiAssistant().ShowDialog(this);
            pnlCenter.Controls.Add(btnAi);
            btnAi.BringToFront();

            pnlCenter.Resize += (s, e) =>
            {
                int maxW = Math.Max(900, (int)(pnlCenter.ClientSize.Width * 0.88));
                int maxH = Math.Max(480, (int)(pnlCenter.ClientSize.Height * 0.82));
                grid.Width = Math.Min(1460, maxW);
                grid.Height = Math.Min(680, maxH);
                grid.Left = Math.Max(10, (pnlCenter.ClientSize.Width - grid.Width) / 2);
                grid.Top = Math.Max(16, (pnlCenter.ClientSize.Height - grid.Height) / 2);

                // Köşeden biraz daha içeri/ortaya yakın, dengeli ve ferah konum
                btnAi.Left = pnlCenter.ClientSize.Width - btnAi.Width - 76;
                btnAi.Top = pnlCenter.ClientSize.Height - btnAi.Height - 78;
            };

            // Alt Bilgi Çubuğu
            var pnlFooter = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 38,
                BackColor = Color.FromArgb(241, 245, 249)
            };
            var lblFooter = new Label
            {
                Text = "Spor Salonu && Üye Takip Sistemi  |  Tüm hakları saklıdır",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Regular),
                ForeColor = Color.FromArgb(100, 116, 139),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };
            pnlFooter.Controls.Add(lblFooter);

            this.Controls.Add(pnlCenter);
            this.Controls.Add(pnlHeader);
            this.Controls.Add(pnlFooter);
            pnlCenter.BringToFront();
            pnlHeader.BringToFront();
            pnlFooter.BringToFront();
        }

        private Control MenuButonuOlustur(string baslik, string altYazi, Color renkUst, Color renkAlt, Action tiklama)
        {
            var kart = new YansimaliKartPanel
            {
                Dock = DockStyle.Fill,
                Baslik = baslik,
                AltYazi = altYazi,
                RenkUst = renkUst,
                RenkAlt = renkAlt,
                Margin = new Padding(14),
                Cursor = Cursors.Hand
            };
            kart.Click += (s, e) => tiklama();
            return kart;
        }

        // Üst bant için pastel gradyanlı ve hafif cam yansımalı özel panel
        private class PastelHeaderPanel : Panel
        {
            public PastelHeaderPanel()
            {
                this.DoubleBuffered = true;
                this.SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                Rectangle rect = this.ClientRectangle;
                if (rect.Width <= 0 || rect.Height <= 0) return;

                // Pudra Mavisi -> Açık Lavanta yatay pastel geçiş
                using (var brush = new LinearGradientBrush(
                    rect,
                    Color.FromArgb(224, 242, 254),
                    Color.FromArgb(237, 233, 254),
                    LinearGradientMode.Horizontal))
                {
                    e.Graphics.FillRectangle(brush, rect);
                }

                // Üst yarıya hafif cam parlaklığı
                Rectangle yansima = new Rectangle(0, 0, rect.Width, rect.Height / 2);
                using (var yBrush = new LinearGradientBrush(
                    yansima,
                    Color.FromArgb(95, Color.White),
                    Color.FromArgb(0, Color.White),
                    LinearGradientMode.Vertical))
                {
                    e.Graphics.FillRectangle(yBrush, yansima);
                }

                // Alt kısımda ince ayırıcı çizgi
                using (var pen = new Pen(Color.FromArgb(203, 213, 225), 1.5f))
                {
                    e.Graphics.DrawLine(pen, 0, rect.Height - 1, rect.Width, rect.Height - 1);
                }
            }
        }

        // Alta al ve küçült/büyüt için aynı pastel cam yansımalı pencere butonu
        private class PastelPencereButonu : Panel
        {
            [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
            public string Simge { get; set; } = "—";

            [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
            public Color RenkUst { get; set; } = Color.FromArgb(224, 242, 254);

            [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
            public Color RenkAlt { get; set; } = Color.FromArgb(147, 197, 253);

            [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
            public Color RenkHoverUst { get; set; } = Color.FromArgb(209, 232, 255);

            [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
            public Color RenkHoverAlt { get; set; } = Color.FromArgb(96, 165, 250);

            [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
            public Color RenkKenar { get; set; } = Color.FromArgb(59, 130, 246);

            [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
            public Color RenkYazi { get; set; } = Color.FromArgb(30, 58, 138);

            private bool uzerinde = false;

            public PastelPencereButonu()
            {
                this.DoubleBuffered = true;
                this.SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
                this.MouseEnter += (s, e) => { uzerinde = true; this.Invalidate(); };
                this.MouseLeave += (s, e) => { uzerinde = false; this.Invalidate(); };
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

                Rectangle rect = new Rectangle(1, 1, this.Width - 3, this.Height - 3);
                using GraphicsPath path = YuvarlakYol(rect, 14);

                Color ust = uzerinde ? RenkHoverUst : RenkUst;
                Color alt = uzerinde ? RenkHoverAlt : RenkAlt;

                using (var brush = new LinearGradientBrush(rect, ust, alt, LinearGradientMode.ForwardDiagonal))
                {
                    e.Graphics.FillPath(brush, path);
                }

                Rectangle yansimaRect = new Rectangle(rect.X, rect.Y, rect.Width, rect.Height / 2);
                using (var yBrush = new LinearGradientBrush(
                    yansimaRect,
                    Color.FromArgb(uzerinde ? 120 : 90, Color.White),
                    Color.FromArgb(0, Color.White),
                    LinearGradientMode.Vertical))
                {
                    e.Graphics.SetClip(path);
                    e.Graphics.FillRectangle(yBrush, yansimaRect);
                    e.Graphics.ResetClip();
                }

                using (var pen = new Pen(uzerinde ? RenkKenar : Color.FromArgb(140, Color.White), 1.4f))
                {
                    e.Graphics.DrawPath(pen, path);
                }

                using Font f = new Font("Segoe UI", 13.5F, FontStyle.Bold);
                using Brush b = new SolidBrush(RenkYazi);
                using StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                e.Graphics.DrawString(Simge, f, b, rect, sf);
            }

            private GraphicsPath YuvarlakYol(Rectangle r, int radius)
            {
                GraphicsPath path = new GraphicsPath();
                int d = radius * 2;
                path.AddArc(r.X, r.Y, d, d, 180, 90);
                path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
                path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
                path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
                path.CloseFigure();
                return path;
            }
        }

        // Kartlarla birebir uyumlu, yumuşak köşeli, pastel gül kurusu gradyanlı Çıkış Yap butonu
        private class PastelCikisButonu : Panel
        {
            private bool uzerinde = false;

            public PastelCikisButonu()
            {
                this.DoubleBuffered = true;
                this.SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
                this.MouseEnter += (s, e) => { uzerinde = true; this.Invalidate(); };
                this.MouseLeave += (s, e) => { uzerinde = false; this.Invalidate(); };
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

                Rectangle rect = new Rectangle(1, 1, this.Width - 3, this.Height - 3);
                using GraphicsPath path = YuvarlakYol(rect, 14);

                Color ust = uzerinde ? Color.FromArgb(255, 210, 216) : Color.FromArgb(255, 228, 230);
                Color alt = uzerinde ? Color.FromArgb(251, 113, 133) : Color.FromArgb(253, 164, 175);

                using (var brush = new LinearGradientBrush(rect, ust, alt, LinearGradientMode.ForwardDiagonal))
                {
                    e.Graphics.FillPath(brush, path);
                }

                // Üst yarıya cam yansıması
                Rectangle yansimaRect = new Rectangle(rect.X, rect.Y, rect.Width, rect.Height / 2);
                using (var yBrush = new LinearGradientBrush(
                    yansimaRect,
                    Color.FromArgb(uzerinde ? 120 : 90, Color.White),
                    Color.FromArgb(0, Color.White),
                    LinearGradientMode.Vertical))
                {
                    e.Graphics.SetClip(path);
                    e.Graphics.FillRectangle(yBrush, yansimaRect);
                    e.Graphics.ResetClip();
                }

                // Zarif kenarlık
                using (var pen = new Pen(uzerinde ? Color.FromArgb(244, 63, 94) : Color.FromArgb(140, Color.White), 1.4f))
                {
                    e.Graphics.DrawPath(pen, path);
                }

                // Ortalanmış şık yazı
                using Font f = new Font("Segoe UI", 10.5F, FontStyle.Bold);
                using Brush b = new SolidBrush(Color.FromArgb(136, 19, 55));
                using StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                e.Graphics.DrawString("Çıkış Yap", f, b, rect, sf);
            }

            private GraphicsPath YuvarlakYol(Rectangle r, int radius)
            {
                GraphicsPath path = new GraphicsPath();
                int d = radius * 2;
                path.AddArc(r.X, r.Y, d, d, 180, 90);
                path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
                path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
                path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
                path.CloseFigure();
                return path;
            }
        }

        // Sağ alt köşe için pastel lavanta-mavi gradyanlı, cam yansımalı ve yazısı tam ortalı AI Asistan butonu
        private class PastelAiButonu : Panel
        {
            private bool uzerinde = false;

            public PastelAiButonu()
            {
                this.DoubleBuffered = true;
                this.SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
                this.MouseEnter += (s, e) => { uzerinde = true; this.Invalidate(); };
                this.MouseLeave += (s, e) => { uzerinde = false; this.Invalidate(); };
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

                Rectangle rect = new Rectangle(1, 1, this.Width - 3, this.Height - 3);
                using GraphicsPath path = YuvarlakYol(rect, 18);

                // Açık gökyüzü mavisi -> pastel lavanta gradyan
                Color ust = uzerinde ? Color.FromArgb(209, 232, 255) : Color.FromArgb(224, 242, 254);
                Color alt = uzerinde ? Color.FromArgb(180, 165, 250) : Color.FromArgb(196, 181, 253);

                using (var brush = new LinearGradientBrush(rect, ust, alt, LinearGradientMode.ForwardDiagonal))
                {
                    e.Graphics.FillPath(brush, path);
                }

                // Üst yarıya cam parlaklığı
                Rectangle yansimaRect = new Rectangle(rect.X, rect.Y, rect.Width, rect.Height / 2);
                using (var yBrush = new LinearGradientBrush(
                    yansimaRect,
                    Color.FromArgb(uzerinde ? 125 : 95, Color.White),
                    Color.FromArgb(0, Color.White),
                    LinearGradientMode.Vertical))
                {
                    e.Graphics.SetClip(path);
                    e.Graphics.FillRectangle(yBrush, yansimaRect);
                    e.Graphics.ResetClip();
                }

                // Zarif kenarlık
                using (var pen = new Pen(uzerinde ? Color.FromArgb(129, 140, 248) : Color.FromArgb(165, Color.White), 1.5f))
                {
                    e.Graphics.DrawPath(pen, path);
                }

                using Font f = new Font("Segoe UI", 12F, FontStyle.Bold);
                using Brush b = new SolidBrush(Color.FromArgb(30, 27, 75));
                using StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                e.Graphics.DrawString("✦  AI Asistan", f, b, rect, sf);
            }

            private GraphicsPath YuvarlakYol(Rectangle r, int radius)
            {
                GraphicsPath path = new GraphicsPath();
                int d = radius * 2;
                path.AddArc(r.X, r.Y, d, d, 180, 90);
                path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
                path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
                path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
                path.CloseFigure();
                return path;
            }
        }

        // Yumuşak köşeli, pastel gradyanlı ve hafif cam yansımalı özel kart kontrolü
        private class YansimaliKartPanel : Panel
        {
            [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
            public string Baslik { get; set; } = "";

            [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
            public string AltYazi { get; set; } = "";

            [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
            public Color RenkUst { get; set; }

            [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
            public Color RenkAlt { get; set; }

            private bool uzerinde = false;

            public YansimaliKartPanel()
            {
                this.DoubleBuffered = true;
                this.SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
                this.MouseEnter += (s, e) => { uzerinde = true; this.Invalidate(); };
                this.MouseLeave += (s, e) => { uzerinde = false; this.Invalidate(); };
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

                Rectangle rect = new Rectangle(1, 1, this.Width - 3, this.Height - 3);
                int radius = 18;

                using GraphicsPath path = YuvarlakYol(rect, radius);

                // Pastel gradyan arka plan
                Color ust = uzerinde ? ControlPaint.Light(RenkUst, 0.25f) : RenkUst;
                Color alt = uzerinde ? ControlPaint.Light(RenkAlt, 0.18f) : RenkAlt;

                using (var brush = new LinearGradientBrush(rect, ust, alt, LinearGradientMode.ForwardDiagonal))
                {
                    e.Graphics.FillPath(brush, path);
                }

                // Üst kısımda hafif beyaz cam yansıma efekti
                Rectangle yansimaRect = new Rectangle(rect.X, rect.Y, rect.Width, rect.Height / 2);
                using (var yansimaBrush = new LinearGradientBrush(
                    yansimaRect,
                    Color.FromArgb(uzerinde ? 115 : 85, Color.White),
                    Color.FromArgb(0, Color.White),
                    LinearGradientMode.Vertical))
                {
                    e.Graphics.SetClip(path);
                    e.Graphics.FillRectangle(yansimaBrush, yansimaRect);
                    e.Graphics.ResetClip();
                }

                // İnce çerçeve
                using (var pen = new Pen(uzerinde ? Color.FromArgb(140, Color.White) : Color.FromArgb(90, Color.White), uzerinde ? 2f : 1.2f))
                {
                    e.Graphics.DrawPath(pen, path);
                }

                // Başlık ve Alt Yazı
                int padX = 28;
                Rectangle textArea = new Rectangle(padX, 0, Math.Max(40, this.Width - padX * 2), this.Height);

                using Font fBaslik = new Font("Segoe UI", 15F, FontStyle.Bold);
                using Font fAlt = new Font("Segoe UI", 10F, FontStyle.Regular);
                using Brush bBaslik = new SolidBrush(Color.FromArgb(15, 23, 42));
                using Brush bAlt = new SolidBrush(Color.FromArgb(51, 65, 85));

                SizeF baslikBoyut = e.Graphics.MeasureString(Baslik, fBaslik, textArea.Width);
                SizeF altBoyut = e.Graphics.MeasureString(AltYazi, fAlt, textArea.Width);

                float toplamYukseklik = baslikBoyut.Height + 6 + altBoyut.Height;
                float baslangicY = (this.Height - toplamYukseklik) / 2f;

                RectangleF rectBaslik = new RectangleF(textArea.X, baslangicY, textArea.Width, baslikBoyut.Height + 4);
                RectangleF rectAlt = new RectangleF(textArea.X, baslangicY + baslikBoyut.Height + 6, textArea.Width, altBoyut.Height + 4);

                e.Graphics.DrawString(Baslik, fBaslik, bBaslik, rectBaslik);
                e.Graphics.DrawString(AltYazi, fAlt, bAlt, rectAlt);
            }

            private GraphicsPath YuvarlakYol(Rectangle r, int radius)
            {
                GraphicsPath path = new GraphicsPath();
                int d = radius * 2;
                path.AddArc(r.X, r.Y, d, d, 180, 90);
                path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
                path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
                path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
                path.CloseFigure();
                return path;
            }
        }
    }
}