using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using System.Reflection;
namespace Micro.Rest.Api.PersonalMessage
{

    public enum ErrorCodes
    {
        [Description("The system is currently under service maintenance. Please contact administrator for action")]
        ERR_GENERAL_BUSINESS = 6000,
    }
    public static class EnumExtensionMethods
    {
        public static string GetCustomErrorCode()
        {
            StringBuilder stringBuilder = new StringBuilder();
            foreach (ErrorCodes errorEnum in Enum.GetValues(typeof(ErrorCodes)))
            {
                stringBuilder.Append(errorEnum.GetDescription() + "|");
            }
            return stringBuilder.ToString();
        }

        public static string GetDescription(this Enum GenericEnum)
        {
            Type genericEnumType = GenericEnum.GetType();
            MemberInfo[] memberInfo = genericEnumType.GetMember(GenericEnum.ToString());
            if ((memberInfo != null && memberInfo.Length > 0))
            {
                var _Attribs = memberInfo[0].GetCustomAttributes(typeof(System.ComponentModel.DescriptionAttribute), false);
                if ((_Attribs != null && _Attribs.Count() > 0))
                {
                    return ((System.ComponentModel.DescriptionAttribute)_Attribs.ElementAt(0)).Description;
                }
            }
            return GenericEnum.ToString();
        }



    }



}