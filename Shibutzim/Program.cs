using Microsoft.EntityFrameworkCore;
using Shibutzim.Data;
using Shibutzim.Filters;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add(new RequireLoginFilter());
});
builder.Services.AddSession();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// הזנת נתונים התחלתיים (Seed Data): מילות מפתח, חילות ותפקידים
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    context.Database.Migrate();

    // 1. מילות מפתח (מוסיף אוטומטית רק את אלו שעדיין לא קיימות במסד הנתונים)
    var allKeywords = new[]
    {
        // מילות מפתח קיימות
        "שטח",
        "אתגר",
        "פקידות",
        "פיקוד",
        "לוחמה",
        "טכנולוגיה",
        "הדרכה",
        "עבודה עם אנשים",
        "ארגון וניהול",
        "מודיעין",
        "משרד",

        // מילות מפתח חדשות (כולל זוגות סותרים)
        "יומיות",
        "בסיס סגור",
        "עבודה פיזית",
        "מול מחשב",
        "עבודת צוות",
        "עבודה עצמאית",
        "רפואה וטיפול",
        "יצירתיות ותקשורת",
        "שפות זרות"
    };

    var existingWords = context.Keywords.Select(k => k.Word).ToHashSet();
    var newKeywords = allKeywords
        .Where(w => !existingWords.Contains(w))
        .Select(w => new Keyword { Word = w })
        .ToList();

    if (newKeywords.Any())
    {
        context.Keywords.AddRange(newKeywords);
        context.SaveChanges();
    }

    // טוענים את מילות המפתח למילון כדי לקשר אותן בקלות לתפקידים
    var kw = context.Keywords.ToDictionary(k => k.Word, k => k);
    List<Keyword> GetKeywords(params string[] words) =>
        words.Where(w => kw.ContainsKey(w)).Select(w => kw[w]).ToList();

    // 2. חילות
    if (!context.Corps.Any())
    {
        context.Corps.AddRange(
            new Corps { Name = "חיל המודיעין (אמ\"ן)" },
            new Corps { Name = "חיל התקשוב וההגנה בסב\"ר" },
            new Corps { Name = "חיל האוויר והחלל" },
            new Corps { Name = "חיל הים" },
            new Corps { Name = "חיל הגנת הגבולות ולוחמה" },
            new Corps { Name = "חיל החינוך והנוער / הדרכה" },
            new Corps { Name = "חיל השלישות ומשאבי האנוש" },
            new Corps { Name = "חיל הרפואה" }
        );
        context.SaveChanges();
    }

    var corps = context.Corps.ToDictionary(c => c.Name, c => c);

    // 3. תפקידים אמיתיים (26 תפקידים)
    if (!context.MilitaryRoles.Any())
    {
        context.MilitaryRoles.AddRange(
            // --- חיל המודיעין (אמ"ן) ---
            new MilitaryRole
            {
                RoleName = "חוקרת מודיעין",
                Description = "ניתוח מידע מודיעיני, בניית תמונת מצב ומתן הערכות לגורמים מבצעיים.",
                CorpsId = corps["חיל המודיעין (אמ\"ן)"].Id,
                MinDapar = 60,
                MinInstructionScore = 1,
                MinPeopleCareScore = 1,
                MinTechnicalActionScore = 1,
                MinManagementOrgScore = 1,
                MinInfoProcessingScore = 4,
                MinCommandScore = 1,
                MinTeamworkScore = 3,
                MinPersistenceScore = 1,
                MinFrameworkBehaviorScore = 1,
                MinMaturityScore = 3,
                MinSpatialPerceptionScore = 1,
                Keywords = GetKeywords("מודיעין", "משרד", "אתגר")
            },
            new MilitaryRole
            {
                RoleName = "מפענחת תצלומי אוויר (תצ\"א)",
                Description = "פענוח חזותי של צילומי אוויר ולוויין לאיתור מטרות ושינויים בשטח.",
                CorpsId = corps["חיל המודיעין (אמ\"ן)"].Id,
                MinDapar = 60,
                MinInstructionScore = 1,
                MinPeopleCareScore = 1,
                MinTechnicalActionScore = 1,
                MinManagementOrgScore = 1,
                MinInfoProcessingScore = 4,
                MinCommandScore = 1,
                MinTeamworkScore = 1,
                MinPersistenceScore = 3,
                MinFrameworkBehaviorScore = 1,
                MinMaturityScore = 1,
                MinSpatialPerceptionScore = 4,
                Keywords = GetKeywords("מודיעין", "טכנולוגיה", "משרד")
            },
            new MilitaryRole
            {
                RoleName = "מאזינה / אלחוטנית (8200)",
                Description = "איסוף, תרגום וניתוח של תקשורת ומודיעין אותות.",
                CorpsId = corps["חיל המודיעין (אמ\"ן)"].Id,
                MinDapar = 70,
                MinInstructionScore = 1,
                MinPeopleCareScore = 1,
                MinTechnicalActionScore = 1,
                MinManagementOrgScore = 1,
                MinInfoProcessingScore = 4,
                MinCommandScore = 1,
                MinTeamworkScore = 1,
                MinPersistenceScore = 4,
                MinFrameworkBehaviorScore = 3,
                MinMaturityScore = 1,
                MinSpatialPerceptionScore = 1,
                Keywords = GetKeywords("מודיעין", "טכנולוגיה", "אתגר")
            },
            new MilitaryRole
            {
                RoleName = "מש\"קית ביטחון מידע (ב\"מ)",
                Description = "שמירה על סודיות המידע בצה\"ל, תחקירים ביטחוניים והדרכת חיילים.",
                CorpsId = corps["חיל המודיעין (אמ\"ן)"].Id,
                MinDapar = 50,
                MinInstructionScore = 3,
                MinPeopleCareScore = 3,
                MinTechnicalActionScore = 1,
                MinManagementOrgScore = 3,
                MinInfoProcessingScore = 1,
                MinCommandScore = 1,
                MinTeamworkScore = 1,
                MinPersistenceScore = 1,
                MinFrameworkBehaviorScore = 1,
                MinMaturityScore = 1,
                MinSpatialPerceptionScore = 1,
                Keywords = GetKeywords("מודיעין", "עבודה עם אנשים", "משרד")
            },

            // --- חיל התקשוב וההגנה בסב"ר ---
            new MilitaryRole
            {
                RoleName = "תוכניתנית (בסמ\"ח)",
                Description = "פיתוח תוכנה ומערכות מידע מבצעיות ותומכות לחימה.",
                CorpsId = corps["חיל התקשוב וההגנה בסב\"ר"].Id,
                MinDapar = 70,
                MinInstructionScore = 1,
                MinPeopleCareScore = 1,
                MinTechnicalActionScore = 4,
                MinManagementOrgScore = 1,
                MinInfoProcessingScore = 4,
                MinCommandScore = 1,
                MinTeamworkScore = 1,
                MinPersistenceScore = 4,
                MinFrameworkBehaviorScore = 1,
                MinMaturityScore = 1,
                MinSpatialPerceptionScore = 1,
                Keywords = GetKeywords("טכנולוגיה", "אתגר", "משרד")
            },
            new MilitaryRole
            {
                RoleName = "מגנת סייבר",
                Description = "הגנה על רשתות המחשב של צה\"ל מפני תקיפות סייבר.",
                CorpsId = corps["חיל התקשוב וההגנה בסב\"ר"].Id,
                MinDapar = 70,
                MinInstructionScore = 1,
                MinPeopleCareScore = 1,
                MinTechnicalActionScore = 4,
                MinManagementOrgScore = 1,
                MinInfoProcessingScore = 4,
                MinCommandScore = 1,
                MinTeamworkScore = 1,
                MinPersistenceScore = 1,
                MinFrameworkBehaviorScore = 1,
                MinMaturityScore = 3,
                MinSpatialPerceptionScore = 1,
                Keywords = GetKeywords("טכנולוגיה", "מודיעין", "אתגר")
            },
            new MilitaryRole
            {
                RoleName = "מנהלת רשת (מר\"מ)",
                Description = "תפעול, תחזוקה ומתן תמיכה טכנית לרשתות מחשוב ותקשורת ביחידות.",
                CorpsId = corps["חיל התקשוב וההגנה בסב\"ר"].Id,
                MinDapar = 50,
                MinInstructionScore = 1,
                MinPeopleCareScore = 1,
                MinTechnicalActionScore = 3,
                MinManagementOrgScore = 3,
                MinInfoProcessingScore = 1,
                MinCommandScore = 1,
                MinTeamworkScore = 3,
                MinPersistenceScore = 1,
                MinFrameworkBehaviorScore = 1,
                MinMaturityScore = 1,
                MinSpatialPerceptionScore = 1,
                Keywords = GetKeywords("טכנולוגיה", "עבודה עם אנשים", "משרד")
            },
            new MilitaryRole
            {
                RoleName = "טכנאית מערכות תקשוב (טמ\"מ)",
                Description = "התקנה, אחזקה ותיקון של ציוד קשר ותקשורת בבסיסים ובשטח.",
                CorpsId = corps["חיל התקשוב וההגנה בסב\"ר"].Id,
                MinDapar = 50,
                MinInstructionScore = 1,
                MinPeopleCareScore = 1,
                MinTechnicalActionScore = 4,
                MinManagementOrgScore = 1,
                MinInfoProcessingScore = 1,
                MinCommandScore = 1,
                MinTeamworkScore = 1,
                MinPersistenceScore = 3,
                MinFrameworkBehaviorScore = 1,
                MinMaturityScore = 1,
                MinSpatialPerceptionScore = 3,
                Keywords = GetKeywords("טכנולוגיה", "שטח")
            },

            // --- חיל האוויר והחלל ---
            new MilitaryRole
            {
                RoleName = "בקרית טיסה",
                Description = "ניהול ושליטה על התנועה האווירית והמטוסים בזמן אמת מחדר הבקרה.",
                CorpsId = corps["חיל האוויר והחלל"].Id,
                MinDapar = 70,
                MinInstructionScore = 1,
                MinPeopleCareScore = 1,
                MinTechnicalActionScore = 1,
                MinManagementOrgScore = 1,
                MinInfoProcessingScore = 4,
                MinCommandScore = 3,
                MinTeamworkScore = 1,
                MinPersistenceScore = 1,
                MinFrameworkBehaviorScore = 1,
                MinMaturityScore = 1,
                MinSpatialPerceptionScore = 4,
                Keywords = GetKeywords("טכנולוגיה", "אתגר", "ארגון וניהול")
            },
            new MilitaryRole
            {
                RoleName = "פקחית טיסה",
                Description = "ניהול המראות ונחיתות ממגדל הפיקוח בבסיסי חיל האוויר.",
                CorpsId = corps["חיל האוויר והחלל"].Id,
                MinDapar = 60,
                MinInstructionScore = 1,
                MinPeopleCareScore = 1,
                MinTechnicalActionScore = 1,
                MinManagementOrgScore = 1,
                MinInfoProcessingScore = 1,
                MinCommandScore = 1,
                MinTeamworkScore = 3,
                MinPersistenceScore = 1,
                MinFrameworkBehaviorScore = 1,
                MinMaturityScore = 3,
                MinSpatialPerceptionScore = 4,
                Keywords = GetKeywords("אתגר", "ארגון וניהול")
            },
            new MilitaryRole
            {
                RoleName = "מדריכת סימולטור",
                Description = "הדרכת טייסים ואנשי צוות אוויר באימונים על מדמה הטיסה.",
                CorpsId = corps["חיל האוויר והחלל"].Id,
                MinDapar = 60,
                MinInstructionScore = 4,
                MinPeopleCareScore = 1,
                MinTechnicalActionScore = 3,
                MinManagementOrgScore = 1,
                MinInfoProcessingScore = 1,
                MinCommandScore = 3,
                MinTeamworkScore = 1,
                MinPersistenceScore = 1,
                MinFrameworkBehaviorScore = 1,
                MinMaturityScore = 1,
                MinSpatialPerceptionScore = 1,
                Keywords = GetKeywords("הדרכה", "טכנולוגיה", "עבודה עם אנשים")
            },
            new MilitaryRole
            {
                RoleName = "חוקרת מודיעין אוויר",
                Description = "איסוף וניתוח מודיעין ייעודי למשימות חיל האוויר.",
                CorpsId = corps["חיל האוויר והחלל"].Id,
                MinDapar = 60,
                MinInstructionScore = 1,
                MinPeopleCareScore = 1,
                MinTechnicalActionScore = 1,
                MinManagementOrgScore = 1,
                MinInfoProcessingScore = 4,
                MinCommandScore = 1,
                MinTeamworkScore = 1,
                MinPersistenceScore = 3,
                MinFrameworkBehaviorScore = 3,
                MinMaturityScore = 1,
                MinSpatialPerceptionScore = 1,
                Keywords = GetKeywords("מודיעין", "משרד")
            },

            // --- חיל הים ---
            new MilitaryRole
            {
                RoleName = "בקרית שליטה ימית (בקש\"ית)",
                Description = "מעקב וזיהוי כלי שיט בגבולות הימיים באמצעות מכ\"ם ותצפיות.",
                CorpsId = corps["חיל הים"].Id,
                MinDapar = 50,
                MinInstructionScore = 1,
                MinPeopleCareScore = 1,
                MinTechnicalActionScore = 1,
                MinManagementOrgScore = 1,
                MinInfoProcessingScore = 1,
                MinCommandScore = 1,
                MinTeamworkScore = 1,
                MinPersistenceScore = 4,
                MinFrameworkBehaviorScore = 1,
                MinMaturityScore = 3,
                MinSpatialPerceptionScore = 4,
                Keywords = GetKeywords("מודיעין", "אתגר", "טכנולוגיה")
            },
            new MilitaryRole
            {
                RoleName = "לוחמת סנפיר",
                Description = "אבטחה ימית של נמלים וכלי שיט של חיל הים על גבי סירות מהירות.",
                CorpsId = corps["חיל הים"].Id,
                MinDapar = 40,
                MinInstructionScore = 1,
                MinPeopleCareScore = 1,
                MinTechnicalActionScore = 1,
                MinManagementOrgScore = 1,
                MinInfoProcessingScore = 1,
                MinCommandScore = 1,
                MinTeamworkScore = 4,
                MinPersistenceScore = 3,
                MinFrameworkBehaviorScore = 1,
                MinMaturityScore = 3,
                MinSpatialPerceptionScore = 1,
                Keywords = GetKeywords("לוחמה", "שטח", "אתגר")
            },

            // --- חיל הגנת הגבולות ולוחמה ---
            new MilitaryRole
            {
                RoleName = "לוחמת חי\"ר גבולות (קרקל/אריות הירדן וכו')",
                Description = "פעילות מבצעית וביטחון שוטף להגנה על גבולות המדינה.",
                CorpsId = corps["חיל הגנת הגבולות ולוחמה"].Id,
                MinDapar = 40,
                MinInstructionScore = 1,
                MinPeopleCareScore = 1,
                MinTechnicalActionScore = 1,
                MinManagementOrgScore = 1,
                MinInfoProcessingScore = 1,
                MinCommandScore = 1,
                MinTeamworkScore = 4,
                MinPersistenceScore = 4,
                MinFrameworkBehaviorScore = 1,
                MinMaturityScore = 3,
                MinSpatialPerceptionScore = 1,
                Keywords = GetKeywords("לוחמה", "שטח", "אתגר")
            },
            new MilitaryRole
            {
                RoleName = "תצפיתנית",
                Description = "תצפית ואיתור איומים בגזרות השונות בחמ\"ל ומתן התרעה לכוחות בשטח.",
                CorpsId = corps["חיל הגנת הגבולות ולוחמה"].Id,
                MinDapar = 40,
                MinInstructionScore = 1,
                MinPeopleCareScore = 1,
                MinTechnicalActionScore = 1,
                MinManagementOrgScore = 1,
                MinInfoProcessingScore = 1,
                MinCommandScore = 1,
                MinTeamworkScore = 1,
                MinPersistenceScore = 4,
                MinFrameworkBehaviorScore = 1,
                MinMaturityScore = 3,
                MinSpatialPerceptionScore = 3,
                Keywords = GetKeywords("שטח", "מודיעין", "אתגר")
            },
            new MilitaryRole
            {
                RoleName = "לוחמת פלח\"ץ (פיקוד העורף)",
                Description = "פעילות מבצעית וחילוץ והצלה באירועי חירום וביטחון שוטף.",
                CorpsId = corps["חיל הגנת הגבולות ולוחמה"].Id,
                MinDapar = 40,
                MinInstructionScore = 1,
                MinPeopleCareScore = 1,
                MinTechnicalActionScore = 1,
                MinManagementOrgScore = 1,
                MinInfoProcessingScore = 1,
                MinCommandScore = 3,
                MinTeamworkScore = 4,
                MinPersistenceScore = 1,
                MinFrameworkBehaviorScore = 1,
                MinMaturityScore = 3,
                MinSpatialPerceptionScore = 1,
                Keywords = GetKeywords("לוחמה", "שטח", "עבודה עם אנשים")
            },

            // --- חיל החינוך והנוער / הדרכה ---
            new MilitaryRole
            {
                RoleName = "מדריכת חי\"ר / שריון / תותחנים",
                Description = "הכשרת לוחמים בתחומי נשק, קשר, תפעול מערכות או שטח.",
                CorpsId = corps["חיל החינוך והנוער / הדרכה"].Id,
                MinDapar = 50,
                MinInstructionScore = 4,
                MinPeopleCareScore = 1,
                MinTechnicalActionScore = 1,
                MinManagementOrgScore = 1,
                MinInfoProcessingScore = 1,
                MinCommandScore = 4,
                MinTeamworkScore = 3,
                MinPersistenceScore = 1,
                MinFrameworkBehaviorScore = 1,
                MinMaturityScore = 1,
                MinSpatialPerceptionScore = 1,
                Keywords = GetKeywords("הדרכה", "שטח", "פיקוד")
            },
            new MilitaryRole
            {
                RoleName = "מ\"כית (מפקדת כיתה)",
                Description = "פיקוד ישיר והכשרת טירונים וטירוניות בבסיסי הטירונות.",
                CorpsId = corps["חיל החינוך והנוער / הדרכה"].Id,
                MinDapar = 50,
                MinInstructionScore = 3,
                MinPeopleCareScore = 1,
                MinTechnicalActionScore = 1,
                MinManagementOrgScore = 1,
                MinInfoProcessingScore = 1,
                MinCommandScore = 4,
                MinTeamworkScore = 1,
                MinPersistenceScore = 1,
                MinFrameworkBehaviorScore = 1,
                MinMaturityScore = 4,
                MinSpatialPerceptionScore = 1,
                Keywords = GetKeywords("פיקוד", "שטח", "אתגר")
            },
            new MilitaryRole
            {
                RoleName = "מש\"קית חינוך",
                Description = "תכנון והעברת פעילויות ערכים, סיורים והסברה לחיילים ביחידה.",
                CorpsId = corps["חיל החינוך והנוער / הדרכה"].Id,
                MinDapar = 50,
                MinInstructionScore = 4,
                MinPeopleCareScore = 4,
                MinTechnicalActionScore = 1,
                MinManagementOrgScore = 3,
                MinInfoProcessingScore = 1,
                MinCommandScore = 1,
                MinTeamworkScore = 1,
                MinPersistenceScore = 1,
                MinFrameworkBehaviorScore = 1,
                MinMaturityScore = 1,
                MinSpatialPerceptionScore = 1,
                Keywords = GetKeywords("הדרכה", "עבודה עם אנשים", "ארגון וניהול")
            },

            // --- חיל השלישות ומשאבי האנוש ---
            new MilitaryRole
            {
                RoleName = "מש\"קית ת\"ש (תנאי שירות)",
                Description = "טיפול ברווחת החיילים, סיוע כלכלי, ביקורי בית וליווי אישי.",
                CorpsId = corps["חיל השלישות ומשאבי האנוש"].Id,
                MinDapar = 50,
                MinInstructionScore = 1,
                MinPeopleCareScore = 4,
                MinTechnicalActionScore = 1,
                MinManagementOrgScore = 3,
                MinInfoProcessingScore = 1,
                MinCommandScore = 1,
                MinTeamworkScore = 1,
                MinPersistenceScore = 1,
                MinFrameworkBehaviorScore = 1,
                MinMaturityScore = 4,
                MinSpatialPerceptionScore = 1,
                Keywords = GetKeywords("עבודה עם אנשים", "ארגון וניהול", "משרד")
            },
            new MilitaryRole
            {
                RoleName = "מאבחנת פסיכוטכנית",
                Description = "ביצוע ראיונות אישיים ואבחונים למלש\"בים בלשכת הגיוס לקביעת נתוניהם.",
                CorpsId = corps["חיל השלישות ומשאבי האנוש"].Id,
                MinDapar = 60,
                MinInstructionScore = 1,
                MinPeopleCareScore = 4,
                MinTechnicalActionScore = 1,
                MinManagementOrgScore = 1,
                MinInfoProcessingScore = 4,
                MinCommandScore = 1,
                MinTeamworkScore = 1,
                MinPersistenceScore = 1,
                MinFrameworkBehaviorScore = 1,
                MinMaturityScore = 4,
                MinSpatialPerceptionScore = 1,
                Keywords = GetKeywords("עבודה עם אנשים", "משרד", "אתגר")
            },
            new MilitaryRole
            {
                RoleName = "מש\"קית שלישות / משאבי אנוש",
                Description = "ניהול רישומים, מצבת כוח אדם, שיבוצים ופניות חיילים ביחידה.",
                CorpsId = corps["חיל השלישות ומשאבי האנוש"].Id,
                MinDapar = 40,
                MinInstructionScore = 1,
                MinPeopleCareScore = 3,
                MinTechnicalActionScore = 1,
                MinManagementOrgScore = 4,
                MinInfoProcessingScore = 1,
                MinCommandScore = 1,
                MinTeamworkScore = 1,
                MinPersistenceScore = 1,
                MinFrameworkBehaviorScore = 3,
                MinMaturityScore = 1,
                MinSpatialPerceptionScore = 1,
                Keywords = GetKeywords("פקידות", "ארגון וניהול", "משרד")
            },
            new MilitaryRole
            {
                RoleName = "פקידה / עוזרת מפקד (לו\"ז)",
                Description = "ניהול יומנים, תיאום פגישות וטיפול אדמיניסטרטיבי בלשכה.",
                CorpsId = corps["חיל השלישות ומשאבי האנוש"].Id,
                MinDapar = 30,
                MinInstructionScore = 1,
                MinPeopleCareScore = 1,
                MinTechnicalActionScore = 1,
                MinManagementOrgScore = 3,
                MinInfoProcessingScore = 1,
                MinCommandScore = 1,
                MinTeamworkScore = 1,
                MinPersistenceScore = 2,
                MinFrameworkBehaviorScore = 3,
                MinMaturityScore = 1,
                MinSpatialPerceptionScore = 1,
                Keywords = GetKeywords("פקידות", "משרד")
            },

            // --- חיל הרפואה ---
            new MilitaryRole
            {
                RoleName = "פרמדיקית",
                Description = "מתן טיפול רפואי מציל חיים בשטח ובמצבי חירום.",
                CorpsId = corps["חיל הרפואה"].Id,
                MinDapar = 60,
                MinInstructionScore = 1,
                MinPeopleCareScore = 1,
                MinTechnicalActionScore = 1,
                MinManagementOrgScore = 1,
                MinInfoProcessingScore = 1,
                MinCommandScore = 1,
                MinTeamworkScore = 4,
                MinPersistenceScore = 4,
                MinFrameworkBehaviorScore = 1,
                MinMaturityScore = 4,
                MinSpatialPerceptionScore = 1,
                Keywords = GetKeywords("שטח", "אתגר", "עבודה עם אנשים")
            },
            new MilitaryRole
            {
                RoleName = "חובשת כללית / קרבית",
                Description = "מתן טיפול רפואי ראשוני במרפאות בסיסיות או בליווי כוחות בשטח.",
                CorpsId = corps["חיל הרפואה"].Id,
                MinDapar = 40,
                MinInstructionScore = 1,
                MinPeopleCareScore = 3,
                MinTechnicalActionScore = 1,
                MinManagementOrgScore = 1,
                MinInfoProcessingScore = 1,
                MinCommandScore = 1,
                MinTeamworkScore = 3,
                MinPersistenceScore = 1,
                MinFrameworkBehaviorScore = 1,
                MinMaturityScore = 3,
                MinSpatialPerceptionScore = 1,
                Keywords = GetKeywords("עבודה עם אנשים", "שטח")
            }
        );
        context.SaveChanges();
    }

    // 4. עדכון פרופיל מינימלי לתפקידים שטרם הוגדר להם MinProfile
    var rolesNeedingProfile = context.MilitaryRoles.Where(r => r.MinProfile == 0).ToList();
    if (rolesNeedingProfile.Any())
    {
        var defaultMinProfiles = new Dictionary<string, int>
        {
            // חיל המודיעין (אמ"ן)
            ["חוקרת מודיעין"] = 45,
            ["מפענחת תצלומי אוויר (תצ\"א)"] = 45,
            ["מאזינה / אלחוטנית (8200)"] = 45,
            ["מש\"קית ביטחון מידע (ב\"מ)"] = 45,

            // חיל התקשוב וההגנה בסב"ר
            ["תוכניתנית (בסמ\"ח)"] = 45,
            ["מגנת סייבר"] = 45,
            ["מנהלת רשת (מר\"מ)"] = 45,
            ["טכנאית מערכות תקשוב (טמ\"מ)"] = 64,

            // חיל האוויר והחלל
            ["בקרית טיסה"] = 64,
            ["פקחית טיסה"] = 64,
            ["מדריכת סימולטור"] = 64,
            ["חוקרת מודיעין אוויר"] = 45,

            // חיל הים
            ["בקרית שליטה ימית (בקש\"ית)"] = 64,
            ["לוחמת סנפיר"] = 82,

            // חיל הגנת הגבולות ולוחמה
            ["לוחמת חי\"ר גבולות (קרקל/אריות הירדן וכו')"] = 72,
            ["תצפיתנית"] = 64,
            ["לוחמת פלח\"ץ (פיקוד העורף)"] = 72,

            // חיל החינוך והנוער / הדרכה
            ["מדריכת חי\"ר / שריון / תותחנים"] = 72,
            ["מ\"כית (מפקדת כיתה)"] = 72,
            ["מש\"קית חינוך"] = 45,

            // חיל השלישות ומשאבי האנוש
            ["מש\"קית ת\"ש (תנאי שירות)"] = 45,
            ["מאבחנת פסיכוטכנית"] = 45,
            ["מש\"קית שלישות / משאבי אנוש"] = 45,
            ["פקידה / עוזרת מפקד (לו\"ז)"] = 45,

            // חיל הרפואה
            ["פרמדיקית"] = 72,
            ["חובשת כללית / קרבית"] = 64
        };

        foreach (var role in rolesNeedingProfile)
        {
            role.MinProfile = defaultMinProfiles.TryGetValue(role.RoleName, out var minP) ? minP : 45;
        }
        context.SaveChanges();
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseSession();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();