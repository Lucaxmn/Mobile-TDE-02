namespace MathGame
{
    public partial class BhaskaraPage : ContentPage
    {
        public BhaskaraPage()
        {
            InitializeComponent();
        }

        private async void btCalcular_Clicked(object? sender, EventArgs e)
        {
            float fA = 0.0f;
            float fB = 0.0f;
            float fC = 0.0f;

            if (!LerCampo(txA, out fA) || !LerCampo(txB, out fB) || !LerCampo(txC, out fC))
            {
                LimparResultados();
                await DisplayAlertAsync("ERRO", "Preencha todos os coeficientes com números válidos!", "OK");
                return;
            }

            if (fA == 0)
            {
                LimparResultados();
                lbMensagem.Text = "O coeficiente A não pode ser zero.";
                lbMensagem.TextColor = Colors.Red;
                await DisplayAlertAsync("ERRO", "Com A igual a zero a equação não é do 2º grau!", "OK");
                return;
            }

            // Delta = b² - 4ac
            double dDelta = (fB * fB) - (4 * fA * fC);
            lbDelta.Text = dDelta.ToString("0.####");

            if (dDelta < 0)
            {
                lbX1.Text = "---";
                lbX2.Text = "---";
                lbMensagem.Text = "A equação não possui raízes reais.";
                lbMensagem.TextColor = Colors.Red;
                return;
            }

            if (dDelta == 0)
            {
                double dRaizUnica = -fB / (2 * fA);
                lbX1.Text = dRaizUnica.ToString("0.####");
                lbX2.Text = "---";
                lbMensagem.Text = "Delta igual a zero: a equação possui apenas uma raiz real.";
                lbMensagem.TextColor = Colors.Green;
                return;
            }

            // X = (-b ± raiz de Delta) / 2a
            double dRaizDelta = Math.Sqrt(dDelta);
            double dX1 = (-fB + dRaizDelta) / (2 * fA);
            double dX2 = (-fB - dRaizDelta) / (2 * fA);

            lbX1.Text = dX1.ToString("0.####");
            lbX2.Text = dX2.ToString("0.####");
            lbMensagem.Text = "Delta positivo: a equação possui duas raízes reais.";
            lbMensagem.TextColor = Colors.Green;
        }

        private void LimparResultados()
        {
            lbDelta.Text = "---";
            lbX1.Text = "---";
            lbX2.Text = "---";
        }

        private bool LerCampo(Entry campo, out float fValor)
        {
            fValor = 0.0f;

            string sTexto = (campo.Text ?? "").Trim();

            if (sTexto.Length == 0)
            {
                campo.Focus();
                return false;
            }

            // Aceita vírgula ou ponto como separador decimal
            sTexto = sTexto.Replace(',', '.');

            if (!float.TryParse(sTexto, System.Globalization.NumberStyles.Float,
                                System.Globalization.CultureInfo.InvariantCulture, out fValor))
            {
                campo.Focus();
                return false;
            }

            return true;
        }
    }
}
