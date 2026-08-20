namespace MathGame
{
    public partial class MenuPage : ContentPage
    {
        public MenuPage()
        {
            InitializeComponent();
        }

        private async void btDistancia_Clicked(object? sender, EventArgs e)
        {
            await Navigation.PushAsync(new DistanciaPage());
        }

        private async void btBhaskara_Clicked(object? sender, EventArgs e)
        {
            await Navigation.PushAsync(new BhaskaraPage());
        }

        private async void btJogo_Clicked(object? sender, EventArgs e)
        {
            await Navigation.PushAsync(new ConfigPage());
        }
    }
}
