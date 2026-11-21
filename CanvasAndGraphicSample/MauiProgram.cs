#if DEBUG && (ANDROID || IOS || MACCATALYST || WINDOWS)
using Microsoft.Maui.DevFlow.Agent;
#endif
using CanvasAndGraphicSample.Extensions;
using Microsoft.Extensions.Logging;

namespace CanvasAndGraphicSample;

/// <summary>
/// נקודת הכניסה והתצורה של אפליקציית .NET MAUI.
/// כאן מוגדרים הגופנים, מיכל הזרקת התלויות (DI) באמצעות פעולות הרחבה, וכלי הדיבוג.
/// </summary>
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
            })
            .RegisterServices()
            .RegisterViewModels()
            .RegisterViews();

#if DEBUG
        builder.Logging.AddDebug();
#endif

#if DEBUG && (ANDROID || IOS || MACCATALYST || WINDOWS)
        builder.AddMauiDevFlowAgent();
#endif
        return builder.Build();
    }
}
