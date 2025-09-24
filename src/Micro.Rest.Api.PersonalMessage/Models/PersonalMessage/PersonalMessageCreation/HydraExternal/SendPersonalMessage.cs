using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using static Micro.Rest.Api.PersonalMessage.Models.Enums;
using System.Linq;
using System.Text.RegularExpressions;

namespace Micro.Rest.Api.PersonalMessage.Models
{
    public class SendPersonalMessage
    {
        public string SalesforceRefID { get; set; }

        public string JourneyID { get; set; }

        public string JourneyName { get; set; }

        public string CommPointID { get; set; }

        public string CommPointName { get; set; }

        public string ThirdPartyApi { get;set; }

        [Required]
        public string ApplicableSite { get; set; }

        [Required]
        public string PushNotification { get; set; }

        [Required]
        public int MessageTypeID { get; set; }

        [Required]
        public int MessageTypeOptionID { get; set; }

        [Required]
        public DateTime SendDate { get; set; }

        [Required]
        public DateTime ExpireDate { get; set; }
        public CustomVariableInput CustomVariableInput { get; set; }
        [Required]
        public List<string> SendTo { get; set; }

        public List<MessageContent> MessageContent { get; set; }

        public List<string> CustomValidation()
        {
            string InvalidErrorMessage = "'{0}' Value Invalid. Eg: {1}. ";
            List<string> errorMessageList = new List<string>();

            List<ApplicableSiteEnum> validApplicableSites = Enum.GetValues(typeof(ApplicableSite))
                .Cast<ApplicableSite>()
                .Select(e => new ApplicableSiteEnum { Value = (int)e, Name = e.ToString() })
                .ToList();

            if (!IsValidApplicableSite(validApplicableSites))
            {
                errorMessageList.Add(string.Format(
                    InvalidErrorMessage,
                    "Applicable Site",
                    BuildErrorMessageForList(
                        validApplicableSites.Select(x => x.Value).ToArray(),
                        validApplicableSites.Select(x => x.Name).ToArray())
                ));
            }

            return errorMessageList;
        }
        private bool IsValidApplicableSite(List<ApplicableSiteEnum> validApplicableSites)
        {
            Regex digitOnly = new Regex(@"^\d+$");

            if (!string.IsNullOrEmpty(this.ApplicableSite))
            {
                foreach (var intString in this.ApplicableSite.Split(',').ToList())
                {
                    if (!digitOnly.IsMatch(intString) || !validApplicableSites.Any(x => x.Value == Convert.ToInt32(intString)))
                    {
                        return false;
                    }
                }
            }

            return true;
        }
        private string BuildErrorMessageForList(int[] value, string[] name)
        {
            List<string> enumList = new List<string>();

            for (int i = 0; i < value.Length; i++)
            {
                enumList.Add(string.Format("{0} - {1}", value[i], name[i]));
            }

            return string.Format(string.Join(", ", enumList));
        }
    }
    public class ApplicableSiteEnum
    {
        public int Value { get; set; }
        public string Name { get; set; }
    }
}