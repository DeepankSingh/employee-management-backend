using System.Data;
using CrudProject.Contract;
using CrudProject.Model;
using DataAccessLayer.Contract.EmpRequest;
using DataAccessLayer.Contract.EmpResponse;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CrudProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {

        EmployeeModel empModel = new EmployeeModel();

        [HttpGet("GetEmployee")]
        public IActionResult GetEmployee()
        {
            

            var dt = empModel.GetEmployeeUsingSL();
            var employees = dt.AsEnumerable().Select(row => new
            {
                employee_Id = row.Field<int>("employee_Id"),
                employee_Name = row.Field<string>("employee_Name"),
                hobbies = row.Field<string>("hobbies"),
                age = row.Field<int>("age"),
                department_Name = row.Field<string>("department_Name")
            }).ToList();

            return Ok(new { dataTable = employees });


            //ResponseClass result = new ResponseClass();
            //result.dataTable = empModel.GetEmployeeUsingSL();

            //return Ok(result);

        }

        [HttpPost("AddEmployee")]
        public IActionResult AddEmployee(string employeeName, string hobbies, int age, int dep_id)
        {
            var dt = empModel.AddEmployee(employeeName, hobbies, age, dep_id);

            var employees = dt.AsEnumerable().Select(row => new
            {
                employee_Id = row.Field<int>("employee_Id"),
                employee_Name = row.Field<string>("employee_Name"),
                hobbies = row.Field<string>("hobbies"),
                age = row.Field<int>("age"),
                department_Name = row.Field<string>("department_Name")
            }).ToList();

            return Ok(new
            {
                message = "Employee Added Successfully",
                dataTable = employees
            });
        }



        [HttpPost("UpdateEmployee")]
        public IActionResult UpdateEmployee(int empId, string employeeName, string hobbies, int age, int dep_id)
        {
            var dt = empModel.UpdateEmployee(empId, employeeName, hobbies, age, dep_id);

            var employees = dt.AsEnumerable().Select(row => new
            {
                employee_Id = row.Field<int>("employee_Id"),
                employee_Name = row.Field<string>("employee_Name"),
                hobbies = row.Field<string>("hobbies"),
                age = row.Field<int>("age"),
                department_Name = row.Field<string>("department_Name")
            }).ToList();

            return Ok(new
            {
                message = "Employee Updated Successfully",
                dataTable = employees
            });
        }



        [HttpDelete("DeleteEmployee")]
        public IActionResult DeleteEmployee(int employeeId)
        {
            var dt = empModel.DeleteEmployee(employeeId);

            if (dt == null || dt.Rows.Count == 0)
            {
                return Ok(new
                {
               
                    dataTable = new List<object>(), // empty array instead of null
                    message = "Employee Deleted Successfully",
                });
            }

            var employees = dt.AsEnumerable().Select(row => new
            {
                employee_Id = row.Field<int>("employee_Id"),
                employee_Name = row.Field<string>("employee_Name"),
                hobbies = row.Field<string>("hobbies"),
                age = row.Field<int>("age"),
                department_Name = row.Field<string>("department_Name")
            }).ToList();

            return Ok(new
            {
                message = "Employee Deleted Successfully",
                dataTable = employees
            });
        }


        //[HttpPost("AddEmployee")]
        //public IActionResult AddEmployee(string employeeName, string hobbies, int age, int dep_id)
        //{
        //    ResponseClass result = new ResponseClass();

        //    result.dataTable = empModel.AddEmployee(employeeName, hobbies, age, dep_id);
        //    result.message = "Employee Added Successfully";
        //    return Ok(result);
        //}


        //[HttpPost("UpdateEmployee")]
        //public IActionResult UpdateEmployee(int empId, string employeeName, string hobbies, int age, int dep_id)
        //{
        //    ResponseClass result = new ResponseClass();




        //    result.dataTable = empModel.UpdateEmployee(empId,employeeName, hobbies, age, dep_id);
        //    result.message = "Employee Updated Successfully";
        //    return Ok(result);

        //}


        //[HttpDelete("DeleteEmployee")]
        //public IActionResult DeleteEmployee(int employeeId)
        //{
        //    ResponseClass result = new ResponseClass();
        //    result.dataTable = empModel.DeleteEmployee(employeeId);
        //    return Ok(result);

        //}


    }
}
