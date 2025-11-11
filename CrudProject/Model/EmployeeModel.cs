using System.Data;
using BusinessLayer.Shared;
using DataAccessLayer.Contract.EmpRequest;
using DataAccessLayer.Contract.EmpResponse;

namespace CrudProject.Model
{
    public class EmployeeModel
    {
        public DataTable GetEmployeeUsingSL()
        {
            ServiceLocator SLObject = new ServiceLocator();

            EmpRequestBLL requestBLL = new EmpRequestBLL
            {
                BehaviorAction = "send_data_to_DAL",
                BehaviorType = "BusinessLayer.Behavior.EmployeeService"
            };

            BaseResponse baseResponseObj = SLObject.Execute(requestBLL);
            EmpResponseBLL empResponseBLL = (EmpResponseBLL)baseResponseObj;
            
            return empResponseBLL.dataTable;
        }

        public DataTable AddEmployee(string employeeName, string emphobbies, int empage, int dep_id)
        {
            ServiceLocator SLObject = new ServiceLocator();

            EmpRequestBLL empRequestBLLObj = new EmpRequestBLL
            {
                employee_name = employeeName,
                hobbies = emphobbies,
                age = empage,
                department_id = dep_id,
                BehaviorAction = "add_employee",
                BehaviorType = "BusinessLayer.Behavior.EmployeeService"
            };

            BaseResponse baseResponseObj = SLObject.Execute(empRequestBLLObj);
            EmpResponseBLL empResponseBLL = (EmpResponseBLL)baseResponseObj;

            return empResponseBLL.dataTable;
        }

        public DataTable DeleteEmployee(int employeeId)
        {
            ServiceLocator SLObject = new ServiceLocator();

            EmpRequestBLL empRequestBLLObj = new EmpRequestBLL
            {
                employee_id = employeeId,
                BehaviorAction = "delete_employee",
                BehaviorType = "BusinessLayer.Behavior.EmployeeService"
            };


            BaseResponse baseResponseObj = SLObject.Execute(empRequestBLLObj);
            EmpResponseBLL empResponseBLL = ( EmpResponseBLL)baseResponseObj;
            return empResponseBLL.dataTable;



        }

        public DataTable UpdateEmployee(int empId,string employeeName, string hobbies, int age, int dep_id)
        {
            ServiceLocator SLObject = new ServiceLocator();

            EmpRequestBLL empRequestBLLObj = new EmpRequestBLL()
            {
                employee_id= empId,
                employee_name = employeeName,
                hobbies = hobbies,
                age = age,
                department_id = dep_id,
                BehaviorAction = "update_employee",
                BehaviorType = "BusinessLayer.Behavior.EmployeeService"

            };

            BaseResponse baseResponseObj = SLObject.Execute(empRequestBLLObj);
            EmpResponseBLL empResponseBLL = (EmpResponseBLL)baseResponseObj;
            return empResponseBLL.dataTable;



        }
    }
}
