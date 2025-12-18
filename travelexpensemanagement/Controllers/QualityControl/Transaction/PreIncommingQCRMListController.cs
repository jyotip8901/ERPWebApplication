
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;
using travelexpensemanagement.Controllers.Globalvariable;
using travelexpensemanagement.Dbconnection;
using travelexpensemanagement.Models.QualityControl.Transaction;

namespace travelexpensemanagement.Controllers.QualityControl.Transaction
{
    public class PreIncommingQCRMListController : Controller
    {
        private readonly DataBaseConnection _dbConnection;
        private readonly GlobalVariableService _globalVariableService;
        private readonly travelexpensemanagement.Controllers.DropdownService.DropdownService _dropdownService;
        private readonly travelexpensemanagement.DbHelper.DbHelper _dbHelper;
        private readonly travelexpensemanagement.ModuleService.ModuleService _moduleService;
        private int? userLevel;
        public PreIncommingQCRMListController(DataBaseConnection dbConnection, GlobalVariableService globalVariableService,
    travelexpensemanagement.Controllers.DropdownService.DropdownService dropdownService, travelexpensemanagement.DbHelper.DbHelper dbHelper,
    ModuleService.ModuleService moduleService)
        {
            _dbConnection = dbConnection;
            _globalVariableService = globalVariableService;
            _dropdownService = dropdownService;
            _dbHelper = dbHelper;
            _moduleService = moduleService;
        }
        public IActionResult Index()
        {
            return View("~/Views/QualityControl/Transaction/PreIncommingQCRMList/Index.cshtml");
        }
        [HttpGet]
        public JsonResult GetQCTemperatureEntryList(string searchTerm, int pageNumber = 1, int pageSize = 10)
        {
            var results = new List<object>();
            int totalCount = 0;

            try
            {
                var gv = _globalVariableService.GetGlobalVariables();

                using (var con = _dbConnection.GetErpConnection())
                using (var cmd = new SqlCommand("usp_InsertQC1PreIncommingQCRM", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Required parameters
                    cmd.Parameters.AddWithValue("@Action", "SELECT");
                    cmd.Parameters.AddWithValue("@COMP_CODE", gv.PubCompCode);
                    cmd.Parameters.AddWithValue("@YEAR_CODE", gv.PubFYearCode);
                    cmd.Parameters.AddWithValue("@BRANCH_CODE", 1);
                    cmd.Parameters.AddWithValue("@V_TYPE", DBNull.Value); // <-- supply it (null if not filtering)

                    // Paging + search
                    cmd.Parameters.AddWithValue("@SearchTerm", string.IsNullOrWhiteSpace(searchTerm) ? (object)DBNull.Value : searchTerm);
                    cmd.Parameters.AddWithValue("@PageNumber", pageNumber);
                    cmd.Parameters.AddWithValue("@PageSize", pageSize);

                    con.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            results.Add(new
                            {
                                SearchCode = reader["SearchCode"]?.ToString(),
                                V_TYPE = reader["V_TYPE"]?.ToString(),
                                DocTypeName = reader["DocTypeName"]?.ToString(),
                                V_NO = reader["V_NO"]?.ToString(),
                                V_DATE = reader["V_DATE"]?.ToString(),
                                MRN_NO = reader["MRN_NO"]?.ToString(),
                                MRN_TYPE = reader["MRN_TYPE"]?.ToString(),
                                MRNDate = reader["MRNDate"]?.ToString(),
                                BALES = reader["BALES"]?.ToString(),
                                PARTY_CODE = reader["PARTY_CODE"]?.ToString(),
                                PartyName = reader["PartyName"]?.ToString(),
                                BillNo = reader["BillNo"]?.ToString(),
                                BillDate = reader["BillDate"]?.ToString(),
                                TransportName = reader["TransportName"]?.ToString(),
                                TruckNo = reader["TruckNo"]?.ToString(),
                                INV_QTY = reader["INV_QTY"]?.ToString(),
                                RECD_QTY = reader["RECD_QTY"]?.ToString(),
                                SHORT_QTY = reader["SHORT_QTY"]?.ToString(),
                                REMARKS = reader["REMARKS"]?.ToString(),
                                DEDUCT_AMT = reader["DEDUCT_AMT"]?.ToString(),
                                DEDUCT_NARR = reader["DEDUCT_NARR"]?.ToString(),
                                PUR_TYPE = reader["PUR_TYPE"]?.ToString(),
                                WASTE_WGT = reader["WASTE_WGT"]?.ToString(),
                                STATUS = reader["STATUS"]?.ToString()
                            });
                        }

                        // Read total count (2nd resultset)
                        if (reader.NextResult() && reader.Read())
                        {
                            totalCount = reader.GetInt32(0);
                        }
                    }
                }

                return Json(new { items = results, totalCount });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = "An error occurred while fetching the QC Temperature Entry List.",
                    error = ex.Message
                });
            }
        }
        [HttpPost]
        public async Task<IActionResult> GetAllDatadetails([FromBody] RequestModel request)
        {
            var gv = _globalVariableService.GetGlobalVariables();
            var response = new GatePreIncommingQCRM();

            try
            {
                if (!int.TryParse(request.vNo, out int vNo))
                    return BadRequest("Invalid gate number format.");

                string strVType = request.vType?.Length >= 4 ? request.vType.Substring(0, 4) : request.vType;

                using (SqlConnection con = _dbConnection.GetErpConnection())
                using (var command = new SqlCommand("usp_GetGatePreIncommingQCRMList", con))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    //command.Parameters.AddWithValue("@V_TYPE", "INFU");
                    command.Parameters.AddWithValue("@V_TYPE", strVType);
                    //command.Parameters.AddWithValue("@V_NO", 66);
                    command.Parameters.AddWithValue("@V_NO", vNo);
                    command.Parameters.AddWithValue("@COMP_CODE", gv.PubCompCode);
                    command.Parameters.AddWithValue("@BRANCH_CODE", 1);
                    command.Parameters.AddWithValue("@YEAR_CODE", gv.PubFYearCode);

                    await con.OpenAsync();

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        // ----------- Header List -----------
                        while (await reader.ReadAsync())
                        {
                            var header = new Dictionary<string, object>();
                            for (int i = 0; i < reader.FieldCount; i++)
                                header[reader.GetName(i)] = reader.IsDBNull(i) ? null : reader.GetValue(i);
                            response.Header.Add(header);
                        }

                        // ----------- Items List (pivot result) -----------
                        if (await reader.NextResultAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                var item = new Dictionary<string, object>();
                                for (int i = 0; i < reader.FieldCount; i++)
                                    item[reader.GetName(i)] = reader.IsDBNull(i) ? null : reader.GetValue(i);
                                response.Items.Add(item);
                            }
                        }
                    }
                }

                return Json(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred: {ex.Message}");
            }
        }
        public class RequestModel
        {
            public string vNo { get; set; }
            public string vType { get; set; }
        }

    }
}

