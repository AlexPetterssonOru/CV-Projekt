using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations.Schema;

namespace CV_Projekt.Models
{
    public class ApplicationUser : IdentityUser
    {
        //genom att instansiera egenskapen med '= ""', tar vi bort äckliga gröna varningen under texten
        //eftersom att denna model ärver från IdentityUser kommer redan Id, telefonnummer, email, och lösenord
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public bool IsPrivate { get; set; } = false;
        public string? Address { get; set; } = "";

        //länk till projekt
        public ICollection<Project> Projects { get; set; } = new List<Project>();

        //meddelanden
        public ICollection<Message> SentMessages { get; set; } = new List<Message>();

        public ICollection<Message> ReceivedMessages { get; set; } = new List<Message>();
    }
}
