# טבלת תכולות ובקרת עמידה בדרישות פרויקט גמר 5 יח"ל (חלופת טלפונים חכמים — 883589)

קובץ זה מרכז את עמידת הפרויקט בדרישות החובה והבחירה של משרד החינוך, ומשמש גם כבסיס הישיר לפרק **"טבלת תכולות הפרויקט"** בתיק הפרויקט.
- במהלך השנה: סמנו `PLANNED` על כל סעיף שנבחר לתוכנית העבודה של הפרויקט.
- לאחר מימוש בקוד: עדכנו מ-`PLANNED` ל-`IMPLEMENTED` וציינו בעמודת המימוש את שם הקובץ והמחלקה המדויקים.

## 1. פרטי דף השער (Cover Page Metadata)

```text
School Name (שם בית הספר): [TBD]
Institution Code (סמל מוסד): [TBD]
Project Title (שם העבודה): סדנת Canvas וגרפיקה 2D ב-.NET MAUI (CanvasAndGraphicSample)
Student Name (שם התלמיד/ה): [שם התלמיד/ה]
Student ID (ת.ז. התלמיד/ה): [ת.ז.]
Mentor Name (שם המנחה): טל סימון (tal.simon@gmail.com)
Track Name (שם החלופה): תכנות טלפונים חכמים (.NET MAUI) — 883589 (5 יח"ל)
Submission Date (תאריך הגשה): 2026
```

## 2. דרישות סף חובה (סעיפים 1–4 — חובה לכל פרויקט)

| סעיף | דרישת החובה במחוון | סטטוס (`PLANNED` / `IMPLEMENTED`) | קובצי מימוש והסבר קצר בהקשר הפרויקט |
| :--- | :--- | :--- | :--- |
| `REQ-1` | אפליקציה לטלפונים חכמים (אנדרואיד) עובדת ללא קריסות | `IMPLEMENTED` | `MauiProgram.cs`, `AppShell.xaml`, אומתה על אמולטור Android באמצעות MAUI DevFlow |
| `REQ-2` | לוגיקה מורכבת ומשמעותית מעבר לדרישות המינימום | `IMPLEMENTED` | `Services/SignatureService.cs`, `Services/GameEngineService.cs`, `Services/GridGameService.cs` |
| `REQ-3` | ממשק גרפי אינטראקטיבי מרובה מסכים, הנדסת אנוש ונוחות שימוש | `IMPLEMENTED` | `Views/BasicShapesPage.xaml`, `Views/SignaturePage.xaml`, `Views/GamePage.xaml`, `Views/GridAndChartsPage.xaml` |
| `REQ-4` | שימוש באירועים (פקדים, מאזינים, אירועי מערכת) והרשאות זמן-ריצה | `IMPLEMENTED` | `StartInteraction`/`DragInteraction`/`EndInteraction`, `RedrawRequested`, `RunningStateChanged`, `IDispatcherTimer.Tick` |

## 3. סעיף 5 — בינה מלאכותית (חובה לממש לפחות נתיב AI אחד בפרויקט האישי; נספר גם כנושא 1 בסעיף 6)

| מזהה | נתיב ה-AI במחוון | סטטוס (`NOT_SELECTED` / `PLANNED` / `IMPLEMENTED`) | מחלקת ה-Service, סכמת הנתונים והשילוב בלוגיקת האפליקציה |
| :--- | :--- | :--- | :--- |
| `AI-1` | נתיב 1: אינטגרציית מודל שפה (`LLM API`) עם סכמת פלט מובנית (`JSON Schema`) ופענוח לאובייקטים/DB | `PLANNED` | להשלמה בפרויקט האישי של התלמיד (`Google.GenAI`) |
| `AI-2` | נתיב 2: שילוב מודלים מוכנים מראש (`Pre-Trained Models`) | `NOT_SELECTED` | `-` |
| `AI-3` | נתיב 3: סוכן בינה מלאכותית בזמן ריצה (`Runtime AI Agent`) | `NOT_SELECTED` | `-` |
| `AI-4` | נתיב 4: אימון מודל מותאם אישית (`Custom ML Pipeline`) | `NOT_SELECTED` | `-` |

## 4. סעיף 6 — נושאי ליבה ו-MAUI (חובה לפחות 2 נושאים; נתיב ה-AI מסעיף 5 נספר כנושא 1)

