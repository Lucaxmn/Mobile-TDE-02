namespace MathGame
{
    public partial class MainPage : ContentPage
    {
        const int TOTAL_QUESTOES = 10;
        const int SEGUNDOS_POR_QUESTAO = 30;

        int iLB1 = 0;
        int iLB2 = 0;
        int iLB3 = 0;

        float fR = 0.0f;
        int iAcertouCount = 0;
        int iErrouCount = 0;

        int iQuestaoAtual = 0;
        int iPontos = 0;
        int iTempoRestante = 0;
        bool bRespondendo = false;
        bool bPartidaEncerrada = false;

        readonly ConfigJogo config;
        readonly IDispatcherTimer cronometro;

        Random rand = new Random();

        public MainPage(ConfigJogo config)
        {
            InitializeComponent();

            this.config = config;

            cronometro = Dispatcher.CreateTimer();
            cronometro.Interval = TimeSpan.FromSeconds(1);
            cronometro.Tick += Cronometro_Tick;

            GerarJogo();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();

            // Se o usuário voltar da tela de resultado, a partida já terminou e
            // esta tela ficaria congelada. Neste caso, retorna ao menu inicial.
            if (bPartidaEncerrada)
            {
                Dispatcher.Dispatch(async () => await Navigation.PopToRootAsync());
            }
        }

        protected override void OnDisappearing()
        {
            base.OnDisappearing();
            cronometro.Stop();
        }

        private async void btOK_Clicked(object? sender, EventArgs e)
        {
            if (!bRespondendo)
            {
                return;
            }

            float fResult = 0.0f;

            if (!float.TryParse(txR.Text, out fResult))
            {
                await DisplayAlertAsync("ERRO", "Digite um número válido!", "OK");
                return;
            }

            cronometro.Stop();
            bRespondendo = false;

            // Se o usuário acertou a resposta...
            if (fResult == fR)
            {
                // Incrementa o contador de acertos
                iAcertouCount++;
                lbAcertou.Text = $"Acertos: {iAcertouCount}";
                imR.Source = "win.png";

                // A pontuação soma os pontos do nível mais um bônus pelo
                // tempo que sobrou no cronômetro
                iPontos += config.PontosBase + (iTempoRestante * 2);
                lbPontos.Text = $"{iPontos} pontos";
            }
            // Se o usuário errou a resposta...
            else
            {
                iErrouCount++;
                lbErrou.Text = $"Erros: {iErrouCount}";
                imR.Source = "loose.png";
            }

            await FinalizarQuestao();
        }

        private async void Cronometro_Tick(object? sender, EventArgs e)
        {
            iTempoRestante--;
            AtualizarTempo();

            if (iTempoRestante <= 0)
            {
                cronometro.Stop();
                bRespondendo = false;

                iErrouCount++;
                lbErrou.Text = $"Erros: {iErrouCount}";
                imR.Source = "loose.png";

                await DisplayAlertAsync("TEMPO ESGOTADO", $"A resposta certa era {fR}.", "OK");
                await FinalizarQuestao();
            }
        }

        private async Task FinalizarQuestao()
        {
            pbProgresso.Progress = (double)iQuestaoAtual / TOTAL_QUESTOES;

            // Aguarda 2 segundos para o usuário visualizar o
            // resultado
            await Task.Delay(2000);
            imR.Source = "question.png";

            if (iQuestaoAtual >= TOTAL_QUESTOES)
            {
                bPartidaEncerrada = true;
                await Navigation.PushAsync(new ResultadoPage(iAcertouCount, iErrouCount, iPontos, config));
                return;
            }

            // Gera um novo jogo
            GerarJogo();
        }

        public void GerarJogo()
        {
            iQuestaoAtual++;
            lbQuestao.Text = $"Questão {iQuestaoAtual} de {TOTAL_QUESTOES}";
            pbProgresso.Progress = (double)(iQuestaoAtual - 1) / TOTAL_QUESTOES;

            int iMaximo = config.ValorMaximo;

            iLB1 = rand.Next(1, iMaximo + 1);
            iLB3 = rand.Next(1, iMaximo + 1);

            // Sorteia a operação apenas entre as que foram marcadas na tela
            // de configuração da partida
            iLB2 = config.Operacoes[rand.Next(config.Operacoes.Count)];

            switch (iLB2)
            {
                case 1:
                    fR = (iLB1 + iLB3);
                    lb2.Text = "+";
                    break;

                case 2:
                    // Garante que o maior número venha primeiro para o
                    // resultado não ficar negativo
                    if (iLB3 > iLB1)
                    {
                        int iTroca = iLB1;
                        iLB1 = iLB3;
                        iLB3 = iTroca;
                    }

                    fR = (iLB1 - iLB3);
                    lb2.Text = "-";
                    break;

                case 3:
                    fR = (iLB1 * iLB3);
                    lb2.Text = "*";
                    break;

                case 4:
                    // Monta o dividendo a partir do divisor e do resultado
                    // para que a divisão seja sempre exata
                    fR = iLB1;
                    iLB1 = iLB3 * (int)fR;
                    lb2.Text = "÷";
                    break;
            } // fim do switch

            lb1.Text = Convert.ToString(iLB1);
            lb3.Text = Convert.ToString(iLB3);

            txR.Text = "";

            iTempoRestante = SEGUNDOS_POR_QUESTAO;
            AtualizarTempo();

            bRespondendo = true;
            cronometro.Start();
        } // fim função GerarJogo()

        // Mostra o tempo restante e muda a cor conforme ele diminui
        public void AtualizarTempo()
        {
            lbTempo.Text = $"{iTempoRestante} s";
            pbTempo.Progress = (double)iTempoRestante / SEGUNDOS_POR_QUESTAO;

            Color cor = Colors.Green;

            if (iTempoRestante <= 5)
            {
                cor = Colors.Red;
            }
            else if (iTempoRestante <= 10)
            {
                cor = Colors.Orange;
            }

            lbTempo.TextColor = cor;
            pbTempo.ProgressColor = cor;
        }
    }
}
