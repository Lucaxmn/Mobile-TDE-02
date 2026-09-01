namespace MathGame
{
    public partial class ResultadoPage : ContentPage
    {
        public ResultadoPage(int iAcertos, int iErros, int iPontos, ConfigJogo config)
        {
            InitializeComponent();

            int iTotal = iAcertos + iErros;
            float fAproveitamento = iTotal == 0 ? 0 : ((float)iAcertos / iTotal) * 100;

            lbPontuacao.Text = $"{iPontos} pontos";
            lbAcertos.Text = $"Acertos: {iAcertos}";
            lbErros.Text = $"Erros: {iErros}";
            lbAproveitamento.Text = $"Aproveitamento: {fAproveitamento:0}%";
            lbNivel.Text = $"Nível: {config.NomeNivel}";
            lbOperacoes.Text = $"Operações: {config.NomeOperacoes}";

            imResultado.Source = fAproveitamento >= 50 ? "win.png" : "loose.png";

            if (fAproveitamento >= 90)
            {
                lbClassificacao.Text = "Excelente";
                lbClassificacao.TextColor = Colors.Green;
            }
            else if (fAproveitamento >= 70)
            {
                lbClassificacao.Text = "Muito bom";
                lbClassificacao.TextColor = Colors.Green;
            }
            else if (fAproveitamento >= 50)
            {
                lbClassificacao.Text = "Regular";
                lbClassificacao.TextColor = Colors.Orange;
            }
            else
            {
                lbClassificacao.Text = "Precisa praticar";
                lbClassificacao.TextColor = Colors.Red;
            }
        }

        // O botão físico de voltar do Android também retorna ao menu, em vez
        // de reabrir a partida já encerrada
        protected override bool OnBackButtonPressed()
        {
            Dispatcher.Dispatch(async () => await Navigation.PopToRootAsync());
            return true;
        }

        private async void btVoltar_Clicked(object? sender, EventArgs e)
        {
            await Navigation.PopToRootAsync();
        }
    }
}