| מזהה | נושא בסעיף 6 (מותאם ל-.NET MAUI) | סטטוס (`NOT_SELECTED` / `PLANNED` / `IMPLEMENTED`) | קובצי מימוש והסבר |
| :--- | :--- | :--- | :--- |
| `6.1` | תזמון משימות רקע (`Job Scheduler / Work Manager / Background Service`) | `NOT_SELECTED` | `-` |
| `6.3` | הורדת נתוני מידע מהרשת (`REST API` / `HttpClient`) | `NOT_SELECTED` | `-` |
| `6.4` | כתיבת מחלקת `Service` משמעותית עם הקשר ישיר לאפליקציה | `IMPLEMENTED` | `Services/ShapePaletteService.cs`, `Services/SignatureService.cs`, `Services/GameEngineService.cs`, `Services/GridGameService.cs` |
| `6.5` | מסד נתונים עם יחסים מורכבים (`1:N` / `M:N`) ושאילתות מתקדמות | `NOT_SELECTED` | `-` |
| `6.7` | תצוגת דפים מרובים בהחלקה (`CarouselView` / `TabbedPage`) | `NOT_SELECTED` | `-` |
| `6.8` | שימוש ב-`Task` / `async-await` ו-`MainThread` בסביבת MAUI | `IMPLEMENTED` | `Services/SignatureService.cs` (`SaveSignatureSvgAsync`), `ViewModels/SignatureViewModel.cs` (`SaveSignatureAsync`) |
| `6.9` | הקפצת והאזנה לאירועים מאובייקט (`event` / `Invoke`) | `IMPLEMENTED` | `RedrawRequested` בכל ה-ViewModels, `RunningStateChanged` ב-`GameViewModel.cs` |
| `6.10` | שימוש ב-`DataBinding`, `IValueConverter`, ו-Compiled Bindings (`x:DataType`) | `IMPLEMENTED` | `Views/*.xaml` (כל המסכים עם `x:DataType`) |
| `6.11` | שימוש ב-`ObservableCollection<T>` + `CollectionView` | `NOT_SELECTED` | `-` |
| `6.12` | שימוש ב-`MVVM` מקיף בכל הפרויקט לפי כללי התכנות | `IMPLEMENTED` | `Models/`, `Views/`, `ViewModels/`, `Services/`, `Extensions/MauiBuilderExtensions.cs` |

## 5. סעיף 7 — אחסון וטיפול בבסיס נתונים (חובה בפרויקט האישי)

| מזהה | סוג בסיס הנתונים | סטטוס (`NOT_SELECTED` / `PLANNED` / `IMPLEMENTED`) | טבלאות/אוספים ומחלקת ה-Service |
| :--- | :--- | :--- | :--- |
| `DB-Local` | בסיס נתונים מקומי `SQLite` (`sqlite-net-pcl` + `SQLiteAsyncConnection`) | `PLANNED` | להשלמה בפרויקט האישי של התלמיד (למשל שמירת שיאי משחק או היסטוריית חתימות) |
| `DB-Remote-Sync` | בסיס נתונים מרוחק (`Firebase Firestore` / `Realtime DB` / `MySQL`) | `NOT_SELECTED` | `-` |

## 6. סעיף 8 — נושאים מתקדמים (סעיפים 9 ו-10)

### טבלת סעיף 9:

| מזהה | נושא בסעיף 9 (מותאם ל-.NET MAUI) | סטטוס (`NOT_SELECTED` / `PLANNED` / `IMPLEMENTED`) | קובצי מימוש והסבר |
| :--- | :--- | :--- | :--- |
| `9.1` | מימוש גרפי דו-ממדי ייעודי (`GraphicsView` / קנבס ציור) | `IMPLEMENTED` | `Views/BasicShapesPage.xaml`, `Views/SignaturePage.xaml`, `Views/GamePage.xaml`, `Views/GridAndChartsPage.xaml` |
| `9.2` | התראות מתוזמנות (`AlarmManager / Local Notification`) | `NOT_SELECTED` | `-` |
| `9.3` | ירושה ומימוש `IDrawable` / `GraphicsView` לצורך מימוש גרפי מותאם | `IMPLEMENTED` | `Controls/BasicShapesDrawable.cs`, `Controls/SignatureDrawable.cs`, `Controls/GameCanvasDrawable.cs`, `Controls/GridBoardDrawable.cs`, `Controls/StatsBarChartDrawable.cs` |
| `9.4` | שילוב מפות (`Map`) ושימוש בנתוני מיקום | `NOT_SELECTED` | `-` |
| `9.5` | מאזיני מיקום או תנועה רציפים | `NOT_SELECTED` | `-` |
| `9.6` | תקשורת `Bluetooth` (`BLE`) | `NOT_SELECTED` | `-` |
| `9.7` | תקשורת `NFC` | `NOT_SELECTED` | `-` |
| `9.8` | תקשורת ישירה (`Sockets` / `SignalR`) | `NOT_SELECTED` | `-` |
| `9.9` | פיתוח `API` בצד שרת | `NOT_SELECTED` | `-` |
| `9.10` | כתיבת מנוע מוח / מודל אלגוריתמי מורכב | `PLANNED` | להשלמה בפרויקט האישי (למשל Minimax ללוח המשבצות) |
| `9.11` | טכנולוגיה חדשה | `NOT_SELECTED` | `-` |
| `9.12` | אפליקציית רב-משתתפים סימולטנית בזמן אמת | `NOT_SELECTED` | `-` |

