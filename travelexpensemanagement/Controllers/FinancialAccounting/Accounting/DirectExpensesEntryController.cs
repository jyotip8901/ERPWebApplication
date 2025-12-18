using Microsoft.AspNetCore.Mvc;

namespace travelexpensemanagement.Controllers.FinancialAccounting.Accounting
{
    public class DirectExpensesEntryController : Controller
    {
        public IActionResult Index()
        {
            return View("~/Views/FinancialAccounting/Accounting/DirectExpensesEntry/Index.cshtml");
        }
    }
}
