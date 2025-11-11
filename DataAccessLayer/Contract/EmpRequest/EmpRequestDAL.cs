using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Contract.EmpRequest
{
    public class EmpRequestDAL
    {
        public int employee_id {  get; set; }
        public string employee_name { get; set; }
        public string hobbies {  get; set; }

        public int age {  get; set; }
        public int department_id {  get; set; }


    }
}
