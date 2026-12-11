namespace odev2_gorselproglama;

public partial class Kredi_Hesaplama : ContentPage
{
	public Kredi_Hesaplama()
	{
		InitializeComponent();
	}
    private void VadeSlider_ValueChanged(object sender, ValueChangedEventArgs e)
    {
        int vade = (int)e.NewValue;
        VadeLabel.Text = "Vade: " + vade + " Ay";
    }

    private void Hesapla_Clicked(object sender, EventArgs e)
    {
        if (KrediTuruPicker.SelectedIndex == -1 ||
            string.IsNullOrWhiteSpace(KrediTutariEntry.Text) ||
            string.IsNullOrWhiteSpace(FaizOraniEntry.Text))
        {
            DisplayAlert("Uyarı", "Lütfen bütün alanları doldurunuz.", "Tamam");
            return;
        }

        if (!double.TryParse(KrediTutariEntry.Text, out double tutar) ||
            !double.TryParse(FaizOraniEntry.Text, out double faiz) ||
            tutar <= 0 || faiz < 0)
        {
            DisplayAlert("Hata", "Geçerli tutar ve faiz giriniz.", "Tamam");
            return;
        }

        int vade = (int)VadeSlider.Value;

        double aylikFaiz = faiz / 12 / 100;

        double taksit;

        if (aylikFaiz == 0)
        {
            taksit = tutar / vade;
        }
        else
        {
            taksit = tutar * aylikFaiz /
                     (1 - Math.Pow(1 + aylikFaiz, -vade));
        }

        double toplam = taksit * vade;

        SonucLabel.Text =
            "Kredi Türü: " + KrediTuruPicker.SelectedItem +
            "\nAylık Taksit: " + taksit.ToString("N2") + " TL" +
            "\nToplam Ödeme: " + toplam.ToString("N2") + " TL";
    }
}
