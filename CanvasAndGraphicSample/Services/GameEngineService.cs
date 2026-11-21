using CanvasAndGraphicSample.Models;
using Microsoft.Maui.Graphics;

namespace CanvasAndGraphicSample.Services;

/// <summary>
/// מימוש מנוע המשחק "תפוס את הכוכבים" — לוגיקת תנועה, התנגשויות AABB (<see cref="RectF.IntersectsWith"/>) וניקוד.
/// </summary>
public class GameEngineService : IGameEngineService
{
    private const float PlayerWidth = 88f;
    private const float PlayerHeight = 18f;
    private const float PlayerBottomMargin = 26f;
    private const int InitialLives = 3;

    private readonly List<FallingItem> _items = [];
    private readonly Random _random = new();
    private int _nextId = 1;

    /// <inheritdoc />
    public float FieldWidth { get; private set; } = 360f;

    /// <inheritdoc />
    public float FieldHeight { get; private set; } = 460f;

    /// <inheritdoc />
    public RectF PlayerRect { get; private set; }

    /// <inheritdoc />
    public IReadOnlyList<FallingItem> Items => _items;

    /// <inheritdoc />
    public int Score { get; private set; }

    /// <inheritdoc />
    public int Lives { get; private set; } = InitialLives;

    /// <inheritdoc />
    public bool IsGameOver => Lives <= 0;

    /// <summary>יוצר מנוע משחק מאותחל בגודל ברירת מחדל.</summary>
    public GameEngineService()
    {
        Reset(FieldWidth, FieldHeight);
    }

    /// <inheritdoc />
    public void Reset(float fieldWidth, float fieldHeight)
    {
        FieldWidth = Math.Max(160f, fieldWidth);
        FieldHeight = Math.Max(200f, fieldHeight);
        _items.Clear();
        Score = 0;
        Lives = InitialLives;
        _nextId = 1;

        float startX = (FieldWidth - PlayerWidth) / 2f;
        float startY = FieldHeight - PlayerBottomMargin - PlayerHeight;
        PlayerRect = new RectF(startX, startY, PlayerWidth, PlayerHeight);
    }

    /// <inheritdoc />
    public void ResizeField(float fieldWidth, float fieldHeight)
    {
        if (fieldWidth < 100f || fieldHeight < 100f)
            return;

        FieldWidth = fieldWidth;
        FieldHeight = fieldHeight;
        float clampedX = Math.Clamp(PlayerRect.X, 0f, Math.Max(0f, FieldWidth - PlayerWidth));
        float newY = FieldHeight - PlayerBottomMargin - PlayerHeight;
        PlayerRect = new RectF(clampedX, newY, PlayerWidth, PlayerHeight);
    }

    /// <inheritdoc />
    public void MovePlayerToX(float targetCenterX)
    {
        float desiredLeft = targetCenterX - (PlayerWidth / 2f);
        float clampedLeft = Math.Clamp(desiredLeft, 0f, Math.Max(0f, FieldWidth - PlayerWidth));
        PlayerRect = new RectF(clampedLeft, PlayerRect.Y, PlayerWidth, PlayerHeight);
    }

    /// <inheritdoc />
    public void SpawnItem(FallingItem? explicitItem = null)
    {
        if (explicitItem is not null)
        {
            _items.Add(explicitItem);
            return;
        }

        float radius = 16f;
        float x = radius + (float)_random.NextDouble() * Math.Max(20f, FieldWidth - radius * 2f);
        float speed = 3.2f + (float)_random.NextDouble() * 2.8f + Math.Min(Score / 80f, 3f);
        FallingItemKind kind = _random.NextDouble() < 0.72 ? FallingItemKind.Star : FallingItemKind.Bomb;

        _items.Add(new FallingItem(_nextId++, x, -radius, radius, speed, kind));
    }

    /// <inheritdoc />
    public void StepFrame()
    {
        if (IsGameOver)
            return;

        for (int i = _items.Count - 1; i >= 0; i--)
        {
            FallingItem moved = _items[i] with { Y = _items[i].Y + _items[i].SpeedY };

            if (PlayerRect.IntersectsWith(moved.GetBounds()))
            {
                if (moved.Kind == FallingItemKind.Star)
                {
                    Score += 10;
                }
                else
                {
                    Lives = Math.Max(0, Lives - 1);
                }
                _items.RemoveAt(i);
                continue;
            }

            if (moved.Y - moved.Radius > FieldHeight)
            {
                _items.RemoveAt(i);
                continue;
            }

            _items[i] = moved;
        }
    }
}
