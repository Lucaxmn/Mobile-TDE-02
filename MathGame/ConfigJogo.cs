namespace MathGame
{
    public enum Nivel
    {
        Facil,
        Medio,
        Dificil
    }

    public class ConfigJogo
    {
        public List<int> Operacoes { get; set; } = new List<int>();

        public Nivel Dificuldade { get; set; } = Nivel.Facil;

        public int ValorMaximo
        {
            get
            {
                switch (Dificuldade)
                {
                    case Nivel.Facil: return 10;
                    case Nivel.Medio: return 50;
                    default: return 100;
                }
            }
        }

        public int PontosBase
        {
            get
            {
                switch (Dificuldade)
                {
                    case Nivel.Facil: return 10;
                    case Nivel.Medio: return 20;
                    default: return 30;
                }
            }
        }

        public string NomeNivel
        {
            get
            {
                switch (Dificuldade)
                {
                    case Nivel.Facil: return "Fácil (1 a 10)";
                    case Nivel.Medio: return "Médio (1 a 50)";
                    default: return "Difícil (1 a 100)";
                }
            }
        }

        public string NomeOperacoes
        {
            get
            {
                List<string> nomes = new List<string>();

                foreach (int operacao in Operacoes)
                {
                    if (operacao == 1) nomes.Add("Adição");
                    else if (operacao == 2) nomes.Add("Subtração");
                    else if (operacao == 3) nomes.Add("Multiplicação");
                    else nomes.Add("Divisão");
                }

                return string.Join(", ", nomes);
            }
        }
    }
}
