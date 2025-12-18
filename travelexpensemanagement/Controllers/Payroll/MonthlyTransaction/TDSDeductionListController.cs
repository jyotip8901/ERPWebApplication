using Microsoft.AspNetCore.Mvc;
using travelexpensemanagement.Controllers.Globalvariable;
using travelexpensemanagement.Controllers.Travelexpense;
using travelexpensemanagement.Dbconnection;
using Microsoft.Data.SqlClient;

namespace travelexpensemanagement.Controllers.Payroll.MonthlyTransaction
{
    public class TDSDeductionListController : Controller
    {
        private readonly travelexpensemanagement.DbHelper.DbHelper _dbHelper;
        private readonly DataBaseConnection _dbcontext;
        private readonly GlobalVariableService _globalValue;
        private readonly travelexpensemanagement.ModuleService.ModuleService _moduleService;
        public TDSDeductionListController(DataBaseConnection dbcontext, travelexpensemanagement.DbHelper.DbHelper dbHelper, GlobalVariableService globalValue, ModuleService.ModuleService moduleService)
        {
            _dbHelper = dbHelper;
            _dbcontext = dbcontext;
            _globalValue = globalValue;
            _moduleService = moduleService;
        }
        public IActionResult Index()
        {
            ViewBag.CurrentMenu = "TDS Deduction Entry";
            var permissions = _moduleService.GetUserMenuPermissions();
            var userLevel = _moduleService.GetUserLevel();

            var model = new UserMenuPermissionsViewModel
            {
                UserMenuPermissions = permissions,
                UserLevel = userLevel
            };
            return View("~/Views/Payroll/MonthlyTransaction/TDSDeductionList/Index.cshtml", model);
        }

        [HttpGet]
        public async Task<IActionResult> GetTDSDeductionEntryList(string searchTerm = "", int pageNumber = 1, int pageSize = 10)
        {
            try
            {
                var userSessionData = _globalValue.GetGlobalVariables();
                var CompanyCd = userSessionData.PubCompCode;
                var yearCd = userSessionData.PubFYearCode;
                var parameters = new Dictionary<string, object>
                {
                    {"@COMP_CODE", CompanyCd},
                    {"@YEAR_CODE", yearCd},
                    {"@BRANCH_CODE", 1},
                    {"@Action", "TDSDeductionEntryList"}
                };

                var fullList = await _dbHelper.GetJsonFromProcedureAsync("[dbo].[sp_GetTDSDeductionEntry]", parameters);
                if (!string.IsNullOrEmpty(searchTerm))
                {
                    searchTerm = searchTerm.ToLower();
                    fullList = fullList
                        .Where(x =>
                        {
                            var dict = (IDictionary<string, object>)x;
                            string[] searchableKeys = { "EMP_CODE" };
                            return searchableKeys.Any(key =>
                                dict.ContainsKey(key) &&
                                dict[key]?.ToString().ToLower().Contains(searchTerm) == true
                            );
                        })
                        .ToList();
                }
                var totalCount = fullList.Count;
                var pagedList = fullList
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                return Json(new { status = true, data = pagedList, totalCount });

            }
            catch (Exception ex)
            {
                return Json(new { status = false, message = ex.Message });
            }
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteTDSDeductionEntryEntry(string empCode)
        {
            try
            {
                if (string.IsNullOrEmpty(empCode))
                {
                    return Json(new { status = false, message = "Invalid ID" });
                }

                var userSession = _globalValue.GetGlobalVariables();

                using (var con = _dbcontext.GetErpConnection())
                {
                    await con.OpenAsync();
                    using (var transaction = con.BeginTransaction())
                    {
                        try
                        {
                            int x = 0;

                            string[] queries = new string[]
                            {
                        "DELETE FROM PAY_TDS1 WHERE COMP_CODE=@COMP_CODE AND YEAR_CODE=@YEAR_CODE AND BRANCH_CODE=@BRANCH_CODE AND EMP_CODE=@EMP_CODE",
                        "DELETE FROM PAY_TDS2 WHERE COMP_CODE=@COMP_CODE AND YEAR_CODE=@YEAR_CODE AND BRANCH_CODE=@BRANCH_CODE AND EMP_CODE=@EMP_CODE"
                            };

                            foreach (var str in queries)
                            {
                                using (var cmd = new SqlCommand(str, con, transaction))
                                {
                                    cmd.Parameters.AddWithValue("@COMP_CODE", userSession.PubCompCode);
                                    cmd.Parameters.AddWithValue("@YEAR_CODE", userSession.PubFYearCode);
                                    cmd.Parameters.AddWithValue("@BRANCH_CODE", 1);  // Assuming branch code is 1
                                    cmd.Parameters.AddWithValue("@EMP_CODE", empCode);

                                    x += await cmd.ExecuteNonQueryAsync();
                                }
                            }

                            if (x > 0)
                            {
                                transaction.Commit();
                                return Json(new { status = true, message = "Data deleted successfully" });
                            }
                            else
                            {
                                transaction.Rollback();
                                return Json(new { status = false, message = "Delete failed, no rows affected" });
                            }
                        }
                        catch (Exception ex)
                        {
                            transaction.Rollback();
                            return Json(new { status = false, message = $"Delete failed: {ex.Message}" });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { status = false, message = $"An unexpected error occurred: {ex.Message}" });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetTDSDeductionEntryEntryDetails(int empCode)
        {
            try
            {
                var usersession = _globalValue.GetGlobalVariables();                 
               
                var parameter = new Dictionary<string, object>
                {
                    {"@COMP_CODE", usersession.PubCompCode },
                    {"@YEAR_CODE", usersession.PubFYearCode},
                    {"@BRANCH_CODE", 1},
                    {"@EMP_CODE", empCode},                   
                    {"@Action", "EntryDetail" }
                };
                var entryDetailList = await _dbHelper.GetJsonFromProcedureAsync("[dbo].[sp_GetTDSDeductionEntry]", parameter);
                return Json(new { status = true, data = entryDetailList });
            }
            catch (Exception ex)
            {
                return Json(new { status = false, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> ExportAllDocs()
        {
            try
            {
                var usersession = _globalValue.GetGlobalVariables();
                var parameter = new Dictionary<string, object>
                {
                    {"@COMP_CODE", usersession.PubCompCode },
                    {"@YEAR_CODE", usersession.PubFYearCode},
                    {"@BRANCH_CODE", 1},
                    {"@Action", "Excel" }
                };
                var dataList = await _dbHelper.GetJsonFromProcedureAsync("[dbo].[sp_GetTDSDeductionEntry]", parameter);

                return Json(new { status = true, data = dataList });
            }
            catch (Exception ex)
            {
                return Json(new { status = false, message = ex.Message });
            }
        }


    }
}
