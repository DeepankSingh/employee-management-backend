using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer.Contract.DepResponse;
using DataAccessLayer.Contract.EmpRequest;
using DataAccessLayer.Contract.EmpResponse;
using DataAccessLayer.Entities;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Behavior
{
    public class EmployeeRepository
    {



        private readonly string? _dbstring = new CrudDbContext().Database.GetConnectionString();

        

        public EmpResponseDAL GetEmployee()
        {
            EmpResponseDAL empResponseDAL = new EmpResponseDAL();

            DataTable dataTable  = new DataTable();

            using (SqlConnection con = new SqlConnection(_dbstring))
            {

                SqlCommand command = new SqlCommand("SP_Select_Employee", con);
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.Add("@Employee_Id", SqlDbType.Int);

                con.Open();
                SqlDataAdapter sqlDataAdapter = new SqlDataAdapter();
                sqlDataAdapter.SelectCommand = command;
                sqlDataAdapter.Fill(dataTable);
            }
            empResponseDAL.dataTable = dataTable;
            
            return empResponseDAL;
        }

        public EmpResponseDAL AddEmployee(EmpRequestDAL dalreq)
        {

            EmpResponseDAL newEmployee = new EmpResponseDAL();
            int newEmployeeId = 0;

            int result = 0;
            using (CrudDbContext context = new CrudDbContext())
            {
                //Add Employee
                Employee empData = new Employee();
                empData.EmployeeName = dalreq.employee_name;
                empData.DepartmentId = dalreq.department_id;
                empData.Age = dalreq.age;
                empData.Hobbies = dalreq.hobbies;

                context.Employees.Add(empData);
                result = context.SaveChanges();

                newEmployeeId = empData.EmployeeId;

            }


            DataTable dataTable = new DataTable();
            using (SqlConnection con = new SqlConnection(_dbstring))
            using (SqlCommand command = new SqlCommand("SP_Select_Employee", con))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@Employee_Id", SqlDbType.Int).Value = newEmployeeId;

                con.Open();
                SqlDataAdapter adapter = new SqlDataAdapter(command);
                adapter.Fill(dataTable);
            }

            newEmployee.dataTable = dataTable;

            return newEmployee;
        }


        public EmpResponseDAL DeleteEmployee(EmpRequestDAL dalreq)
        {
            EmpResponseDAL newEmployee = new EmpResponseDAL();

            using (CrudDbContext context = new CrudDbContext())
            {
                // Fetch the employee to delete
                var empData = context.Employees.FirstOrDefault(e => e.EmployeeId == dalreq.employee_id);

                if (empData != null)
                {
                    context.Employees.Remove(empData);
                    context.SaveChanges();
                }
                else
                {
                    //newEmployee.message = "Employee not found";
                    return newEmployee;
                }
            }

                DataTable dataTable = new DataTable();
            using (SqlConnection con = new SqlConnection(_dbstring))
            using (SqlCommand command = new SqlCommand("SP_Select_Employee", con))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@Employee_Id", dalreq.employee_id);

                con.Open();
                SqlDataAdapter adapter = new SqlDataAdapter(command);
                adapter.Fill(dataTable);
            }

            newEmployee.dataTable = dataTable;

            return newEmployee;
        }

        public EmpResponseDAL UpdateEmployee(EmpRequestDAL dalreq)
        {
            EmpResponseDAL updateEmployee = new EmpResponseDAL();
            int employeeId = dalreq.employee_id;
            int result = 0;

            using (CrudDbContext context = new CrudDbContext())
            {
                // Find the existing employee record
                Employee? empData = context.Employees.FirstOrDefault(e => e.EmployeeId == employeeId);

                if (empData != null)
                {
                    // Update fields
                    empData.EmployeeName = dalreq.employee_name;
                    empData.DepartmentId = dalreq.department_id;
                    empData.Age = dalreq.age;
                    empData.Hobbies = dalreq.hobbies;

                    // No need to call Update(), EF is already tracking this entity
                    result = context.SaveChanges();
                }
                else
                {
                    throw new Exception("Employee not found for update.");
                }
            }

            // Fetch updated record using stored procedure
            DataTable dataTable = new DataTable();
            using (SqlConnection con = new SqlConnection(_dbstring))
            using (SqlCommand command = new SqlCommand("SP_Select_Employee", con))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@Employee_Id", SqlDbType.Int).Value = employeeId;

                con.Open();
                SqlDataAdapter adapter = new SqlDataAdapter(command);
                adapter.Fill(dataTable);
            }

            updateEmployee.dataTable = dataTable;
            return updateEmployee;
        }
    }
}
