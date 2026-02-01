using Microsoft.Extensions.Logging;

namespace DiscosPDF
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
                    fonts.AddFont("LobsterTwo-Regular.ttf", "LobsterTwo");
                    fonts.AddFont("LobsterTwo-Bold.ttf", "LobsterTwoBold");

                    fonts.AddFont("Roboto-Regular.ttf", "Roboto");
                    fonts.AddFont("Roboto-Bold.ttf", "RobotoBold");

                    fonts.AddFont("SmoochSans-Regular.ttf", "SmoochSans");

                });

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
