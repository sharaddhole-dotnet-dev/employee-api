namespace EmployeeApi.Models
{
    public class Employee
    {
        public int EmployeeID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Gender { get; set; }
        public int DepartmentID { get; set; }
        public int DesignationID { get; set; }
        public bool IsActive { get; set; }
    }
}
