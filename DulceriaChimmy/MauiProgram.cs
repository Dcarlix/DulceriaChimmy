using DulceriaChimmy.Data;
using DulceriaChimmy.Views;
using Microsoft.Extensions.Logging;

namespace DulceriaChimmy;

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
				fonts.AddFont("AlegreyaSans-Medium.ttf", "Sweet");
			});

#if DEBUG
		builder.Logging.AddDebug();
#endif
		builder.Services.AddSingleton<Ingresar>();
		builder.Services.AddSingleton<Registrarse>();
		builder.Services.AddSingleton<UsuariosDatabase>();

		return builder.Build();
	}
}
