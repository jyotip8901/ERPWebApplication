using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;
using travelexpensemanagement.Controllers.Globalvariable;
using travelexpensemanagement.Controllers.Travelexpense;
using travelexpensemanagement.Dbconnection;
using travelexpensemanagement.DbHelper;
using travelexpensemanagement.ModuleService;

namespace travelexpensemanagement.Controllers.Payroll.Master
{
    public class DesignationMasterController : Controller
    {
        private readonly travelexpensemanagement.DbHelper.DbHelper _dbHelper;
        private readonly DataBaseConnection _dbcontext;
        private readonly GlobalVariableService _globalValue;
        private readonly travelexpensemanagement.ModuleService.ModuleService _moduleService;
        private readonly travelexpensemanagement.Services.IMasterDataService _masterDataService;

        public DesignationMasterController(DataBaseConnection dbcontext, travelexpensemanagement.DbHelper.DbHelper dbHelper, GlobalVariableService globalValue, Services.IMasterDataService masterDataService, ModuleService.ModuleService moduleService)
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
            return View("~/Views/Payroll/Master/DesignationMaster/Index.cshtml", model);
        }

        [HttpGet]
        public async Task<IActionResult> GetNameList(string Strname)
        {          
                try
                {
                    string strcondition = "";              
                    strcondition = @$" and NAME like '%{Strname}%'";
                     
                    var datatList = await _dbHelper.GetJsonDataAsync($@" select NAME from DESG_MAST where COMP_CODE = {_globalValue.GetGlobalVariables().PubCompCode}  {strcondition}  ");
                    return Json(new { status = true, data = datatList });
                }
                catch (Exception ex)
                {
                    return Json(new { status = false, message = ex.Message });
                }
            
        }

        public class DesignationModel
        {
            public int? code { get; set; }
            public string? Name { get; set; }
            public string? ShortName { get; set; }   
            public decimal? MinSalary { get; set; }
            public decimal? MaxSalarty { get; set; }
            public int? costCode { get; set; }
            public string? misReportFilter { set; get; }
            public int? active { get; set; }
        }

        [HttpGet]
        public async Task<IActionResult> GetCostCenterList()
        {
            var dataList=await _masterDataService.GetCostCenterCodeListAsync();
            return Json(dataList);
        }

        [HttpGet]
        public JsonResult getExistOrNot(string inputData)
        {
            try
            {
                bool isExist = false;

                using (var con = _dbcontext.GetErpConnection())
                {
                    using (SqlCommand cmd = new SqlCommand())
                    {
                        cmd.Connection = con;
                        cmd.CommandText = @"
                         SELECT CASE 
                        WHEN EXISTS (
                        SELECT 1 
                        FROM DESG_MAST 
                        WHERE UPPER(ISNULL(NAME, '')) = UPPER(@Inputdata) 
                        AND COMP_CODE = @CompCode
                        ) 
                        THEN 1 ELSE 0 
                        END";

                        cmd.Parameters.AddWithValue("@Inputdata", inputData);
                        cmd.Parameters.AddWithValue("@CompCode", _globalValue.GetGlobalVariables().PubCompCode);
                        con.Open();
                        var result = cmd.ExecuteScalar();
                        isExist = Convert.ToInt32(result) == 1;
                    }
                }

                return Json(new { status = true, exists = isExist });
            }
            catch (Exception ex)
            {
                return Json(new { status = false, message = "Data check failed: " + ex.Message });
            }
        }


