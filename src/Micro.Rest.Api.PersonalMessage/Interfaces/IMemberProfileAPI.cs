using MemberProfileContract = Micro.Rest.Client.MemberProfile.v2.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Micro.Rest.Api.PersonalMessage.Models.Member;

namespace Micro.Rest.Api.PersonalMessage.Interfaces
{
    public interface IMemberProfileAPI
    {
        IEnumerable<MemberProfileContract.MemberDataBatch> GetListOfMemberDetails(IEnumerable<string> memberCodes, bool? status = true);
        ICollection<MemberProfileContract.PreferredLanguageCountResponse> GetMemberTotalCountBasedOnLanguage(IEnumerable<string> languages, DateTime? dateRegisteredTo);
    }
}
