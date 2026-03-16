using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WaterProject.API.Data;

namespace WaterProject.API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class WaterController : ControllerBase
    {
        private WaterDbContext _waterContext;
        public WaterController(WaterDbContext temp) => _waterContext = temp;

        [HttpGet("AllProjects")] // you'd type /Water/AllProjects
        public IEnumerable<Project> Get()
        {
            return _waterContext.Projects.ToList();
        }
        [HttpGet("FunctionalProjects")]
        public IEnumerable<Project> GetFunctionalProjects()
        {
            return _waterContext.Projects.Where(x => x.ProjectFunctionalityStatus == "Functional").ToList();

        }

    }
}
