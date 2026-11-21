using CanvasAndGraphicSample.Services;
using CanvasAndGraphicSample.ViewModels;
using CanvasAndGraphicSample.Views;

namespace CanvasAndGraphicSample.Extensions;

/// <summary>
/// פעולות הרחבה (Extension Methods) עבור <see cref="MauiAppBuilder"/> לרישום נקי ומודולרי
/// של שירותים, ViewModels ומסכים במיכל הזרקת התלויות (DI Container).
/// </summary>
public static class MauiBuilderExtensions
{
    /// <summary>
    /// רושמת את כל השירותים (Services) של האפליקציה במיכל ה-DI.
    /// </summary>
    /// <param name="builder">בונה האפליקציה של .NET MAUI.</param>
    /// <returns>אותו <see cref="MauiAppBuilder"/> כדי לאפשר שרשור קריאות (Fluent API).</returns>
    public static MauiAppBuilder RegisterServices(this MauiAppBuilder builder)
    {
        builder.Services.AddSingleton<IShapePaletteService, ShapePaletteService>();
        builder.Services.AddSingleton<ISignatureService, SignatureService>();
        builder.Services.AddTransient<IGameEngineService, GameEngineService>();
        builder.Services.AddSingleton<IGridGameService, GridGameService>();
        return builder;
    }

    /// <summary>
    /// רושמת את כל ה-ViewModels במיכל ה-DI.
    /// </summary>
    /// <param name="builder">בונה האפליקציה של .NET MAUI.</param>
    /// <returns>אותו <see cref="MauiAppBuilder"/> לשרשור קריאות.</returns>
    public static MauiAppBuilder RegisterViewModels(this MauiAppBuilder builder)
    {
        builder.Services.AddTransient<BasicShapesViewModel>();
        builder.Services.AddTransient<SignatureViewModel>();
        builder.Services.AddTransient<GameViewModel>();
        builder.Services.AddTransient<GridAndChartsViewModel>();
        return builder;
    }

    /// <summary>
    /// רושמת את כל המסכים (Pages / Views) במיכל ה-DI כך ש-Shell יוכל להזריק להם את ה-ViewModel.
    /// </summary>
    /// <param name="builder">בונה האפליקציה של .NET MAUI.</param>
    /// <returns>אותו <see cref="MauiAppBuilder"/> לשרשור קריאות.</returns>
    public static MauiAppBuilder RegisterViews(this MauiAppBuilder builder)
    {
        builder.Services.AddTransient<BasicShapesPage>();
        builder.Services.AddTransient<SignaturePage>();
        builder.Services.AddTransient<GamePage>();
        builder.Services.AddTransient<GridAndChartsPage>();
        return builder;
    }
}
