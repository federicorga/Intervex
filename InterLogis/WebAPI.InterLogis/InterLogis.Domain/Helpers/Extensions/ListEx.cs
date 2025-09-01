using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterLogis.Domain.Helpers.Extensions
{
    public static class ListEx
    {
        public static void SetList<T>(this List<T> list, List<T> valuesNew)
        {
            list.Clear();
            list.AddRange(valuesNew);
        }
    }
}
