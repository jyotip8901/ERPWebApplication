using Microsoft.AspNetCore.Mvc;

namespace travelexpensemanagement.Controllers.FinancialAccounting.Accounting
{
    public class DirectExpensesEntryListController : Controller
    {
        public IActionResult Index()
        {
            return View("~/Views/FinancialAccounting/Accounting/DirectExpensesEntryList/Index.cshtml");
        }
    }
}
