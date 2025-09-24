using System;
using System.Collections.Generic;
using System.Data;
using Micro.Rest.Api.PersonalMessage.Interfaces;

namespace Micro.Rest.Api.PersonalMessage.Models
{
    ///<Summary>
    /// Personal Message 
    ///</Summary>
    public class PersonalMessageRecordResponse : ExceptionResponse
    {
        public PersonalMessageRecordResponse() { }

        public PersonalMessageRecordResponse(PMHydraCreationRequest request)
        {
            this.PersonalMessage = new PersonalMessageRecord(request);
            this.PersonaMessageLangList = new List<PersonalMessageLang>();

            /*add primary content lang*/
            this.PersonaMessageLangList.Insert(0, new PersonalMessageLang
            {
                MessageID = (int?)null,
                ParentMessageID = this.PersonalMessage.MessageID,
                LanguageCode = this.PersonalMessage.LanguageCode,
                Title = this.PersonalMessage.Title,
                Content = this.PersonalMessage.Content,
                AppTitle = this.PersonalMessage.AppTitle,
                ApplyAppLinkURL = this.PersonalMessage.ApplyAppLinkURL,
                AppLinkURL = this.PersonalMessage.AppLinkURL,
                AppContent = this.PersonalMessage.AppContent,
                CreationDate = this.PersonalMessage.CreationDate,
                UpdatedDate = this.PersonalMessage.UpdatedDate,
                IsDefault = true
            });

            /*add secondary content lang*/
            foreach (HydraMessageContentLang contentLang in request.MessageContentLang)
            {
                this.PersonaMessageLangList.Add(new PersonalMessageLang(contentLang));
            }
        }

        public PersonalMessageRecord PersonalMessage { get; set; }
        public List<PersonalMessageLang> PersonaMessageLangList { get; set; }
    }
}
