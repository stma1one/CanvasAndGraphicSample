using CanvasAndGraphicSample.Models;
using Microsoft.Maui.Graphics;

namespace CanvasAndGraphicSample.Services;

/// <summary>
/// חוזה למנוע המשחק הדו-ממדי: מנהל פיזיקה, מיקום שחקן, זימון אובייקטים וזיהוי התנגשויות
/// בצורה טהורה הניתנת לבדיקת יחידה (xunit.v3) ללא תלות במסך או בטיימר.
/// </summary>
public interface IGameEngineService
{
    /// <summary>רוחב מגרש המשחק הנוכחי בפיקסלים.</summary>
    float FieldWidth { get; }

    /// <summary>גובה מגרש המשחק הנוכחי בפיקסלים.</summary>
    float FieldHeight { get; }

    /// <summary>מלבן השחקן (המחבט/הסל) בתחתית המסך.</summary>
    RectF PlayerRect { get; }

    /// <summary>אוסף כל האובייקטים הנופלים הפעילים כרגע (לקריאה בלבד).</summary>
    IReadOnlyList<FallingItem> Items { get; }

    /// <summary>הניקוד הנוכחי.</summary>
    int Score { get; }

    /// <summary>מספר החיים שנותרו לשחקן.</summary>
    int Lives { get; }

    /// <summary>האם המשחק הסתיים (נגמרו החיים).</summary>
    bool IsGameOver { get; }

    /// <summary>מאפסת את המשחק לגודל המגרש הנתון.</summary>
    void Reset(float fieldWidth, float fieldHeight);

    /// <summary>מעדכנת את ממדי המגרש ושומרת את השחקן בתוך הגבולות.</summary>
    void ResizeField(float fieldWidth, float fieldHeight);

    /// <summary>מזיזה את מרכז השחקן לקואורדינטת X המבוקשת תוך הגבלה לגבולות המסך.</summary>
    void MovePlayerToX(float targetCenterX);

    /// <summary>מזמנת אובייקט חדש בראש המסך (או מוסיפה אובייקט מוגדר מראש עבור בדיקות יחידה).</summary>
    void SpawnItem(FallingItem? explicitItem = null);

    /// <summary>מקדמת את המשחק בפריים אחד: מזיזה אובייקטים, בודקת התנגשויות ומנקה אובייקטים שיצאו מהמסך.</summary>
    void StepFrame();
}
