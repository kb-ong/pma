using System;


namespace Micro.Rest.Api.PersonalMessage.Models
{
    public class MemberDetails
    {
        public string MembershipID { get; set; }
        public string MemberCode { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime DOB { get; set; }
        public string Currency { get; set; }
        public DateTime RegistrationDate { get; set; }
        public string RegistrationSite { get; set; }
        public string Country { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
    }
}