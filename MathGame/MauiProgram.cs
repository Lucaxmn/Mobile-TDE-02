using Microsoft.Extensions.Logging;

#if ANDROID
using Android.Text;
using Microsoft.Maui.Handlers;
#endif

namespace MathGame
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if ANDROID
            // O teclado Numeric do Android não mostra a tecla de sinal, o que
            // impede digitar coeficientes e coordenadas negativas. Aqui o tipo
            // de entrada é ajustado para aceitar número, decimal e negativo.
            EntryHandler.Mapper.AppendToMapping("TecladoNumericoComSinal", (handler, view) =>
            {
                if (view.Keyboard == Keyboard.Numeric)
                {
                    handler.PlatformView.InputType = InputTypes.ClassNumber
                                                   | InputTypes.NumberFlagDecimal
                                                   | InputTypes.NumberFlagSigned;
                }
            });
#endif

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
