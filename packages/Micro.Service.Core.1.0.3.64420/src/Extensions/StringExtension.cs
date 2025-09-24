using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Micro.Service.Core.Extensions
{
    public static class StringExtension
    {
        /// <summary>
        /// Get substring of specified number of characters on the right.
        /// </summary>
        public static string Right(this string value, int length)
        {
            if (String.IsNullOrEmpty(value)) return string.Empty;

            return value.Length <= length ? value : value.Substring(value.Length - length);
        }

        public static string Left(this string value, int maxLength)
        {
            if (string.IsNullOrEmpty(value)) return value;
            maxLength = Math.Abs(maxLength);

            return (value.Length <= maxLength
                   ? value
                   : value.Substring(0, maxLength)
                   );
        }

        public static T ToEnum<T>(this string value)
        {
            return (T)Enum.Parse(typeof(T), value, true);
        }

        public static T ToEnum<T>(this int value)
        {
            return value.ToString().ToEnum<T>();
        }

        public static T ToEnum<T>(this uint value)
        {
            return value.ToString().ToEnum<T>();
        }

        public static T ToEnum<T>(this ushort value)
        {
            return value.ToString().ToEnum<T>();
        }

        public static T ToEnum<T>(this short value)
        {
            return value.ToString().ToEnum<T>();
        }
    }
}
