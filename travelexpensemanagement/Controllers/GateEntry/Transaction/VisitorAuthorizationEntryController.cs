using Microsoft.AspNetCore.Mvc;
using System.Data;
using travelexpensemanagement.Controllers.Globalvariable;
using travelexpensemanagement.Controllers.Travelexpense;
using travelexpensemanagement.Dbconnection;
using travelexpensemanagement.DbHelper;
using travelexpensemanagement.Models.GateEntry;
using Microsoft.Data.SqlClient;

namespace travelexpensemanagement.Controllers.GateEntry.Transaction
{
    public class VisitorAuthorizationEntryController : Controller
    {
        private readonly travelexpensemanagement.DbHelper.DbHelper _dbHelper;
        private readonly DataBaseConnection _dbcontext;
        private readonly GlobalVariableService _globalValue;
        private readonly travelexpensemanagement.ModuleService.ModuleService _moduleService;
        public VisitorAuthorizationEntryController(DataBaseConnection dbcontext, travelexpensemanagement.DbHelper.DbHelper dbHelper, GlobalVariableService globalValue, ModuleService.ModuleService moduleService)
        {
            _dbHelper = dbHelper;
            _dbcontext = dbcontext;
            _globalValue = globalValue;
            _moduleService = moduleService;
        }

        public IActionResult Index()
        {            
            return View("~/Views/GateEntry/Transaction/VisitorAuthorizationEntry/Index.cshtml");
        }

        [HttpGet]
        public async Task<IActionResult> GetDocType()
        {
            try
            {
                var Doctype = await _dbHelper.GetJsonDataAsync("select CODE, NAME from DOCTYPE_MAST where isnull(name, '')='VisitorAuthorization' ");
                return Json(new { status = true, data = Doctype });

            }
            catch (Exception ex)
            {
                return Json(new { status = false, message = "data load failed" });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetMaxVNo(string V_type)
        {
            try
            {
                var userSession = _globalValue.GetGlobalVariables();
                var companyCode = userSession.PubCompCode;
                var yearCode = userSession.PubFYearCode;
                var branchCode = "1";
                var vType = V_type;
                var tableName = "VisitorAuthorization";

                var yearParams = new Dictionary<string, object> { { "@YearCd", yearCode } };
                var vnoParams = new Dictionary<string, object>
            {
            { "@COMP_CODE", companyCode },
            { "@BRANCH_CODE", branchCode },
            { "@YEAR_CODE", yearCode },
            { "@V_TYPE", vType },
            { "@TableName", tableName }
            };

                string nextVNo = await _dbHelper.GetExecuteScalarAsync<string>("sp_GetMaxVNo", vnoParams, isStoredProc: true);
                string year = await _dbHelper.GetExecuteScalarAsync<string>("SELECT dbo.fn_GetCurrentYear(@YearCd)", yearParams);
                var docId = (vType) + (year) + (nextVNo);
                var newVno = year + nextVNo;
                var docIdNoList = new { DocId = docId, VNo = newVno };
                return Json(new { status = true, data = docIdNoList });
            }
            catch (Exception ex)
            {
                return Json(new { status = false, message = "data load failed" });
            }

        }

        [HttpGet]
        public async Task<IActionResult> GetEmployeeList()
        {
            try
            {
                var UsersessionDt = _globalValue.GetGlobalVariables();
                string strqry = $@"
                select distinct e.CODE, e.NAME
                from EMP_MAST e  
                where e.COMP_CODE={_globalValue.GetGlobalVariables().PubCompCode} ";
                var data = await _dbHelper.GetJsonDataAsync(strqry);
                return Json(new { status = true, data = data });

            }
            catch (Exception ex)
            {
                return Json(new { status = false, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetVisitorAuthorizedRecordsById(string Docid)
        {
            try
            {
                var VNo = Docid.Substring(4);
                var VType = Docid.Substring(0,4);
                var usersessionDt = _globalValue.GetGlobalVariables(); 
                var parameter = new Dictionary<string, object> {
                    {"@COMP_CODE", usersessionDt.PubCompCode},
                    {"@YEAR_CODE", usersessionDt.PubFYearCode},
                    {"@BRANCH_CODE", 1},
                    {"@V_TYPE", VType},
                    {"@V_NO",  VNo},
                    {"@Action", "VisitorAuthorizationDataByID" }
                };
                var visitorAuthList = await _dbHelper.GetJsonFromProcedureAsync("[dbo].[sp_VisitorAuthenticationEntry]", parameter);
                return Json(new { status = true, data = visitorAuthList });
            }
            catch(Exception ex)
            {
                return Json(new { status = false, message = "data load failed" });
            }
        }

        [HttpPost]
        public async Task<IActionResult> SaveOrUpdateVisitorAuthorization([FromBody] VisitorAuthorization model)
        {
            try
            {
                var usersessionDt=_globalValue.GetGlobalVariables();
                using (var conn = _dbcontext.GetErpConnection())
                {
                    using (var cmd = new SqlCommand("sp_VisitorAuthenticationEntry", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        if (model.SaveOrUpdate == "Add")
                            cmd.Parameters.AddWithValue("@Action", "Add");
                        else
                            cmd.Parameters.AddWithValue("@Action", "Edit");

                        cmd.Parameters.AddWithValue("@COMP_CODE", usersessionDt.PubCompCode);
                        cmd.Parameters.AddWithValue("@BRANCH_CODE", 1);
                        cmd.Parameters.AddWithValue("@YEAR_CODE", usersessionDt.PubFYearCode);
                        cmd.Parameters.AddWithValue("@V_TYPE", (object?)model.V_TYPE ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@V_NO", (object?)model.V_NO ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@V_DATE", (object?)model.V_DATE ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@VisitorName", (object?)model.VisitorName ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@Purpose", (object?)model.Purpose ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@EmployeeID", (object?)model.EmployeeID ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@EmployeeName", (object?)model.EmployeeName ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@ContactNumber", (object?)model.ContactNumber ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@Email", (object?)model.Email ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@Organization", (object?)model.Organization ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@MaterialName", (object?)model.MaterialName ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@AreaOfVisit", (object?)model.AreaOfVisit ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@IDProofType", (object?)model.IDProofType ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@IDProofNumber", (object?)model.IDProofNumber ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@ExpectedVisitDate", (object?)model.ExpectedVisitDate ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@ExpectedExitDate", (object?)model.ExpectedExitDate ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@AuthorizationStatus", (object?)model.AuthorizationStatus ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@AuthorizationTime", (object?)model.AuthorizationTime ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@AuthorizedBy", (object?)model.AuthorizedBy ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@Remarks", (object?)model.Remarks ?? DBNull.Value);
                        var returnParam = new SqlParameter("@ReturnVal", SqlDbType.Int) { Direction = ParameterDirection.ReturnValue };
                        cmd.Parameters.Add(returnParam);
                        var errorParam = new SqlParameter("@ErrorMessage", SqlDbType.NVarChar, 4000)
                        {
                            Direction = ParameterDirection.Output
                        };
                        cmd.Parameters.Add(errorParam);
                        await conn.OpenAsync();
                        await cmd.ExecuteNonQueryAsync();
                        string errorMessage = errorParam.Value?.ToString();
                        if ((int)returnParam.Value > 0)
                            return Json(new { status = true, message = "Data Save/Update Successfully" });
                        else
                            return Json(new { status = false, message = "Data save/update failed" });


                    }

                }
            }
            catch (Exception ex)
            {
              return Json(new {status=false, message="data save/update failed"});
            }
        }


    }
}
