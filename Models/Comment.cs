using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using IssueTrackerApi.Models;
namespace IssueTrackerApi.Models
{
    public class Comment
    {
        public int Id { get; set; }
        public int IssueId { get; set; }
        [Required, EmailAddress]
        public string AuthorEmail { get; set; } = string.Empty;
        [Required]
        public string Body { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        [JsonIgnore]
        public Issue? Issue { get; set; }
    }
}