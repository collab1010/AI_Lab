using TaskFlowSuite.Maui.Services;
using TaskFlowSuite.Shared.Services;

namespace TaskFlowSuite.Maui;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>();
        builder.Services.AddMauiBlazorWebView();

        var baseUrl = DeviceInfo.Current.Platform == DevicePlatform.Android ? "http://10.0.2.2:5101/" : "http://localhost:5101/";
        builder.Services.AddSingleton<AuthStateService>();
        builder.Services.AddSingleton(new HttpClient { BaseAddress = new Uri(baseUrl) });
        builder.Services.AddSingleton<TaskApiClient>();
        builder.Services.AddSingleton<IFormFactorService, MauiFormFactorService>();
        builder.Services.AddSingleton<ITokenStorageService, MauiTokenStorageService>();
        builder.Services.AddSingleton<INativeFeedbackService, MauiNativeFeedbackService>();

        return builder.Build();
    }
}
