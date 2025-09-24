using Micro.Rest.Api.PersonalMessage.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Micro.Rest.Api.PersonalMessage.Models
{
    public class PersonalMessageItemHydra : IPersonalMessageFilterHydra, IPersonalMessageLangHydra
    {
        public virtual int? MessageID { get; set; }
        //public virtual int? UsedTemplateID { get; set; }
        public virtual string PushNotification { get; set; }

        public string ApplicableSite { get; set; }
        public virtual string MessageTypeName { get; set; }
        public virtual string MessageTypeOptionName { get; set; }
        public virtual string MessageStatusName { get; set; }
        public virtual string DeliveryStateName { get; set; }
        public virtual string DocumentTypeName { get; set; }

        public virtual DateTime CreationDate { get; set; }
        public virtual DateTime? UpdatedDate { get; set; }
        //public virtual DateTime? UpdatedDateFrom { get; set; }
        //public virtual DateTime? UpdatedDateTo { get; set; }
        //for PersonalMessageClass
        public virtual bool IsShow { get; set; }
        public virtual bool IsDeleted { get; set; }
        public virtual DateTime? SendOn { get; set; }
        public virtual DateTime? ExpireDate { get; set; }
        //public virtual int TotalOpenCount { get; set; }
        //public virtual int TotalReadCount { get; set; }

        public int? SendOnOption { get; set; }
        public int? ExpireOnOption { get; set; }
        public int? ExpireAfterDays { get; set; }
        public int? SendToOption { get; set; }


        //implements iPersonalMessageFilter
        public virtual int? MessageTypeID { get; set; }
        public virtual int? MessageTypeOptionID { get; set; }
        public virtual int? MessageStatusID { get; set; }
        public virtual int? DeliveryStateID { get; set; }
        public virtual int? DocumentTypeId { get; set; }

        //implements PersonalMessageLang
        public virtual string Title { get; set; }
        public virtual string Content { get; set; }
        public virtual int LanguageCode { get; set; }
        public virtual string AppTitle { get; set; }
        public virtual bool? ApplyAppLinkURL { get; set; }
        public virtual string AppLinkURL { get; set; }
        public virtual string AppContent { get; set; }

        public virtual string CreateBy { get; set; }
        public virtual string UpdatedBy { get; set; }
        public virtual int TotalRecords { get; set; }
        public virtual string Headline { get; set; }
        
        public virtual string CreationChannelName { get; set; }
        public int? CreationChannelID { get; set; }
    }
}