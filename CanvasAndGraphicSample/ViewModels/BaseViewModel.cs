using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace CanvasAndGraphicSample.ViewModels;

/// <summary>
/// מחלקת בסיס עבור כל ה-ViewModels באפליקציה.
/// מממשת את ממשק <see cref="INotifyPropertyChanged"/> בצורה מפורשת (Vanilla C# MVVM)
/// כדי להודיע לממשק המשתמש (XAML) בכל פעם שערך של תכונה משתנה.
/// </summary>
public abstract class BaseViewModel : INotifyPropertyChanged
{
    private string _title = string.Empty;
    private bool _isLoading;

    /// <summary>
    /// האירוע שה-Binding של .NET MAUI מאזין לו כדי לעדכן את התצוגה.
    /// </summary>
    public event PropertyChangedEventHandler? PropertyChanged;

    /// <summary>
    /// כותרת המסך המוצגת בסרגל העליון או בכותרת הדף.
    /// </summary>
    public string Title
    {
        get => _title;
        set
        {
            if (_title == value)
                return;
            _title = value;
            OnPropertyChanged();
        }
    }

    /// <summary>
    /// מציין האם המסך מבצע כרגע פעולה אסינכרונית (לחיבור ל-ActivityIndicator).
    /// </summary>
    public bool IsLoading
    {
        get => _isLoading;
        set
        {
            if (_isLoading == value)
                return;
            _isLoading = value;
            OnPropertyChanged();
        }
    }

    /// <summary>
    /// מפעילה את אירוע <see cref="PropertyChanged"/> עבור התכונה שהשתנתה.
    /// התכונה [CallerMemberName] ממלאת אוטומטית את שם המאפיין שקרא לפעולה.
    /// </summary>
    /// <param name="propertyName">שם התכונה שהשתנתה (ממולא אוטומטית על ידי המהדר).</param>
    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
