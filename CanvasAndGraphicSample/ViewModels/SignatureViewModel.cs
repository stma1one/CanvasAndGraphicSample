using System.Windows.Input;
using CanvasAndGraphicSample.Models;
using CanvasAndGraphicSample.Services;
using Microsoft.Maui.Graphics;

namespace CanvasAndGraphicSample.ViewModels;

/// <summary>
/// ViewModel עבור מסך שלב 2: אינטראקציית מגע, ציור חופשי וחתימה דיגיטלית.
/// מנהל את רשימת המשיכות (Strokes), צבע ועובי העט, Undo/Clear ושמירת חתימה מאומתת.
/// </summary>
public class SignatureViewModel : BaseViewModel
{
    private readonly ISignatureService _signatureService;
    private readonly List<DrawingStroke> _strokes = [];
    private DrawingStroke? _activeStroke;

    private string _signerName = "טל סימון";
    private Color _selectedColor = Color.FromArgb("#1E3A8A");
    private string _selectedColorName = "כחול דיו";
    private float _brushSize = 4f;
    private string _statusMessage = "חתמו באצבע על הקו המקווקו או לחצו על 'חתימה לדוגמה'.";

    private readonly Command<string> _selectColorCommand;
    private readonly Command _undoCommand;
    private readonly Command _clearCommand;
    private readonly Command _saveSignatureCommand;
    private readonly Command _addDemoSignatureCommand;

    /// <summary>מודיע ל-View שיש לקרוא ל-Invalidate() כדי לעדכן את משטח החתימה.</summary>
    public event EventHandler? RedrawRequested;

    /// <summary>
    /// מקבל את שירות החתימה הדיגיטלית באמצעות DI ומאתחל את הפקודות.
    /// </summary>
    public SignatureViewModel(ISignatureService signatureService)
    {
        _signatureService = signatureService ?? throw new ArgumentNullException(nameof(signatureService));
        Title = "שלב 2: ציור חופשי וחתימה דיגיטלית";

        _selectColorCommand = new Command<string>(SelectColor);
        _undoCommand = new Command(UndoLastStroke, () => _strokes.Count > 0);
        _clearCommand = new Command(ClearCanvas, () => _strokes.Count > 0);
        _saveSignatureCommand = new Command(
            async () => await SaveSignatureAsync(),
            () => !IsLoading && _strokes.Count > 0 && !string.IsNullOrWhiteSpace(SignerName));
        _addDemoSignatureCommand = new Command(AddDemoSignature);
    }

    /// <summary>אוסף כל המשיכות שצוירו על משטח החתימה (לקריאה בלבד).</summary>
    public IReadOnlyList<DrawingStroke> Strokes => _strokes;

    /// <summary>שם החותם להצגה ולשם קובץ ה-SVG.</summary>
    public string SignerName
    {
        get => _signerName;
        set
        {
            if (_signerName == value)
                return;
            _signerName = value;
            OnPropertyChanged();
            _saveSignatureCommand.ChangeCanExecute();
        }
    }

    /// <summary>צבע העט הפעיל כרגע.</summary>
    public Color SelectedColor
    {
        get => _selectedColor;
        private set
        {
            if (_selectedColor == value)
                return;
            _selectedColor = value;
            OnPropertyChanged();
        }
    }

    /// <summary>שם הצבע הפעיל להצגה למשתמש.</summary>
    public string SelectedColorName
    {
        get => _selectedColorName;
        private set
        {
            if (_selectedColorName == value)
                return;
            _selectedColorName = value;
            OnPropertyChanged();
        }
    }

    /// <summary>עובי העט בפיקסלים.</summary>
    public float BrushSize
    {
        get => _brushSize;
        set
        {
            float clamped = Math.Clamp(value, 2f, 12f);
            if (Math.Abs(_brushSize - clamped) < 0.001f)
                return;
            _brushSize = clamped;
            OnPropertyChanged();
            OnPropertyChanged(nameof(BrushSizeLabel));
        }
    }

    /// <summary>תווית עובי העט.</summary>
    public string BrushSizeLabel => $"עובי עט: {BrushSize:0}px";

    /// <summary>הודעת מצב / תוצאת אימות ושמירה למשתמש.</summary>
    public string StatusMessage
    {
        get => _statusMessage;
        private set
        {
            if (_statusMessage == value)
                return;
            _statusMessage = value;
            OnPropertyChanged();
        }
    }

    /// <summary>מונה המשיכות והנקודות הנוכחי.</summary>
    public string MetricsText =>
        $"משיכות: {_strokes.Count} | נקודות: {_strokes.Sum(s => s.Points.Count)} | צבע: {SelectedColorName}";

    /// <summary>פקודת בחירת צבע עט לפי שם מפתח.</summary>
    public ICommand SelectColorCommand => _selectColorCommand;

    /// <summary>פקודת ביטול המשיכה האחרונה (פעילה רק כשיש משיכות).</summary>
    public ICommand UndoCommand => _undoCommand;

