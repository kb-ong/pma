using System.Collections.Generic;

namespace Micro.Rest.Api.PersonalMessage.Models.PersonalMessage.Transaction
{
    public class PersonalMessageTransactionCount
    {
        public List<PersonalMessageTransactionCountByOptionType> Data { get; set; }
        public int TotalCount { get; set; }
    }

    public class PersonalMessageTransactionCountByOptionType
    {
        public int OptionID { get; set; }
        public int Count { get; set; }
        public string Name  { get; set; }

    }
}