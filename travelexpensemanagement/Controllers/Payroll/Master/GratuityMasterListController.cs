using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;
using travelexpensemanagement.Controllers.Globalvariable;
using travelexpensemanagement.Controllers.Travelexpense;
using travelexpensemanagement.Dbconnection;
using travelexpensemanagement.ModuleService;

namespace travelexpensemanagement.Controllers.Payroll.Master
{
    public class GratuityMasterListController : Controller
    {
        private readonly travelexpensemanagement.DbHelper.DbHelper _dbHelper;
        private readonly DataBaseConnection _dbcontext;
        private readonly GlobalVariableService _globalValue;
        private readonly travelexpensemanagement.ModuleService.ModuleService _moduleService;
        public GratuityMasterListController(DataBaseConnection dbcontext, travelexpensemanagement.DbHelper.DbHelper dbHelper, GlobalVariableService globalValue, ModuleService.ModuleService moduleService)
        {
            _dbHelper = dbHelper;
            _dbcontext = dbcontext;
            _globalValue = globalValue;
            _moduleService = moduleService;
        }
        public IActionResult Index()
        {
            ViewBag.CurrentMenu = "Department Master";
            var permissions = _moduleService.GetUserMenuPermissions();
            var userLevel = _moduleService.GetUserLevel();

            var model = new UserMenuPermissionsViewModel
            {
                UserMenuPermissions = permissions,
                UserLevel = userLevel
            };
            return View("~/Views/Payroll/Master/GratuityMasterList/Index.cshtml", model);
        }

        [HttpGet]
        public async Task<IActionResult> GetGratuityData(string searchTerm = "", int pageNumber = 1, int pageSize = 10)
        {
            try
            {
                var UsersessionDt = _globalValue.GetGlobalVariables();
                string strqry = $@"
             select V_NO,format(V_DATE, 'dd-MMM-yyyy') V_DATE,DOC_ID,EMP_CODE,EMP_NAME,GYEAR,GDAYS from PAY_GRATUITY  
             WHERE COMP_CODE = '{UsersessionDt.PubCompCode}' order by DOC_ID desc ";
                var fullList = await _dbHelper.GetJsonDataAsync(strqry);
                if (!string.IsNullOrEmpty(searchTerm))
                {
                    searchTerm = searchTerm.ToLower();
                    fullList = fullList
                        .Where(x =>
                        {
                            var dict = (IDictionary<string, object>)x;
                            string[] searchableKeys = { "V_NO" };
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
        public async Task<IActionResult> DelGratuityMastDt(string Code)
        {
            try
            {
                int x;
                using (var con = _dbcontext.GetErpConnection())
                {
                    using (SqlCommand cmd = new SqlCommand("[dbo].[sp_GratuityMast_AED]", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@AED", "D");
                        cmd.Parameters.AddWithValue("@companyCd", _globalValue.GetGlobalVariables().PubCompCode);
                        cmd.Parameters.AddWithValue("@Docid", _dbHelper.Xnull(Code));

                        var returnParam = new SqlParameter("@ReturnVal", SqlDbType.Int) { Direction = ParameterDirection.ReturnValue };
                        cmd.Parameters.Add(returnParam);
                        await con.OpenAsync();
                        await cmd.ExecuteNonQueryAsync();
                        x = (int)cmd.Parameters["@ReturnVal"].Value;
                    }
                }

                if (x > 0)
                    return Json(new { status = true, message = "Data delete Successfully" });
                return Json(new { status = false, message = "Data delete failed" });

            }
            catch (Exception ex)
            {
                return Json(new { status = false, message = "data delete failed" });
            }
        }


        [HttpGet]
        public async Task<IActionResult> GetGratuityMastDetails(string Code)
        {
            try
            {
                var companyCd = _globalValue.GetGlobalVariables().PubCompCode;

                string strqry = $@"
                SELECT DISTINCT 
                da.DOC_ID AS Doc_code,
                ISNULL(um.USER_NAME, '') AS UUser,
                FORMAT(da.UDATE, 'dd-MMM-yyyy') AS UDATE,
                ISNULL(ume.USER_NAME, '') AS EUSER,
                FORMAT(da.EDATE, 'dd-MMM-yyyy') AS EDATE,
                da.WSID, 
                da.LIP, 
                da.LID
            FROM PAY_GRATUITY da
            LEFT JOIN CONDATABASE..USER_MAST um ON da.UUSER = um.CODE
            LEFT JOIN CONDATABASE..USER_MAST ume ON da.EUSER = ume.CODE
            WHERE da.COMP_CODE = {companyCd}
            AND da.DOC_ID = '{Code}' ";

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
        string strqry = $@"  SELECT V_TYPE
      ,V_NO
      ,V_DATE
      ,DOC_ID
      ,EMP_CODE
      ,EMP_NAME
      ,GYEAR
      ,GDAYS     
      FROM ERPDB.dbo.PAY_GRATUITY  where COMP_CODE={companyCd} ";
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
