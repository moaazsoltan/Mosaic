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

		// Field draws the edge, so Android's own underline is not needed.
		Microsoft.Maui.Handlers.EntryHandler.Mapper.AppendToMapping("NoUnderline", (handler, _) =>
			handler.PlatformView.BackgroundTintList = Android.Content.Res.ColorStateList.ValueOf(Android.Graphics.Color.Transparent));

		builder.Services.AddSingleton(TimeProvider.System);
		builder.Services.AddSingleton<ILogStore>(
			_ => new SqliteLogStore(Path.Combine(FileSystem.AppDataDirectory, "logs.db")));
		builder.Services.AddTransient<HomePage>();

#if DEBUG
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
