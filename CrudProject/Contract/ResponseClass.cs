using System.Data;

namespace CrudProject.Contract
{
    public class ResponseClass
    {
        public string? message {  get; set; }
        public DataTable dataTable { get; set; }
    }
}
