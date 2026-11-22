# תרשימי ארכיטקטורה ופרומפטים לתיק הפרויקט (883589)

קובץ זה נוצר אוטומטית מתוך קוד הפרויקט על ידי `Generate-Architecture-Diagrams.py`.
הוא מכיל את **תרשים זרימת המסכים (Screen Flow Diagram)** ואת **תרשים המחלקות (UML Class Diagram)** — כולל **תמונות PNG ויזואליות מוכנות** (`Learning/Images/Screen-Flow.png` ו-`Learning/Images/Architecture-UML.png`) — לשילוב בפרק **"מבנה / ארכיטקטורה של הפרויקט"** בתיק הפרויקט ובספר הלמידה (`MAUI-Learning-Book.pdf`).

---

## 1. תרשים זרימת מסכים (Screen Flow Diagram)

![תרשים זרימת מסכים (Screen Flow)](../Images/Screen-Flow.png)

```mermaid
flowchart TD
  AppShell(["AppShell (נקודת פתיחה וניווט)"])
  AppShell -->|"Shell Tab / Flyout"| BasicShapesPage
  AppShell -->|"Shell Tab / Flyout"| SignaturePage
  AppShell -->|"Shell Tab / Flyout"| GamePage
  AppShell -->|"Shell Tab / Flyout"| GridAndChartsPage
```

### פרומפט שמור ליצירת תרשים זרימת המסכים בעיצוב גרפי:
> צור תרשים זרימת מסכים (Screen Flow Diagram) נקי וברור עבור אפליקציית .NET MAUI. מסך הפתיחה וההיררכיה הראשיים מנוהלים ב-`AppShell`, והמסכים בפרויקט הם: `BasicShapesPage, GamePage, GridAndChartsPage, MainPage, SignaturePage`. הצג חיצים ברורים למעברי הניווט (`Shell.Current.GoToAsync`) בין המסכים לפי מבנה ה-Mermaid שלעיל.

---

## 2. תרשים מחלקות (UML Class Diagram)

![תרשים מחלקות (UML Class Diagram)](../Images/Architecture-UML.png)

