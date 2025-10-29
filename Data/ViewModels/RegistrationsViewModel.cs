using Microsoft.AspNetCore.Mvc.Rendering;
using registrationApp.Models;
using registrationApp.Models.buttontemplates;
using System.ComponentModel.DataAnnotations;

namespace registrationApp.Data.ViewModels
{
    public class RegistrationsViewModel
    {
        [Key]
        public int RregistratonIds { get; set; }
        public string? UserId { get; set; }

        public int SelectedRegistrationTypeId { get; set; }

        public IEnumerable<RegistrationsListItem>? RegistrationistrationTypes { get; set; }
        public DateTime VisitTime { get; set; }
        public DateTime NextVisitDate { get; set; }
        public string? FirstName { get; set; }
        public string LastName { get; set; }
        public string EmailAddress { get; set; }
        public string PhoneNumber { get; set; }
        public string? Notes { get; set; }
        public int emailconcernt { get; set; }
        public int Phoneconcernt { get; set; }
        public int Privacyconcernt { get; set; }



        public List<RegistrationsListItem>? RegistrationsListItemModel { get; set; }
        public List<RegistrationsListItemsOptions>? RegistrationsListOptionsModel { get; set; }


    }

}
