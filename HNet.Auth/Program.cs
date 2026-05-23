using HNet.Auth.Data;
using HNet.Auth.Features;
using HNet.Auth.Models;
using HNet.Auth.Options;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);


// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddDbContext<ApplicationDbContext>(
    options => options.UseSqlServer(
        //builder.Configuration.GetConnectionString("InMemory")
        builder.Configuration.GetConnectionString("Default")
        ));

builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("Jwt"));


builder.Services.AddIdentity<ApplicationUser, ApplicationRole>(options =>
{
    options.Password.RequiredLength = 8;
    options.Password.RequireNonAlphanumeric = true;
})
    .AddRoles<ApplicationRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>();
// .AddDefaultTokenProviders();

// JWT Authentication
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{

    options.TokenValidationParameters.ValidIssuer = builder.Configuration["Jwt:Issuer"];
    options.TokenValidationParameters.ValidAudience = builder.Configuration["Jwt:Audience"];
    options.TokenValidationParameters.IssuerSigningKey = 
        new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:SecretKey"]!));

    options.TokenValidationParameters.ValidateIssuer = true;
    options.TokenValidationParameters.ValidateAudience = true;
    options.TokenValidationParameters.ValidateLifetime = true;
    options.TokenValidationParameters.ValidateIssuerSigningKey = true;
    options.TokenValidationParameters.ClockSkew = TimeSpan.Zero;


});

builder.Services.AddAuthorization();

builder.Services.AddControllers();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowSpecificOrigins",
        builder => builder.WithOrigins("http://localhost:5127", "https://localhost:7246") //TODO:: Read from configuration
                       .AllowAnyMethod() 
                       .AllowAnyHeader());
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    using var scope = app.Services.CreateScope();
    var dbContext  = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    dbContext.Database.Migrate();

    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<ApplicationRole>>();
    if (! await roleManager.RoleExistsAsync(ApplicationRole.Roles.Admin) )
    {
        await roleManager.CreateAsync(new ApplicationRole(ApplicationRole.Roles.Admin));
    }
    if (!await roleManager.RoleExistsAsync(ApplicationRole.Roles.Member))
    {
        await roleManager.CreateAsync(new ApplicationRole(ApplicationRole.Roles.Member));
    }
    if (!await roleManager.RoleExistsAsync(ApplicationRole.Roles.HNetService))
    {
        await roleManager.CreateAsync(new ApplicationRole(ApplicationRole.Roles.HNetService));
    }

    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
    if( ! await userManager.Users.AnyAsync(u => u.UserName == "admin" && u.Email == "admin@hnet.com"))
    {
        using var transaction = await dbContext.Database.BeginTransactionAsync(); // TODO: check if this is necessary, since Identity should handle transactions internally.

        var user = new ApplicationUser()
        {
            UserName = "admin",
            Email = "admin@hnet.com"
        };

        IdentityResult identityResult = await userManager.CreateAsync(user, "Admin#1234"); // TODO: remove later

        if (!identityResult.Succeeded)
        {
            throw new Exception("Admin not initialized." + identityResult.Errors.First());
        }

        IdentityResult addToRoleResult = await userManager.AddToRoleAsync(user, ApplicationRole.Roles.Admin);
        
        if (!addToRoleResult.Succeeded)
        {   
            throw new Exception("Admin not added to their role.");
        }

        await transaction.CommitAsync();
    }

}

app.UseHttpsRedirection();

app.UseCors("AllowSpecificOrigins");

app.UseAuthentication();
app.UseAuthorization();

// Endpoints
var authGroup = app.MapGroup("api/auth");
LoginUser.MapEndpoint(authGroup);
RegisterUser.MapEndpoint(authGroup);

app.MapControllers();

app.Run();
