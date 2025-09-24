using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web;

namespace Micro.Rest.Api.PersonalMessage.Models
{
    public class Enums
    {
        public enum MessageTransactionType
        {
            Create = 1,
            Read = 2,
            Update = 3,
            Delete = 4
        }
        public enum PersonalMessageType
        {
            All = 0,
            Personal = 1,
            Transaction = 2
        }
        public enum PersonalMessageTypeOptionLookup
        {
            General = 1,
            Promotions = 2
        }
        public enum PersonalMessageTypeOption
        {
            Deposit = 3,
            Transfer = 4,
            Withdrawal = 5,
            Bonus = 6,
            KYC = -98,
            Transaction_KYC = -97,
            Freebet = 11,
            DepositVerification = 12,
            All = 0
        }

        public enum DepositMessageTypeOptions
        {
            DepositSuccess = 1,
            DepositFail = 2,
        }
        public enum WithdrawalMessageTypeOptions
        {
            WithdrawalSuccess = 3,
            WithdrawalFail = 4,
            ConfirmWithdrawalSucceed = 29
        }

        public enum BonusTypeOptionsFun88
        {
            BonusSuccess = 5,
            BonusExpired = 6,
            BonusServed = 7,
            BonusForcedServe = 8,
            DailyDeals = 11,
            FreeBetSuccess = 24,
            FreeBetFailed = 25,
            CampaignEligible = 201,
            CampaignNotEligible = 202,
            BonusCancelled = 999
        }

        public enum DepositValidationTypeOptionFun88
        {
            Approved = 27,
            Rejected = 28
        }

        public enum FreebetTypeOptionsFun88
        {
            FreebetClaimed = 26,
            DailyDealsFreebetClaimed = 30,
            DailyDealsFreebetServed = 31,
            DailyDealsFreebetForcedToServe = 32
        }

        public enum BonusTypeOptions
        {
            BonusSuccess = 5,
            BonusExpired = 6,
            BonusServed = 7,
            BonusForcedServe = 8,
            RebateBonusSuccess = 10
        }
        public enum BonusTypeOptionsBetway
        {
            BonusSuccess = 5,
            BonusExpired = 6,
            BonusServed = 7,
            BonusForcedServe = 8,
            AdjustmentSuccess = 9,
            RebateBonusSuccess = 10,
            Campaign = 12,
            Quelea = 14,
            CnyBagPromo = 88,
            ThbSongkranPromo = 89,
            CnyDragonFestivalPromo = 90,
            AdjustmentBonus = 101,
            AdjustmentRetentionLapsesCashBack = 102,
            AdjustmentRetentionLapsessFreeMoney = 103,
            AdjustmentRetentionBadMargin = 104,
            AdjustmentRetentionBirthdayFreeMoney = 105,
            AdjustmentRetentionRAF = 106,
            AdjustmentVipBonus = 107
        }

        public enum TransferTypeOptions
        {
            AdjustmentSuccess = 9,
            RebateBonusSuccess = 10
        }

        public enum SendToOption
        {
            All = 1,
            TargetedSegment = 2,
            Individual = 3
        }
        public enum KYCTypeOptions
        {
            fraudNotification = 12,
            withdrawalRealNameDifferenece = 13,
            earlyKYCNotification = 14,
            mediumKYCNotification = 15,
            hitKYCNotification = 16,
            queleaNotification = 17,
            approvedKYCNotification = 19,
            RejectedKYCNotificationLessThan3times = 20,
            RejectedKYCNotificationMoreThan3times = 21,
            ApprovedSecondaryNameNotification = 22,
            RejectedSecondaryNameNotification = 23
        }

        public enum KYCTypeOptionsBW
        {
            approvedKYCNotification = 19,
            rejectedKYCNotificationLessThan3times = 20,
            rejectedKYCNotificationMoreThan3times = 21,
            approvedSecondaryNameNotification = 22,
            rejectedSecondaryNameNotification = 23,
            earlyKYCNotification = 24,
            mediumKYCNotification = 25,
            hitKYCNotification = 26,
            fraudNotification = 27,
            withdrawalRealNameDifferenece = 28
        }

        public enum ApplicableSite
        {         
            Web = 1,
            Native = 2,
            Skynet = 3,
            [Description("Sportbook 2.0")]
            Sportbook_2_0 = 4
        }

        public enum MessageStatus
        {
            New = 1,
            Scheduled = 2,
            Active = 3,
            Expired = 4,
            Deactivated = 5,
            Failed = 6
        }

        public enum ExternalHydraLogType
        {
            Normal = 1,
            Acknowledgement = 2

        }

        public enum SendAcknowledgement
        {
            Attempt = 0,
            Successful = 1
        }

        public enum CreationChannel
        {
            HydraBO = 1,
            ExternalHydra = 2,
            SalesForceAPI = 3
        }

        public enum DocumentTypeID
        {
            Message = 1,
            Template = 2
        }
        public enum LanguageEnum
        {
            English = 1,
            Chinese = 2,
            Viet = 3,
            Thai = 4,
            Indo = 5,
            Korea = 6,
            Japan = 7
        }
        public enum PMADeliveryStateEnum
        {
            Processing = 1,
            Delivered = 2,
            Open = 3,
            Read = 4,
            Fail = 5
        }

        public enum ApplicationTypeEnum
        {
            RB88_android = 11,
            RB88_ios = 12,
            TLCNative_android = 19,
            TLCNative_ios = 20
        }

        public enum SendOnOption
        {
            Now = 1,
            Scheduled = 2
        }

        public enum NotificationEnum
        {
            All = 0,
            ThisMonth = 1,
            PastWeek = 2
        }
        public enum PushNotificationEnum
        {
            Web=1,
            Native=2,
           
        }
    }
}