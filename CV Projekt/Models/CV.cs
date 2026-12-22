using Microsoft.AspNetCore.Identity;
using System.Reflection.Metadata;

namespace CV_Projekt.Models
{
    public class CV
    {
        public string CVId { get; set; }
        public string Title { get; set; } = "";
        public string MainText { get; set; } = "";
        public string? Skills { get; set; } = "";
        public string? Education { get; set; } = "";
        public string? PreviousExperience { get; set; } = "";
        public string Picture { get; set; } = "";

        //länk till user
        public ApplicationUser? User { get; set; }
        public string UserId { get; set; } = "";
    }
}
