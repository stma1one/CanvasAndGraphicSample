using System.Windows.Input;
using CanvasAndGraphicSample.Models;
using CanvasAndGraphicSample.Services;

namespace CanvasAndGraphicSample.ViewModels;

/// <summary>
/// ViewModel עבור מסך שלב 1: צורות 2D בסיסיות על גבי GraphicsView.
/// מנהל את מצב הציור (פלטת צבעים, עובי קו, הצגת רשת ומילוי) ומודיע לתצוגה מתי לצייר מחדש.
/// </summary>
public class BasicShapesViewModel : BaseViewModel
{
    private const float DefaultStrokeSize = 3f;

    private readonly IShapePaletteService _paletteService;
    private readonly IReadOnlyList<CanvasThemePalette> _palettes;
    private int _paletteIndex;
    private bool _showGrid = true;
    private bool _showFill = true;
    private float _strokeSize = DefaultStrokeSize;

    private readonly Command _nextPaletteCommand;
    private readonly Command _increaseStrokeCommand;
    private readonly Command _decreaseStrokeCommand;
    private readonly Command _resetCommand;

    /// <summary>
    /// אירוע המודיע לדף (View) שיש לקרוא ל-GraphicsView.Invalidate() כדי לצייר מחדש את ה-Canvas.
    /// כך ה-ViewModel נשאר מנותק לחלוטין מפקדי UI.
    /// </summary>
    public event EventHandler? RedrawRequested;

    /// <summary>
    /// יוצר מופע חדש של <see cref="BasicShapesViewModel"/> ומקבל את שירות הפלטות באמצעות DI.
    /// </summary>
    /// <param name="paletteService">שירות המספק ערכות צבעים וטווחי עובי קו.</param>
    public BasicShapesViewModel(IShapePaletteService paletteService)
    {
        _paletteService = paletteService ?? throw new ArgumentNullException(nameof(paletteService));
        _palettes = _paletteService.GetPalettes();
        Title = "שלב 1: צורות בסיסיות על Canvas";

        _nextPaletteCommand = new Command(
            execute: SwitchToNextPalette,
            canExecute: () => _palettes.Count > 1);

        _increaseStrokeCommand = new Command(
            execute: () => StrokeSize = _paletteService.ClampStrokeSize(StrokeSize + 1f),
            canExecute: () => StrokeSize < _paletteService.MaxStrokeSize);

        _decreaseStrokeCommand = new Command(
            execute: () => StrokeSize = _paletteService.ClampStrokeSize(StrokeSize - 1f),
            canExecute: () => StrokeSize > _paletteService.MinStrokeSize);

        _resetCommand = new Command(
            execute: ResetToDefaults,
            canExecute: HasNonDefaultSettings);
    }

    /// <summary>
    /// פלטת הצבעים הפעילה כרגע על ה-Canvas.
    /// </summary>
    public CanvasThemePalette SelectedPalette => _palettes[_paletteIndex];

    /// <summary>
    /// שם הפלטה הפעילה להצגה בממשק המשתמש.
    /// </summary>
    public string SelectedPaletteName => SelectedPalette.Name;

    /// <summary>
    /// האם להציג את רשת הקואורדינטות ברקע (עוזר להבין את מערכת הצירים של ICanvas).
    /// </summary>
    public bool ShowGrid
    {
        get => _showGrid;
        set
        {
            if (_showGrid == value)
                return;
            _showGrid = value;
            OnPropertyChanged();
            OnVisualStateChanged();
        }
    }

    /// <summary>
    /// האם למלא את פנים הצורות בצבע (Fill) או לצייר רק קווי מתאר (Stroke).
    /// </summary>
    public bool ShowFill
    {
        get => _showFill;
        set
        {
            if (_showFill == value)
                return;
            _showFill = value;
            OnPropertyChanged();
            OnVisualStateChanged();
        }
    }

    /// <summary>
    /// עובי קו המתאר (StrokeSize) בפיקסלים לציור הצורות.
    /// </summary>
    public float StrokeSize
    {
        get => _strokeSize;
        set
        {
            float clamped = _paletteService.ClampStrokeSize(value);
            if (Math.Abs(_strokeSize - clamped) < 0.001f)
                return;
            _strokeSize = clamped;
            OnPropertyChanged();
            OnPropertyChanged(nameof(StrokeSizeLabel));
            OnVisualStateChanged();
        }
    }

    /// <summary>
    /// טקסט תצוגה ידידותי עבור עובי הקו הנוכחי.
    /// </summary>
    public string StrokeSizeLabel => $"{StrokeSize:0} px";

    /// <summary>
    /// שורת סיכום חיה המתארת את הגדרות הציור הנוכחיות.
    /// </summary>
    public string SummaryText =>
        $"פלטה: {SelectedPaletteName} | עובי קו: {StrokeSize:0}px | מילוי: {(ShowFill ? "פעיל" : "כבוי")} | רשת: {(ShowGrid ? "פעילה" : "כבויה")}";

    /// <summary>פקודה למעבר לפלטת הצבעים הבאה.</summary>
    public ICommand NextPaletteCommand => _nextPaletteCommand;

    /// <summary>פקודה להגדלת עובי הקו ב-1 פיקסל (ננעלת בגבול המקסימלי).</summary>
    public ICommand IncreaseStrokeCommand => _increaseStrokeCommand;

    /// <summary>פקודה להקטנת עובי הקו ב-1 פיקסל (ננעלת בגבול המינימלי).</summary>
    public ICommand DecreaseStrokeCommand => _decreaseStrokeCommand;

    /// <summary>פקודה לאיפוס כל ההגדרות לברירת המחדל (פעילה רק כשבוצע שינוי).</summary>
    public ICommand ResetCommand => _resetCommand;

    private void SwitchToNextPalette()
    {
        _paletteIndex = (_paletteIndex + 1) % _palettes.Count;
        OnPropertyChanged(nameof(SelectedPalette));
        OnPropertyChanged(nameof(SelectedPaletteName));
        OnVisualStateChanged();
    }

    private void ResetToDefaults()
    {
        _paletteIndex = 0;
        _showGrid = true;
        _showFill = true;
        _strokeSize = DefaultStrokeSize;

        OnPropertyChanged(nameof(SelectedPalette));
        OnPropertyChanged(nameof(SelectedPaletteName));
        OnPropertyChanged(nameof(ShowGrid));
        OnPropertyChanged(nameof(ShowFill));
        OnPropertyChanged(nameof(StrokeSize));
        OnPropertyChanged(nameof(StrokeSizeLabel));
        OnVisualStateChanged();
    }

    private bool HasNonDefaultSettings()
    {
        return _paletteIndex != 0
            || !_showGrid
            || !_showFill
            || Math.Abs(_strokeSize - DefaultStrokeSize) > 0.001f;
    }

    private void OnVisualStateChanged()
    {
        OnPropertyChanged(nameof(SummaryText));
        _increaseStrokeCommand.ChangeCanExecute();
        _decreaseStrokeCommand.ChangeCanExecute();
        _resetCommand.ChangeCanExecute();
        RedrawRequested?.Invoke(this, EventArgs.Empty);
    }
}
