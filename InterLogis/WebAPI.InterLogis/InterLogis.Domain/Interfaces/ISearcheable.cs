using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterLogis.Domain.Interfaces
{
    public interface ISearcheable
    {
        public long GetId();
        public string GetDescriptionForSearch();
    }
}
