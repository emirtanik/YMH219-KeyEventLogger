using KeyEventLogger.Models;
using KeyEventLogger.Services;

namespace KeyEventLogger
{
    /// <summary>
    /// Ana pencere. Form.KeyPreview = true olduğu için formun içindeki kontrollere gelen tuş olayları
    /// önce formun KeyDown/KeyUp/KeyPress olaylarına düşer. Pencere aktif değilken Windows bu olayları
    /// forma göndermez; yani uygulama yalnızca kendi penceresindeki tuşları görür.
    /// </summary>
    public partial class AnaForm : Form
    {
        private const int MaksimumGosterilenOlay = 5000;

        private readonly OlayKaydedici _kaydedici = new();
        private bool _filtreAktif;

        public AnaForm()
        {
            InitializeComponent();
            _kaydedici.DurumDegisti += (s, e) => GostergeyiGuncelle();
            _kaydedici.OlayEklendi += Kaydedici_OlayEklendi;
        }

        // ---------------------------------------------------------------
        // Form olayları
        // ---------------------------------------------------------------

        private void AnaForm_Load(object? sender, EventArgs e)
        {
            dtpBaslangic.Value = DateTime.Now.AddMinutes(-10);
            dtpBitis.Value = DateTime.Now.AddMinutes(10);
            GostergeyiGuncelle();
            IstatistikleriGuncelle();
        }

        private void AnaForm_Activated(object? sender, EventArgs e)
        {
            if (_kaydedici.KayitAktif) DurumYaz("Pencere aktif — tuş olayları yakalanıyor.");
        }

        private void AnaForm_Deactivate(object? sender, EventArgs e)
        {
            if (_kaydedici.KayitAktif)
                DurumYaz("Pencere aktif değil — başka uygulamalardaki tuşlar yakalanmaz.");
        }

        private void AnaForm_KeyDown(object? sender, KeyEventArgs e)
        {
            _kaydedici.Ekle(TusOlayi.TustanOlustur(OlayTuru.KeyDown, e, DateTime.Now));
        }

        private void AnaForm_KeyUp(object? sender, KeyEventArgs e)
        {
            if (chkKeyUp.Checked)
                _kaydedici.Ekle(TusOlayi.TustanOlustur(OlayTuru.KeyUp, e, DateTime.Now));
        }

        private void AnaForm_KeyPress(object? sender, KeyPressEventArgs e)
        {
            if (chkKeyPress.Checked)
                _kaydedici.Ekle(TusOlayi.KarakterdenOlustur(e.KeyChar, DateTime.Now));
        }

        private void Kaydedici_OlayEklendi(object? sender, TusOlayi olay)
        {
            // Filtre açıkken liste filtrelenmiş sonucu gösterir; yeni olaylar yalnızca istatistiğe yansır
            if (!_filtreAktif)
            {
                lstOlaylar.Items.Add(olay);
                if (lstOlaylar.Items.Count > MaksimumGosterilenOlay)
                    lstOlaylar.Items.RemoveAt(0);
                lstOlaylar.TopIndex = lstOlaylar.Items.Count - 1;
            }
            IstatistikleriGuncelle();
        }

        // ---------------------------------------------------------------
        // Butonlar
        // ---------------------------------------------------------------

        private void btnBaslat_Click(object? sender, EventArgs e)
        {
            _kaydedici.Baslat();
            DurumYaz("Kayıt başladı. Deneme alanına veya pencerenin herhangi bir yerine yazabilirsiniz.");
            txtDeneme.Focus();
        }

        private void btnDurdur_Click(object? sender, EventArgs e)
        {
            _kaydedici.Durdur();
            DurumYaz("Kayıt durduruldu.");
            txtDeneme.Focus();
        }

