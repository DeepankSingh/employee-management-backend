using System;
using System.Collections.Generic;

namespace DataAccessLayer.Entities;

public partial class Department
{
    public int DepartmentId { get; set; }

    public string? DepartmentName { get; set; }

    public string? Division { get; set; }

    public virtual ICollection<Employee> Employees { get; set; } = new List<Employee>();
}
