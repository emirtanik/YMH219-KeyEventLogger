namespace KeyEventLogger
{
    partial class AnaForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            pnlUst = new Panel();
            flpButonlar = new FlowLayoutPanel();
            btnBaslat = new Button();
            btnDurdur = new Button();
            btnTemizle = new Button();
            btnKaydet = new Button();
            chkKeyUp = new CheckBox();
            chkKeyPress = new CheckBox();
            lblGosterge = new Label();
            lblBilgi = new Label();
            pnlSag = new Panel();
            grpFiltre = new GroupBox();
            btnFiltreKaldir = new Button();
            btnFiltrele = new Button();
            dtpBitis = new DateTimePicker();
            lblBitis = new Label();
            dtpBaslangic = new DateTimePicker();
            lblBaslangic = new Label();
            grpIstatistik = new GroupBox();
            lstEnSik = new ListBox();
            lblEnSik = new Label();
            lblToplam = new Label();
            pnlOrta = new Panel();
            lstOlaylar = new ListBox();
            lblOlaylar = new Label();
            txtDeneme = new TextBox();
            lblDeneme = new Label();
            statusStrip = new StatusStrip();
            lblDurum = new ToolStripStatusLabel();
            lblSayac = new ToolStripStatusLabel();
            pnlUst.SuspendLayout();
            flpButonlar.SuspendLayout();
            pnlSag.SuspendLayout();
            grpFiltre.SuspendLayout();
            grpIstatistik.SuspendLayout();
            pnlOrta.SuspendLayout();
            statusStrip.SuspendLayout();
            SuspendLayout();
            //
            // pnlUst
            //
            pnlUst.Controls.Add(flpButonlar);
            pnlUst.Controls.Add(lblGosterge);
            pnlUst.Controls.Add(lblBilgi);
            pnlUst.Dock = DockStyle.Top;
            pnlUst.Name = "pnlUst";
            pnlUst.Padding = new Padding(10, 8, 10, 4);
            pnlUst.Size = new Size(1000, 108);
            pnlUst.TabIndex = 0;
            //
            // lblBilgi
            //
            lblBilgi.Dock = DockStyle.Top;
            lblBilgi.ForeColor = Color.FromArgb(90, 90, 90);
            lblBilgi.Name = "lblBilgi";
            lblBilgi.Size = new Size(980, 22);
            lblBilgi.Text = "Eğitsel uygulama: Tuş olayları yalnızca bu pencere aktifken yakalanır. Global hook, arka plan çalışması veya ağ gönderimi yoktur.";
            //
            // lblGosterge
            //
            lblGosterge.Dock = DockStyle.Right;
            lblGosterge.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblGosterge.Name = "lblGosterge";
            lblGosterge.Size = new Size(300, 74);
            lblGosterge.Text = "■ KAYIT DURDURULDU";
            lblGosterge.TextAlign = ContentAlignment.MiddleCenter;
            //
            // flpButonlar
            //
            flpButonlar.Controls.Add(btnBaslat);
            flpButonlar.Controls.Add(btnDurdur);
            flpButonlar.Controls.Add(btnTemizle);
            flpButonlar.Controls.Add(btnKaydet);
            flpButonlar.Controls.Add(chkKeyUp);
            flpButonlar.Controls.Add(chkKeyPress);
            flpButonlar.Dock = DockStyle.Fill;
            flpButonlar.Name = "flpButonlar";
            flpButonlar.Padding = new Padding(0, 10, 0, 0);
            flpButonlar.TabIndex = 0;
            //
            // btnBaslat
            //
            btnBaslat.Name = "btnBaslat";
            btnBaslat.Size = new Size(100, 40);
            btnBaslat.TabIndex = 0;
            btnBaslat.Text = "▶ Başlat";
            btnBaslat.UseVisualStyleBackColor = true;
            btnBaslat.Click += btnBaslat_Click;
            //
            // btnDurdur
            //
            btnDurdur.Name = "btnDurdur";
            btnDurdur.Size = new Size(100, 40);
            btnDurdur.TabIndex = 1;
            btnDurdur.Text = "■ Durdur";
            btnDurdur.UseVisualStyleBackColor = true;
            btnDurdur.Click += btnDurdur_Click;
            //
            // btnTemizle
            //
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(100, 40);
            btnTemizle.TabIndex = 2;
            btnTemizle.Text = "Temizle";
            btnTemizle.UseVisualStyleBackColor = true;
            btnTemizle.Click += btnTemizle_Click;
            //
            // btnKaydet
            //
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(170, 40);
            btnKaydet.TabIndex = 3;
            btnKaydet.Text = "TXT Olarak Kaydet";
            btnKaydet.UseVisualStyleBackColor = true;
            btnKaydet.Click += btnKaydet_Click;
            //
            // chkKeyUp
            //
            chkKeyUp.AutoSize = true;
            chkKeyUp.Margin = new Padding(16, 12, 3, 3);
            chkKeyUp.Name = "chkKeyUp";
            chkKeyUp.TabIndex = 4;
            chkKeyUp.Text = "KeyUp";
            chkKeyUp.UseVisualStyleBackColor = true;
            //
            // chkKeyPress
            //
            chkKeyPress.AutoSize = true;
            chkKeyPress.Margin = new Padding(6, 12, 3, 3);
            chkKeyPress.Name = "chkKeyPress";
            chkKeyPress.TabIndex = 5;
            chkKeyPress.Text = "KeyPress";
            chkKeyPress.UseVisualStyleBackColor = true;
            //
            // pnlSag
            //
            pnlSag.Controls.Add(grpIstatistik);
            pnlSag.Controls.Add(grpFiltre);
            pnlSag.Dock = DockStyle.Right;
            pnlSag.Name = "pnlSag";
            pnlSag.Padding = new Padding(4, 4, 10, 10);
            pnlSag.Size = new Size(300, 500);
            pnlSag.TabIndex = 2;
            //
            // grpFiltre
            //
            grpFiltre.Controls.Add(btnFiltreKaldir);
            grpFiltre.Controls.Add(btnFiltrele);
            grpFiltre.Controls.Add(dtpBitis);
            grpFiltre.Controls.Add(lblBitis);
            grpFiltre.Controls.Add(dtpBaslangic);
            grpFiltre.Controls.Add(lblBaslangic);
            grpFiltre.Dock = DockStyle.Top;
            grpFiltre.Name = "grpFiltre";
            grpFiltre.Size = new Size(286, 190);
            grpFiltre.TabIndex = 0;
            grpFiltre.TabStop = false;
            grpFiltre.Text = "Tarih / Saat Aralığına Göre Filtre";
            //
            // lblBaslangic
            //
            lblBaslangic.AutoSize = true;
            lblBaslangic.Location = new Point(12, 28);
            lblBaslangic.Name = "lblBaslangic";
            lblBaslangic.Text = "Başlangıç:";
            //
            // dtpBaslangic
            //
            dtpBaslangic.CustomFormat = "dd.MM.yyyy HH:mm:ss";
            dtpBaslangic.Format = DateTimePickerFormat.Custom;
            dtpBaslangic.Location = new Point(12, 50);
            dtpBaslangic.Name = "dtpBaslangic";
            dtpBaslangic.ShowUpDown = true;
            dtpBaslangic.Size = new Size(262, 27);
            dtpBaslangic.TabIndex = 0;
            //
            // lblBitis
            //
            lblBitis.AutoSize = true;
            lblBitis.Location = new Point(12, 84);
            lblBitis.Name = "lblBitis";
            lblBitis.Text = "Bitiş:";
            //
            // dtpBitis
            //
            dtpBitis.CustomFormat = "dd.MM.yyyy HH:mm:ss";
            dtpBitis.Format = DateTimePickerFormat.Custom;
            dtpBitis.Location = new Point(12, 106);
            dtpBitis.Name = "dtpBitis";
            dtpBitis.ShowUpDown = true;
            dtpBitis.Size = new Size(262, 27);
            dtpBitis.TabIndex = 1;
            //
            // btnFiltrele
            //
            btnFiltrele.Location = new Point(12, 144);
            btnFiltrele.Name = "btnFiltrele";
            btnFiltrele.Size = new Size(125, 34);
            btnFiltrele.TabIndex = 2;
            btnFiltrele.Text = "Filtrele";
            btnFiltrele.UseVisualStyleBackColor = true;
            btnFiltrele.Click += btnFiltrele_Click;
            //
            // btnFiltreKaldir
            //
            btnFiltreKaldir.Location = new Point(149, 144);
            btnFiltreKaldir.Name = "btnFiltreKaldir";
            btnFiltreKaldir.Size = new Size(125, 34);
            btnFiltreKaldir.TabIndex = 3;
            btnFiltreKaldir.Text = "Filtreyi Kaldır";
            btnFiltreKaldir.UseVisualStyleBackColor = true;
            btnFiltreKaldir.Click += btnFiltreKaldir_Click;
            //
            // grpIstatistik
            //
            grpIstatistik.Controls.Add(lstEnSik);
            grpIstatistik.Controls.Add(lblEnSik);
            grpIstatistik.Controls.Add(lblToplam);
            grpIstatistik.Dock = DockStyle.Fill;
            grpIstatistik.Name = "grpIstatistik";
            grpIstatistik.Padding = new Padding(10, 6, 10, 10);
            grpIstatistik.TabIndex = 1;
            grpIstatistik.TabStop = false;
            grpIstatistik.Text = "İstatistikler";
            //
            // lblToplam
            //
            lblToplam.Dock = DockStyle.Top;
            lblToplam.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblToplam.Name = "lblToplam";
            lblToplam.Size = new Size(266, 30);
            lblToplam.Text = "Toplam tuş basımı: 0";
            //
            // lblEnSik
            //
            lblEnSik.Dock = DockStyle.Top;
            lblEnSik.Name = "lblEnSik";
            lblEnSik.Size = new Size(266, 24);
            lblEnSik.Text = "En sık kullanılan tuşlar:";
            //
            // lstEnSik
            //
            lstEnSik.Dock = DockStyle.Fill;
            lstEnSik.Font = new Font("Consolas", 10F);
            lstEnSik.IntegralHeight = false;
            lstEnSik.Name = "lstEnSik";
            lstEnSik.TabStop = false;
            //
            // pnlOrta
            //
            pnlOrta.Controls.Add(lstOlaylar);
            pnlOrta.Controls.Add(lblOlaylar);
            pnlOrta.Controls.Add(txtDeneme);
            pnlOrta.Controls.Add(lblDeneme);
            pnlOrta.Dock = DockStyle.Fill;
            pnlOrta.Name = "pnlOrta";
            pnlOrta.Padding = new Padding(10, 4, 6, 10);
            pnlOrta.TabIndex = 1;
            //
            // lblDeneme
            //
            lblDeneme.Dock = DockStyle.Top;
            lblDeneme.Name = "lblDeneme";
            lblDeneme.Size = new Size(684, 24);
            lblDeneme.Text = "Deneme alanı (buraya yazabilirsiniz):";
            //
            // txtDeneme
            //
            txtDeneme.Dock = DockStyle.Top;
            txtDeneme.Font = new Font("Segoe UI", 11F);
            txtDeneme.Multiline = true;
            txtDeneme.Name = "txtDeneme";
            txtDeneme.ScrollBars = ScrollBars.Vertical;
            // TextBox kısayolları (Ctrl+A, Ctrl+C...) KeyDown olayından önce işlenip olayı yuttuğu için kapatıldı
            txtDeneme.ShortcutsEnabled = false;
            txtDeneme.Size = new Size(684, 70);
            txtDeneme.TabIndex = 0;
            //
            // lblOlaylar
            //
            lblOlaylar.Dock = DockStyle.Top;
            lblOlaylar.Name = "lblOlaylar";
            lblOlaylar.Padding = new Padding(0, 8, 0, 0);
            lblOlaylar.Size = new Size(684, 32);
            lblOlaylar.Text = "Yakalanan olaylar:";
            //
            // lstOlaylar
            //
            lstOlaylar.Dock = DockStyle.Fill;
            lstOlaylar.Font = new Font("Consolas", 10.5F);
            lstOlaylar.HorizontalScrollbar = true;
            lstOlaylar.IntegralHeight = false;
            lstOlaylar.Name = "lstOlaylar";
            lstOlaylar.TabIndex = 1;
            //
            // statusStrip
            //
            statusStrip.Items.AddRange(new ToolStripItem[] { lblDurum, lblSayac });
            statusStrip.Name = "statusStrip";
            statusStrip.TabIndex = 3;
            //
            // lblDurum
            //
            lblDurum.Name = "lblDurum";
            lblDurum.Spring = true;
            lblDurum.Text = "Hazır. Kaydı başlatmak için Başlat'a basın.";
            lblDurum.TextAlign = ContentAlignment.MiddleLeft;
            //
            // lblSayac
            //
            lblSayac.Name = "lblSayac";
            lblSayac.Text = "0 olay";
            //
            // AnaForm
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 640);
            Controls.Add(pnlOrta);
            Controls.Add(pnlSag);
            Controls.Add(pnlUst);
            Controls.Add(statusStrip);
            KeyPreview = true;
            MinimumSize = new Size(900, 520);
            Name = "AnaForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Key Event Logger (Eğitsel) — YMH219";
            Activated += AnaForm_Activated;
            Deactivate += AnaForm_Deactivate;
            KeyDown += AnaForm_KeyDown;
            KeyPress += AnaForm_KeyPress;
            KeyUp += AnaForm_KeyUp;
            Load += AnaForm_Load;
            pnlUst.ResumeLayout(false);
            flpButonlar.ResumeLayout(false);
            flpButonlar.PerformLayout();
            pnlSag.ResumeLayout(false);
            grpFiltre.ResumeLayout(false);
            grpFiltre.PerformLayout();
            grpIstatistik.ResumeLayout(false);
            pnlOrta.ResumeLayout(false);
            pnlOrta.PerformLayout();
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlUst;
        private FlowLayoutPanel flpButonlar;
        private Button btnBaslat;
        private Button btnDurdur;
        private Button btnTemizle;
        private Button btnKaydet;
        private CheckBox chkKeyUp;
        private CheckBox chkKeyPress;
        private Label lblGosterge;
        private Label lblBilgi;
        private Panel pnlSag;
        private GroupBox grpFiltre;
        private Button btnFiltreKaldir;
        private Button btnFiltrele;
        private DateTimePicker dtpBitis;
        private Label lblBitis;
        private DateTimePicker dtpBaslangic;
        private Label lblBaslangic;
        private GroupBox grpIstatistik;
        private ListBox lstEnSik;
        private Label lblEnSik;
        private Label lblToplam;
        private Panel pnlOrta;
        private ListBox lstOlaylar;
        private Label lblOlaylar;
        private TextBox txtDeneme;
        private Label lblDeneme;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel lblDurum;
        private ToolStripStatusLabel lblSayac;
    }
}
