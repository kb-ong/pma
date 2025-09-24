using Micro.Rest.Api.PersonalMessage.CustomExtensions;
using Micro.Rest.Api.PersonalMessage.Helpers.Interface;
using Micro.Rest.Api.PersonalMessage.Models;
using Micro.Rest.Api.PersonalMessage.Services;
using Micro.Rest.Api.PersonalMessage.Interfaces;
using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Micro.Rest.Api.PersonalMessage.Models.PersonalMessage.CustomVariable;
using System.Xml.Serialization;
using System.IO;

namespace Micro.Rest.Api.PersonalMessage.Helpers
{
    public class CustomVariableHelper : ICustomVariableHelper
    {
        const string _customVariableFormat = @"((\{{2})(\$)[a-zA-Z0-9]*(\}{2})|(\{{2})(\$)[a-zA-Z0-9]*(\|)fallback:"".*?""(\}{2}))";
        const string _unMatchOpenCurly = @"(([^\}{1}]\{{1})(\$)[a-zA-Z0-9]*(\}{2})[^\}{1}]|([^\}{1}]\{{1})(\$)[a-zA-Z0-9]*(\|)fallback:""[a-zA-Z0-9]*""(\}{2}))";
        const string _unMatchCloseCurly = @"((\{{2})(\$)[a-zA-Z0-9]*(\}{1})[^\}{1}]|(\{{2})(\$)[a-zA-Z0-9]*(\|)fallback:""[a-zA-Z0-9]*""(\}{1})[^\}{1}])";
        private static Logger _logger = LogManager.GetLogger("PersonalMessageLog");

        private readonly IPersonalMessageService _personalMessageService;
        public CustomVariableHelper(string buCode) : this(new PersonalMessageService(buCode))
        {
        }

        public CustomVariableHelper(IPersonalMessageService personalMessageService)
        {
            _personalMessageService = personalMessageService;

        }

        public List<MessageVariable> _customVariables = null;
        public List<MessageVariable> ActiveCustomVariables
        {
            get
            {
                if (_customVariables == null)
                {
                    _customVariables = _personalMessageService.GetMessageVariables();
                }
                return _customVariables;
            }
        }

        public List<LanguageInfo> _languageInfo = null;
        public List<LanguageInfo> LanguageInfo
        {
            get
            {
                if (_languageInfo == null || _languageInfo.Count() == 0)
                {
                    _languageInfo = _personalMessageService.GetLanguageInfo();
                }

                return _languageInfo;

            }
        }


