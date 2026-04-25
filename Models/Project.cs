
using System.ComponentModel.DataAnnotations;
namespace IssueTrackerApi.Models {

    public class Project {
        public int id { get; set; }
        [Required, MaxLength(100)]
       public string Name { get; set; }= string.Empty;
        public DateTime CreatedAt { get; set; }


    }
}