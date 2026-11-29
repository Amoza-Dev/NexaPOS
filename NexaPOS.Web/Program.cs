using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MudBlazor;
using MudBlazor.Services;
using NexaPOS.Application.DTOs.Authentication;
using NexaPOS.Application.Interfaces;
using NexaPOS.Identity;
using NexaPOS.Infrastructure.Persistence;
using NexaPOS.Infrastructure.Services;
using NexaPOS.Web.Components;
using NexaPOS.Web.Theme;
using FluentValidation;
using NexaPOS.Application.Validators;

var builder = WebApplication.CreateBuilder(args);


// =====================================================
// Database
// =====================================================

var connectionString =
    builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "DefaultConnection was not found.");


// =====================================================
// Razor Components / Blazor
// =====================================================

builder.Services
    .AddRazorComponents()
    .AddInteractiveServerComponents();


// =====================================================
// Authentication State for Blazor
// =====================================================

builder.Services.AddCascadingAuthenticationState();


// =====================================================
// MudBlazor
// =====================================================

builder.Services.AddMudServices(config =>
{
    config.SnackbarConfiguration.PositionClass =
        Defaults.Classes.Position.BottomCenter;

    config.SnackbarConfiguration.PreventDuplicates = false;
    config.SnackbarConfiguration.NewestOnTop = true;
    config.SnackbarConfiguration.ShowCloseIcon = true;
    config.SnackbarConfiguration.VisibleStateDuration = 4000;
});


// =====================================================
// Current User
// =====================================================

builder.Services.AddHttpContextAccessor();

builder.Services.AddScoped<
    ICurrentUserService,
    CurrentUserService>();


// =====================================================
// DbContext Factory
// =====================================================

builder.Services.AddDbContextFactory<ApplicationDbContext>(
    options =>
    {
        options.UseSqlServer(
            connectionString,
            sql =>
            {
                sql.MigrationsAssembly(
                    typeof(ApplicationDbContext)
                        .Assembly
                        .FullName);
            });
    },
    ServiceLifetime.Scoped);


// =====================================================
// Application DbContext Abstraction
// =====================================================

builder.Services.AddScoped<IApplicationDbContext>(
    provider =>
        provider.GetRequiredService<ApplicationDbContext>());


// =====================================================
// Application Services
// =====================================================

// Product
builder.Services.AddScoped<
    IProductService,
    ProductService>();

// Unit
builder.Services.AddScoped<
    IUnitService,
    UnitService>();

// Category
builder.Services.AddScoped<
    ICategoryService,
    CategoryService>();

// Currency
builder.Services.AddScoped<
    ICurrencyService,
    CurrencyService>();

// Exchange Rate
builder.Services.AddScoped<
    IExchangeRateService,
    ExchangeRateService>();

// Exchange Rate History
builder.Services.AddScoped<
    IExchangeRateHistoryService,
    ExchangeRateHistoryService>();

// Storehouse
builder.Services.AddScoped<
    IStorehouseService,
    StorehouseService>();

builder.Services.AddScoped<
    IBranchService, 
    BranchService>();

// Account
builder.Services.AddScoped<
    IAccountService,
    AccountService>();

// Numbering
builder.Services.AddScoped<
    INumberingService, 
    NumberingService>();

//Shift
builder.Services.AddScoped<
    IShiftService,
    ShiftService>();

//cashBox
builder.Services.AddScoped<
    ICashBoxService,
    CashBoxService>();

//CashBox Transaction
builder.Services.AddScoped<
    ICashBoxTransactionService,
    CashBoxTransactionService>();

//CashBox Out/In
builder.Services.AddScoped<
    ICashBoxOutInService,
    CashBoxOutInService>();

// =====================================================
// Authentication Services
// =====================================================

builder.Services.AddScoped<
    ILoginService,
    LoginService>();


// =====================================================
// Application State
// =====================================================

builder.Services.AddScoped<
    ICurrencyState,
    CurrencyState>();

// =====================================================
// User Branch
// =====================================================

builder.Services.AddScoped<
    IUserBranchService,
    UserBranchService>();

// =====================================================
// User
// =====================================================

builder.Services.AddScoped<
    IUserService,
    UserService>();

// =====================================================
// Current Branch 
// =====================================================

builder.Services.AddScoped<
    ICurrentBranchContext,
    CurrentBranchContext>();