        public List<MessageItem> ReplaceCustomVariables(List<MessageTemplate> templates, List<MessageRecipient> recipients, int? bonusId, int? promoId, bool filterByLang)
        {
            var messageContent = string.Empty;
            List<MessageItem> actualMessage = new List<MessageItem>();

            try
            {
                if (recipients != null && recipients.Count() > 0)
                {
                    var memberList = _personalMessageService.GetMemberDetailList(recipients);
                    var promotion = promoId > 0 && promoId != null ? _personalMessageService.GetPromotionDetailsById(promoId) : null;
                    var bonusDetails = bonusId > 0 && bonusId != null ? _personalMessageService.GetBonusDetails(bonusId, recipients) : null;
                    if (memberList.Count() > 0)
                    {
                        foreach (var recipient in recipients)
                        {
                            if (filterByLang == true)
                            {
                                if (!templates.Any(p => p.LanguageId == recipient.MemberLanguage))
                                {
                                    continue;
                                }
                            }

                            var promotionDetails = promotion != null ? EnrichPromotionDetails(recipient.MemberLanguage, promotion).ToCustomVariablesDictionary() : null;
                            var listOfInvalidCustomvariable = new List<string>();
                            var listOfInvalidCustomvariableFromAppContent = new List<string>();
                            var templatesByCode = string.Empty;
                            var appContentByCode = string.Empty;
                            if (filterByLang == true)
                            {
                                templatesByCode = templates.Where(p => p.LanguageId == recipient.MemberLanguage).OrderBy(p => p.IsDefault).Select(p => p.Content).FirstOrDefault();
                                appContentByCode = templates.Where(p => p.LanguageId == recipient.MemberLanguage).OrderBy(p => p.IsDefault).Select(p => p.AppContent).FirstOrDefault();
                                listOfInvalidCustomvariable = HasInvalidCustomVariable(templatesByCode);
                                listOfInvalidCustomvariableFromAppContent = HasInvalidCustomVariable(appContentByCode);
                            }
                            else
                            {
                                templatesByCode = templates.Where(p => p.LanguageId == recipient.MemberLanguage || p.IsDefault == true).OrderBy(p => p.IsDefault).Select(p => p.Content).FirstOrDefault();
                                appContentByCode = templates.Where(p => p.LanguageId == recipient.MemberLanguage || p.IsDefault == true).OrderBy(p => p.IsDefault).Select(p => p.AppContent).FirstOrDefault();
                                listOfInvalidCustomvariable = HasInvalidCustomVariable(templatesByCode);
                                listOfInvalidCustomvariableFromAppContent = HasInvalidCustomVariable(appContentByCode);
                            }
                            if (listOfInvalidCustomvariable.Count() == 0 && listOfInvalidCustomvariableFromAppContent.Count() == 0)
                            {
                                var customVariables = GetCustomVariables(templatesByCode);
                                var appContentCustomVariables = GetCustomVariables(appContentByCode);
                                var alteredMessage = templatesByCode;
                                var alteredAppMessage = appContentByCode;
                                var bonusDetailsByMemberCode = bonusId > 0 && bonusDetails.Count() > 0 ? GetBonusDetailsByMember(bonusDetails,recipient.MemberCode,recipient.MemberLanguage).ToCustomVariablesDictionary() : null;
                                if ((customVariables.Count() != 0 && customVariables != null) || (appContentCustomVariables.Count() != 0 && appContentCustomVariables != null))
                                {
                                    foreach (var cVariables in customVariables)
                                    {
                                        //membershipId = membercode in DB and Membercode = username in DB
                                        var memberInfo = memberList.FirstOrDefault(c => c.MembershipID.ToLower() == recipient.MemberCode.ToLower()).ToCustomVariablesDictionary();
                                        var customType = ActiveCustomVariables.Where(p => p.DefaultCustomVariable.ToLower() == cVariables.ToLower() ||
                                                                cVariables.ToLower().StartsWith(p.WithFallbackCustomVariable.ToLower())).Select(d => d.Area).FirstOrDefault().ToString();

                                        var trimmedVariable = string.Empty;

                                        if (cVariables.ToLower().Contains("|fallback"))
                                        {
                                            Match fallbackMessage = Regex.Match(cVariables, @"(\{{2})(\$)[a-zA-Z0-9]*(\|)fallback:");
                                            trimmedVariable = fallbackMessage.Value.Replace('"', ' ').Trim();
                                        }
                                        else
                                        {
                                            trimmedVariable = cVariables;
                                        }

                                        string dbValue = string.Empty, valueToReplace = string.Empty;

                                        switch (customType.ToLower())
                                        {
                                            case "member":

                                                dbValue = memberInfo.Where(d => d.Key.ToLower().StartsWith(trimmedVariable.ToLower())).Select(d => d.Value).FirstOrDefault();
                                                valueToReplace = GetReplaceValue(cVariables, dbValue);
                                                break;

                                            case "promotion":
                                                dbValue = promotionDetails != null ? promotionDetails.Where(d => d.Key.ToLower().StartsWith(trimmedVariable.ToLower())).Select(d => d.Value).FirstOrDefault() : null;
                                                valueToReplace = GetReplaceValue(cVariables, dbValue);
                                                break;

                                            case "bonus":
                                                dbValue = bonusDetailsByMemberCode != null ? bonusDetailsByMemberCode.Where(d => d.Key.ToLower().StartsWith(trimmedVariable.ToLower())).Select(d => d.Value).FirstOrDefault() : null;
                                                valueToReplace = GetReplaceValue(cVariables, dbValue);
                                                break;

                                            default:
                                                break;
                                        }

                                        alteredMessage = alteredMessage.Replace(cVariables, valueToReplace);
                                    }

                                    foreach (var cVariables in appContentCustomVariables)
                                    {
                                        //membershipId = membercode in DB and Membercode = username in DB
                                        var memberInfo = memberList.FirstOrDefault(c => c.MembershipID.ToLower() == recipient.MemberCode.ToLower()).ToCustomVariablesDictionary();
                                        var customType = ActiveCustomVariables.Where(p => p.DefaultCustomVariable.ToLower() == cVariables.ToLower() ||
                                                                cVariables.ToLower().StartsWith(p.WithFallbackCustomVariable.ToLower())).Select(d => d.Area).FirstOrDefault().ToString();

                                        var trimmedVariable = string.Empty;

                                        if (cVariables.ToLower().Contains("|fallback"))
                                        {
                                            Match fallbackMessage = Regex.Match(cVariables, @"(\{{2})(\$)[a-zA-Z0-9]*(\|)fallback:");
                                            trimmedVariable = fallbackMessage.Value.Replace('"', ' ').Trim();
                                        }
                                        else
                                        {
                                            trimmedVariable = cVariables;
                                        }

                                        string dbValue = string.Empty, valueToReplace = string.Empty;

                                        switch (customType.ToLower())
                                        {
                                            case "member":

                                                dbValue = memberInfo.Where(d => d.Key.ToLower().StartsWith(trimmedVariable.ToLower())).Select(d => d.Value).FirstOrDefault();
                                                valueToReplace = GetReplaceValue(cVariables, dbValue);
                                                break;

                                            case "promotion":
                                                dbValue = promotionDetails != null ? promotionDetails.Where(d => d.Key.ToLower().StartsWith(trimmedVariable.ToLower())).Select(d => d.Value).FirstOrDefault() : null;
                                                valueToReplace = GetReplaceValue(cVariables, dbValue);
                                                break;

                                            case "bonus":
                                                dbValue = bonusDetailsByMemberCode != null ? bonusDetailsByMemberCode.Where(d => d.Key.ToLower().StartsWith(trimmedVariable.ToLower())).Select(d => d.Value).FirstOrDefault() : null;
                                                valueToReplace = GetReplaceValue(cVariables, dbValue);
                                                break;

                                            default:
                                                break;
                                        }

                                        alteredAppMessage = alteredAppMessage.Replace(cVariables, valueToReplace);
                                    }

                                }
                                actualMessage.Add(new MessageItem() { MemberCode = recipient.MemberCode, MessageContent = alteredMessage, LanguageId = recipient.MemberLanguage, MessageAppContent = alteredAppMessage });
                            }

                            else
                            {
                                throw new System.ArgumentException(string.Format("Invalid custom variable: {0} language id: {1}", string.Join(",", listOfInvalidCustomvariable), recipient.MemberLanguage));

                            }

                        }


                    }

                    else
                    {
                        _logger.Error("Unable to message retrieve member details");

                    }
                }

            }
            catch (Exception ex)
            {
                _logger.Error("PersonalMessage | ReplaceCustomVariables Error :{0} | Error Message: {1} | Stack Trace", ex, ex.Message, ex.StackTrace);
                throw new Exception(ex.Message);
            }

            return actualMessage;
        }

