namespace HRMS1.DTOs.Employees
{

    //DTO : Data Transfer Objects --> used only for reiceving or sending info
    public class EmployeeDTO
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string Position { get; set; }
        public DateTime BirthDate { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}
