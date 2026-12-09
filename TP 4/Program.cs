using Microsoft.EntityFrameworkCore;
using TP.Models;
using TP.Services;
using Microsoft.AspNetCore.Identity;


var builder = WebApplication.CreateBuilder(args);

var connectionString2 = builder.Configuration.GetConnectionString("DefaultConnection2");
builder.Services.AddDbContext<RentalDbContext>(options => options.UseMySql(connectionString2, ServerVersion.AutoDetect(connectionString2)).LogTo(Console.WriteLine, new[] { DbLoggerCategory.Database.Command.Name }, LogLevel.Information));

var connectionString3 = builder.Configuration.GetConnectionString("DefaultConnection3");
builder.Services.AddDbContext<AppIdentityDbContext>(options => options.UseMySql(connectionString3, ServerVersion.AutoDetect(connectionString3)).LogTo(Console.WriteLine, new[] { DbLoggerCategory.Database.Command.Name }, LogLevel.Information));


builder.Services.AddControllersWithViews();

var connectionString=builder.Configuration.GetConnectionString("DefaultConnection");


builder.Services.AddDbContext<AppDbContext>(options => options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));
builder.Services.AddScoped<IRentalService, RentalService>();
builder.Services.Configure<MongoSettings>(builder.Configuration.GetSection("MongoSettings"));
builder.Services.AddSingleton<ReviewService>();

builder.Services.AddScoped<IGenericRepository<Movie>, GenericRepository<Movie, AppDbContext>>();
builder.Services.AddScoped<IGenericRepository<Genre>, GenericRepository<Genre, AppDbContext>>();


builder.Services.AddScoped<IGenericRepository<Customer>, GenericRepository<Customer, RentalDbContext>>();
builder.Services.AddScoped<IGenericRepository<Rental>, GenericRepository<Rental, RentalDbContext>>();
builder.Services.AddScoped<IGenericRepository<MembershipType>, GenericRepository<MembershipType, RentalDbContext>>();

builder.Services.AddScoped<IUnitOfWork<AppDbContext>, UnitOfWork<AppDbContext>>();
builder.Services.AddScoped<IUnitOfWork<RentalDbContext>, UnitOfWork<RentalDbContext>>();

builder.Services.AddScoped<IMovieRepository, MovieRepository>();
builder.Services.AddScoped<IGenreService, GenreService>();
builder.Services.AddScoped<ICustomerService, CustomerService>();
builder.Services.AddScoped<IUserManagementService, UserManagementService>();

builder.Services.AddSingleton<IReviewRepository, ReviewRepository>();
builder.Services.AddScoped<IMovieService, MovieService>();
//builder.Services.AddSingleton<IMovieService, MovieService>();

builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
        options.SignIn.RequireConfirmedAccount = false)
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<AppIdentityDbContext>();

builder.Services.AddRazorPages();


builder.Services.Configure<IdentityOptions>(options =>
{
    options.Password.RequiredLength = 8;
    options.Password.RequireDigit = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireNonAlphanumeric = false;
});

builder.Services.AddScoped<ICustomerAccountService, CustomerAccountService>();
var app = builder.Build();


using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    foreach (var role in new[] { "Admin", "Customer" })
    {
        if (!await roleManager.RoleExistsAsync(role))
        {
            var result = await roleManager.CreateAsync(new IdentityRole(role));
            if (!result.Succeeded)
                throw new InvalidOperationException($"Failed to create the {role} role: {string.Join(", ", result.Errors.Select(error => error.Description))}");
        }
    }

    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
    var adminEmail = app.Configuration["AdminSeed:Email"];
    var adminPassword = app.Configuration["AdminSeed:Password"];

    if (!string.IsNullOrEmpty(adminEmail) && !string.IsNullOrEmpty(adminPassword))
    {
        var admin = await userManager.FindByEmailAsync(adminEmail);
        if (admin == null)
        {
            admin = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true,
                City = "Tunis"
            };
            var created = await userManager.CreateAsync(admin, adminPassword);
            if (!created.Succeeded)
                throw new InvalidOperationException($"Failed to create the configured admin user: {string.Join(", ", created.Errors.Select(error => error.Description))}");
        }

        if (!await userManager.IsInRoleAsync(admin, "Admin"))
        {
            var roleResult = await userManager.AddToRoleAsync(admin, "Admin");
            if (!roleResult.Succeeded)
                throw new InvalidOperationException($"Failed to assign the Admin role: {string.Join(", ", roleResult.Errors.Select(error => error.Description))}");
        }
    }

    foreach (var u in await userManager.Users.ToListAsync())
    {
        if ((await userManager.GetRolesAsync(u)).Count == 0)
        {
            var result = await userManager.AddToRoleAsync(u, "Customer");
            if (!result.Succeeded)
                throw new InvalidOperationException($"Failed to assign the Customer role: {string.Join(", ", result.Errors.Select(error => error.Description))}");
        }
    }
}




if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();


app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.MapRazorPages();
app.Run();

