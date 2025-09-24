using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Web;

namespace Micro.Rest.Api.PersonalMessage.CustomExtensions
{
    public static class ObjectToDictionaryHelper
    {
        internal static IDictionary<string, object> ToObjectDictionary(this object source)
        {
            return source.ToObjectDictionary<object>();
        }

        internal static IDictionary<string, T> ToObjectDictionary<T>(this object source)
        {
            var dictionary = new Dictionary<string, T>();

            if (source == null) return dictionary;
            foreach (PropertyInfo prop in source.GetType().GetProperties())
            {
                string propName = prop.Name;
                var val = source.GetType().GetProperty(propName).GetValue(source, null);
                /*  //if (val != null)
                  //{
                  //    dictionary.Add(propName, (T)val);
                  //}
                  //else
                  //{
                  //    dictionary.Add(propName, (T)val);

                  //}**/

                dictionary.Add(propName, (T)val);

            }

            return dictionary;

        }

        internal static IDictionary<string, string> ToCustomVariablesDictionary(this object source)
        {
            return source.ToCustomVariablesDictionary<string>();
        }

        internal static IDictionary<string, string> ToCustomVariablesDictionary<T>(this object source)
        {
            var dictionary = new Dictionary<string, string>();

            if (source == null) return dictionary;
            foreach (PropertyInfo prop in source.GetType().GetProperties())
            {
                string propName = prop.Name;
                var val = source.GetType().GetProperty(propName).GetValue(source, null);
                var val2 = val != null ? val.ToString() : string.Empty;

                dictionary.Add("{{$" + propName + "}}", val2);
                dictionary.Add("{{$" + propName + "|fallback:", val2);
            }

            return dictionary;

        }

    }
}