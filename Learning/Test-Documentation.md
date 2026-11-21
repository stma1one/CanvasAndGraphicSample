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

---

## שלב 2 (`02-touch-drawing-and-signature`) — `SignatureTests.cs`

| שם הבדיקה | רכיב נבדק | תרחיש (Arrange / Act / Assert) | כותב |
| :--- | :--- | :--- | :--- |
| `ValidateSignature_WhenEmpty_ReturnsInvalid` | `SignatureService` | מוודאת שחתימה ריקה נדחית עם `IsValid == false` ו-0 נקודות. | Agent |
| `ValidateSignature_WhenTooShortTap_ReturnsInvalid` | `SignatureService` | מוודאת שנגיעה קצרה (2 נקודות) נדחית ולא מתקבלת כחתימה. | Agent |
| `ValidateSignature_WhenWideAndDetailed_ReturnsValidAndBoundingBox` | `SignatureService` | יוצרת משיכה רחבה ומפורטת ומוודאת `IsValid == true` ורוחב `BoundingBox` מדויק (`90f`). | Agent |
| `ExportSignatureSvg_GeneratesValidSvgPathMarkup` | `SignatureService` | מוודאת יצירת מחרוזת `<svg>` תקינה הכוללת `M 10 20 L 30 40` ועובי קו. | Agent |
| `SignatureViewModel_UndoAndClear_ToggleCanExecuteProperly` | `SignatureViewModel` | מוודאת ש-`UndoCommand` ו-`ClearCommand` נפתחים לאחר ציור וננעלים לאחר ביטול. | Agent |
| `SignatureViewModel_SaveSignatureAsync_CallsServiceWhenValid` | `SignatureViewModel` | מוודאת שמירה אסינכרונית עם `FakeSignatureService`, עדכון `StatusMessage`, ואיפוס `IsLoading`. | Agent |

---

## שלב 3 (`03-game-loop-and-collisions`) — `GameEngineTests.cs`

| שם הבדיקה | רכיב נבדק | תרחיש (Arrange / Act / Assert) | כותב |
| :--- | :--- | :--- | :--- |
| `MovePlayerToX_ClampsPlayerWithinFieldBounds` | `GameEngineService` | מוודאת שהשחקן נעצר בדיוק בגבול שמאל (`0`) וגבול ימין (`FieldWidth - Width`). | Agent |
| `StepFrame_WhenStarCollidesWithPlayer_IncreasesScoreAndRemovesItem` | `GameEngineService` | מזמנת כוכב מעל השחקן, מריצה `StepFrame()` ומוודאת `+10` נקודות והסרת הכוכב. | Agent |
| `StepFrame_WhenThreeBombsHitPlayer_TriggersGameOver` | `GameEngineService` | מפילה 3 פצצות על השחקן ומוודאת `Lives == 0` ו-`IsGameOver == true`. | Agent |
| `StepFrame_RemovesItemsFallingPastBottom` | `GameEngineService` | מוודאת שאובייקט שירד מתחת ל-`FieldHeight` מוסר מהרשימה ללא שינוי ניקוד. | Agent |
| `GameViewModel_StartAndPauseCommands_ToggleCanExecuteCorrectly` | `GameViewModel` | מוודאת ש-`StartCommand` ו-`PauseCommand` מחליפים `CanExecute` בהתאם ל-`IsRunning`. | Agent |

---

## שלב 4 (`04-grid-board-and-charts`) — `GridAndChartsTests.cs`

| שם הבדיקה | רכיב נבדק | תרחיש (Arrange / Act / Assert) | כותב |
| :--- | :--- | :--- | :--- |
| `MapPointToCell_InsideBoard_ReturnsExpectedRowAndColumn` | `GridGameService` | בדיקת `Theory` על 4 נקודות מגע שונות ואימות המיפוי ל-`(Row, Col)`. | Agent |
| `MapPointToCell_OutsideBoard_ReturnsNull` | `GridGameService` | מוודאת שלחיצה מחוץ לגבולות הלוח מחזירה `null`. | Agent |
| `PlayMove_WhenXCompletesTopRow_DetectsWinnerAndUpdatesChart` | `GridGameService` | מדמה ניצחון שורה עליונה של X ומוודאת זיהוי מנצח ועדכון עמודת `X Wins` בגרף. | Agent |
| `PlayMove_OnOccupiedCell_IsRejected` | `GridGameService` | מוודאת שלחיצה חוזרת על תא תפוס נדחית ואינה מחליפה תור. | Agent |
| `PlayMove_WhenBoardFullWithoutWinner_DetectsDraw` | `GridGameService` | ממלאת לוח מלא ללא מנצח ומוודאת `IsDraw == true` ועליית `Draws`. | Agent |
| `GridAndChartsViewModel_CommandsUpdateCanExecuteAfterMoves` | `GridAndChartsViewModel` | מוודאת ש-`NewRoundCommand` נפתח לאחר מהלך ראשון בעוד `ResetStatsCommand` נשאר נעול עד סיום סיבוב. | Agent |
