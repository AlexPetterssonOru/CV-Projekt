using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations.Schema;

namespace CV_Projekt.Models
{
    public class Project
    {
        public int ProjectId { get; set; }
        public string Title { get; set; } = "";
        public string Description { get; set; } = "";
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        //länk till skapare, 1:N
        public string CreatedByUserId { get; set; } = "";
        [ForeignKey("CreatedByUserId")]
        public ApplicationUser? CreatedByUser { get; set; }

        //länk till användare, dehär är för M:N relationen
        public ICollection<ApplicationUser> Users { get; set; } = new List<ApplicationUser>();
    }
}