### טבלת סעיף 10:

| מזהה | נושא בסעיף 10 (מותאם ל-.NET MAUI) | סטטוס (`NOT_SELECTED` / `PLANNED` / `IMPLEMENTED`) | קובצי מימוש והסבר |
| :--- | :--- | :--- | :--- |
| `10.1` | העברת הודעות מנותקת צימוד (`WeakReferenceMessenger`) | `NOT_SELECTED` | `-` |
| `10.2` | שמירת העדפות משתמש (`Preferences.Default`) | `PLANNED` | אתגר בונוס במשימה 3 (שמירת HighScore) |
| `10.3` | שימוש במצלמה וגלריה (`MediaPicker.Default`) | `NOT_SELECTED` | `-` |
| `10.5` | הקלטת שמע ממיקרופון | `NOT_SELECTED` | `-` |
| `10.6` | שימוש ב-`GPS` | `NOT_SELECTED` | `-` |
| `10.7` | החזרת תוצאה ממסך משנה (`IQueryAttributable`) | `NOT_SELECTED` | `-` |
| `10.8` | טיימר (`IDispatcherTimer`) | `IMPLEMENTED` | `Views/GamePage.xaml.cs` (לולאת משחק `20ms` עם עצירה בטוחה ב-`OnDisappearing`) |
| `10.9` | הקראת טקסט לדיבור (`TextToSpeech`) | `NOT_SELECTED` | `-` |
| `10.10` | המרת דיבור לטקסט (`SpeechToText`) | `NOT_SELECTED` | `-` |
| `10.11` | שימוש בחיישני מכשיר (`Sensors`) | `NOT_SELECTED` | `-` |
| `10.12` | לוח שנה עם סינון מתקדם | `NOT_SELECTED` | `-` |

## 7. בקרת פרקי תיק הפרויקט (8 פרקי החובה — משקל 20% מהציון)

| פרק | שם הפרק בתיק הפרויקט | סטטוס (`PLANNED` / `IMPLEMENTED`) | מיקום התיעוד בפרויקט |
| :--- | :--- | :--- | :--- |
| `DOC-1` | דף שער + תוכן עניינים + טבלת תכולות הפרויקט | `IMPLEMENTED` | `Learning/Bagrut-Compliance.md`, `Learning/MAUI-Learning-Book.md` |
| `DOC-2` | מבוא ותיאור תחום הידע | `IMPLEMENTED` | `Learning/Guides/00-Architecture-Overview.md` |
| `DOC-3` | מבנה / ארכיטקטורה (מסכים, Screen-Flow, UML) | `IMPLEMENTED` | `Learning/Diagrams/`, `Learning/Images/Screen-Flow.png`, `Learning/Images/Architecture-UML.png`, `Docs/00-Architecture-And-Overview.pdf` |
| `DOC-4` | מימוש הפרויקט (פירוט מחלקות, תכונות, פעולות) | `IMPLEMENTED` | `Learning/Guides/01..04`, `Docs/01..04` |
| `DOC-5` | מדריך למשתמש | `IMPLEMENTED` | `Docs/README.md`, צילומי מסך חיים ב-`Learning/Images/` |
| `DOC-6` | סיכום אישי / רפלקציה | `PLANNED` | להשלמה על ידי התלמיד לאחר ביצוע המשימות |
| `DOC-7` | ביבליוגרפיה APA + טבלת שקיפות קוד AI | `IMPLEMENTED` | `Learning/AI-And-External-Code-Attribution.md` |
| `DOC-8` | נספחים (קוד + בדיקות יחידה) | `IMPLEMENTED` | `Learning/Test-Documentation.md`, `Learning/MAUI-Learning-Book.pdf` |
