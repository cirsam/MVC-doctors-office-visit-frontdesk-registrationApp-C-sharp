using System.ComponentModel.DataAnnotations;

namespace registrationApp.Data
{
    public class VisitType
    {
        [Key]
        public int VisitTypeId { get; set; }
        public string? UserId { get; set; }
        public string? VisitTpeName { get; set; }
        public string? VisitTypeDescription { get; set; }
    }
}