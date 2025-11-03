
using BLL.Services.Abstracts;
using BLL.Services.Concretes;
using DAL.Context;
using DAL.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

using Model.Entities.AppUsers;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();





//connectionString


string defaultConnection = builder.Configuration.GetConnectionString("DefaultConnection");


//Dbcontext
builder.Services.AddDbContext<EcommerceContext>(options => options.UseSqlServer(defaultConnection));


//IdentityService

builder.Services.AddIdentity<AppUser, AppUserRole>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 6;
}).AddEntityFrameworkStores<EcommerceContext>()
  .AddDefaultTokenProviders();



//Repository Services
builder.Services.AddScoped(typeof(IBaseRepository<>), typeof(BaseRepository<>));
//BLL Services
//builder.Services.AddScoped<ICategoryService, CategoryService>();
#region ServiceManagers
//builder.Services.AddScoped(typeof(IServiceManager<>),typeof(ServiceManager<>));

////Custom Service Manager
//builder.Services.AddScoped<ICategoryServiceManager, CategoryServiceManager>();
//builder.Services.AddScoped<ISupplierServiceManager, SupplierServiceManager>(); 
#endregion

builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<ISupplierService, SupplierService>();

//Cookie Service
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/User/Login";
    options.LogoutPath = "/User/Logout";
    options.AccessDeniedPath = "/User/AccessDenied";
});


//Session Configure
builder.Services.AddSession(x =>
{
    x.Cookie.Name = "project_cart";
    x.IdleTimeout = TimeSpan.FromMinutes(1);
});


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

app.UseSession();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "dashboard",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();

