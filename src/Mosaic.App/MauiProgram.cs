using Microsoft.Extensions.Logging;

namespace Mosaic.App;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("Gabarito-Regular.ttf", "Gabarito");
				fonts.AddFont("Gabarito-SemiBold.ttf", "GabaritoSemiBold");
				fonts.AddFont("Gabarito-Bold.ttf", "GabaritoBold");
			});

#if DEBUG
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
