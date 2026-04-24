using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OOPAlgoQuizGame.Data;

namespace OOPAlgoQuizGame.Controllers
{
    public class AdminController : Controller
    {
        private readonly QuizDbContext _db;
        public AdminController(QuizDbContext db) => _db = db;

        public async Task<IActionResult> Winners()
        {
            var winners = await _db.Winners
                .OrderByDescending(w => w.Score)
                .ThenBy(w => w.CompletionTimeSeconds)
                .ThenBy(w => w.DateAchieved)
                .ToListAsync();

            return View(winners);
        }
    }
}
