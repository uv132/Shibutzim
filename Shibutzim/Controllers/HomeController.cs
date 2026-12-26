using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shibutzim.Data;

namespace Shibutzim.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 1. דף הבית: יצירת משתמש או התחברות (כולל בחירת מורשה וסיסמה)
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(string fullName, bool isAuthorized = false, string? adminPassword = null)
        {
            if (string.IsNullOrWhiteSpace(fullName))
            {
                ViewBag.Error = "נא להזין שם מלא כדי להמשיך.";
                return View();
            }

            if (isAuthorized)
            {
                if (adminPassword != "1234")
                {
                    ViewBag.Error = "סיסמת מורשה שגויה! לא ניתן להיכנס כמורשה.";
                    return View();
                }
                HttpContext.Session.SetString("IsAuthorized", "true");
            }
            else
            {
                HttpContext.Session.Remove("IsAuthorized");
            }

            var trimmedName = fullName.Trim();

            var candidate = await _context.Candidates
                .FirstOrDefaultAsync(c => c.FullName == trimmedName);

            if (candidate == null)
            {
                candidate = new Candidate { FullName = trimmedName };
                _context.Candidates.Add(candidate);
                await _context.SaveChangesAsync();
            }

            // שמירת פרטי המשתמש ב-Session כדי שאייקון המעטפה יעבוד גם למשתמש רגיל
            HttpContext.Session.SetInt32("CandidateId", candidate.Id);
            HttpContext.Session.SetString("CandidateName", candidate.FullName);

            if (candidate.Dapar > 0)
            {
                return RedirectToAction(nameof(Results), new { id = candidate.Id });
            }

            return RedirectToAction(nameof(Questionnaire), new { id = candidate.Id });
        }

        // 2. דף השאלון
        [HttpGet]
        public async Task<IActionResult> Questionnaire(int id)
        {
            var candidate = await _context.Candidates
                .Include(c => c.SelectedKeywords)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (candidate == null) return NotFound();

            ViewBag.Keywords = await _context.Keywords.ToListAsync();
            return View(candidate);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Questionnaire(int id, Candidate model, int[] selectedKeywordIds)
        {
            var candidate = await _context.Candidates
                .Include(c => c.SelectedKeywords)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (candidate == null) return NotFound();

            candidate.Dapar = model.Dapar;
            candidate.InstructionScore = model.InstructionScore;
            candidate.PeopleCareScore = model.PeopleCareScore;
            candidate.TechnicalActionScore = model.TechnicalActionScore;
            candidate.ManagementOrgScore = model.ManagementOrgScore;
            candidate.InfoProcessingScore = model.InfoProcessingScore;
            candidate.CommandScore = model.CommandScore;
            candidate.TeamworkScore = model.TeamworkScore;
            candidate.PersistenceScore = model.PersistenceScore;
            candidate.FrameworkBehaviorScore = model.FrameworkBehaviorScore;
            candidate.MaturityScore = model.MaturityScore;
            candidate.SpatialPerceptionScore = model.SpatialPerceptionScore;

            candidate.SelectedKeywords.Clear();
            if (selectedKeywordIds != null && selectedKeywordIds.Length > 0)
            {
                var keywords = await _context.Keywords
                    .Where(k => selectedKeywordIds.Contains(k.Id))
                    .ToListAsync();

                // בדיקת זוגות סותרים בצד השרת
                var conflictingPairs = new List<(string WordA, string WordB)>
                {
                    ("שטח", "משרד"),
                    ("יומיות", "בסיס סגור"),
                    ("עבודה פיזית", "מול מחשב"),
                    ("עבודת צוות", "עבודה עצמאית")
                };

                var selectedWords = keywords.Select(k => k.Word.Trim()).ToList();
                foreach (var pair in conflictingPairs)
                {
                    if (selectedWords.Contains(pair.WordA) && selectedWords.Contains(pair.WordB))
                    {
                        ModelState.AddModelError("", $"לא ניתן לבחור יחד את מילות המפתח \"{pair.WordA}\" ו-\"{pair.WordB}\".");
                        ViewBag.Keywords = await _context.Keywords.ToListAsync();
                        return View(candidate);
                    }
                }

                candidate.SelectedKeywords.AddRange(keywords);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Results), new { id = candidate.Id });
        }

        // 3. דף התוצאות
        [HttpGet]
        public async Task<IActionResult> Results(int id)
        {
            var candidate = await _context.Candidates
                .Include(c => c.SelectedKeywords)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (candidate == null) return NotFound();

            var selectedIds = candidate.SelectedKeywords.Select(k => k.Id).ToList();

            var allRoles = await _context.MilitaryRoles
                .Include(r => r.Corps)
                .Include(r => r.Keywords)
                .ToListAsync();

            var matchingRoles = allRoles.Where(r =>
                candidate.Dapar >= r.MinDapar &&
                candidate.InstructionScore >= r.MinInstructionScore &&
                candidate.PeopleCareScore >= r.MinPeopleCareScore &&
                candidate.TechnicalActionScore >= r.MinTechnicalActionScore &&
                candidate.ManagementOrgScore >= r.MinManagementOrgScore &&
                candidate.InfoProcessingScore >= r.MinInfoProcessingScore &&
                candidate.CommandScore >= r.MinCommandScore &&
                candidate.TeamworkScore >= r.MinTeamworkScore &&
                candidate.PersistenceScore >= r.MinPersistenceScore &&
                candidate.FrameworkBehaviorScore >= r.MinFrameworkBehaviorScore &&
                candidate.MaturityScore >= r.MinMaturityScore &&
                candidate.SpatialPerceptionScore >= r.MinSpatialPerceptionScore &&
                (selectedIds.Count == 0 || r.Keywords.Any(k => selectedIds.Contains(k.Id)))
            ).ToList();

            ViewBag.CandidateName = candidate.FullName;
            ViewBag.CandidateId = candidate.Id;
            return View(matchingRoles);
        }

        // 4. דף תפקיד בודד (כולל בדיקת מורשה לשאלות)
        [HttpGet]
        public async Task<IActionResult> RoleDetails(int id, int? candidateId)
        {
            var role = await _context.MilitaryRoles
                .Include(r => r.Corps)
                .Include(r => r.Keywords)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (role == null) return NotFound();

            ViewBag.CandidateId = candidateId ?? HttpContext.Session.GetInt32("CandidateId");
            ViewBag.IsAuthorized = HttpContext.Session.GetString("IsAuthorized") == "true";

            if (ViewBag.CandidateId != null)
            {
                var candidate = await _context.Candidates.FindAsync((int)ViewBag.CandidateId);
                ViewBag.CandidateName = candidate?.FullName;
            }

            ViewBag.PendingQuestions = await _context.RoleQuestions
                .Where(q => q.MilitaryRoleId == id && (q.AnswerText == null || q.AnswerText.Trim() == ""))
                .OrderByDescending(q => q.CreatedAt)
                .ToListAsync();

            return View(role);
        }
    }
}