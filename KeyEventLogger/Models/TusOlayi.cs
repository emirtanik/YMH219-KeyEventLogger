namespace KeyEventLogger.Models
{
    public enum OlayTuru
    {
        KeyDown,
        KeyUp,
        KeyPress
    }

    /// <summary>
    /// Yakalanan tek bir klavye olayını (tuş adı, olay türü, zaman) temsil eder.
    /// </summary>
    public class TusOlayi
    {
        public DateTime Zaman { get; }
        public OlayTuru Tur { get; }

        /// <summary>Tuşun okunabilir adı (ör. "A", "Enter", "Ctrl + C").</summary>
        public string TusAdi { get; }

        /// <summary>İstatistikler için değiştirici tuşlar hariç ana tuş adı.</summary>
        public string AnaTus { get; }

        public TusOlayi(DateTime zaman, OlayTuru tur, string tusAdi, string anaTus)
        {
            Zaman = zaman;
            Tur = tur;
            TusAdi = tusAdi;
            AnaTus = anaTus;
        }

        /// <summary>KeyDown/KeyUp olayından TusOlayi oluşturur.</summary>
        public static TusOlayi TustanOlustur(OlayTuru tur, KeyEventArgs e, DateTime zaman)
        {
            string ana = TusAdiniBul(e.KeyCode);
            var parcalar = new List<string>();
            if (e.Control && e.KeyCode is not (Keys.ControlKey or Keys.LControlKey or Keys.RControlKey)) parcalar.Add("Ctrl");
            if (e.Alt && e.KeyCode is not (Keys.Menu or Keys.LMenu or Keys.RMenu)) parcalar.Add("Alt");
            if (e.Shift && e.KeyCode is not (Keys.ShiftKey or Keys.LShiftKey or Keys.RShiftKey)) parcalar.Add("Shift");
            parcalar.Add(ana);
            return new TusOlayi(zaman, tur, string.Join(" + ", parcalar), ana);
        }

        /// <summary>KeyPress olayından (üretilen karakter) TusOlayi oluşturur.</summary>
        public static TusOlayi KarakterdenOlustur(char karakter, DateTime zaman)
        {
            string ad = char.IsControl(karakter) ? $"(kontrol karakteri {(int)karakter})" : $"'{karakter}'";
            return new TusOlayi(zaman, OlayTuru.KeyPress, ad, ad);
        }

        private static string TusAdiniBul(Keys tus)
        {
            return tus switch
            {
                Keys.Space => "Boşluk",
                Keys.Return => "Enter",
                Keys.Back => "Backspace",
                Keys.ControlKey or Keys.LControlKey or Keys.RControlKey => "Ctrl",
                Keys.ShiftKey or Keys.LShiftKey or Keys.RShiftKey => "Shift",
                Keys.Menu or Keys.LMenu or Keys.RMenu => "Alt",
                Keys.Capital => "CapsLock",
                Keys.Escape => "Esc",
                Keys.Up => "Yukarı Ok",
                Keys.Down => "Aşağı Ok",
                Keys.Left => "Sol Ok",
                Keys.Right => "Sağ Ok",
                >= Keys.D0 and <= Keys.D9 => ((int)(tus - Keys.D0)).ToString(),
                >= Keys.NumPad0 and <= Keys.NumPad9 => "Num " + (int)(tus - Keys.NumPad0),
                Keys.OemPeriod => ".",
                Keys.Oemcomma => ",",
                Keys.OemMinus => "-",
                Keys.Oemplus => "+",
                _ => tus.ToString()
            };
        }

        /// <summary>Dosyaya ve listeye yazılan kayıt formatı.</summary>
        public override string ToString()
        {
            return $"[{Zaman:dd.MM.yyyy HH:mm:ss.fff}]  {Tur,-8}  {TusAdi}";
        }
    }
}
