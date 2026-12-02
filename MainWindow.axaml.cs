using System.Globalization;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;

namespace TatliHesapMakinesi;

public partial class MainWindow : Window
{
    private double _ilkSayi;
    private string _seciliIslem = string.Empty;
    private bool _yeniSayiGirilecek = true;
    private bool _sonucGosterildi;

    private const int MaksimumKarakter = 14;

    public MainWindow()
    {
        InitializeComponent();
    }

    private void SayiButonu_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is Button { Content: string rakam })
            RakamEkle(rakam);
    }

    private void NoktaButonu_Click(object? sender, RoutedEventArgs e) => NoktaEkle();

    private void IslemButonu_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is Button { Tag: string islem })
            IslemSec(islem);
    }

    private void EsittirButonu_Click(object? sender, RoutedEventArgs e) => SonucuHesapla();

    private void TemizleButonu_Click(object? sender, RoutedEventArgs e) => Sifirla();

    private void SilButonu_Click(object? sender, RoutedEventArgs e) => SonKarakteriSil();

    private void RakamEkle(string rakam)
    {
        UyariKutusu.IsVisible = false;

        if (_sonucGosterildi)
        {
            TxtIslemGecmisi.Text = "🌸";
            _sonucGosterildi = false;
        }

        string mevcut = TxtEkran.Text ?? "0";

        if (_yeniSayiGirilecek || mevcut == "0")
        {
            TxtEkran.Text = rakam;
            _yeniSayiGirilecek = false;
        }
        else if (mevcut.Length < MaksimumKarakter)
        {
            TxtEkran.Text = mevcut + rakam;
        }

        YaziBoyutunuAyarla();
    }

    private void NoktaEkle()
    {
        UyariKutusu.IsVisible = false;

        if (_sonucGosterildi)
        {
            TxtIslemGecmisi.Text = "🌸";
            _sonucGosterildi = false;
        }

        string mevcut = TxtEkran.Text ?? "0";

        if (_yeniSayiGirilecek)
        {
            TxtEkran.Text = "0.";
            _yeniSayiGirilecek = false;
        }
        else if (!mevcut.Contains('.'))
        {
            TxtEkran.Text = mevcut + ".";
        }

        YaziBoyutunuAyarla();
    }

    private void IslemSec(string yeniIslem)
    {
        UyariKutusu.IsVisible = false;

        if (!string.IsNullOrEmpty(_seciliIslem) && !_yeniSayiGirilecek && !SonucuHesapla(true))
            return;

        double.TryParse(TxtEkran.Text, NumberStyles.Float, CultureInfo.InvariantCulture, out _ilkSayi);
        _seciliIslem = yeniIslem;
        _yeniSayiGirilecek = true;
        _sonucGosterildi = false;

        TxtIslemGecmisi.Text = $"{Bicimlendir(_ilkSayi)} {Sembol(_seciliIslem)}";
    }

    private bool SonucuHesapla(bool devamEdenIslem = false)
    {
        if (string.IsNullOrEmpty(_seciliIslem))
            return true;

        if (!double.TryParse(TxtEkran.Text, NumberStyles.Float, CultureInfo.InvariantCulture, out double ikinciSayi))
            return false;

        if (_seciliIslem == "/" && ikinciSayi == 0)
        {
            Sifirla();
            UyariGoster("🌸 Ups! Bir sayıyı sıfıra bölemezsin tatlım, başka sayı dene 🌷");
            return false;
        }

        double sonuc = _seciliIslem switch
        {
            "+" => _ilkSayi + ikinciSayi,
            "-" => _ilkSayi - ikinciSayi,
            "*" => _ilkSayi * ikinciSayi,
            "/" => _ilkSayi / ikinciSayi,
            _ => 0
        };

        if (double.IsInfinity(sonuc) || double.IsNaN(sonuc))
        {
            Sifirla();
            UyariGoster("🌸 Bu sayı ekrana sığmayacak kadar kocaman oldu, yeniden deneyelim!");
            return false;
        }

        if (!devamEdenIslem)
        {
            TxtIslemGecmisi.Text = $"{Bicimlendir(_ilkSayi)} {Sembol(_seciliIslem)} {Bicimlendir(ikinciSayi)} =";
            _seciliIslem = string.Empty;
            _sonucGosterildi = true;
        }

        TxtEkran.Text = Bicimlendir(sonuc);
        _ilkSayi = sonuc;
        _yeniSayiGirilecek = true;
        YaziBoyutunuAyarla();
        return true;
    }

    private void Sifirla()
    {
        _ilkSayi = 0;
        _seciliIslem = string.Empty;
        _yeniSayiGirilecek = true;
        _sonucGosterildi = false;
        TxtEkran.Text = "0";
        TxtIslemGecmisi.Text = "🌸";
        UyariKutusu.IsVisible = false;
        YaziBoyutunuAyarla();
    }

    private void SonKarakteriSil()
    {
        UyariKutusu.IsVisible = false;

        if (_sonucGosterildi)
        {
            Sifirla();
            return;
        }

        if (_yeniSayiGirilecek)
            return;

        string mevcut = TxtEkran.Text ?? "0";

        if (mevcut.Length <= 1 || (mevcut.Length == 2 && mevcut.StartsWith('-')))
        {
            TxtEkran.Text = "0";
            _yeniSayiGirilecek = true;
        }
        else
        {
            TxtEkran.Text = mevcut[..^1];
        }

        YaziBoyutunuAyarla();
    }

    protected override void OnTextInput(TextInputEventArgs e)
    {
        base.OnTextInput(e);
        if (e.Text is not [var ch]) return;

        if (char.IsDigit(ch)) RakamEkle(ch.ToString());
        else if (ch is '.' or ',') NoktaEkle();
        else if (ch is '+' or '-' or '*' or '/') IslemSec(ch.ToString());
        else if (ch == '=') SonucuHesapla();
        else if (ch is 'c' or 'C') Sifirla();
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (e.Key is Key.Enter or Key.Return) { SonucuHesapla(); e.Handled = true; }
        else if (e.Key == Key.Back) { SonKarakteriSil(); e.Handled = true; }
        else if (e.Key == Key.Escape) { Sifirla(); e.Handled = true; }
        else base.OnKeyDown(e);
    }

    private void UyariGoster(string mesaj)
    {
        TxtUyari.Text = mesaj;
        UyariKutusu.IsVisible = true;
    }

    private void YaziBoyutunuAyarla()
    {
        TxtEkran.FontSize = (TxtEkran.Text ?? "0").Length switch
        {
            <= 9 => 36,
            <= 12 => 28,
            _ => 22
        };
    }

    private static string Bicimlendir(double sayi) =>
        sayi == 0 ? "0" : sayi.ToString("G12", CultureInfo.InvariantCulture);

    private static string Sembol(string islem) => islem switch
    {
        "*" => "×",
        "/" => "÷",
        _ => islem
    };
}
