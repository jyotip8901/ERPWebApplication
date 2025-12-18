using iTextSharp.text.pdf;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;
using travelexpensemanagement.Controllers.Globalvariable;
using travelexpensemanagement.Controllers.Travelexpense;
using travelexpensemanagement.Dbconnection;
using travelexpensemanagement.Models.Payroll.MonthlyTransaction;
using travelexpensemanagement.Models.Payroll.Transaction;

namespace travelexpensemanagement.Controllers.Payroll.MonthlyTransaction
{
    public class TDSDeductionEntryController : Controller
    {
        private readonly travelexpensemanagement.DbHelper.DbHelper _dbHelper;
        private readonly DataBaseConnection _dbcontext;
        private readonly GlobalVariableService _globalValue;
        private readonly travelexpensemanagement.ModuleService.ModuleService _moduleService;
        private readonly travelexpensemanagement.Services.IMasterDataService _masterDataService;
        public TDSDeductionEntryController(DataBaseConnection dbcontext, travelexpensemanagement.DbHelper.DbHelper dbHelper, GlobalVariableService globalValue, ModuleService.ModuleService moduleService, Services.IMasterDataService masterDataService)
        {
            _dbHelper = dbHelper;
            _dbcontext = dbcontext;
            _globalValue = globalValue;
            _moduleService = moduleService;
            _masterDataService = masterDataService;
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
            return View("~/Views/Payroll/MonthlyTransaction/TDSDeductionEntry/Index.cshtml", model);
        }

