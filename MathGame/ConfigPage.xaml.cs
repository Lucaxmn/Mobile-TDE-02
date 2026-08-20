namespace MathGame
{
    public partial class ConfigPage : ContentPage
    {
        public ConfigPage()
        {
            InitializeComponent();
        }

        private async void btIniciar_Clicked(object? sender, EventArgs e)
        {
            ConfigJogo config = new ConfigJogo();

            if (ckAdicao.IsChecked) config.Operacoes.Add(1);
            if (ckSubtracao.IsChecked) config.Operacoes.Add(2);
            if (ckMultiplicacao.IsChecked) config.Operacoes.Add(3);
            if (ckDivisao.IsChecked) config.Operacoes.Add(4);

            if (config.Operacoes.Count == 0)
            {
                await DisplayAlertAsync("ERRO", "Selecione ao menos uma operação!", "OK");
                return;
            }

            if (rbMedio.IsChecked)
            {
                config.Dificuldade = Nivel.Medio;
            }
            else if (rbDificil.IsChecked)
            {
                config.Dificuldade = Nivel.Dificil;
            }
            else
            {
                config.Dificuldade = Nivel.Facil;
            }

            await Navigation.PushAsync(new MainPage(config));
        }
    }
}
