//using Microsoft.Extensions.Hosting;
//using Microsoft.Extensions.Logging;
//using Microsoft.AspNetCore.Http;
//using System;
//using System.Threading;
//using System.Threading.Tasks;
//using System.Data.SqlClient;

//namespace travelexpensemanagement.Controllers
//{
//    public class SessionTimeoutMiddleware : BackgroundService
//    {
//        private readonly IHttpContextAccessor _httpContextAccessor;
//        private readonly IConfiguration _config;
//        private readonly ILogger<SessionTimeoutMiddleware> _logger;

//        public SessionTimeoutMiddleware(IHttpContextAccessor httpContextAccessor, IConfiguration config, ILogger<SessionTimeoutMiddleware> logger)
//        {
//            _httpContextAccessor = httpContextAccessor;
//            _config = config;
//            _logger = logger;
//        }
//        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
//        {
//            while (!stoppingToken.IsCancellationRequested)
//            {
//                await Task.Delay(TimeSpan.FromMinutes(2), stoppingToken); // Wait for 2 minutes
//                var lastActivity = _httpContextAccessor.HttpContext.Session.GetString("LastActivity");

//                if (!string.IsNullOrEmpty(lastActivity) &&
//                    DateTime.TryParse(lastActivity, out DateTime lastTime) &&
//                    (DateTime.Now - lastTime).TotalMinutes > 2) // Check inactivity for 2 minutes
//                {
//                    string code = _httpContextAccessor.HttpContext.Session.GetString("CODE");
//                    string compCode = _httpContextAccessor.HttpContext.Session.GetString("COMP_CODE");

//                    if (!string.IsNullOrEmpty(code) && !string.IsNullOrEmpty(compCode))
//                    {
//                        try
//                        {
//                            using (SqlConnection con = new SqlConnection(_config.GetConnectionString("Dbcs")))
//                            {
//                                string query = "UPDATE USER_MAST SET IsLoggedIn = 0 WHERE CODE = @Code AND COMP_CODE = @CompCode";
//                                SqlCommand cmd = new SqlCommand(query, con);
//                                cmd.Parameters.AddWithValue("@Code", code);
//                                cmd.Parameters.AddWithValue("@CompCode", compCode);
//                                con.Open();
//                                cmd.ExecuteNonQuery();
//                            }

//                            _httpContextAccessor.HttpContext.Session.Clear(); // Clear session on timeout
//                            _logger.LogInformation($"Session for {code} timed out due to inactivity.");
//                        }
//                        catch (Exception ex)
//                        {
//                            _logger.LogError($"Error during session timeout check: {ex.Message}");
//                        }
//                    }
//                }
//            }
//        }
//    }
//}


using Microsoft.Data.SqlClient;

public class SessionTimeoutMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IConfiguration _config;

    public SessionTimeoutMiddleware(RequestDelegate next, IConfiguration config)
    {
        _next = next;
        _config = config;
    }

    public async Task Invoke(HttpContext context)
    {
        var path = context.Request.Path.ToString().ToLower();

        // Skip static files and error page itself
        if (path.Contains("/login") || path.Contains("/css") || path.Contains("/js") || path.Contains("/accessederror/index"))
        {
            await _next(context);
            return;
        }

        var session = context.Session;
        var lastActivity = session.GetString("LastActivity");

        if (!string.IsNullOrEmpty(lastActivity) &&
            DateTime.TryParse(lastActivity, out var lastTime) &&
            (DateTime.Now - lastTime).TotalMinutes > 2)
        {
            var code = session.GetString("CODE");
            var compCode = session.GetString("COMP_CODE");

            if (!string.IsNullOrEmpty(code) && !string.IsNullOrEmpty(compCode))
            {
                using (SqlConnection con = new SqlConnection(_config.GetConnectionString("Dbcs")))
                {
                    string query = "UPDATE USER_MAST SET IsLoggedIn = 0 WHERE CODE = @Code AND COMP_CODE = @CompCode";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@Code", code);
                    cmd.Parameters.AddWithValue("@CompCode", compCode);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }

            session.Clear();

            if (context.Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                context.Response.StatusCode = 401;
                await context.Response.WriteAsync("SessionExpired");
                return;
            }
            else
            {
                context.Response.Redirect("/AccessedError/Index");
                return;
            }
        }

        // Refresh last activity
        session.SetString("LastActivity", DateTime.Now.ToString());

        await _next(context);
    }
}


