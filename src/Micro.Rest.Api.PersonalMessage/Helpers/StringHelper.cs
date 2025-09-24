using System;
using static Micro.Rest.Api.PersonalMessage.Models.Enums;

namespace Micro.Rest.Api.PersonalMessage.Helpers
{
    public static class StringHelper
    {

        #region DBStringHelper
        /// <summary>
        /// Get String Value of object and handle DBNull/null values
        /// </summary>
        /// <param name="o"></param>
        /// <returns></returns>
        public static string GetString(object o)
        {
            if (o == DBNull.Value || o == null)
                return string.Empty;

            return o.ToString();
        }
        /// <summary>
        /// Get int? value of object and handle DBNull/null values. Returns int? if null.
        /// </summary>
        /// <param name="o"></param>
        /// <returns></returns>

        public static int? GetNullableInt(object o)
        {
            if (o == DBNull.Value || o == null)
                return (int?)null;

            return Convert.ToInt32(o.ToString());
        }
        /// <summary>
        /// Get Int value of object and handle DBNull/null values. Returns 0 if null.
        /// </summary>
        /// <param name="o"></param>
        /// <returns></returns>

        public static int GetInt(object o)
        {
            if (o == DBNull.Value || o == null)
                return 0;

            return Convert.ToInt32(o.ToString());
        }

        /// <summary>
        /// Get Boolean value of object and handle DBNull/null values. Returns false if null.
        /// </summary>
        /// <param name="o"></param>
        /// <returns></returns>
        public static bool GetBoolean(object o)
        {
            if (o == DBNull.Value || o == null)
                return false;

            return Convert.ToBoolean(o.ToString());
        }
        /// <summary>
        /// Get Datetime? value of object and handle DBNull/null values. Returns (DateTime?)null if null else Datetime ( "dd-MM-yyyy HH:mm:ss" )
        /// </summary>
        /// <param name="o"></param>
        /// <returns></returns>

        public static DateTime? GetNullableDate(object o)
        {
            if (o == DBNull.Value || o == null)
                return (DateTime?)null;

            return DateTime.Parse(o.ToString());
        }

        /// <summary>
        /// Get Datetime value of object. No checking of null values.
        /// </summary>
        /// <param name="o"></param>
        /// <returns></returns>

        public static DateTime GetDate(object o)
        {
            if (o == DBNull.Value || o == null)
                return DateTime.MinValue;

            return DateTime.Parse(o.ToString());

        }

        public static DateTime GetDateUTC(object o)
        {
            if (o == DBNull.Value || o == null)
                return DateTime.MinValue;

            return DateTime.Parse(o.ToString()).ToUniversalTime();

        }

        public static DateTime? GetNullableDateUTC(object o)
        {
            if (o == DBNull.Value || o == null)
                return (DateTime?)null;

            return DateTime.Parse(o.ToString()).ToUniversalTime();
        }

        #endregion
        #region LogStringHelper

        /// <summary>
        /// Get string value of object. Handles DBNull/Null values. Returns Empty string if null.
        /// </summary>
        /// <param name="o"></param>
        /// <returns></returns>


        public static string GetLogNullableDate(object o)
        {
            if (o == DBNull.Value || o == null)
                return string.Empty;

            return DateTime.Parse(o.ToString()).ToString("dd/MM/yyyy");
        }

        #endregion

        #region LangaugeHelper
        public static int GetLangaugeID(string Language)
        {
            int languageCode = 0;

            switch (Language.ToLower())
            {
                case "en-us":
                    languageCode = (int)LanguageEnum.English;
                    break;
                case "zh-cn":
                    languageCode = (int)LanguageEnum.Chinese;
                    break;
                case "vi-vn":
                    languageCode = (int)LanguageEnum.Viet;
                    break;
                case "th-th":
                    languageCode = (int)LanguageEnum.Thai;
                    break;
                case "id-id":
                    languageCode = (int)LanguageEnum.Indo;
                    break;
                case "ko-kr":
                    languageCode = (int)LanguageEnum.Korea;
                    break;
                case "ja-jp":
                    languageCode = (int)LanguageEnum.Japan;
                    break;
            }
            return languageCode;
        }

        public static string GetLanguageCode(int LanguageID)
        {
            switch (LanguageID)
            {
                case (int)LanguageEnum.English: return "en-us";
                case (int)LanguageEnum.Chinese: return "zh-cn";
                case (int)LanguageEnum.Viet: return "vi-vn";
                case (int)LanguageEnum.Thai: return "th-th";
                case (int)LanguageEnum.Indo: return "id-id";
                case (int)LanguageEnum.Korea: return "ko-kr";
                case (int)LanguageEnum.Japan: return "ja-jp";
                default: return "zh-cn";
            }
        }
        #endregion
    }
}