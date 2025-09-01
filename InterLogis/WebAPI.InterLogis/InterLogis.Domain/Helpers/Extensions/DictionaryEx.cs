using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace InterLogis.Domain.Helpers.Extensions
{
    public class DictionaryEx
    {
        public static Dictionary<string, string?> ToQueryDictionary<T>(T obj)
        {
            var dict = new Dictionary<string, string?>();

            if (obj == null)
                return dict;

            var props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);

            foreach (var prop in props)
            {
                var value = prop.GetValue(obj);

                if (value == null)
                    continue;

                string? stringValue;

                if (value is DateTime dateTime)
                {
                    stringValue = dateTime.ToString("o"); // ISO 8601
                }
                else
                {
                    stringValue = Convert.ToString(value, CultureInfo.InvariantCulture);
                }

                dict[prop.Name] = stringValue;
            }

            return dict;
        }
    }
}
