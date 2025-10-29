using System.ComponentModel.DataAnnotations;

namespace registrationApp.Models
{
    public class RegistrationsListItemsOptions
    {
        [Key]
        public int RegistrationsListItemsOptionsId { get; set; }



        public string? displayText { get; internal set; }
    }
}
