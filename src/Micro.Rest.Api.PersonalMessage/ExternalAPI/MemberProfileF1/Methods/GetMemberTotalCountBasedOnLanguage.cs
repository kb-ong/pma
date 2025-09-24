using Micro.Rest.Api.PersonalMessage.Models.Member;
using Micro.Rest.Client.MemberProfile.v2.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using MemberProfileContract = Micro.Rest.Client.MemberProfile.v2.Contracts;

namespace Micro.Rest.Api.PersonalMessage.ExternalAPI
{
	public partial class MemberProfileAPI
	{
        public ICollection<MemberProfileContract.PreferredLanguageCountResponse> GetMemberTotalCountBasedOnLanguage(IEnumerable<string> languages, DateTime? dateRegisteredTo)
        {
            var request = new MemberLanguageCountRequest
            {
                DateRegisteredTo = dateRegisteredTo,
                LanguageList = languages
            };

            return GetMemberLanguageCount(request);
        }
    }
	
}