using System.ComponentModel.DataAnnotations;

namespace registrationApp.Data.ViewModels
{
    public class RegistrationTypesViewModel
    {
        [Key]
        public int RegistrationTypeId { get; set; }
        public string UserId { get; set; }
        public string? RegistrationTypeName { get; set; }
        public string? RegistrationTypeDescription { get; set; }

    }
}
