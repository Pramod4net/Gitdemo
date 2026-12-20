using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using GitDemoAPI.Models;
namespace GitDemoAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmpController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetEmps()
        {
           var emps= new []   
           { 
              new Models.Employee{ Eno = 1, Ename = "Pramod Kumar" },
              new Models.Employee{ Eno = 2, Ename = "Ravi" },
              new Models.Employee{ Eno = 3, Ename = "Raju" },
              new Models.Employee{ Eno = 4, Ename = "Kiran" }
           };
            return Ok(emps);
        }

    }
}