        private void btnTemizle_Click(object? sender, EventArgs e)
        {
            if (_kaydedici.Olaylar.Count == 0)
            {
                DurumYaz("Temizlenecek kayıt yok.");
                return;
            }
            var cevap = MessageBox.Show($"{_kaydedici.Olaylar.Count} olay kaydı silinsin mi?", "Temizle",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (cevap != DialogResult.Yes) return;

            _kaydedici.Temizle();
            _filtreAktif = false;
            lstOlaylar.Items.Clear();
            txtDeneme.Clear();
            IstatistikleriGuncelle();
            DurumYaz("Kayıtlar temizlendi.");
            txtDeneme.Focus();
        }

        private void btnKaydet_Click(object? sender, EventArgs e)
        {
            // Filtre açıksa ekranda görünen (filtrelenmiş) kayıtlar, değilse tüm kayıtlar kaydedilir
            var kaydedilecek = lstOlaylar.Items.Cast<TusOlayi>().ToList();
            if (!_filtreAktif) kaydedilecek = _kaydedici.Olaylar.ToList();

            if (kaydedilecek.Count == 0)
            {
                MessageBox.Show("Kaydedilecek olay yok.", "Kaydet", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var dialog = new SaveFileDialog
            {
                Title = "Kayıtları TXT olarak kaydet",
                Filter = "Metin dosyası (*.txt)|*.txt",
                FileName = $"tus_kayitlari_{DateTime.Now:yyyyMMdd_HHmmss}.txt"
            };
            if (dialog.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                OlayKaydedici.TxtKaydet(dialog.FileName, kaydedilecek);
                DurumYaz($"{kaydedilecek.Count} olay kaydedildi: {dialog.FileName}");
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                MessageBox.Show("Dosya kaydedilemedi.\n\nAyrıntı: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                DurumYaz("Kaydetme başarısız.");
            }
        }

        private void btnFiltrele_Click(object? sender, EventArgs e)
        {
            try
            {
                var sonuc = _kaydedici.Filtrele(dtpBaslangic.Value, dtpBitis.Value);
                _filtreAktif = true;
                ListeyiDoldur(sonuc);
                DurumYaz($"Filtre uygulandı: {sonuc.Count} olay ({dtpBaslangic.Value:HH:mm:ss} – {dtpBitis.Value:HH:mm:ss}).");
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Geçersiz Aralık", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnFiltreKaldir_Click(object? sender, EventArgs e)
        {
            _filtreAktif = false;
            ListeyiDoldur(_kaydedici.Olaylar);
            DurumYaz("Filtre kaldırıldı, tüm olaylar gösteriliyor.");
        }

        // ---------------------------------------------------------------
        // Yardımcılar
        // ---------------------------------------------------------------

        private void ListeyiDoldur(IEnumerable<TusOlayi> olaylar)
        {
            lstOlaylar.BeginUpdate();
            lstOlaylar.Items.Clear();
            foreach (var olay in olaylar.TakeLast(MaksimumGosterilenOlay))
                lstOlaylar.Items.Add(olay);
            lstOlaylar.EndUpdate();
            if (lstOlaylar.Items.Count > 0)
                lstOlaylar.TopIndex = lstOlaylar.Items.Count - 1;
            SayaciGuncelle();
        }

        private void GostergeyiGuncelle()
        {
            bool aktif = _kaydedici.KayitAktif;
            lblGosterge.Text = aktif ? "● KAYIT AKTİF" : "■ KAYIT DURDURULDU";
            lblGosterge.ForeColor = Color.White;
            lblGosterge.BackColor = aktif ? Color.FromArgb(200, 40, 40) : Color.FromArgb(110, 110, 110);
            btnBaslat.Enabled = !aktif;
            btnDurdur.Enabled = aktif;
            Text = (aktif ? "● " : "") + "Key Event Logger (Eğitsel) — YMH219";
        }

        private void IstatistikleriGuncelle()
        {
            lblToplam.Text = $"Toplam tuş basımı: {_kaydedici.ToplamTusBasimi}";
            lstEnSik.BeginUpdate();
            lstEnSik.Items.Clear();
            int sira = 1;
            foreach (var (tus, adet) in _kaydedici.EnSikTuslar(10))
                lstEnSik.Items.Add($"{sira++,2}. {tus,-14} {adet,5}");
            lstEnSik.EndUpdate();
            SayaciGuncelle();
        }

        private void SayaciGuncelle()
        {
            lblSayac.Text = _filtreAktif
                ? $"{lstOlaylar.Items.Count} / {_kaydedici.Olaylar.Count} olay (filtreli)"
                : $"{_kaydedici.Olaylar.Count} olay";
        }

        private void DurumYaz(string mesaj)
        {
            lblDurum.Text = $"[{DateTime.Now:HH:mm:ss}] {mesaj}";
        }
    }
}
