using Blog.Data;
using Blog.Intefaces;
using Blog.Models;
using Blog.Repositorys;
using Blog.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
IConfigurationRoot _confString = new ConfigurationBuilder().
SetBasePath(AppDomain.CurrentDomain.BaseDirectory).AddJsonFile("appsettings.json").Build();

builder.Services.AddDbContext<ApplicationContext>(options =>
                options.UseSqlServer(_confString.GetConnectionString("DefaultConnection")));
builder.Services.AddScoped<ICategory, CategoryRepository>();
builder.Services.AddScoped<IPublication, PublicationRepository>();

builder.Services.AddIdentity<User, IdentityRole>(opts =>
{
    opts.Password.RequiredLength = 8;   // мінімальна довжина
    opts.Password.RequireNonAlphanumeric = false;   //чи потрібні алфавітно-цифрові символи
    opts.Password.RequireLowercase = false; // чи потрібні символи в нижньому регістрі
    opts.Password.RequireUppercase = false; //чи потрібні символи у верхньому регістрі
    opts.Password.RequireDigit = true; //чи потрібні цифри
})
    .AddEntityFrameworkStores<ApplicationContext>()
    .AddDefaultTokenProviders();
builder.Services.AddScoped<IMembership, MembershipRepository>();

// Налаштування відправки email (MailKit)
builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("EmailSettings"));
builder.Services.AddTransient<IEmailSender, EmailSender>();
builder.Services.AddScoped<ICategory, CategoryRepository>();
builder.Services.AddScoped<IPublication, PublicationRepository>();
builder.Services.AddTransient<ISubscriber, SubscriberRepository>();

var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var applicationContext = services.GetRequiredService<ApplicationContext>();

        // Спочатку створюємо базу, лише потім заповнюємо її даними
        applicationContext.Database.EnsureCreated();

        await SeedData.EnsurePopulated(app);

        var userManager = services.GetRequiredService<UserManager<User>>();
        var rolesManager = services.GetRequiredService<RoleManager<IdentityRole>>();
       await RoleInitializer.InitializeAsync(userManager, rolesManager);
        await ContentInitializer.InitializeAsync(applicationContext);
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while seeding the database.");
    }
}


// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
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


app.Run();
