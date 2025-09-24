using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using MemberProfileContract = Micro.Rest.Client.MemberProfile.v2.Contracts;

namespace Micro.Rest.Api.PersonalMessage.ExternalAPI
{
    public partial class MemberProfileAPI
    {
        private const int _currentPageIndex = 1;
        private const int _pageSize = 5000;

        public IEnumerable<MemberProfileContract.MemberDataBatch> GetListOfMemberDetails(IEnumerable<string> memberCodes, bool? status = true)
        {
            List<MemberProfileContract.MemberDataBatch> memberDetails = new List<MemberProfileContract.MemberDataBatch>();

            for (int size = 0; size < memberCodes.Count(); size += _pageSize)
            {
                List<string> batchMemberCodes = memberCodes.Skip(size).Take(_pageSize).ToList();

                // request object
                var request = new MemberProfileContract.MemberDataListBatchRequest()
                {
                    Active = status,
                    MemberCodes = batchMemberCodes,
                    CurrentPageIndex = _currentPageIndex,
                    PageSize = _pageSize,
                };

                // Call the API via GetMemberDataList to get the member details
                var memberDataListBatchResponse = GetMemberDataListBatch(request);

                // Add the member data batch to the results
                memberDetails.AddRange(memberDataListBatchResponse.MemberDataBatchList);
            }

            return memberDetails;
        }
    }
}