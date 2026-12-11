namespace odev2_gorselproglama;

public partial class Vkindeksi : ContentPage
{
	public Vkindeksi()
	{
		InitializeComponent();
        VKIHesapla();
    }
    private void Slider_Degisti(object sender, ValueChangedEventArgs e)
    {
        KiloLabel.Text = "Kilo: " + KiloSlider.Value.ToString("F0") + " kg";

        BoyLabel.Text = "Boy: " + BoySlider.Value.ToString("F0") + " cm";

        VKIHesapla();
    }

    private void VKIHesapla()
    {
        double kilo = KiloSlider.Value;

        double boy = BoySlider.Value / 100;

        double vki = kilo / (boy * boy);

        SonucLabel.Text = vki.ToString("F2");
    }
}