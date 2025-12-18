using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient; 
using Microsoft.EntityFrameworkCore;
using System.Data;
using travelexpensemanagement.Controllers.Globalvariable;
using travelexpensemanagement.Dbconnection;
using travelexpensemanagement.DbHelper;
using travelexpensemanagement.Controllers.Travelexpense;

namespace travelexpensemanagement.Controllers.Payroll.Master
{
    public class DesignationMasterListController : Controller
    {
        private readonly travelexpensemanagement.DbHelper.DbHelper _dbHelper;
        private readonly DataBaseConnection _dbcontext;
        private readonly GlobalVariableService _globalValue;
        private readonly travelexpensemanagement.ModuleService.ModuleService _moduleService;
        private readonly travelexpensemanagement.Services.IMasterDataService _masterDataService;

        public DesignationMasterListController(DataBaseConnection dbcontext, travelexpensemanagement.DbHelper.DbHelper dbHelper, GlobalVariableService globalValue, Services.IMasterDataService masterDataService, ModuleService.ModuleService moduleService)
        {
            _dbHelper = dbHelper;
            _dbcontext = dbcontext;
            _globalValue = globalValue;
            _masterDataService = masterDataService;
            _moduleService = moduleService;
        }
        public IActionResult Index()
        {
            ViewBag.CurrentMenu = "Designation Master";
            var permissions = _moduleService.GetUserMenuPermissions();
            var userLevel = _moduleService.GetUserLevel();

            var model = new UserMenuPermissionsViewModel
            {
                UserMenuPermissions = permissions,
                UserLevel = userLevel
            };
            return View("~/Views/Payroll/Master/DesignationMasterList/Index.cshtml", model);

        }
 
        [HttpGet]
        public async Task<IActionResult> GetDesignationData(string searchTerm = "", int pageNumber = 1, int pageSize = 10)
        {
            try
            {
                var UsersessionDt = _globalValue.GetGlobalVariables();
                string strqry = $@"
               select CODE,NAME,SHORTNAME,ACTIVE  from DESG_MAST
               WHERE COMP_CODE = '{UsersessionDt.PubCompCode}' order by NAME ";

                var fullList = await _dbHelper.GetJsonDataAsync(strqry);
                if (!string.IsNullOrEmpty(searchTerm))
                {
                    searchTerm = searchTerm.ToLower();
                    fullList = fullList
                        .Where(x =>
                        {
                            var dict = (IDictionary<string, object>)x;
                            string[] searchableKeys = { "NAME" };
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
        public async Task<IActionResult> DelDesignationMastDt(int Code)
        {
            try
            {
                int x;
                using (var con = _dbcontext.GetErpConnection())
                {
                    using (SqlCommand cmd = new SqlCommand("[dbo].[sp_DesignationMast_AED]", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@AED", "D");
                        cmd.Parameters.AddWithValue("@companyCd", _globalValue.GetGlobalVariables().PubCompCode);
                        cmd.Parameters.AddWithValue("@Code", _dbHelper.Xnull(Code));
                        await con.OpenAsync();
                        x = await cmd.ExecuteNonQueryAsync();

                    }
                }

                return Json(new { status = true, message = "Data delete successfully" });

            }
            catch (Exception ex)
            {
                return Json(new { status = false, message = "data delete failed" });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetDesignationMastDetails(int Code)
        {
            try
            {
                var companyCd = _globalValue.GetGlobalVariables().PubCompCode;

                string strqry = $@"
                SELECT DISTINCT 
                da.CODE AS Doc_code,
                ISNULL(um.USER_NAME, '') AS UUser,
                FORMAT(da.UDATE, 'dd-MMM-yyyy') AS UDATE,
                ISNULL(ume.USER_NAME, '') AS EUSER,
                FORMAT(da.EDATE, 'dd-MMM-yyyy') AS EDATE,
                da.WSID, 
                da.LIP, 
                da.LID
            FROM DESG_MAST da
            LEFT JOIN CONDATABASE..USER_MAST um ON da.UUSER = um.CODE
            LEFT JOIN CONDATABASE..USER_MAST ume ON da.EUSER = ume.CODE
            WHERE da.COMP_CODE = {companyCd}
              AND da.CODE = {Code}";

                var entryDetailList = await _dbHelper.GetJsonDataAsync(strqry);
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
                var companyCd = _globalValue.GetGlobalVariables().PubCompCode;
                string strqry = $@" select NAME,SHORTNAME,MIN_SAL, MAX_SAL, INSU_RPT_FILTER from DESG_MAST where COMP_CODE={companyCd} ";
                var dataList = await _dbHelper.GetJsonDataAsync(strqry);
                return Json(new { status = true, data = dataList });
            }
            catch (Exception ex)
            {
                return Json(new { status = false, message = ex.Message });
            }
        }


    }
}
