# סדנת Canvas וגרפיקה 2D ב-.NET MAUI — פרויקט הוראה לכיתה י"א

> **נוצר על ידי טל סימון (`tal.simon@gmail.com`)** | הנדסת תוכנה כיתה י"א — `.NET 10 MAUI` | Vanilla C# MVVM | DI Extensions | Shell Flyout | `xunit.v3`

פרויקט הוראה הדרגתי ומובנה לעבודה עם **`GraphicsView`**, **`IDrawable`** ו-**`ICanvas`** (`Microsoft.Maui.Graphics`), שנועד להכין תלמידי תיכון לשילוב **משחקי 2D**, **חתימה דיגיטלית / לוח ציור**, **לוח משבצות (Grid Game)** ו**גרפים מותאמים אישית** בפרויקט האישי שלהם לבגרות (5 יח"ל — 883589).

---

## איך המאגר בנוי? (מפת Branches)

- **ענף `main` (סביבת העבודה של התלמיד):** מכיל פרויקט `.NET MAUI` נקי (שלד בסיסי) יחד עם **כל מדריכי ה-PDF** (`CanvasAndGraphicSample/Docs/`), **כל המשימות היישומיות ב-PDF** (`CanvasAndGraphicSample/Docs/Assignments/`), ו**מלוא תיקיית `Learning/`** (מדריכי Markdown, תרשימי `Screen-Flow` ו-`UML`, צילומי אמת מ-Android וספר הלימוד המאוחד).
- **4 ענפי הדוגמה המצטברים (Branches):** כל ענף ממשיך את קודמו ומוסיף מסך חדש בתפריט ה-`Flyout`, עם בדיקות יחידה (`xunit.v3`) ומדריך מלא:

| שלב | Branch ב-Git | נושא עיקרי | מדריך PDF (`CanvasAndGraphicSample/Docs/`) | משימה יישומית (`Assignments/`) |
| :--- | :--- | :--- | :--- | :--- |
| **מבט-על** | `main` | ארכיטקטורה, שכבות MVVM, תרשימי `Screen-Flow` ו-`UML` | [00-Architecture-And-Overview.pdf](CanvasAndGraphicSample/Docs/00-Architecture-And-Overview.pdf) | — |
| **שלב 1** | `01-architecture-and-basic-shapes` | היכרות עם `Canvas`, `BaseViewModel`, `MauiBuilderExtensions` (DI), `Shell Flyout` וצורות 2D בסיסיות | [01-Basic-Shapes-Guide.pdf](CanvasAndGraphicSample/Docs/01-Basic-Shapes-Guide.pdf) | [01-Basic-Shapes-Assignment.pdf](CanvasAndGraphicSample/Docs/Assignments/01-Basic-Shapes-Assignment.pdf) |
| **שלב 2** | `02-touch-drawing-and-signature` | אינטראקציית מגע (`Start/Drag/EndInteraction`), ציור חופשי, אימות חתימה דיגיטלית וייצוא `SVG` | [02-Digital-Signature-Guide.pdf](CanvasAndGraphicSample/Docs/02-Digital-Signature-Guide.pdf) | [02-Digital-Signature-Assignment.pdf](CanvasAndGraphicSample/Docs/Assignments/02-Digital-Signature-Assignment.pdf) |
| **שלב 3** | `03-game-loop-and-collisions` | מיני-משחק 2D ("תפוס את הכוכבים"), לולאת משחק (`IDispatcherTimer`), `record` + `with`, והתנגשויות AABB (`RectF.IntersectsWith`) | [03-Game-Loop-Guide.pdf](CanvasAndGraphicSample/Docs/03-Game-Loop-Guide.pdf) | [03-Game-Loop-Assignment.pdf](CanvasAndGraphicSample/Docs/Assignments/03-Game-Loop-Assignment.pdf) |
| **שלב 4** | `04-grid-board-and-charts` | לוח משבצות אינטראקטיבי `3x3` (מיפוי `PointF -> (Row, Col)`) + גרף עמודות חי על `GraphicsView` שני | [04-Grid-And-Charts-Guide.pdf](CanvasAndGraphicSample/Docs/04-Grid-And-Charts-Guide.pdf) | [04-Grid-And-Charts-Assignment.pdf](CanvasAndGraphicSample/Docs/Assignments/04-Grid-And-Charts-Assignment.pdf) |

---

## הצצה למסכי הדוגמה (צילומי אמת מאמולטור Android דרך MAUI DevFlow)

| שלב 1: צורות בסיסיות | שלב 2: חתימה דיגיטלית | שלב 3: לולאת משחק 2D | שלב 4: לוח משבצות וגרף |
| :---: | :---: | :---: | :---: |
| ![שלב 1](Learning/Images/BasicShapes-live.png) | ![שלב 2](Learning/Images/Signature-signed-live.png) | ![שלב 3](Learning/Images/Game-live.png) | ![שלב 4](Learning/Images/GridAndCharts-live.png) |

---

## עקרונות ארכיטקטורה בפרויקט

- **Vanilla C# MVVM:** מימוש מפורש של `INotifyPropertyChanged` ו-`ICommand` (`CanExecute` / `ChangeCanExecute`) ללא Source Generators (`[ObservableProperty]` / `[RelayCommand]`).
- **הזרקת תלויות (DI Container):** רישום נקי באמצעות פעולות הרחבה (`Extension Methods`) ב-`Extensions/MauiBuilderExtensions.cs` (`RegisterServices`, `RegisterViewModels`, `RegisterViews`).
- **ניווט Shell Flyout ועברית RTL:** `FlowDirection="RightToLeft"` על `AppShell` והמסכים, ו-`FlowDirection="LeftToRight"` ישירות על כל `<GraphicsView>` למניעת כתב ראי ב-Android.
- **בדיקות יחידה (`xunit.v3`):** 32 בדיקות יחידה רצות על `net10.0` ללא צורך באמולטור (מתועדות בעברית ב-[Learning/Test-Documentation.md](Learning/Test-Documentation.md)).
- **ספר הלימוד והארכיטקטורה (`Learning/` ו-`CanvasAndGraphicSample/Docs/`):**
  - ספר לימוד מאוחד: [CanvasAndGraphicSample/Docs/MAUI-Learning-Book.pdf](CanvasAndGraphicSample/Docs/MAUI-Learning-Book.pdf) ([Markdown](Learning/MAUI-Learning-Book.md))
  - תרשימי ארכיטקטורה ו-UML: [Learning/Diagrams/](Learning/Diagrams/)

---

## פקודות שימושיות לתלמיד

### מעבר בין השלבים (Branches)
```bash
# צפייה בפתרון המלא של שלב 1:
git checkout 01-architecture-and-basic-shapes

# צפייה בפתרון המלא של שלב 2 / 3 / 4:
git checkout 02-touch-drawing-and-signature
git checkout 03-game-loop-and-collisions
git checkout 04-grid-board-and-charts

# חזרה לענף העבודה הנקי (main):
git checkout main
```

### בנייה והרצת בדיקות יחידה (`xunit.v3`)
```powershell
dotnet build
dotnet test CanvasAndGraphicSample.Tests\CanvasAndGraphicSample.Tests.csproj
```
