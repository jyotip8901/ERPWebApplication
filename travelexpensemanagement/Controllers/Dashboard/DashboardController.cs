using Microsoft.AspNetCore.Mvc;
using System.Data;
using Microsoft.Data.SqlClient;
using travelexpensemanagement.Dbconnection;

namespace travelexpensemanagement.Controllers.Dashboard
{
    public class DashboardController : Controller
    {
        private readonly DataBaseConnection _dbConnection;
        public DashboardController(DataBaseConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }
        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("USER_NAME") == null)
            {
                return RedirectToAction("Index", "Login");
            }
            //return View();
            return View("Index");
        }
        //public JsonResult GetAllDashboardCount()
        //{
        //    int travelFromCount = 0;
        //    int statusCount = 0;
        //    int sendRequestStatus = 0;
        //    var GetCODE = HttpContext.Session.GetString("CODE");

        //    using (SqlConnection con = _dbConnection.GetErpConnection())
        //    {
        //        using (SqlCommand cmd = new SqlCommand("GetDashboardRequestCount", con))
        //        {
        //            cmd.CommandType = CommandType.StoredProcedure;
        //            cmd.Parameters.AddWithValue("@GetCODE", GetCODE ?? "System");

        //            con.Open();
        //            using (SqlDataReader reader = cmd.ExecuteReader())
        //            {
        //                if (reader.Read())
        //                {
        //                    travelFromCount = reader.GetInt32(0);
        //                    statusCount = reader.GetInt32(1);
        //                    sendRequestStatus = reader.GetInt32(2);
        //                }
        //            }
        //        }
        //    }
        //    return Json(new { success = true, requestCount = travelFromCount, pendingCount = statusCount, sendRequestStatus });
        //}
    }
}
