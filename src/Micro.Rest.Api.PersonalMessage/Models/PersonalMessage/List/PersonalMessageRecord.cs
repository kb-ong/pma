using System;
using System.Data;
using Micro.Rest.Api.PersonalMessage.Interfaces;
using System.Collections.Generic;
using Newtonsoft.Json;
using Micro.Rest.Api.PersonalMessage.Helpers;
using System.Net;

namespace Micro.Rest.Api.PersonalMessage.Models
{
    ///<Summary>
    ///Personal Message
    ///</Summary>
    public class PersonalMessageRecord : PersonalMessageItem
    {
        
        public int? DocTypeID { get; set; }

        //Personal Message Lang
        public int? PersonalMessageLangMessageID { get; set; }
        public int? PersonalMessageLangParentMessageID { get; set; }
        public string PersonalMessageLangTitle { get; set; }
        public string PersonalMessageLangContent { get; set; }
        public int? PersonalMessageLangLanguageCode { get; set; }
        public string PersonalMessageLangAppTitle { get; set; }
        public bool? PersonalMessageLangApplyAppLinkURL { get; set; }
        public string PersonalMessageLangAppLinkURL { get; set; }
        public string PersonalMessageLangAppContent { get; set; }
        public string PersonalMessageLangCreateBy { get; set; }
        public string PersonalMessageLangUpdatedBy { get; set; }
        public DateTime? PersonalMessageLangCreationDate { get; set; }
        public DateTime? PersonalMessageLangUpdatedDate { get; set; }
        public string PreDefinedMembers { get; set; }
        [JsonIgnore]
        public override string MessageTypeName { get; set; }
        [JsonIgnore]
        public override string MessageTypeOptionName { get; set; }
        [JsonIgnore]
        public override string MessageStatusName { get; set; }
        [JsonIgnore]
        public override string DeliveryStateName { get; set; }
        [JsonIgnore]
        public override DateTime? UpdatedDateFrom { get; set; }
        [JsonIgnore]
        public override DateTime? UpdatedDateTo { get; set; }
        [JsonIgnore]
        public override int? PageSize { get; set; }
        [JsonIgnore]
        public override int? PageIndex { get; set; }
        [JsonIgnore]
        public override List<string> MemberCode { get; set; }
        [JsonIgnore]
        public override int TotalOpenCount { get; set; }
        [JsonIgnore]
        public override int TotalReadCount { get; set; }
        [JsonIgnore]
        public override bool IsDefault { get; set; }

        public int? SendToOption { get; set; }

        public int? SendOnOption { get; set; }
        public int? ExpireOnOption { get; set; }
        public int? ExpireAfterDays { get; set; }
        public string SalesForceRefID { get; set; }
        public int? CreationChannelID { get; set; }

        public PersonalMessageRecord() { }

        public PersonalMessageRecord(PMHydraCreationRequest request)
        {
            this.MessageID = StringHelper.GetInt(request.MessageID);
            this.ApplicableSite = StringHelper.GetString(request.MessageItem.ApplicableSite);
            this.LanguageCode = StringHelper.GetInt(request.MessageItem.LanguageCode);
            this.Headline = StringHelper.GetString(request.MessageItem.Headline);
            this.PushNotification = StringHelper.GetString(request.MessageItem.PushNotification);
            this.Title = WebUtility.UrlEncode(StringHelper.GetString(request.MessageItem.Title));
            this.Content = WebUtility.UrlEncode(StringHelper.GetString(request.MessageItem.Content));
            this.IsShow = StringHelper.GetBoolean(request.MessageItem.IsShow);
            this.IsDeleted = StringHelper.GetBoolean(request.MessageItem.IsDeleted);
            this.DocTypeID = StringHelper.GetNullableInt(request.MessageItem.DocumentTypeId);
            this.MessageTypeID = StringHelper.GetNullableInt(request.MessageItem.MessageTypeID);
            this.MessageTypeOptionID = StringHelper.GetNullableInt(request.MessageItem.MessageTypeOptionID);
            this.AppTitle = WebUtility.UrlEncode(StringHelper.GetString(request.MessageItem.AppTitle));
            this.ApplyAppLinkURL = StringHelper.GetBoolean(request.MessageItem.ApplyAppLinkURL);
            this.AppLinkURL = StringHelper.GetString(request.MessageItem.ApplyAppLinkURL);
            this.AppContent = WebUtility.UrlEncode(StringHelper.GetString(request.MessageItem.AppContent));
            this.MessageStatusID = (int)Enums.MessageStatus.New; ;
            this.DeliveryStateID = (int)Enums.PMADeliveryStateEnum.Processing;
            this.CreationDate = StringHelper.GetDate(request.MessageItem.CreationDate);
            this.CreateBy = StringHelper.GetString(request.MessageItem.CreateBy);
            this.UpdatedDate = StringHelper.GetNullableDate(request.MessageItem.UpdatedDate);
            this.UpdatedBy = StringHelper.GetString(request.MessageItem.UpdatedBy);
            this.SendOnOption = StringHelper.GetNullableInt(request.MessageItem.SendOnOption);
            this.ExpireOnOption = StringHelper.GetNullableInt(request.MessageItem.ExpireOnOption);
            this.ExpireAfterDays = StringHelper.GetNullableInt(request.MessageItem.ExpireAfterDays);
            this.SendToOption = StringHelper.GetNullableInt(request.MessageItem.SendToOption);
            this.CreationChannelID = StringHelper.GetInt(request.MessageItem.CreationChannelID);
            this.PreDefinedMembers = StringHelper.GetString(string.Join(",", request.memberCodes));

            /*logic from sp_PersonalMessageNewInsert_Hydra*/
            if (request.MessageItem.SendOnOption == 1)
            {
                this.SendOn = DateTime.UtcNow;
            }
            else
            {
                this.SendOn = StringHelper.GetDate(request.MessageItem.SendOn);
            }

            if (request.MessageItem.ExpireOnOption == 3)
            {
                this.ExpireDate = StringHelper.GetDate(request.MessageItem.SendOn).AddDays(request.MessageItem.ExpireAfterDays ?? 0);
            }
            else if (request.MessageItem.ExpireOnOption == 2)
            {
                this.ExpireDate = StringHelper.GetDate(request.MessageItem.ExpireDate);
            }
            else
            {
                this.ExpireDate = DateTime.UtcNow.AddDays(90);
            }
        }
    }
}
