namespace MathGame
{
    public partial class DistanciaPage : ContentPage
    {
        public DistanciaPage()
        {
            InitializeComponent();
        }

        private async void btCalcular_Clicked(object? sender, EventArgs e)
        {
            float fX1 = 0.0f;
            float fY1 = 0.0f;
            float fX2 = 0.0f;
            float fY2 = 0.0f;

            if (!LerCampo(txX1, out fX1) || !LerCampo(txY1, out fY1) ||
                !LerCampo(txX2, out fX2) || !LerCampo(txY2, out fY2))
            {
                lbResultado.Text = "---";
                await DisplayAlertAsync("ERRO", "Preencha todos os campos com números válidos!", "OK");
                return;
            }

            // Distância euclidiana: raiz de (x2 - x1)^2 + (y2 - y1)^2
            double dDeltaX = fX2 - fX1;
            double dDeltaY = fY2 - fY1;
            double dDistancia = Math.Sqrt((dDeltaX * dDeltaX) + (dDeltaY * dDeltaY));

            lbResultado.Text = dDistancia.ToString("F4");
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
