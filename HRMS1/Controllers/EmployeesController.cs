using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using HRMS1.Models;
using HRMS1.DTOs.Employees;

namespace HRMS1.Controllers
{
    //Data Annotations : Extra Informations
    //When running it changes to [Route("api/Employees")] Or [Route("api/Emp")]
    [Route("api/[controller]")] //When receiving a controller tell which cont. it is
    [ApiController] //Helps tell ASP.Net that this is a controller (receive & send reqs)
    public class EmployeesController : ControllerBase
    {

        //CRUD Operations (C : Create, R : Read, U : Update, D: Delete)

        public static List<Employee> employees = new List<Employee>()
        {
            new Employee(){ Id = 1, FirstName = "Ahmad", LastName = "Naser", Email = "Ahmad@123.com", Position = "Developer", BirthDate = new DateTime(1995, 1, 25), PhoneNumber = "+962334990", IsActive = true, StartDate = new DateTime(), Salary = 1000},
            new Employee(){ Id = 2, FirstName = "Layla", LastName = "Kareem", Email = "Layla@123.com", Position = "HR", BirthDate = new DateTime(2000,1,25), PhoneNumber = "+9625588625", IsActive = true, StartDate = new DateTime(2026, 1, 1), Salary = 1000},
            new Employee(){ Id = 3, FirstName = "Ali", LastName = "Faris", Email = "Ali@123.com", Position = "Manager", BirthDate = new DateTime(1996,1,25), PhoneNumber = "+9625588625", IsActive = true, StartDate = new DateTime(2026, 1, 1), Salary = 1200},
            new Employee(){ Id = 4, FirstName = "Nadia", LastName = "Zaid", Email = "Nadia@123.com", Position = "Developer", BirthDate = new DateTime(1999,1,25), PhoneNumber = "+9625588625", IsActive = true, StartDate = new DateTime(2026, 1, 1), Salary = 800}
        };

        [HttpGet("GetByCriteria")] //Data Notation which tells me what type req needed to reach the end point

        public IActionResult GetByCriteria([FromQuery]SearchEmployeeDto searchEmployeeDto)//if i didn't specify a position then no error
        {
            var data = from emp in employees
                       //where (position == null || emp.Position.ToUpper() == position.ToUpper()) //this helps filter by criteria in swagger and helps the constructor not care for upper or lower
                       where (searchEmployeeDto.Position == null || emp.Position.ToUpper().Contains(searchEmployeeDto.Position.ToUpper())) //This here allows the user to give parts or whole of a criteria 
                       && (searchEmployeeDto.Name == null || emp.FirstName.ToUpper().Contains(searchEmployeeDto.Name.ToUpper()))
                       orderby emp.Id descending
                       select new EmployeeDTO
                       {
                           Id = emp.Id,
                           Name = emp.FirstName + " " + emp.LastName,
                           Position = emp.Position,
                           BirthDate = emp.BirthDate,
                           StartDate = emp.StartDate,
                           EndDate = emp.EndDate
                       };

            return Ok(data);
        }
        //in any endpoint i should never send or recieve an object of type Model --> use DTO
        //i changed the parameters of the get by cirteria to a DTO cause the criteria could be an infinite number of parameters

        //public IActionResult GetEmployees() //Endpoint, IActionResult allow respose return
        //{
        //    return Ok(new { Name = "Emp", Age = 30 }); //200 Ok
        //    //return BadRequest("Data Not Loaded"); //400 Bad Request
        //    //return NotFound("Data/Employee Not Found"); //404 Not Found
        //    //return StatusCode(500, "Somethin Went Wrong"); //500 Internal Error
        //}

        //[HttpPost] //this here changes the type of endpoint req
        //public IActionResult GetAll()
        //{
        //    return Ok(new { Name = "Emp", Age = 30 }); //200 Ok
        //    //return BadRequest("Data Not Loaded"); //400 Bad Request
        //    //return NotFound("Data/Employee Not Found"); //404 Not Found
        //    //return StatusCode(500, "Somethin Went Wrong"); //500 Internal Error
        //}

