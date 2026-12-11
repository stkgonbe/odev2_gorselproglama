namespace odev2_gorselproglama;

public partial class RenkSecici : ContentPage
{
	public RenkSecici()
	{
		InitializeComponent();
        Renk_Degisti(this, null);
    }
    private void Renk_Degisti(object sender, ValueChangedEventArgs e)
    {
        int kirmizi = (int)RedSlider.Value;
        int yesil = (int)GreenSlider.Value;
        int mavi = (int)BlueSlider.Value;

        RedLabel.Text = "Kırmızı: " + kirmizi;
        GreenLabel.Text = "Yeşil: " + yesil;
        BlueLabel.Text = "Mavi: " + mavi;

        string renk_kodu = $"#{kirmizi:X2}{yesil:X2}{mavi:X2}";

        RenkKoduLabel.Text = renk_kodu;

        BackgroundColor = Color.FromRgb(kirmizi, yesil, mavi);
    }

    private async void Kopyala_Clicked(object sender, EventArgs e)
    {
        string renk_kodu = RenkKoduLabel.Text;

        await Clipboard.SetTextAsync(renk_kodu);

        await DisplayAlert("Kopyalandı", $"{renk_kodu}", "OK");
    }

    private void Rastgele_Clicked(object sender, EventArgs e)
    {
        Random rastgele = new Random();

        RedSlider.Value = rastgele.Next(0, 256);
        GreenSlider.Value = rastgele.Next(0, 256);
        BlueSlider.Value = rastgele.Next(0, 256);
    }
}