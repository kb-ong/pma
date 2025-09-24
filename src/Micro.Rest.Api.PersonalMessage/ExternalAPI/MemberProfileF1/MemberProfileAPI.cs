using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Web;
using Micro.Rest.Client.MemberProfile.v2;
using Micro.Rest.Client.MemberProfile.v2.Contracts;
using MemberProfileContract = Micro.Rest.Client.MemberProfile.v2.Contracts;
using Micro.Rest.Api.PersonalMessage.Interfaces;
using NLog;
using Micro.Rest.Api.PersonalMessage.Models.Member;

namespace Micro.Rest.Api.PersonalMessage.ExternalAPI
{
    public partial class MemberProfileAPI : IMemberProfileAPI
    {
        private readonly string _baseUrl;
        private readonly MemberProfileApiClient _memberProfileApiClient;
        private static Logger _logger = LogManager.GetLogger("PersonalMessageLog");
        private static HttpClient _httpClient = new HttpClient();

        public MemberProfileAPI(string baseUrl)
        {
            _baseUrl = baseUrl;
            _memberProfileApiClient = new MemberProfileApiClient(_baseUrl, _httpClient);
            _memberProfileApiClient.CallUser = "Customer.PersonalMessage.API.F1";

        }

        private MemberProfileContract.MemberDetailsBatch GetMemberDataListBatch(MemberProfileContract.MemberDataListBatchRequest requestBody)
        {
            _logger.Trace(nameof(GetMemberDataListBatch), $"Start calling MemberProfileAPI | request: {JsonConvert.SerializeObject(requestBody)}");

            return _memberProfileApiClient.Members_GetMemberDataListByBatch(requestBody);
        }

        private ICollection<PreferredLanguageCountResponse> GetMemberLanguageCount(MemberLanguageCountRequest requestBody)
        {
            _logger.Trace(nameof(GetMemberLanguageCount),
                $"Start calling MemberProfileAPI | request: {JsonConvert.SerializeObject(requestBody)}");

            return _memberProfileApiClient.Members_GetMemberLanguageTotalCount(
                languages: requestBody.LanguageList,
                fromMemberRegisterDateTime: null,
                toMemberRegisterDateTime: requestBody.DateRegisteredTo,
                memberStatus: MemberStatus.Active
            );
        }
    }
}