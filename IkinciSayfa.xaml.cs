namespace Navigasyon_Ödevi_M_Emin_Yurt;

public partial class IkinciSayfa : ContentPage
{
    public IkinciSayfa()
    {
        InitializeComponent();
    }

    private async void btnGeri_Clicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}
