var builder = WebApplication.CreateBuilder(args);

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

//👉 AddDbContext 會負責「產生 options」，然後傳進你的 FriendContext
// namespace MvcFriends.Data
// {
//     public class FriendContext : DbContext
//     {
//         public FriendContext (DbContextOptions<FriendContext> options) : base(options)
//         {

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");


app.Run();
