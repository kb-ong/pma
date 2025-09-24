using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Micro.Rest.Api.PersonalMessage.Interfaces
{
    public interface IPersonalMessageLangHydra
    {
        string Title { get; set; }
        string Content { get; set; }
        int LanguageCode { get; set; }
        string AppTitle { get; set; }
        bool? ApplyAppLinkURL { get; set; }
        string AppLinkURL { get; set; }
        string AppContent { get; set; }
        string CreateBy { get; set; }
        string UpdatedBy { get; set; }
    }
}