builder.Services.AddScoped<NexaThemeState>();


// =====================================================
// ASP.NET Core Identity
// =====================================================

builder.Services
    .AddIdentity<ApplicationUser, ApplicationRole>(options =>
    {
        // -------------------------------------------------
        // Password
        // -------------------------------------------------

        options.Password.RequireDigit = true;
        options.Password.RequiredLength = 6;
        options.Password.RequireNonAlphanumeric = false;
        options.Password.RequireUppercase = false;
        options.Password.RequireLowercase = false;


        // -------------------------------------------------
        // User
        // -------------------------------------------------

        options.User.RequireUniqueEmail = false;


        // -------------------------------------------------
        // Lockout
        // -------------------------------------------------

        options.Lockout.AllowedForNewUsers = false;
    })
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();


// =====================================================
// Cookie Configuration
// =====================================================

builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.Name = "NexaPOS.Auth";

    options.LoginPath = "/login";
    options.AccessDeniedPath = "/access-denied";

    options.Cookie.HttpOnly = true;

    options.Cookie.SameSite =
        SameSiteMode.Lax;

    options.Cookie.SecurePolicy =
        CookieSecurePolicy.Always;

    options.SlidingExpiration = false;
});


// =====================================================
// Authorization
// =====================================================

builder.Services.AddAuthorization();


// =====================================================
// Build
// =====================================================

var app = builder.Build();


// =====================================================
// Database Seeding
// =====================================================

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;

    try
    {
        var context =
            services.GetRequiredService<ApplicationDbContext>();

        var userManager =
            services.GetRequiredService<
                UserManager<ApplicationUser>>();

        var roleManager =
            services.GetRequiredService<
                RoleManager<ApplicationRole>>();

        await ApplicationDbContextSeeder.SeedAsync(
            context,
            userManager,
            roleManager);
    }
    catch (Exception ex)
    {
        var logger =
            services.GetRequiredService<
                ILogger<Program>>();

        logger.LogError(
            ex,
            "An error occurred while seeding the database.");
    }
}


// =====================================================
// HTTP Pipeline
// =====================================================

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler(
        "/Error",
        createScopeForErrors: true);

    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseAntiforgery();


// =====================================================
// Authentication / Authorization
// =====================================================

app.UseAuthentication();

app.UseAuthorization();


// =====================================================
// Login Endpoint
// =====================================================

app.MapPost(
    "/api/login",
    async (
        HttpContext context,
        ILoginService loginService) =>
    {
        var form =
            await context.Request.ReadFormAsync();

        var username =
            form["username"].ToString();

        var password =
            form["password"].ToString();

        var rememberMe =
            string.Equals(
                form["rememberMe"].ToString(),
                "true",
                StringComparison.OrdinalIgnoreCase);

        var returnUrl =
            form["returnUrl"].ToString();


        // -------------------------------------------------
        // Validate Input
        // -------------------------------------------------

        if (string.IsNullOrWhiteSpace(username) ||
            string.IsNullOrWhiteSpace(password))
        {
            return Results.Redirect(
                "/login?error=InvalidCredentials");
        }


        // -------------------------------------------------
        // Create Login Request
        // -------------------------------------------------

        var request = new LoginRequest
        {
            UserName = username,
            Password = password,
            RememberMe = rememberMe
        };


        // -------------------------------------------------
        // Login
        // -------------------------------------------------

        var success =
            await loginService.LoginAsync(request);


        // -------------------------------------------------
        // Success
        // -------------------------------------------------

        if (success)
        {
            if (!string.IsNullOrWhiteSpace(returnUrl) &&
                Uri.TryCreate(
                    returnUrl,
                    UriKind.Relative,
                    out _))
            {
                return Results.Redirect(returnUrl);
            }

            return Results.Redirect("/");
        }


        // -------------------------------------------------
        // Failed Login
        // -------------------------------------------------

        return Results.Redirect(
            "/login?error=InvalidCredentials");
    });


// =====================================================
// Logout Endpoint
// =====================================================

app.MapGet(
    "/api/logout",
    async (ILoginService loginService) =>
    {
        await loginService.LogoutAsync();

        return Results.Redirect("/login");
    });


// =====================================================
// Razor Components
// =====================================================

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();


// =====================================================
// Run
// =====================================================

app.Run();