        [HttpPost]
        public async Task<IActionResult> SaveDesignationMast([FromBody] DesignationModel model)
        {
            try
            {
                if (model == null)
                {
                    return Json(new { status = false, message = "Data Save Failed" });
                }

                using (var con = _dbcontext.GetErpConnection())
                {
                    var usersessionDt = _globalValue.GetGlobalVariables();
                    using (SqlCommand cmd = new SqlCommand("[dbo].[sp_DesignationMast_AED]", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@AED", "A");
                        cmd.Parameters.AddWithValue("@companyCd", usersessionDt.PubCompCode);
                        cmd.Parameters.AddWithValue("@Code", _dbHelper.Xnull(model.code));
                        cmd.Parameters.AddWithValue("@Name", _dbHelper.Xnull(model.Name));
                        cmd.Parameters.AddWithValue("@ShortName", _dbHelper.Xnull(model.ShortName));                        
                        cmd.Parameters.AddWithValue("@active", _dbHelper.Xnull(model.active));
                        cmd.Parameters.AddWithValue("@MIN_SAL", _dbHelper.Vnull(model.MinSalary));
                        cmd.Parameters.AddWithValue("@MAX_SAL", _dbHelper.Vnull(model.MaxSalarty));
                        cmd.Parameters.AddWithValue("@SORT_ON", _dbHelper.Xnull(model.costCode));
                        cmd.Parameters.AddWithValue("@INSU_RPT_FILTER", _dbHelper.Xnull(model.misReportFilter)); 
                        cmd.Parameters.AddWithValue("@Lip", usersessionDt.PubLocalId);
                        cmd.Parameters.AddWithValue("@User", usersessionDt.PubUserId);
                        await con.OpenAsync();
                        int x = await cmd.ExecuteNonQueryAsync();

                    }
                }

                return Json(new { status = true, message = "Data Save Successfully" });
            }
            catch (Exception ex)
            {
                return Json(new { status = false, message = "Data Save Failed" });
            }

        }

        [HttpGet]
        public async Task<IActionResult> GetDesignationDetailsById(string id)
        {
            try
            {
                string strqry = $@"
                select distinct CODE,NAME,SHORTNAME,ACTIVE,MIN_SAL,MAX_SAL,SORT_ON,INSU_RPT_FILTER  from DESG_MAST
               WHERE COMP_CODE = '{_globalValue.GetGlobalVariables().PubCompCode}' and code={id} ";

                var data = await _dbHelper.GetJsonDataAsync(strqry);

                if (data.Count > 0)
                    return Json(new { status = true, data = data[0] });

                return Json(new { status = false, message = "Not found" });
            }
            catch (Exception ex)
            {
                return Json(new { status = false, message = ex.Message });
            }
        }


        [HttpPost]
        public async Task<IActionResult> UpdateDesignationMast([FromBody] DesignationModel model)
        {
            try
            {
                if (model == null)
                {
                    return Json(new { status = false, message = "Data update Failed" });
                }

                using (var con = _dbcontext.GetErpConnection())
                {
                    var usersessionDt = _globalValue.GetGlobalVariables();
                    using (SqlCommand cmd = new SqlCommand("[dbo].[sp_DesignationMast_AED]", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@AED", "E");
                        cmd.Parameters.AddWithValue("@companyCd", usersessionDt.PubCompCode);
                        cmd.Parameters.AddWithValue("@Code", _dbHelper.Xnull(model.code));
                        cmd.Parameters.AddWithValue("@Name", _dbHelper.Xnull(model.Name));
                        cmd.Parameters.AddWithValue("@ShortName", _dbHelper.Xnull(model.ShortName));                       
                        cmd.Parameters.AddWithValue("@active", _dbHelper.Xnull(model.active));
                        cmd.Parameters.AddWithValue("@MIN_SAL", _dbHelper.Vnull(model.MinSalary));
                        cmd.Parameters.AddWithValue("@MAX_SAL", _dbHelper.Vnull(model.MaxSalarty));
                        cmd.Parameters.AddWithValue("@SORT_ON", _dbHelper.Xnull(model.costCode));
                        cmd.Parameters.AddWithValue("@INSU_RPT_FILTER", _dbHelper.Xnull(model.misReportFilter));
                        cmd.Parameters.AddWithValue("@Lip", usersessionDt.PubLocalId);
                        cmd.Parameters.AddWithValue("@User", usersessionDt.PubUserId);
                        await con.OpenAsync();
                        int x = await cmd.ExecuteNonQueryAsync();

                    }
                }

                return Json(new { status = true, message = "Data update Successfully" });
            }
            catch (Exception ex)
            {
                return Json(new { status = false, message = "Data update Failed" });
            }

        }

    }
}