        private string GetReplaceValue(string customVariable, string messageActualValue)
        {
            if (string.IsNullOrEmpty(messageActualValue) && customVariable.Contains("|fallback:"))
            {
                Match fallbackMessage = Regex.Match(customVariable, @"(?<=fallback:)(""[^\""].*?\"")");
                messageActualValue = fallbackMessage.Value.Replace('"', ' ').Trim();
            }
            return messageActualValue;
        }

        public bool IsCustomVariableExist(string templates)
        {

            var customVariables = GetCustomVariables(templates);
            var messageVariables = ActiveCustomVariables;
            bool isValid = false;

            if (customVariables.Count != 0 && messageVariables.Count != 0)
            {
                foreach (var customVariable in customVariables)
                {
                    isValid = messageVariables.Exists(c => c.DefaultCustomVariable.ToLower() == customVariable.ToLower()
                                            || customVariable.ToLower().StartsWith(c.WithFallbackCustomVariable.ToLower()));
                    if (!isValid) { return false; }
                }
            }
            else
            { isValid = true; }

            return isValid;
        }

        private List<string> HasInvalidCustomVariable(string templates)
        {
            var customVariables = GetCustomVariables(templates);
            var messageVariables = ActiveCustomVariables;
            var invalidCustomVariables = new List<string>();
            if (customVariables.Count != 0 && messageVariables.Count != 0)
            {
                foreach (var customVariable in customVariables)
                {
                    bool isValid = messageVariables.Exists(c => c.DefaultCustomVariable.ToLower() == customVariable.ToLower()
                                          || customVariable.ToLower().StartsWith(c.WithFallbackCustomVariable.ToLower()));

                    if (!isValid) { invalidCustomVariables.Add(customVariable); }
                }

            }

            return invalidCustomVariables;

        }

