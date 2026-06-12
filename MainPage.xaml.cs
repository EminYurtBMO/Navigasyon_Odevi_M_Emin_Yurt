namespace Navigasyon_Ödevi_M_Emin_Yurt
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private async void btnNavi_Clicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new IkinciSayfa());
        }
    }
}
