using Microsoft.AspNetCore.Mvc;

namespace travelexpensemanagement.Controllers.LoomMonitoringSystem
{
    public class LoomMonitoringSystemEntryController : Controller
    {
        public IActionResult Index()
        {
            return View("~/Views/LoomMonitoringSystem/LoomMonitoringSystemEntry/Index.cshtml");
        }
    }
}
