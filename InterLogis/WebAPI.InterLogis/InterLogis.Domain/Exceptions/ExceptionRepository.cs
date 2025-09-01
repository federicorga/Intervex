using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterLogis.Domain.Exceptions
{
    public class ExceptionRepository : ExceptionInterLogis
    {


        public ExceptionRepository (string msg, Exception e) : base(msg, e)
        {

        }
        public ExceptionRepository(string msg) : base(msg)
        {

        }

    }
}
