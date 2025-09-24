using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web.Http.Controllers;
using System.Web.Http.ModelBinding;

namespace Micro.Rest.Api.PersonalMessage.Models
{
    ///<Summary>
    /// Personal Message 
    ///</Summary>
    [ModelBinder(typeof(InboxMessagesRequestModelBinder))]
    public class InboxMessagesRequest
    {
        private const int MessageTypeOptionIDDefault = 0;

        [Required]
        public string MemberCode { get; set; }
        [Required]
        public int MessageTypeID { get; set; }

        /// <summary>
        /// Gets or sets the message type option id.
        /// </summary>
        /// <remarks>For all brand use except beway.</remarks>
        [Required]
        [DefaultValue(MessageTypeOptionIDDefault)]
        public int MessageTypeOptionID { get; set; } = MessageTypeOptionIDDefault;

        [Required]
        public int? PageSize { get; set; }
        [Required]
        public int? PageIndex { get; set; }

        /// <summary>
        /// Gets or sets message type option id list.
        /// </summary>
        /// <remarks>For Betway use onlym other brands please use MessageTypeOptionID.</remarks>
        public List<int> MessageTypeOptionIDList { get; set; } = null;

        private class InboxMessagesRequestModelBinder : IModelBinder
        {
            public bool BindModel(HttpActionContext actionContext, ModelBindingContext bindingContext)
            {
                string prefix = bindingContext.ValueProvider.ContainsPrefix(bindingContext.ModelName)
                                        ? bindingContext.ModelName + "." : "";

                var model = (InboxMessagesRequest)bindingContext.Model ?? new InboxMessagesRequest();

                string messageTypeID = GetValue(bindingContext, prefix, "MessageTypeID");
                string messageTypeOptionID = GetValue(bindingContext, prefix, "MessageTypeOptionID");
                string pageSize = GetValue(bindingContext, prefix, "PageSize");
                string pageIndex = GetValue(bindingContext, prefix, "PageIndex");

                model.MemberCode = GetValue(bindingContext, prefix, "MemberCode");
                model.MessageTypeID = int.Parse(string.IsNullOrWhiteSpace(messageTypeID) ? "0" : messageTypeID);
                model.MessageTypeOptionID = int.Parse(string.IsNullOrWhiteSpace(messageTypeOptionID) ? "0" : messageTypeOptionID);
                model.PageSize = int.Parse(string.IsNullOrWhiteSpace(pageSize) ? "99" : pageSize);
                model.PageIndex = int.Parse(string.IsNullOrWhiteSpace(pageIndex) ? "1" : pageIndex);
                model.MessageTypeOptionIDList = GetValue(bindingContext, prefix, "MessageTypeOptionIDList").
                                                    Split(new[] { "," }, StringSplitOptions.RemoveEmptyEntries).
                                                    Select(v => int.Parse(v.Trim())).ToList();
                bindingContext.Model = model;

                return true;
            }

            private string GetValue(ModelBindingContext context, string prefix, string key)
            {
                var result = context.ValueProvider.GetValue(prefix + key);
                return result == null ? string.Empty : result.AttemptedValue;
            }
        }
    }
}