        [HttpGet]
        public async Task<IActionResult> GetEmployeeList()
        {
            try
            {
                var companyCd = _globalValue.GetGlobalVariables().PubCompCode;
                var dataList = await _dbHelper.GetJsonDataAsync($@"select CODE,NAME,PAN,MOBILE,DOB,AGE from EMP_MAST where COMP_CODE = {companyCd} and RESIGN_DATE is null order by CODE ");
                return Json(new { status = true, data = dataList });
            }
            catch (Exception ex)
            {
                return Json(new { status = false, message = "data load failed" });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetempPayList(int empCode)
        {
            try
            {
                var userSession = _globalValue.GetGlobalVariables();
                var companyCode = userSession.PubCompCode;
                var yearCode = userSession.PubFYearCode;

                var yearParams = new Dictionary<string, object> { { "@YearCd", yearCode } };
                string startDt = await _dbHelper.GetExecuteScalarAsync<string>("SELECT START_DATE FROM dbo.fn_GetYearDetails(@YearCd)", yearParams);
                string EndDt = await _dbHelper.GetExecuteScalarAsync<string>("SELECT END_DATE FROM dbo.fn_GetYearDetails(@YearCd)", yearParams);
                var parameters = new Dictionary<string, object>
                {
                   { "@COMP_CODE", companyCode },
                   { "@YEAR_CODE", yearCode },
                   { "@BRANCH_CODE", 1 },
                   { "@EMP_CODE", empCode },
                   {"@StartDate", startDt},
                   {"@EndDate",  EndDt},
                   { "@Action", "PaySalaryDataList"}
                };

                var dataList = await _dbHelper.GetJsonFromProcedureAsync("[dbo].[sp_GetTDSDeductionEntry]", parameters);
                return Json(new { status = true, data = dataList });
            }
            catch (Exception ex)
            {
                return Json(new { status = false, message = "data load failed" });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetTDSDeductionEntryList(int EMP_CODE)
        {
            try
            {

                var usersessionDt = _globalValue.GetGlobalVariables();
                var companyCd = usersessionDt.PubCompCode;
                var yearCd = usersessionDt.PubFYearCode;      
                var parametersHeader= new Dictionary<string, object>
                {
                    { "@COMP_CODE", companyCd },
                    { "@YEAR_CODE", yearCd },
                    { "@BRANCH_CODE", 1 },
                    { "@EMP_CODE", EMP_CODE },
                    { "@Action", "TDSDeductionEntryHeaderForUpdate"}
                };
                var parametersDetail= new Dictionary<string, object>
                {
                    { "@COMP_CODE", companyCd },
                    { "@YEAR_CODE", yearCd },
                    { "@BRANCH_CODE", 1 },
                    { "@EMP_CODE", EMP_CODE },
                    {"@Action", "TDSDeductionEntryDetailForUpdate"}
                };

                var TDSlist1 = await _dbHelper.GetJsonFromProcedureAsync("[dbo].[sp_GetTDSDeductionEntry]", parametersHeader);
                var TDSList2 = await _dbHelper.GetJsonFromProcedureAsync("[dbo].[sp_GetTDSDeductionEntry]", parametersDetail);
                return Json(new 
                {
                    status = true,
                    tdsheader = TDSlist1, 
                    tdsdetail = TDSList2 
                });


            }
            catch (Exception ex)
            {
                return Json(new { status = false, message = "data load failed" });
            }

        }

        [HttpPost]
        public async Task<IActionResult> SaveOrUpdateTDSDeductionEntry([FromBody] TDSDeduction model)
        {
            if (model == null)
                return Json(new { status = false, message = "Invalid request: Model is null." });

            using (var con = _dbcontext.GetErpConnection())
            {
                await con.OpenAsync();
                var usersessionDt = _globalValue.GetGlobalVariables();
                int yearCode = Convert.ToInt16(usersessionDt.PubFYearCode);
                int companyCode = Convert.ToInt16(usersessionDt.PubCompCode);
                int userId= Convert.ToInt16(usersessionDt.PubUserId);
                var LocalLip= usersessionDt.PubLocalId;
                var LocalLid = usersessionDt.PubLocalLid;
                using (var transaction = con.BeginTransaction())
                {
                    try
                    {
                        
                        DataTable prod2Table = await ToDataTable(model.tdsDetailTables);                         
                        using (SqlCommand cmd = new SqlCommand("[dbo].[sp_TDSDeductionEntry]", con, transaction))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            AddTDSDeductionParametersForHeader(cmd, model, yearCode, companyCode, userId, LocalLip, LocalLid , prod2Table);

                            var returnParam = new SqlParameter
                            {
                                Direction = ParameterDirection.ReturnValue,
                                SqlDbType = SqlDbType.Int
                            };
                            cmd.Parameters.Add(returnParam);

                            await cmd.ExecuteNonQueryAsync();
                            var returnValue = (int)returnParam.Value;

                            if (returnValue > 0)
                            {                               
                                using (SqlCommand cmd2 = new SqlCommand("[dbo].[sp_TDSDeductionEntry]", con, transaction))
                                {
                                    cmd2.CommandType = CommandType.StoredProcedure;
                                    AddTDSDeductionParametersForDetail(cmd2, model, yearCode, companyCode, userId, LocalLip, LocalLid, prod2Table);

                                    var returnParam2 = new SqlParameter
                                    {
                                        Direction = ParameterDirection.ReturnValue,
                                        SqlDbType = SqlDbType.Int
                                    };
                                    cmd2.Parameters.Add(returnParam2);

                                    await cmd2.ExecuteNonQueryAsync();
                                    var returnValue2 = (int)returnParam2.Value;

                                    if (returnValue2 > 0)
                                    {
                                        transaction.Commit();
                                        return Json(new { status = true, message = "Data saved/updated successfully." });
                                    }
                                    else
                                    {
                                        transaction.Rollback();
                                        return Json(new { status = false, message = "AddDetail operation failed." });
                                    }
                                }
                            }
                            else
                            {
                                transaction.Rollback();
                                return Json(new { status = false, message = "AddHeader operation failed." });
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        return Json(new { status = false, message = "Transaction failed: " + ex.Message });
                    }
                }
            }
        }

        private void AddTDSDeductionParametersForHeader(SqlCommand cmd, TDSDeduction model, int yearCode, int companyCode, int userId, string LocalIp, string LocalLid, DataTable prod2Table)
        {
            if(model.SaveOrUpdate== "Save")
                cmd.Parameters.AddWithValue("@Action", "AddHeader");
            else
                cmd.Parameters.AddWithValue("@Action", "Edit");

            cmd.Parameters.AddWithValue("@YEAR_CODE", yearCode);
            cmd.Parameters.AddWithValue("@COMP_CODE", companyCode);
            cmd.Parameters.AddWithValue("@BRANCH_CODE", 1);  
            cmd.Parameters.AddWithValue("@EMP_CODE", model.EmpCode ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@EMP_NAME", model.EmpName ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@EFF_DATE", model.EffDate ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@CHILD", model.Child ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@INCOME_INT", model.IncomeInt ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@RENT", model.Rent ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@RENT_PAN", model.RentPan ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@US24", model.Us24 ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@US80C_EPF", model.Us80C_EPF ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@US80C_PPF", model.Us80C_PPF ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@US80C_SCSS", model.Us80C_SCSS ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@US80C_NSC", model.Us80C_NSC ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@US80C_FD", model.Us80C_FD ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@US80C_TSB", model.Us80C_TSB ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@US80C_LIP", model.Us80C_LIP ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@US80C_NPS", model.Us80C_NPS ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@US80C_HL", model.Us80C_HL ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@US80C_SSA", model.Us80C_SSA ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@US80C_SD", model.Us80C_SD ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@US80C_TU", model.Us80C_TU ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@US80C_TOT", model.Us80C_Tot ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@US80CCD", model.Us80CCD ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@US80CCG", model.Us80CCG ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@US80D", model.Us80D ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@US80E", model.Us80E ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@US80G", model.Us80G ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@US10", model.Us10 ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@HRA_EX", model.HraEx ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@CHILD_EDU", model.ChildEdu ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@CHILD_HOST", model.ChildHost ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@SALARY_INCOME", model.SalaryIncome ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@TB_SALARY", model.TbSalary ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@TAX_AMT", model.TaxAmt ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@CESS_AMT", model.CessAmt ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@TAX_PAY", model.TaxPay ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@TDS_AMT", model.TdsAmt ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@PROFTAX_AMT", model.ProfTaxAmt ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@BAL_AMT", model.BalAmt ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@TDS_MNTH", model.TdsMnth ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@TOT_SALARY", model.TotSalary ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@PREV_INCOME", model.PrevIncome ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@PREV_TDS", model.PrevTds ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@MOBILE", model.Mobile ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@PAN", model.Pan ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@US80D_P", model.Us80D_P ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@HOME_LOAN", model.HomeLoan ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@MEDICAL_S", model.MedicalS ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@MEDICAL_P", model.MedicalP ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@DONATION", model.Donation ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@DONATION100", model.Donation100 ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@US80G100", model.Us80G100 ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@TAX_REGIME", model.TaxRegime ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@MEDICAL_SP", model.MedicalSp ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@US80D_SP", model.Us80DSp ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@USER", userId);
            cmd.Parameters.AddWithValue("@WSID", Environment.MachineName);
            cmd.Parameters.AddWithValue("@LIP", LocalIp);
            cmd.Parameters.AddWithValue("@LID", LocalLid);
            cmd.Parameters.AddWithValue("@PayTDS2", prod2Table);
        }
        private void AddTDSDeductionParametersForDetail(SqlCommand cmd, TDSDeduction model, int yearCode, int companyCode,int userId, string LocalIp, string LocalLid, DataTable prod2Table)
        {
            cmd.Parameters.AddWithValue("@Action", "AddDetail");
            cmd.Parameters.AddWithValue("@YEAR_CODE", yearCode);
            cmd.Parameters.AddWithValue("@COMP_CODE", companyCode);
            cmd.Parameters.AddWithValue("@BRANCH_CODE", 1);   
            cmd.Parameters.AddWithValue("@EMP_CODE", model.EmpCode ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@EMP_NAME", model.EmpName ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@EFF_DATE", model.EffDate ?? (object)DBNull.Value);            
            cmd.Parameters.AddWithValue("@USER",  userId);
            cmd.Parameters.AddWithValue("@WSID", Environment.MachineName);
            cmd.Parameters.AddWithValue("@LIP", LocalIp);
            cmd.Parameters.AddWithValue("@LID", LocalLid);
            cmd.Parameters.AddWithValue("@PayTDS2", prod2Table);
        }

        private async Task<DataTable> ToDataTable(List<TdsDetailTable> data)
        {
            var table = new DataTable();

            table.Columns.Add("SDATE", typeof(DateTime));
            table.Columns.Add("BASIC", typeof(decimal));
            table.Columns.Add("HRA", typeof(decimal));
            table.Columns.Add("CONV", typeof(decimal));
            table.Columns.Add("ALLOW", typeof(decimal));
            table.Columns.Add("OTHER", typeof(decimal));
            table.Columns.Add("TOTAL", typeof(decimal));
            table.Columns.Add("HRA_RECD", typeof(decimal));
            table.Columns.Add("HRA_PAID", typeof(decimal));
            table.Columns.Add("HRA_40", typeof(decimal));
            table.Columns.Add("HRA_EX", typeof(decimal));

            int x = 1;
            foreach (var row in data)
            {
                table.Rows.Add(
                    row.SDATE ?? (object)DBNull.Value,
                    row.BASIC ?? (object)DBNull.Value,
                    row.HRA ?? (object)DBNull.Value,
                    row.CONV ?? (object)DBNull.Value,
                    row.ALLOW ?? (object)DBNull.Value,
                    row.OTHER ?? (object)DBNull.Value,
                    row.TOTAL ?? (object)DBNull.Value,
                    row.HRA_RECD ?? (object)DBNull.Value,
                    row.HRA_PAID ?? (object)DBNull.Value,
                    row.HRA_40 ?? (object)DBNull.Value,
                    row.HRA_EX ?? (object)DBNull.Value
                );
                x++;
            }

            return table;
        }


    }
}
