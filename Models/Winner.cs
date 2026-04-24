using System.ComponentModel.DataAnnotations;

namespace OOPAlgoQuizGame.Models
{
    public class Winner
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        public double Score { get; set; }

        // Time taken (in seconds) to complete the quiz — used for ranking ties by completion time.
        public double CompletionTimeSeconds { get; set; } = 0;

        public DateTime DateAchieved { get; set; } = DateTime.UtcNow;
    }
}
