using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Net;
using System.Net.Sockets;
using System.Reflection.Emit;
using travelexpensemanagement.DbHelper;
using travelexpensemanagement.Models;

namespace travelexpensemanagement.Controllers.Globalvariable
{
    public class GlobalVariableService
    {
        private readonly string _connectionString;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public GlobalVariableService(IConfiguration configuration, IHttpContextAccessor httpContextAccessor)
        {
            _connectionString = configuration.GetConnectionString("CONDATABASE");
            _httpContextAccessor = httpContextAccessor;
        }

        public UserSessionData GetGlobalVariables()
        {
            var userCode = _httpContextAccessor.HttpContext?.Session.GetString("CODE");
            string sessionYearCode = _httpContextAccessor.HttpContext?.Session.GetString("SessionYearCode");
            //string sessionComp = _httpContextAccessor.HttpContext?.Session.GetString("CompCode");
            string sessionComp = _httpContextAccessor.HttpContext?.Session.GetString("COMP_CODE");
            string loginDate = _httpContextAccessor.HttpContext?.Session.GetString("Logindate");

            //string sessionYearCode = "3";
            if (string.IsNullOrEmpty(userCode))
            {
                return null;
            }
            UserSessionData sessionData = null;
            var UserNameLID = Environment.UserName;
            string localIp = GetLocalIPv4();
            string LocalLid=  GetLoginMachineName();
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand(@"
                SELECT COMP_CODE, CODE, USER_NAME, USER_LEVEL, PC_NAME, LIP
                FROM USER_MAST
                WHERE CODE = @UserCode", con);

                cmd.Parameters.AddWithValue("@UserCode", userCode);

                con.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        sessionData = new UserSessionData
                        {
                            PubCompCode = sessionComp,
                            //PubCompCode = "5",
                            PubUserId = reader["CODE"]?.ToString(),
                            PubUserName = reader["USER_NAME"]?.ToString(),
                            PubUserLevel = reader["USER_LEVEL"]?.ToString(),
                            PubWorkStationID = reader["PC_NAME"]?.ToString(),
                            PubLocalId =  localIp,
                            PubFYearCode = sessionYearCode,
                            PubLocalLid = LocalLid,
                            PubLoginDate = loginDate
                        };
                    }
                }
            }
            return sessionData;
        }

        public static string GetLocalIPv4()
        {
               return Dns.GetHostEntry(Dns.GetHostName())
                      .AddressList
                      .FirstOrDefault(ip => ip.AddressFamily == AddressFamily.InterNetwork)
                      ?.ToString();
        }
        public static string GetLoginMachineName()
        {
            string identity = System.Security.Principal.WindowsIdentity.GetCurrent().Name;
            string userOnly = identity.Contains("\\") ? identity.Split('\\')[1] : identity;
            return userOnly;
        }

    }
}
