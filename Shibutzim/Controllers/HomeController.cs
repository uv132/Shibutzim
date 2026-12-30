using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shibutzim.Data;

namespace Shibutzim.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        private static readonly HashSet<int> ValidProfiles = new() { 0, 21, 25, 45, 64, 72, 82, 97 };
        private static readonly HashSet<int> ValidDapars = new() { 0, 10, 20, 30, 40, 50, 60, 70, 80, 90 };

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 1. דף הבית: הצגת נתוני המשתמשת המחוברת
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var candidateId = HttpContext.Session.GetInt32("CandidateId");
            if (!candidateId.HasValue)
            {
                return RedirectToAction("Login", "Account");
            }

            var candidate = await _context.Candidates
                .Include(c => c.SelectedKeywords)
                .FirstOrDefaultAsync(c => c.Id == candidateId.Value);

            if (candidate == null)
            {
                HttpContext.Session.Clear();
                return RedirectToAction("Login", "Account");
            }

            return View(candidate);
        }

        // עדכון שם מלא, דפ"ר ופרופיל רפואי מדף הבית
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateBasicDetails(string fullName, int dapar, int profile)
        {
            var candidateId = HttpContext.Session.GetInt32("CandidateId");
            if (!candidateId.HasValue)
            {
                return RedirectToAction("Login", "Account");
            }

            if (string.IsNullOrWhiteSpace(fullName))
            {
                TempData["ErrorMessage"] = "נא להזין שם מלא.";
                return RedirectToAction(nameof(Index));
            }

            if (!ValidDapars.Contains(dapar))
            {
                TempData["ErrorMessage"] = "ערך הדפ\"ר אינו תקין.";
                return RedirectToAction(nameof(Index));
            }

            if (!ValidProfiles.Contains(profile))
            {
                TempData["ErrorMessage"] = "ערך הפרופיל הרפואי אינו תקין.";
                return RedirectToAction(nameof(Index));
            }

            var candidate = await _context.Candidates
                .FirstOrDefaultAsync(c => c.Id == candidateId.Value);

            if (candidate == null)
            {
                HttpContext.Session.Clear();
                return RedirectToAction("Login", "Account");
            }

            candidate.FullName = fullName.Trim();
            candidate.Dapar = dapar;
            candidate.Profile = profile;
            await _context.SaveChangesAsync();

            HttpContext.Session.SetString("CandidateName", candidate.FullName);

            TempData["SuccessMessage"] = "הנתונים האישיים עודכנו בהצלחה!";
            return RedirectToAction(nameof(Index));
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

            // מעדכנים פרופיל רק אם נשלח ערך תקין מהטופס, כדי לא לאפס פרופיל שכבר הוזן בדף הבית
            if (model.Profile > 0 && ValidProfiles.Contains(model.Profile))
            {
                candidate.Profile = model.Profile;
            }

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

        // 3. דף התוצאות (סינון סף לדפ"ר, פרופיל ומילות מפתח + גמישות קטנה בציוני יום המאה)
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

            var matchingRoles = allRoles
                .Where(r =>
                    candidate.Dapar >= r.MinDapar &&
                    (candidate.Profile == 0 || candidate.Profile >= r.MinProfile) &&
                    (selectedIds.Count == 0 || r.Keywords.Any(k => selectedIds.Contains(k.Id))))
                .Select(r =>
                {
                    var gaps = new[]
                    {
                        Math.Max(0, r.MinInstructionScore - candidate.InstructionScore),
                        Math.Max(0, r.MinPeopleCareScore - candidate.PeopleCareScore),
                        Math.Max(0, r.MinTechnicalActionScore - candidate.TechnicalActionScore),
                        Math.Max(0, r.MinManagementOrgScore - candidate.ManagementOrgScore),
                        Math.Max(0, r.MinInfoProcessingScore - candidate.InfoProcessingScore),
                        Math.Max(0, r.MinCommandScore - candidate.CommandScore),
                        Math.Max(0, r.MinTeamworkScore - candidate.TeamworkScore),
                        Math.Max(0, r.MinPersistenceScore - candidate.PersistenceScore),
                        Math.Max(0, r.MinFrameworkBehaviorScore - candidate.FrameworkBehaviorScore),
                        Math.Max(0, r.MinMaturityScore - candidate.MaturityScore),
                        Math.Max(0, r.MinSpatialPerceptionScore - candidate.SpatialPerceptionScore)
                    };

                    return new
                    {
                        Role = r,
                        TotalGap = gaps.Sum(),
                        MaxSingleGap = gaps.Max()
                    };
                })
                .Where(x => x.MaxSingleGap <= 1 && x.TotalGap <= 2)
                .OrderBy(x => x.TotalGap)
                .ThenByDescending(x => x.Role.Keywords.Count(k => selectedIds.Contains(k.Id)))
                .Select(x => x.Role)
                .ToList();

            ViewBag.CandidateName = candidate.FullName;
            ViewBag.CandidateId = candidate.Id;
            ViewBag.CandidateProfile = candidate.Profile;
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

            ViewBag.AnsweredQuestions = await _context.RoleQuestions
                .Where(q => q.MilitaryRoleId == id && q.AnswerText != null && q.AnswerText.Trim() != "")
                .OrderByDescending(q => q.CreatedAt)
                .ToListAsync();

            ViewBag.PendingQuestions = await _context.RoleQuestions
                .Where(q => q.MilitaryRoleId == id && (q.AnswerText == null || q.AnswerText.Trim() == ""))
                .OrderByDescending(q => q.CreatedAt)
                .ToListAsync();

            return View(role);
        }

        // 5. שליחת שאלה חדשה
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AskQuestion(int roleId, int? candidateId, string questionText, bool isAnonymous = false)
        {
            if (!string.IsNullOrWhiteSpace(questionText))
            {
                string? realName = null;
                var effectiveCandidateId = candidateId ?? HttpContext.Session.GetInt32("CandidateId");

                if (!isAnonymous)
                {
                    if (effectiveCandidateId.HasValue)
                    {
                        var candidate = await _context.Candidates.FindAsync(effectiveCandidateId.Value);
                        realName = candidate?.FullName;
                    }
                    else
                    {
                        realName = HttpContext.Session.GetString("CandidateName");
                    }
                }

                var question = new RoleQuestion
                {
                    MilitaryRoleId = roleId,
                    QuestionText = questionText.Trim(),
                    IsAnonymous = isAnonymous,
                    AskerName = isAnonymous ? null : realName,
                    CreatedAt = DateTime.Now
                };

                _context.RoleQuestions.Add(question);
                await _context.SaveChangesAsync();
                TempData["QuestionMessage"] = "השאלה נשלחה בהצלחה ותפורסם לאחר מענה!";
            }

            return RedirectToAction(nameof(RoleDetails), new { id = roleId, candidateId });
        }

        // 6. מענה על שאלה (למורשים בלבד)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AnswerQuestion(int questionId, int roleId, int? candidateId, string answerText)
        {
            if (HttpContext.Session.GetString("IsAuthorized") != "true")
            {
                TempData["AdminError"] = "רק משתמש מורשה יכול לענות על שאלות.";
                return RedirectToAction(nameof(RoleDetails), new { id = roleId, candidateId });
            }

            var question = await _context.RoleQuestions.FindAsync(questionId);
            if (question != null && !string.IsNullOrWhiteSpace(answerText))
            {
                question.AnswerText = answerText.Trim();
                await _context.SaveChangesAsync();
                TempData["QuestionMessage"] = "התשובה פורסמה בהצלחה!";
            }

            return RedirectToAction(nameof(RoleDetails), new { id = roleId, candidateId });
        }

        // 7. אינבוקס: למורשה מציג שאלות פתוחות בלבד, למשתמש רגיל מציג שאלות שלו שנענו
        [HttpGet]
        public async Task<IActionResult> Inbox()
        {
            var isAuthorized = HttpContext.Session.GetString("IsAuthorized") == "true";
            ViewBag.IsAuthorized = isAuthorized;

            if (isAuthorized)
            {
                var pendingQuestions = await _context.RoleQuestions
                    .Include(q => q.MilitaryRole)
                    .Where(q => q.AnswerText == null || q.AnswerText.Trim() == "")
                    .OrderByDescending(q => q.CreatedAt)
                    .ToListAsync();

                return View(pendingQuestions);
            }

            var candidateName = HttpContext.Session.GetString("CandidateName");
            if (string.IsNullOrEmpty(candidateName))
            {
                return RedirectToAction(nameof(Index));
            }

            var myAnsweredQuestions = await _context.RoleQuestions
                .Include(q => q.MilitaryRole)
                .Where(q => q.AskerName == candidateName && q.AnswerText != null && q.AnswerText.Trim() != "")
                .OrderByDescending(q => q.CreatedAt)
                .ToListAsync();

            return View(myAnsweredQuestions);
        }

        // 8. מחיקת שאלה (למורשים בלבד)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteQuestion(int questionId, string? returnUrl = null, int? roleId = null, int? candidateId = null)
        {
            if (HttpContext.Session.GetString("IsAuthorized") != "true")
            {
                TempData["AdminError"] = "רק משתמש מורשה יכול למחוק שאלות.";
                return RedirectToAction(nameof(Index));
            }

            var question = await _context.RoleQuestions.FindAsync(questionId);
            if (question != null)
            {
                _context.RoleQuestions.Remove(question);
                await _context.SaveChangesAsync();
                TempData["QuestionMessage"] = "השאלה נמחקה בהצלחה!";
            }

            if (returnUrl == "RoleDetails" && roleId.HasValue)
            {
                return RedirectToAction(nameof(RoleDetails), new { id = roleId.Value, candidateId });
            }

            return RedirectToAction(nameof(Inbox));
        }
    }
}