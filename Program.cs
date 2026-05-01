//var builder = WebApplication.CreateBuilder(args);
var builder = WebApplication.CreateBuilder(
    new WebApplicationOptions
    {
        Args = args,
        ApplicationName = typeof(Program).Assembly.FullName,
        EnvironmentName = Environments.Staging,
        ContentRootPath = Directory.GetCurrentDirectory(),
        WebRootPath = Path.Combine(Directory.GetCurrentDirectory(), "StaticFilesLibrary")
    }
);

Console.WriteLine($"Application Name: {builder.Environment.ApplicationName}");
Console.WriteLine($"Environment Name: {builder.Environment.EnvironmentName}");
Console.WriteLine($"ContentRoot Path: {builder.Environment.ContentRootPath}");
Console.WriteLine($"WebRoot Path: {builder.Environment.WebRootPath}");

var config = builder.Configuration;
// config.AddJsonFile();
// config.AddIniFile();
// config.AddXmlFile();

config.AddInMemoryCollection(
    new Dictionary<string, string>
    {
        {"Asia:employees:1", "Mary"},
        {"Asia:employees:2", "John"},
        {"Asia:employees:3", "Kevin"},
        {"Asia:employees:4", "David"},
        {"Asia:employees:5", "Rose"}
    }
);

// var logging = builder.Logging;
// logging.ClearProviders();
// logging.AddConsole();
// logging.AddDebug();
// logging.AddEventSourceLogger();
// logging.AddEventLog();
// logging.AddTraceSource();
// logging.AddAzureWebAppDiagnostics();
// logging.AddApplicationInsights();


// Add services to the container.
builder.Services.AddControllersWithViews();

//取得資料庫連線設定
string connectionString = builder.Configuration.GetConnectionString("FriendContext");

//在DI Container 註冊 EF Core 的 FriendContext
//這行是在告訴 ASP.NET Core：

//「之後如果有人需要 FriendContext，請幫我建立一個，而且用 SQL Server + 這個 connectionString」

//簡單講就是：

//把 FriendContext 註冊進 DI Container
//順便設定資料庫連線方式
builder.Services.AddDbContext<FriendContext>(FileOptions => FileOptions.UseSqlServer(connectionString));

builder.Services.AddSession();
builder.Services.AddCors();

//👉 AddDbContext 會負責「產生 options」，然後傳進你的 FriendContext
// namespace MvcFriends.Data
// {
//     public class FriendContext : DbContext
//     {
//         public FriendContext (DbContextOptions<FriendContext> options) : base(options)
//         {

//在DI Container 中註冊 DeveloperOptions 類別, 如何從appsetting.json 取值的規則
// builder.Services.Configure<DeveloperOptions>(options => 
//     builder.Configuration.GetSection("Developer").Bind(options));

builder.Services.Configure<DeveloperOptions>(
     builder.Configuration.GetSection("Developer"));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error"); //一般例外頁面
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();  //HTTP Strict Transport Security Protocol
}

app.UseHttpsRedirection();  //將HTTP 轉向 HTTPS
app.UseStaticFiles();       //靜態檔服務

//app.UseCookiePolicy();//new, CookiePolicy 需要加些咚咚

app.UseRouting();   //路由

app.UseRequestLocalization();   //new。根據用戶端提供的資訊，自動設定要求的文化特性資訊
app.UseCors();  //new, 跨源資源分享


app.UseAuthentication(); //驗證
app.UseAuthorization(); //new, 授權

app.UseSession();   //new,使用Session

//app.UseResponseCompression();   //new, 回應壓縮 要在DI註冊服務
//app.UseResponseCaching();   //new, 回應快取 要在DI註冊服務

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");


app.Run();
