using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterLogis.Domain.Services.CustomerService
{
    public class CustomerDTO
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public string LastName { get; set; }
        public CustomerDocumentDTO DocumentDTO { get; set; }
        public DateTime BirthDate { get; set; }
        public List<PhoneDTO> Phones { get; set; }
        public List<string> Emails { get; set; }
    }



}
