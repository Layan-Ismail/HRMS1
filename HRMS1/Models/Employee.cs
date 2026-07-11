namespace HRMS1.Models
{
    //Models contain things i only need when using the Emp.. so i can't alter it to my benefit
    public class Employee //Model has all properties needed to work with anything in the class
    {
        public long Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string? Email { get; set; } // (?) => Optional, Nullable
        public string Position { get; set; }
        public DateTime BirthDate { get; set; }
        public string PhoneNumber { get; set; } //+962
        public bool IsActive { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; } //Nullable cause unreq
        public decimal? Salary { get; set; }
    }

}

