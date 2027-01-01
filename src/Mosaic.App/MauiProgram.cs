using Microsoft.Extensions.Logging;
using Mosaic.Core;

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

		builder.Services.AddSingleton(TimeProvider.System);
		builder.Services.AddSingleton<IHabitStore>(
			_ => new SqliteHabitStore(Path.Combine(FileSystem.AppDataDirectory, "mosaic.db")));
		builder.Services.AddTransient<TodayPage>();

#if DEBUG
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