        //[HttpGet("GetAll")] //this here allows the swagger to know the diff between the endpoints 
        //public IActionResult GetAll()
        //{
        //    return Ok(new { Name = "Emp", Age = 30 }); //200 Ok
        //}

        [HttpGet("GetByID")]
        public IActionResult GetById(long id)
        {
            //var data = employees.SingleOrDefault(x => x.Id == id); //find only same or similar
            //var data = employees.FirstOrDefault(x => x.Id == id); 
            //using the where always expects multi so it returns multiple obj mode so it returns a list or iEnumrable
            //so i use .First: return 1st rec that applies to the condition or .FirstOrDefault to accept null

            //var data = employees.FirstOrDefault(x => x.Id == id).Select(XmlConfigurationExtensions => new EmployeeDTO
            //{
            //    //.Where here works cause select can't loop on 1 item aka first
            //});

            var data = employees.Select(x => new EmployeeDTO
            {
                Id = x.Id,
                Name = x.FirstName + " " + x.LastName,
                Position = x.Position,
                BirthDate = x.BirthDate,
                StartDate = x.StartDate,
                EndDate = x.EndDate


            }).FirstOrDefault(x => x.Id == id);

            if (data == null)
            {
                return NotFound("Employee not found");
            }
            
            return Ok(data);
        }

        [HttpPost]
        public IActionResult Add(SaveEmployeeDto employeeDto)
        {
            var employee = new Employee()
            {
                Id = (employees.LastOrDefault()?.Id??0) + 1, 
                //Causes a problem if the list is empty (null access) --> the single ? makes it null when no obj is found and the double ?? make any null into a zero here i cann add 1
                FirstName = employeeDto.FirstName,
                LastName = employeeDto.LastName,
                Position = employeeDto.Position,
                BirthDate = employeeDto.BirthDate,
                StartDate = employeeDto.StartDate,
                EndDate = employeeDto.EndDate,
                Email = employeeDto.Email,
                IsActive = employeeDto.IsActive,
                PhoneNumber = employeeDto.PhoneNumber,
                Salary = employeeDto.Salary
            };

            employees.Add(employee);
            return Ok(employee.Id); //return last added employee
            //return Ok();
        }

        [HttpPut] //Resource Update: change whole information of a resource
        public IActionResult Update(SaveEmployeeDto employeeDto)
        {
            var employee = employees.FirstOrDefault(x => x.Id == employeeDto.Id);
            if(employee == null)
            {
                return NotFound("Employee Does Not Exist");
            }

            employee.FirstName = employeeDto.FirstName;
            employee.LastName = employeeDto.LastName;
            employee.Position = employeeDto.Position;
            employee.BirthDate = employeeDto.BirthDate;
            employee.StartDate = employeeDto.StartDate;
            employee.EndDate = employeeDto.EndDate;
            employee.Email = employeeDto.Email;
            employee.IsActive = employeeDto.IsActive;
            employee.PhoneNumber = employeeDto.PhoneNumber;
            employee.Salary = employeeDto.Salary;

            return Ok();

        }

        //[HttpPatch] //Resource Update : changes only 1 or little properties of the resourse

        [HttpDelete]
        public IActionResult Delete(long id)
        {
            var employee = employees.FirstOrDefault(x => x.Id == id);
            if (employee == null)
            {
                return NotFound("Employee Does Not Exist");
            }

            employees.Remove(employee);
            return Ok();
        }

    }

}

//Request has: Body(hides the sent in url), Query Parameters (shows the sent in url).
//If the request takes two parameters of two diff types by default they are seperate to:
//Simple Data types => string, int, long.. --> (By Default) Query Parameter
//Complex Data Types => Model, Dto, Objects.. --> (by Default) Request Body
//Can the Default be changed ? yes.
//Type [FromQuery] beside whatever you want to change into a Query Parameter
//Type [FromBody] beside whatever you want to change into a Body (BUT only 1 parameter can be body)
//HttpGet ==> only uses FromQuery
//https : s --> siphers the body for max security; http : no sipher.

//RESTful API