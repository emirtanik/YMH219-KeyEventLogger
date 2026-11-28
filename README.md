# YMH219-KeyEventLogger — Key Event Logger (Eğitsel)

Windows Forms'ta klavye olaylarının (`KeyDown`, `KeyUp`, `KeyPress`) nasıl yakalandığını ve işlendiğini gösteren
eğitsel bir uygulama. Uygulama **yalnızca kendi penceresi aktifken** basılan tuşları, zaman bilgisiyle birlikte listeler
ve kullanıcı isterse kayıtları yerel bir `.txt` dosyasına kaydeder.

Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevi olarak hazırlanmıştır.

> **Kapsam ve güvenlik sınırı:** Bu uygulama gerçek bir sistem keylogger'ı **değildir**.
> Global keyboard hook, gizli/arka plan çalışması, Windows ile otomatik başlama, başka uygulamalardan veri toplama
> veya ağ üzerinden gönderim **yoktur**. Tuş olayları Windows tarafından yalnızca odaktaki pencereye gönderilir;
> uygulama da yalnızca `Form.KeyPreview` ile kendi formuna gelen olayları dinler. Kayıt durumu ekranda her zaman açıkça gösterilir.

## Kullanılan Teknolojiler

| Teknoloji | Açıklama |
|---|---|
| C# / .NET 10 (`net10.0-windows`) | Uygulama dili ve çatısı |
| Windows Forms | `KeyPreview`, `KeyDown` / `KeyUp` / `KeyPress` olayları, ListBox, DateTimePicker, SaveFileDialog |
| `System.IO` | `StreamWriter` ile kayıtların `.txt` dosyasına yazılması |

Harici NuGet paketi **kullanılmamıştır**.

## Kurulum ve Çalıştırma

**Gereksinimler:** Windows 10/11, [.NET 10 SDK](https://dotnet.microsoft.com/download), Visual Studio 2026 (".NET masaüstü geliştirme" iş yükü) veya yalnızca .NET SDK.

```
git clone https://github.com/emirtanik/YMH219-KeyEventLogger.git
cd YMH219-KeyEventLogger
dotnet run --project KeyEventLogger
```

Visual Studio ile: `KeyEventLogger.sln` dosyasını açıp `F5` ile çalıştırın.

## Kullanım

1. **▶ Başlat** ile kaydı başlatın — sağ üstteki gösterge kırmızı **● KAYIT AKTİF** olur.
2. Deneme alanına veya pencerenin herhangi bir yerine yazın; her tuş `[tarih saat.ms]  OlayTürü  Tuş` formatında listelenir.
3. **■ Durdur** ile kaydı durdurun, **Temizle** ile listeyi silin, **TXT Olarak Kaydet** ile dosyaya aktarın.
4. İsteğe bağlı olarak `KeyUp` ve `KeyPress` olaylarını da listeye ekleyebilirsiniz.

## Temel Özellikler

- Pencere aktifken basılan tuşun adı ve zamanı (milisaniye hassasiyetinde) **ListBox** üzerinde gösterilir.
- Değiştirici tuşlar birlikte gösterilir (ör. `Shift + D`, `Ctrl + C`).
- **Başlat / Durdur** butonları ve renkli **kayıt durumu göstergesi** (başlık çubuğunda da `●` işareti).
- **Temizle** (onay sorularak).
- **TXT olarak kaydetme** (`StreamWriter`, UTF-8, başlık bilgisiyle). Filtre açıksa yalnızca filtrelenen kayıtlar kaydedilir.
- **İstatistikler:** toplam tuş basımı ve en sık kullanılan 10 tuş.
- **Tarih/saat aralığına göre filtreleme.**
- Pencere odağını kaybettiğinde durum çubuğunda "başka uygulamalardaki tuşlar yakalanmaz" bilgisi gösterilir.
- Dosya yazma hataları yakalanıp kullanıcıya bildirilir.

## Ekran Görüntüleri

**Kayıt aktifken**

![Kayıt aktif](docs/screenshots/ekran1-kayit-aktif.png)

**Kayıt durdurulduğunda (KeyUp olayları da açık)**

![Kayıt durduruldu](docs/screenshots/ekran2-durduruldu.png)

## Proje Yapısı ve Sınıf Tasarımı

```
KeyEventLogger/
├── Models/TusOlayi.cs          # Tek bir tuş olayı: zaman, olay türü (enum), tuş adı, kayıt formatı
├── Services/OlayKaydedici.cs   # List<TusOlayi>, Başlat/Durdur, filtreleme, istatistik, TXT kaydetme
├── AnaForm.cs                  # Olay yakalama ve arayüz mantığı
├── AnaForm.Designer.cs         # Form kontrolleri
└── Program.cs
```

- **`TusOlayi`**: `KeyEventArgs` / `KeyPressEventArgs` verisinden nesne üreten fabrika metotları (`TustanOlustur`, `KarakterdenOlustur`) ve `ToString()` ile kayıt formatı.
- **`OlayKaydedici`**: Kayıt durumunu yönetir; kayıt kapalıyken gelen olayları eklemez. `DurumDegisti` ve `OlayEklendi`
  **olayları (event)** ile formu bilgilendirir.
- **`AnaForm`**: `KeyPreview = true` sayesinde içindeki kontrollere gelen tuşları önce form yakalar.

## Bilinen Sınırlamalar / Geliştirme Notları

- Deneme alanında `Ctrl+A`, `Ctrl+C` gibi TextBox kısayolları kapalıdır; bu kısayollar açık olduğunda TextBox tuşu
  `KeyDown` olayından önce işleyip olayı tükettiği için kayda düşmezdi.
- `Alt` tuş kombinasyonları ve `Tab` gibi gezinme tuşlarının bir kısmı Windows tarafından form olaylarına ulaşmadan işlenebilir.
- Kayıtlar yalnızca bellekte tutulur; kullanıcı kaydetmezse uygulama kapanınca silinir (bilinçli tercih).
- Ekranda en fazla son 5000 olay gösterilir (tüm olaylar bellekte ve kaydetmede yer alır).

## Öğrenci Bilgileri

- **Ad Soyad:** _<Ad Soyad>_
- **Öğrenci No:** _<Öğrenci Numarası>_
