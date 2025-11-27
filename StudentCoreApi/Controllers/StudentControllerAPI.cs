using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace StudentCoreApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentControllerAPI : ControllerBase
    {
        public List<string> Students = new List<string>()
        {
            "Navneet Kumar",
            "Hariom Patel",
            "Anuj Kumar",
            "Rohit Kumar",
            "Nishant Kumar",
            "Shiva Maurya",
            "Nandini"
        };

        [HttpGet]
        public List<string> GetStudents()
        {
            return Students;
        }

    }
}
