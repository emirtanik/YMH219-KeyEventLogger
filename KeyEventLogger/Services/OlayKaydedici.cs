using System.Text;
using KeyEventLogger.Models;

namespace KeyEventLogger.Services
{
    /// <summary>
    /// Tuş olaylarını bellekte tutar; kayıt durumunu, filtrelemeyi, istatistikleri ve
    /// .txt dosyasına kaydetmeyi yönetir. Yalnızca formun kendisine iletilen olaylarla çalışır.
    /// </summary>
    public class OlayKaydedici
    {
        private readonly List<TusOlayi> _olaylar = new();

        public bool KayitAktif { get; private set; }
        public DateTime? KayitBaslangici { get; private set; }
        public IReadOnlyList<TusOlayi> Olaylar => _olaylar;

        /// <summary>Kayıt durumu değiştiğinde tetiklenir (arayüz göstergesi için).</summary>
        public event EventHandler? DurumDegisti;

        /// <summary>Yeni bir olay eklendiğinde tetiklenir.</summary>
        public event EventHandler<TusOlayi>? OlayEklendi;

        public void Baslat()
        {
            if (KayitAktif) return;
            KayitAktif = true;
            KayitBaslangici = DateTime.Now;
            DurumDegisti?.Invoke(this, EventArgs.Empty);
        }

        public void Durdur()
        {
            if (!KayitAktif) return;
            KayitAktif = false;
            DurumDegisti?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>Kayıt aktifse olayı ekler. Eklendiyse true döner.</summary>
        public bool Ekle(TusOlayi olay)
        {
            if (!KayitAktif) return false;
            _olaylar.Add(olay);
            OlayEklendi?.Invoke(this, olay);
            return true;
        }

        public void Temizle() => _olaylar.Clear();

        /// <summary>Belirtilen tarih/saat aralığındaki olayları döndürür.</summary>
        public List<TusOlayi> Filtrele(DateTime baslangic, DateTime bitis)
        {
            if (bitis < baslangic)
                throw new ArgumentException("Bitiş zamanı başlangıç zamanından önce olamaz.");
            return _olaylar.Where(o => o.Zaman >= baslangic && o.Zaman <= bitis).ToList();
        }

        /// <summary>KeyDown olaylarının toplam sayısı (basılan tuş sayısı).</summary>
        public int ToplamTusBasimi => _olaylar.Count(o => o.Tur == OlayTuru.KeyDown);

        /// <summary>En sık basılan tuşlar (KeyDown olaylarına göre).</summary>
        public List<(string Tus, int Adet)> EnSikTuslar(int adet)
        {
            return _olaylar.Where(o => o.Tur == OlayTuru.KeyDown)
                           .GroupBy(o => o.AnaTus)
                           .Select(g => (Tus: g.Key, Adet: g.Count()))
                           .OrderByDescending(x => x.Adet)
                           .ThenBy(x => x.Tus)
                           .Take(adet)
                           .ToList();
        }

        /// <summary>Verilen olayları başlık bilgisiyle birlikte .txt dosyasına yazar.</summary>
        public static void TxtKaydet(string dosyaYolu, IEnumerable<TusOlayi> olaylar)
        {
            using var yazici = new StreamWriter(dosyaYolu, false, Encoding.UTF8);
            var liste = olaylar.ToList();
            yazici.WriteLine("YMH219 Key Event Logger — Olay Kaydı");
            yazici.WriteLine($"Oluşturulma: {DateTime.Now:dd.MM.yyyy HH:mm:ss}");
            yazici.WriteLine($"Olay sayısı: {liste.Count}");
            yazici.WriteLine(new string('-', 60));
            foreach (var olay in liste)
                yazici.WriteLine(olay.ToString());
        }
    }
}