        public bool IsValidTemplates(string templates)
        {
            var openCurlybrace = new List<string>();
            var closeCurlybrace = new List<string>();

            MatchCollection matchesOpenCurly = Regex.Matches(templates, _unMatchOpenCurly);
            MatchCollection matchesCloseCurly = Regex.Matches(templates, _unMatchCloseCurly);

            foreach (Match match in matchesOpenCurly)
            {
                foreach (Capture capture in match.Captures)
                {
                    openCurlybrace.Add(capture.Value);
                }
            }

            foreach (Match match in matchesCloseCurly)
            {
                foreach (Capture capture in match.Captures)
                {
                    closeCurlybrace.Add(capture.Value);
                }
            }
            return closeCurlybrace.Count() == 0 && openCurlybrace.Count() == 0;
        }

        public bool IsTemplateMessageOk(string templates)
        {
            return IsValidTemplates(templates) && IsCustomVariableExist(templates);
        }

        public bool IsTemplateMessageOK(List<MessageTemplate> templates)
        {
            foreach (var template in templates)
            {
                if ((!(IsValidTemplates(template.Content) && IsCustomVariableExist(template.Content))) &&
                    (!(IsValidTemplates(template.AppContent) && IsCustomVariableExist(template.AppContent))))
                {
                    return false;
                }
            }
            return true;
        }

        public List<string> GetCustomVariables(string templates)
        {
            var customVariables = new List<string>();

            MatchCollection matches = Regex.Matches(templates, _customVariableFormat);

            foreach (Match match in matches)
            {
                foreach (Capture capture in match.Captures)
                {
                    customVariables.Add(capture.Value);
                }
            }
            return customVariables;
        }

