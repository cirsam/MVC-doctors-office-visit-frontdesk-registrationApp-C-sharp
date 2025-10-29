namespace registrationApp.Data
{
    public class VisitInformation
    {
        public int VisitInformationId {get;set;}
        public string? UserId { get; set; }
        //patient information
        public int PatientId { get; set; }

        public string? PatientFirstName {get;set;}
        public  string? PatientLastName {get;set;}
        public  string? PatientAddressLine1 {get;set;}
        public  string? PatientAddressLine2 {get;set;}
        public string? PatientPhoneNumber { get; set; }
        public string? PatientEmailAddress { get; set; }
        
        //patient vitals
        public int systolicheartbeat{get;set;}
        public int diastolicheartbeat{get;set;}
        public int patientPulse{get;set;}
        public int patientBodyTemperature {get;set;}
        public int patientheight {get;set;}
        public int patientBMI {get;set;}
        public int patientweight {get;set;}
        // Patient insurance infrodrmation
        public string? InsuranceProviderName { get; set; }
        public string? InsuranceProviderId { get; set; }
        public string? PatientInsuranceIdNumber { get; set; }
        public string? PatientInsurancegroupIdNumber { get; set; }
        // visit information
        public int VisitTypeId { get; set; }
        public DateTime VisitDate { get;set;}
        public DateTime NextvisitDate { get;set;}
   public string? VisitNotes { get; set; }
   public string? visitsammarry { get; set; }
   public string? Medicationslist { get; set; }
   public string? MedicationslistCnges { get; set; }
        
    

    }
}