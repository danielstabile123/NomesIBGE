using Microsoft.Extensions.Logging;
using NomesIBGE.Services;
using NomesIBGE.Views;

namespace NomesIBGE;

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

		// ---- Camada de Serviços / Integração ----
		// Um único HttpClient reutilizado (evita esgotar sockets)
		builder.Services.AddSingleton(_ => new HttpClient
		{
			BaseAddress = new Uri(IbgeHttpClient.BaseUrl),
			Timeout = TimeSpan.FromSeconds(20)
		});
		builder.Services.AddSingleton<ILocalidadesService, LocalidadesService>();
		builder.Services.AddSingleton<INomesService, NomesService>();

		// ---- Camada de Apresentação ----
		builder.Services.AddTransient<MainPage>();

#if DEBUG
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
