using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OOPAlgoQuizGame.Data;
using OOPAlgoQuizGame.Models;
using OOPAlgoQuizGame.ViewModels;
using System.Text.Json;

namespace OOPAlgoQuizGame.Controllers
{
    public class QuizController : Controller
    {
        private readonly QuizDbContext _db;
        private const string SESSION_KEY = "QuizSession";

        public QuizController(QuizDbContext db)
        {
            _db = db;
        }

        // -------------------------
        // Select Category
        // -------------------------
        [HttpGet]
        public IActionResult SelectCategory()
        {
            return View();
        }

        // -------------------------
        // Register
        // -------------------------
        [HttpGet]
        public IActionResult Register(string? category)
        {
            ViewBag.Category = category ?? "";
            return View();
        }

        [HttpPost]
        public IActionResult Register(string name, string email, string? category)
        {
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(email))
            {
                ViewBag.Error = "كل الحقول مطلوبة.";
                ViewBag.Category = category ?? "";
                return View();
            }

            var session = new QuizSessionViewModel
            {
                Name = name.Trim(),
                Email = email.Trim(),
                QuestionIds = new List<int>(),
                CurrentIndex = 0,
                CorrectAnswers = 0,
                StartedAtUtc = DateTime.UtcNow,
                DurationSeconds = 300 // ⏱️ 5 minutes
            };

            SaveSession(session);

            return RedirectToAction(nameof(Question));
        }

        // -------------------------
        // Question
        // -------------------------
        [HttpGet]
        public async Task<IActionResult> Question()
        {
            var session = LoadSession();
            if (session == null)
                return RedirectToAction(nameof(Register));

            // ⛔ TIMER CHECK (SERVER SIDE)
            if (IsTimeUp(session))
                return RedirectToAction(nameof(Result));

            if (session.QuestionIds == null || session.QuestionIds.Count == 0)
            {
                var ids = await _db.Questions
                    .OrderBy(x => Guid.NewGuid())
                    .Take(10)
                    .Select(x => x.Id)
                    .ToListAsync();

                if (!ids.Any())
                {
                    ViewBag.Error = "مفيش أسئلة متاحة دلوقتي.";
                    return View();
                }

                session.QuestionIds = ids;
                session.CurrentIndex = 0;
                session.CorrectAnswers = 0;
                session.StartedAtUtc = DateTime.UtcNow;

                SaveSession(session);
            }

            if (session.CurrentIndex >= session.QuestionIds.Count)
                return RedirectToAction(nameof(Result));

            var questionId = session.QuestionIds[session.CurrentIndex];
            var question = await _db.Questions.FindAsync(questionId);

            if (question == null)
                return RedirectToAction(nameof(Result));

            var lastCorrect = TempData["LastCorrect"] as string;
            if (!string.IsNullOrEmpty(lastCorrect))
            {
                ViewBag.LastFeedback = new
                {
                    IsCorrect = lastCorrect == "true",
                    Selected = TempData["LastSelected"] as string ?? "",
                    CorrectLetter = TempData["LastCorrectLetter"] as string ?? "",
                    CorrectText = TempData["LastCorrectText"] as string ?? "",
                    Explanation = TempData["LastExplanation"] as string ?? ""
                };
            }

            ViewBag.Session = session;
            ViewBag.Progress = (int)((double)session.CurrentIndex / session.QuestionIds.Count * 100);

            return View(question);
        }

        // -------------------------
        // Answer
        // -------------------------
        [HttpPost]
        public async Task<IActionResult> Answer(int questionId, string selectedAnswer)
        {
            var session = LoadSession();
            if (session == null)
                return RedirectToAction(nameof(Register));

            if (IsTimeUp(session))
                return RedirectToAction(nameof(Result));

            var expectedQuestionId = session.QuestionIds[session.CurrentIndex];
            if (questionId != expectedQuestionId)
                return RedirectToAction(nameof(Question));

            var question = await _db.Questions.FindAsync(questionId);

            if (question != null && !string.IsNullOrWhiteSpace(selectedAnswer))
            {
                bool isCorrect = string.Equals(
                    selectedAnswer.Trim(),
                    question.CorrectAnswer,
                    StringComparison.OrdinalIgnoreCase);

                if (isCorrect)
                    session.CorrectAnswers++;

                SaveSession(session);

                string correctLetter = question.CorrectAnswer ?? "";
                string correctText = correctLetter switch
                {
                    "A" => question.OptionA,
                    "B" => question.OptionB,
                    "C" => question.OptionC,
                    "D" => question.OptionD,
                    _ => ""
                };

                TempData["LastCorrect"] = isCorrect ? "true" : "false";
                TempData["LastSelected"] = selectedAnswer;
                TempData["LastCorrectLetter"] = correctLetter;
                TempData["LastCorrectText"] = correctText;
                TempData["LastExplanation"] = question.Explanation ?? "";
            }

            return RedirectToAction(nameof(Question));
        }

        // -------------------------
        // Continue
        // -------------------------
        [HttpPost]
        public IActionResult Continue()
        {
            var session = LoadSession();
            if (session == null)
                return RedirectToAction(nameof(Register));

            if (IsTimeUp(session))
                return RedirectToAction(nameof(Result));

            session.CurrentIndex++;
            SaveSession(session);

            return RedirectToAction(nameof(Question));
        }

        // -------------------------
        // Result
        // -------------------------
        [HttpGet]
        public async Task<IActionResult> Result()
        {
            var session = LoadSession();
            if (session == null)
                return RedirectToAction(nameof(Register));

            if (session.StartedAtUtc != default)
            {
                session.CompletionTimeSeconds = Math.Min(
                    session.DurationSeconds,
                    (DateTime.UtcNow - session.StartedAtUtc).TotalSeconds
                );
            }

            if (session.Score >= 70)
            {
                bool exists = await _db.Winners.AnyAsync(w =>
                    w.Email == session.Email &&
                    w.Score == session.Score &&
                    Math.Abs(w.CompletionTimeSeconds - session.CompletionTimeSeconds) < 1);

                if (!exists)
                {
                    _db.Winners.Add(new Winner
                    {
                        Name = session.Name,
                        Email = session.Email,
                        Score = session.Score,
                        CompletionTimeSeconds = session.CompletionTimeSeconds,
                        DateAchieved = DateTime.UtcNow
                    });

                    await _db.SaveChangesAsync();
                }
            }

            HttpContext.Session.Remove("QuizSession");

            return View(session);
        }
        // -------------------------
        // Helpers
        // -------------------------
        private bool IsTimeUp(QuizSessionViewModel session)
        {
            var elapsed = (DateTime.UtcNow - session.StartedAtUtc).TotalSeconds;
            return elapsed >= session.DurationSeconds;
        }

        private QuizSessionViewModel? LoadSession()
        {
            var json = HttpContext.Session.GetString(SESSION_KEY);
            return string.IsNullOrEmpty(json)
                ? null
                : JsonSerializer.Deserialize<QuizSessionViewModel>(json);
        }

        private void SaveSession(QuizSessionViewModel session)
        {
            HttpContext.Session.SetString(
                SESSION_KEY,
                JsonSerializer.Serialize(session));
        }
    }
}