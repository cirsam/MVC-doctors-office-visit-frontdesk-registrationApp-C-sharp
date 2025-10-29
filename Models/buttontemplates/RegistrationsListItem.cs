using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace registrationApp.Models.buttontemplates
{
    public class RegistrationsListItem
    {
       
        public int RegistrationsListItemId { get; set; }

     

        public string? displayText { get; internal set; }
    }
}