        private PromotionDetails EnrichPromotionDetails(int languageId, PromotionItem promotion)
        {
            var promotions = new PromotionDetails();
            var langCode = LanguageInfo.Where(p => p.ID == languageId).Select(p => p.Code).FirstOrDefault();
            string promotionTitle = string.Empty;

            if (promotion != null)
            {
                if (promotion.Content != null)
                {
                    // select promotion title base on the language code

                    bool type1 = promotion.Content.GetType() == typeof(List<PromotionContent>);
                    bool type2 = promotion.Content.GetType() == typeof(List<BonusPromotionContent>);
                    bool type3 = promotion.Content.GetType() == typeof(List<RainingPromotionContent>);
                    if (type1 == true)
                    {
                        promotionTitle = ((List<PromotionContent>)promotion.Content).Where(p => p.Language.ToLower() == langCode.ToLower()).Select(p => p.Title).FirstOrDefault();
                        if (string.IsNullOrEmpty(promotionTitle))
                        {
                            // if cannot find the content base on the language the select the first occurrence
                            promotionTitle = ((List<PromotionContent>)promotion.Content).Select(p => p.Title).FirstOrDefault().ToString();
                        }
                    }
                    else if (type2 == true)
                    {
                        promotionTitle = ((List<BonusPromotionContent>)promotion.Content).Where(p => p.Language.ToLower() == langCode.ToLower()).Select(p => p.Title).FirstOrDefault();
                        if (string.IsNullOrEmpty(promotionTitle))
                        {
                            // if cannot find the content base on the language the select the first occurrence
                            promotionTitle = ((List<BonusPromotionContent>)promotion.Content).Select(p => p.Title).FirstOrDefault().ToString();
                        }
                    }
                    else if (type3 == true)
                    {
                        promotionTitle = ((List<RainingPromotionContent>)promotion.Content).Where(p => p.Language.ToLower() == langCode.ToLower()).Select(p => p.Title).FirstOrDefault();
                        if (string.IsNullOrEmpty(promotionTitle))
                        {
                            // if cannot find the content base on the language the select the first occurrence
                            promotionTitle = ((List<RainingPromotionContent>)promotion.Content).Select(p => p.Title).FirstOrDefault().ToString();
                        }
                    }
                }
                else
                {
                    //incase the content is null use the content name
                    promotionTitle = promotion.Name;
                }

                promotions = new PromotionDetails
                {
                    PromotionTitle = promotionTitle,
                    PromotionId = promotion.PromotionID,
                    PromoEndDate = promotion.PromotionEndDate,
                    PromoStartDate = promotion.PromotionStartDate

                };
            }


            return promotions;
        }

        private BonusDetails GetBonusDetailsByMember(List<BonusDetails> availableBonus, string memberCode, int languageId)
        {
            var memberBonus = new BonusDetails();
            if (availableBonus != null && availableBonus.Count > 0)
            {
                if (!availableBonus[0].IsOldBonus)
                {
                    memberBonus = availableBonus.Where(p => p.MemberCode.ToLower() == memberCode.ToLower() && p.LanguageId == languageId).FirstOrDefault();
                    if (memberBonus == null)
                    {
                        memberBonus = availableBonus.Where(p => string.IsNullOrEmpty(p.MemberCode) && p.LanguageId == languageId).FirstOrDefault();
                    }
                }
                else
                {
                    var langCode = LanguageInfo.Where(p => p.ID == languageId).Select(p => p.LanguageCode).FirstOrDefault();
                     LabelsCollection labels = null;
                    memberBonus = availableBonus.Where(p => p.MemberCode.ToLower() == memberCode.ToLower()).FirstOrDefault();

                    if(memberBonus == null)
                    {
                        memberBonus = availableBonus.Where(p => string.IsNullOrEmpty(p.MemberCode)).FirstOrDefault();
                    }

                    //Start to deserialize to get respective language title
                    using (var reader = new StringReader(memberBonus.BonusTitle))
                    {
                        XmlSerializer serializer = new XmlSerializer(typeof(LabelsCollection), new XmlRootAttribute("labels"));
                        labels = (LabelsCollection)serializer.Deserialize(reader);
                    }

                    Dictionary<string, string> dt = new Dictionary<string, string>();
                    if (labels != null && labels.label.Count() > 0)
                    {
                        foreach (var i in labels.label)
                        {
                            dt.Add(i.LanguageCode.ToLower(), i.LangBonusTitle);
                        }
                    }
                    string value = string.Empty;
                    if(dt.TryGetValue(langCode.ToLower(), out value))
                    {
                        memberBonus.BonusTitle = value;
                    }
                    else
                    {
                        // If title not exist means the bonus not created in member's language
                        memberBonus = null;
                    }
                }
            }
            return memberBonus;
        }

        

    }
}