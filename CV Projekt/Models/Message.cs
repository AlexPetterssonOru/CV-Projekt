using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations.Schema;

namespace CV_Projekt.Models
{
    public class Message
    {
        public int MessageId { get; set; }
        public string Title { get; set; } = "";
        public string Content { get; set; } = "";
        public DateTime SentAt { get; set; } = DateTime.UtcNow;
        public bool IsRead { get; set; } = false;

        //skicakre av med
        public string SenderId { get; set; } = null!;
        [ForeignKey("SenderId")]
        public ApplicationUser? Sender { get; set; }

        //mottagare av med
        public string ReceiverId { get; set; } = null!;
        [ForeignKey("ReceiverId")]
        public ApplicationUser? Receiver { get; set; }
    }
}
