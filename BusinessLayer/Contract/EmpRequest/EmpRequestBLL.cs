using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BusinessLayer.Shared;

namespace DataAccessLayer.Contract.EmpRequest
{
    public class EmpRequestBLL:BaseRequest
    {
        public int employee_id {  get; set; }
        public string employee_name { get; set; }
        public string hobbies {  get; set; }
        public int age {  get; set; }
        public int department_id {  get; set; }
    }
}
