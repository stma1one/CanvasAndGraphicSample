# משימה יישומית 3: הרחבת משחק 2D — כוחות מיוחדים (Power-Ups) ורמות קושי

> [!IMPORTANT]
> **Branch בסיס למשימה:** `03-game-loop-and-collisions`
>
> **מטרת המשימה:** לתרגל תכנון מנוע משחק מופרד מה-UI, עבודה עם `record` ו-`with`, זיהוי התנגשויות `RectF.IntersectsWith`, וכתיבת בדיקות יחידה (`xunit.v3`) לפיזיקת משחק.

---

## 1. תיאור המשימה

הרחיבו את המשחק **"תפוס את הכוכבים"** (או צרו מסך משחק משלכם ב-`FlyoutItem` חדש, למשל התחמקות ממטאורים או שובר לבנים) עם **שלוש** תכונות חדשות:

1. **אובייקט שלישי — לב בונוס (`FallingItemKind.Heart`):**
   - נופל לעיתים נדירות (למשל סיכוי של 8%).
   - מצויר על ה-Canvas בצבע ורוד/ירוק בהיר באמצעות `PathF` (או עיגול עם סמל `+`).
   - תפיסה מעלה את `Lives` ב-1 (עד מקסימום 5 חיים).
2. **רמת קושי מתגברת (Level):**
   - הוסיפו תכונה `int Level => (Score / 50) + 1;` במנוע המשחק והציגו אותה בפס ה-HUD (`רמה: 1`, `רמה: 2`...).
   - ככל שהרמה עולה, מהירות האובייקטים עולה בהדרגה.
3. **מנגנון Combo (רצף תפיסות):**
   - כל תפיסת כוכב רצופה מעלה `ComboCount` ב-1; אם כוכב נופל לתחתית המסך בלי שנתפס — ה-`ComboCount` מתאפס ל-0.
   - כאשר `ComboCount >= 3`, כל כוכב מעניק **+20 נקודות** במקום +10!

---

## 2. דרישות טכניות מחייבות

| תחום | דרישה |
| :--- | :--- |
| **Model & Service** | כל לוגיקת ה-`Heart`, `Level` וה-`ComboCount` חייבת להיות בתוך `GameEngineService` (לא ב-Page ולא ב-Drawable!). |
| **Immutable State** | שמרו על שימוש ב-`record FallingItem` ובביטוי `with` לעדכון מיקום. |
| **Drawable** | ציירו את הלב/בונוס על ה-`ICanvas` והציגו תווית `"x2 COMBO!"` בפינת המסך כאשר ה-Combo פעיל. |
| **DI & MVVM** | שמרו על `RegisterServices`, `RegisterViewModels`, `RegisterViews` ועל Vanilla C# MVVM. |
| **בדיקות יחידה** | כתבו לפחות **3 בדיקות `xunit.v3`** ב-`GameEngineTests.cs`:<br>1. תפיסת `Heart` מעלה חיים ולא עוברת את המקסימום (5).<br>2. רצף 3 כוכבים מפעיל בונוס `+20` נקודות.<br>3. החמצת כוכב מאפסת את ה-`ComboCount` ל-0. |

---

## 3. שאלות הבנה להגשה

1. מדוע חשוב לעצור את `IDispatcherTimer` בתוך `OnDisappearing()` של הדף?
2. מדוע אנו מעבירים `explicitItem` אופציונלי לפעולה `SpawnItem(FallingItem? explicitItem = null)`? איך זה עוזר לבדיקות יחידה?
3. למה בחרנו לרשום את `IGameEngineService` כ-`AddTransient` ולא כ-`AddSingleton`?

---

## 4. אתגר בונוס (למתקדמים)

הוסיפו **שמירת שיא (HighScore) קבועה** בין הפעלות האפליקציה באמצעות `Preferences.Default.Get("StarGameHighScore", 0)` ו-`Preferences.Default.Set(...)` בתוך שירות ייעודי `IScoreStorageService` המוזרק ל-`GameViewModel` (כך שבדיקות היחידה עדיין רצות עם Fake בלי לגעת בהעדפות המכשיר!).