```mermaid
classDiagram
  direction TB
  class AppShell {
  }
  class BasicShapesDrawable {
    +Draw() void
  }
  class GameCanvasDrawable {
    +Draw() void
  }
  class GridBoardDrawable {
    +RectF LastBoardBounds
    +Draw() void
  }
  class SignatureDrawable {
    +Draw() void
  }
  class StatsBarChartDrawable {
    +Draw() void
  }
  class MauiBuilderExtensions {
    +RegisterServices() MauiAppBuilder
    +RegisterViewModels() MauiAppBuilder
    +RegisterViews() MauiAppBuilder
  }
  class MainPage {
  }
  class DrawingStroke {
    +Color StrokeColor
    +float StrokeSize
    +TryAddPoint() bool
  }
  class GameEngineService {
    +float FieldWidth
    +float FieldHeight
    +RectF PlayerRect
    +int Score
    +int Lives
    +Reset() void
    +ResizeField() void
    +MovePlayerToX() void
    +SpawnItem() void
    +StepFrame() void
  }
  class GridGameService {
    +char CurrentTurn
    +bool IsRoundOver
    +int MoveCount
    +int XWins
    +int OWins
    +int Draws
    +GetCell() char
    +PlayMove() GridMoveResult
    +ResetBoard() void
    +ResetAllStats() void
    +BuildChartEntries() IReadOnlyList~BarChartEntry~
  }
  class IGameEngineService {
    <<interface>>
  }
  class IGridGameService {
    <<interface>>
  }
  class IShapePaletteService {
    <<interface>>
  }
  class ISignatureService {
    <<interface>>
  }
  class ShapePaletteService {
    +GetPalettes() IReadOnlyList~CanvasThemePalette~
    +ClampStrokeSize() float
  }
  class SignatureService {
    +ValidateSignature() SignatureValidationResult
    +CalculateBoundingBox() RectF
    +ExportSignatureSvg() string
    +SaveSignatureSvgAsync() Task~string~
  }
  class BaseViewModel {
  }
  class BasicShapesViewModel {
  }
  class GameViewModel {
    +UpdateFieldSize() void
    +MovePlayer() void
    +Tick() void
  }
  class GridAndChartsViewModel {
    +GetCell() char
    +HandleBoardTap() void
  }
  class SignatureViewModel {
    +BeginStroke() void
    +ExtendStroke() void
    +EndStroke() void
    +SaveSignatureAsync() Task
  }
  class BasicShapesPage {
  }
  class GamePage {
  }
  class GridAndChartsPage {
  }
  class SignaturePage {
  }
  class ArchitectureSmokeTests {
    +TestHarness_WhenInitialized_PassesSanityCheck() void
  }
  class BasicShapesTests {
    +ShapePaletteService_GetPalettes_ReturnsAtLeastThreeDistinctPalettes() void
    +ShapePaletteService_ClampStrokeSize_ClampsToAllowedBounds() void
    +BasicShapesViewModel_InitialState_HasDefaultValuesAndResetDisabled() void
    +IncreaseStrokeCommand_AtMaxStrokeSize_CannotExecute() void
    +DecreaseStrokeCommand_AtMinStrokeSize_CannotExecute() void
    +NextPaletteCommand_CyclesThroughPalettesAndRequestsRedraw() void
    +ResetCommand_RestoresDefaultsAndDisablesItself() void
  }
  class GameEngineTests {
    +MovePlayerToX_ClampsPlayerWithinFieldBounds() void
    +StepFrame_WhenStarCollidesWithPlayer_IncreasesScoreAndRemovesItem() void
    +StepFrame_WhenThreeBombsHitPlayer_TriggersGameOver() void
    +StepFrame_RemovesItemsFallingPastBottom() void
    +GameViewModel_StartAndPauseCommands_ToggleCanExecuteCorrectly() void
  }
  class GridAndChartsTests {
    +MapPointToCell_InsideBoard_ReturnsExpectedRowAndColumn() void
    +MapPointToCell_OutsideBoard_ReturnsNull() void
    +PlayMove_WhenXCompletesTopRow_DetectsWinnerAndUpdatesChart() void
    +PlayMove_OnOccupiedCell_IsRejected() void
    +PlayMove_WhenBoardFullWithoutWinner_DetectsDraw() void
    +GridAndChartsViewModel_CommandsUpdateCanExecuteAfterMoves() void
  }
  class SignatureTests {
    +int SaveCallCount
    +ValidateSignature() SignatureValidationResult
    +CalculateBoundingBox() RectF
    +ExportSignatureSvg() string
    +SaveSignatureSvgAsync() Task~string~
    +ValidateSignature_WhenEmpty_ReturnsInvalid() void
    +ValidateSignature_WhenTooShortTap_ReturnsInvalid() void
    +ValidateSignature_WhenWideAndDetailed_ReturnsValidAndBoundingBox() void
    +ExportSignatureSvg_GeneratesValidSvgPathMarkup() void
  }
  IDrawable <|-- BasicShapesDrawable
  BasicShapesDrawable ..> BasicShapesViewModel : DI
  IDrawable <|-- GameCanvasDrawable
  GameCanvasDrawable ..> GameViewModel : DI
  IDrawable <|-- GridBoardDrawable
  GridBoardDrawable ..> GridAndChartsViewModel : DI
  IDrawable <|-- SignatureDrawable
  SignatureDrawable ..> SignatureViewModel : DI
  IDrawable <|-- StatsBarChartDrawable
  StatsBarChartDrawable ..> GridAndChartsViewModel : DI
  ContentPage <|-- MainPage
  IGameEngineService <|-- GameEngineService
  IGridGameService <|-- GridGameService
  IShapePaletteService <|-- ShapePaletteService
  ISignatureService <|-- SignatureService
  INotifyPropertyChanged <|-- BaseViewModel
  BaseViewModel <|-- BasicShapesViewModel
  BasicShapesViewModel ..> IShapePaletteService : DI
  BaseViewModel <|-- GameViewModel
  GameViewModel ..> IGameEngineService : DI
  BaseViewModel <|-- GridAndChartsViewModel
  GridAndChartsViewModel ..> IGridGameService : DI
  BaseViewModel <|-- SignatureViewModel
  SignatureViewModel ..> ISignatureService : DI
  ContentPage <|-- BasicShapesPage
  BasicShapesPage ..> BasicShapesViewModel : DI
  ContentPage <|-- GamePage
  GamePage ..> GameViewModel : DI
  ContentPage <|-- GridAndChartsPage
  GridAndChartsPage ..> GridAndChartsViewModel : DI
  ContentPage <|-- SignaturePage
  SignaturePage ..> SignatureViewModel : DI
```

### פרומפט שמור ליצירת תרשים ה-UML בעיצוב גרפי:
> צור תרשים מחלקות UML תקני (UML Class Diagram) המחולק לשכבות MVVM (`Models`, `Services`, `ViewModels`, `Views`) עבור פרויקט ה-.NET MAUI, כולל קשרי ירושה (`<|--`), הכלה, והזרקת תלויות בבנאי (`..> DI`), בהתבסס על הגדרת ה-Mermaid שלעיל.