    /// <summary>פקודת ניקוי כל משטח החתימה (פעילה רק כשיש משיכות).</summary>
    public ICommand ClearCommand => _clearCommand;

    /// <summary>פקודת אימות ושמירת החתימה כ-SVG (פעילה כשיש שם וחתימה).</summary>
    public ICommand SaveSignatureCommand => _saveSignatureCommand;

    /// <summary>פקודה המציירת חתימת הדגמה אוטומטית לבדיקה מהירה בכיתה.</summary>
    public ICommand AddDemoSignatureCommand => _addDemoSignatureCommand;

    /// <summary>מתחילה משיכה חדשה בנקודת המגע הראשונה.</summary>
    public void BeginStroke(PointF point)
    {
        _activeStroke = new DrawingStroke(SelectedColor, BrushSize, point);
        _strokes.Add(_activeStroke);
        NotifyStrokesChanged();
    }

    /// <summary>מרחיבה את המשיכה הפעילה בזמן גרירת האצבע על המסך.</summary>
    public void ExtendStroke(PointF point)
    {
        if (_activeStroke is null)
            return;

        if (_activeStroke.TryAddPoint(point))
        {
            NotifyStrokesChanged();
        }
    }

    /// <summary>מסיימת את המשיכה הפעילה בעת הרמת האצבע.</summary>
    public void EndStroke()
    {
        _activeStroke = null;
        var validation = _signatureService.ValidateSignature(_strokes);
        StatusMessage = validation.Message;
    }

    private void SelectColor(string? colorKey)
    {
        (SelectedColor, SelectedColorName) = colorKey switch
        {
            "black" => (Color.FromArgb("#0F172A"), "שחור קלאסי"),
            "red" => (Color.FromArgb("#DC2626"), "אדום הדגשה"),
            "green" => (Color.FromArgb("#15803D"), "ירוק אמרלד"),
            _ => (Color.FromArgb("#1E3A8A"), "כחול דיו")
        };
        OnPropertyChanged(nameof(MetricsText));
    }

    private void UndoLastStroke()
    {
        if (_strokes.Count == 0)
            return;

        _strokes.RemoveAt(_strokes.Count - 1);
        StatusMessage = _strokes.Count == 0
            ? "משטח החתימה נוקה."
            : "המשיכה האחרונה בוטלה.";
        NotifyStrokesChanged();
    }

    private void ClearCanvas()
    {
        _strokes.Clear();
        _activeStroke = null;
        StatusMessage = "המשטח נוקה — ניתן לחתום מחדש.";
        NotifyStrokesChanged();
    }

    private void AddDemoSignature()
    {
        _strokes.Clear();
        var waveStroke = new DrawingStroke(SelectedColor, BrushSize, new PointF(40, 150));
        for (int i = 1; i <= 24; i++)
        {
            float x = 40 + (i * 10f);
            float y = 145 + (float)Math.Sin(i * 0.55) * 32f - (i * 0.8f);
            waveStroke.TryAddPoint(new PointF(x, y));
        }
        _strokes.Add(waveStroke);

        var underline = new DrawingStroke(Color.FromArgb("#0EA5E9"), 3f, new PointF(50, 195));
        for (int i = 1; i <= 14; i++)
        {
            underline.TryAddPoint(new PointF(50 + i * 16f, 195 - (float)Math.Sin(i * 0.25) * 8f));
        }
        _strokes.Add(underline);

        var validation = _signatureService.ValidateSignature(_strokes);
        StatusMessage = validation.Message;
        NotifyStrokesChanged();
    }

    /// <summary>
    /// מאמתת ושומרת את החתימה באופן אסינכרוני. מוגדרת public כדי לאפשר בדיקת יחידה ישירה.
    /// </summary>
    public async Task SaveSignatureAsync(float canvasWidth = 360f, float canvasHeight = 260f)
    {
        var validation = _signatureService.ValidateSignature(_strokes);
        if (!validation.IsValid)
        {
            StatusMessage = validation.Message;
            return;
        }

        try
        {
            IsLoading = true;
            _saveSignatureCommand.ChangeCanExecute();
            string savedPath = await _signatureService.SaveSignatureSvgAsync(SignerName, _strokes, canvasWidth, canvasHeight);
            StatusMessage = $"נשמר בהצלחה! ({Path.GetFileName(savedPath)})";
        }
        catch (Exception ex)
        {
            StatusMessage = $"שגיאה בשמירה: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
            _saveSignatureCommand.ChangeCanExecute();
        }
    }

    private void NotifyStrokesChanged()
    {
        OnPropertyChanged(nameof(MetricsText));
        _undoCommand.ChangeCanExecute();
        _clearCommand.ChangeCanExecute();
        _saveSignatureCommand.ChangeCanExecute();
        RedrawRequested?.Invoke(this, EventArgs.Empty);
    }
}
