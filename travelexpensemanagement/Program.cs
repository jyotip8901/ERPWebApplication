using travelexpensemanagement.Controllers.DropdownService;
using travelexpensemanagement.Controllers.Globalvariable;
using travelexpensemanagement.Dbconnection;
using travelexpensemanagement.DbHelper;
using travelexpensemanagement.GlobalErrorHandlingMiddleware;
using travelexpensemanagement.LogService;
using travelexpensemanagement.ModuleService;
using travelexpensemanagement.Services;
 
var builder = WebApplication.CreateBuilder(args);
// Add services
builder.Services.AddControllersWithViews();
builder.Services.AddSingleton<DataBaseConnection>();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<DbHelper>();
builder.Services.AddSingleton<GlobalVariableService>();
builder.Services.AddSingleton<DropdownService>();
builder.Services.AddScoped<ModuleService>();
builder.Services.AddScoped<LogService>();
builder.Services.AddSingleton<ErrorLoggerService>();
builder.Services.AddScoped<IMasterDataService, MasterDataService>();

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

// Use global error handling middleware
app.UseMiddleware<GlobalErrorHandlingMiddleware>();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseSession();
app.UseAuthorization();


app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Login}/{action=Index}/{id?}");

app.Run();
