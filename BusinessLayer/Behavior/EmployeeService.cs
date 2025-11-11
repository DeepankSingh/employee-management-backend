using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BusinessLayer.Shared;
using DataAccessLayer.Behavior;
using DataAccessLayer.Contract.EmpRequest;
using DataAccessLayer.Contract.EmpResponse;

namespace BusinessLayer.Behavior
{
    public class EmployeeService : BaseBehavior
    {
        EmployeeRepository employeeRepository = new EmployeeRepository();
        public override BaseResponse Execute(BaseRequest request)
        {
            BaseResponse responseObj = null;

            //later I will change this if conditions to switch case


            if(request.BehaviorAction == "send_data_to_DAL")
            {
                responseObj = GetAllEmployees();
            }

            if (request.BehaviorAction == "add_employee")
            {
                EmpRequestBLL empRequestObj = (EmpRequestBLL)request;
                responseObj = AddEmployee(empRequestObj);
            }
            if (request.BehaviorAction == "delete_employee")
            {
                EmpRequestBLL empRequestObj = (EmpRequestBLL)request;
                responseObj = DeleteEmployee(empRequestObj);

            }
            if (request.BehaviorAction == "update_employee")
            {
                EmpRequestBLL empRequestObj = (EmpRequestBLL)request;
                responseObj = UpdateEmployee(empRequestObj);

            }


            return responseObj;
        }

        

        public EmpResponseBLL GetAllEmployees() {

            //Convert DAL response to BLL response
            EmpResponseDAL response = employeeRepository.GetEmployee();
            EmpResponseBLL result = new EmpResponseBLL();

            result.dataTable = response.dataTable;
            return result;
        }

        public EmpResponseBLL AddEmployee(EmpRequestBLL req)
        {
            //Convert BLL request to DAL request
            EmpRequestDAL dalreq = new EmpRequestDAL
            {
                employee_name = req.employee_name,
                hobbies = req.hobbies,
                age = req.age,
                department_id = req.department_id

            };

            //Call AddEmployee in DAL
            EmpResponseDAL dalres = employeeRepository.AddEmployee(dalreq);


            //Convert DAL response to BLL response
            EmpResponseBLL result = new EmpResponseBLL();
            result.dataTable = dalres.dataTable;

            return result;

        }

        private BaseResponse? UpdateEmployee(EmpRequestBLL req)
        {
            //Convert BLL request to DAL request
            EmpRequestDAL dalreq = new EmpRequestDAL
            {
                employee_id = req.employee_id,
                employee_name = req.employee_name,
                hobbies = req.hobbies,
                age = req.age,
                department_id = req.department_id

            };

            //Call AddEmployee in DAL
            EmpResponseDAL dalres = employeeRepository.UpdateEmployee(dalreq);


            //Convert DAL response to BLL response
            EmpResponseBLL result = new EmpResponseBLL();
            result.dataTable = dalres.dataTable;

            return result;

        }

        public EmpResponseBLL DeleteEmployee(EmpRequestBLL req)
        {

            //Convert BLL request to DAL request
            EmpRequestDAL dalreq = new EmpRequestDAL
            {
                employee_id = req.employee_id

            };

            //Call DeleteEmployee in DAL
            EmpResponseDAL dalres = employeeRepository.DeleteEmployee(dalreq);

            //Convert DAL response to BLL response
            EmpResponseBLL result = new EmpResponseBLL();
            result.dataTable = dalres.dataTable;

            return result;

        }



    }
}
