using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BusinessLayer.Shared;

namespace DataAccessLayer.Contract.DepResponse
{
    public class DepResponseBLL:BaseResponse
    {
        public int department_id { get; set; }
        public string department_name { get; set; }
        public string division { get; set; }
    }
}
