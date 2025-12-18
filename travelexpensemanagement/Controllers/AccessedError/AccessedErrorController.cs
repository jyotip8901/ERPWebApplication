using Microsoft.AspNetCore.Mvc;

namespace travelexpensemanagement.Controllers.AccessedError
{
    
    public class AccessedErrorController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        //public IActionResult Getindex(int? customStatus)
        //{
        //    return View(customStatus);
        //}
    }
}
