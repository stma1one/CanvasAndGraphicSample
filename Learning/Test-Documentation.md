# תיעוד בדיקות יחידה — `CanvasAndGraphicSample.Tests`

מסמך זה מתעד בעברית (עם מזהים באנגלית) את כל בדיקות היחידה (`xunit.v3`) בפרויקט, לפי תבנית **Arrange-Act-Assert (AAA)**, לטובת הוראה והסבר בבחינת הבגרות.

---

## שלב 1 (`01-architecture-and-basic-shapes`) — `BasicShapesTests.cs`

| שם הבדיקה | רכיב נבדק | תרחיש (Arrange / Act / Assert) | כותב |
| :--- | :--- | :--- | :--- |
| `ShapePaletteService_GetPalettes_ReturnsAtLeastThreeDistinctPalettes` | `ShapePaletteService` | מוודאת שהשירות מחזיר לפחות 3 פלטות צבעים בעלות שמות תקינים. | Agent |
| `ShapePaletteService_ClampStrokeSize_ClampsToAllowedBounds` | `ShapePaletteService` | בדיקת `Theory` על 5 ערכי קצה (`-5, 0, 4, 10, 25`) שמוודאת הגבלה לטווח `1..10`. | Agent |
| `BasicShapesViewModel_InitialState_HasDefaultValuesAndResetDisabled` | `BasicShapesViewModel` | מוודאת ערכי ברירת מחדל (`ShowGrid=true`, `ShowFill=true`, `StrokeSize=3`) וש-`ResetCommand.CanExecute(null)` הוא `false`. | Agent |
| `IncreaseStrokeCommand_AtMaxStrokeSize_CannotExecute` | `BasicShapesViewModel` | מוודאת נעילת פקודת הגדלת עובי קו בעובי המקסימלי (`10`). | Agent |
| `DecreaseStrokeCommand_AtMinStrokeSize_CannotExecute` | `BasicShapesViewModel` | מוודאת נעילת פקודת הקטנת עובי קו בעובי המינימלי (`1`). | Agent |
| `NextPaletteCommand_CyclesThroughPalettesAndRequestsRedraw` | `BasicShapesViewModel` | מוודאת מעבר לפלטה הבאה (`שקיעה חמה`), הפעלת `ResetCommand`, והרמת אירוע `RedrawRequested`. | Agent |
| `ResetCommand_RestoresDefaultsAndDisablesItself` | `BasicShapesViewModel` | משנה את כל ההגדרות, מפעילה `ResetCommand`, ומוודאת חזרה מלאה לברירת המחדל ונעילת הכפתור. | Agent |
