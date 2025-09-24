using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Micro.Rest.Api.PersonalMessage.Models;
using Micro.Rest.Api.PersonalMessage.Models.PersonalMessage.CustomVariable;

namespace Micro.Rest.Api.PersonalMessage.Helpers.Interface
{
    public interface ICustomVariableHelper
    {
        List<MessageItem> ReplaceCustomVariables(List<MessageTemplate> templates, List<MessageRecipient> membercode, int? bonusId, int? promoId, bool filterByLang);
        bool IsCustomVariableExist(string templates);
        List<string> GetCustomVariables(string templates);

    }
}
