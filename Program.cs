using BikeDealerWebAPI;
using BikeDealerWebAPI.Converters;
using BikeDealerWebAPI.Data;
using BikeDealerWebAPI.Models;
using BikeDealerWebAPI.Services;
using BikeDealerWebAPI.Services.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Define a name for the CORS policy
var MyAllowSpecificOrigins = "_myAllowSpecificOrigins";

// 1. DbContext
builder.Services.AddDbContext<BikeDealerContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("BikeDealerDB")));

// 2. Identity (Users + Roles)
builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
    .AddEntityFrameworkStores<BikeDealerContext>()
    .AddDefaultTokenProviders();

// 3. JWT Authentication
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]))
    };
});

// 4. Define the CORS policy correctly (ONCE)
builder.Services.AddCors(options =>
{
    options.AddPolicy(name: MyAllowSpecificOrigins,
                      policy =>
                      {
                          // Allow both common Angular ports to avoid this issue in the future
                          policy.WithOrigins("http://localhost:4200", "http://localhost:53420")
                                .AllowAnyHeader()
                                .AllowAnyMethod();
                      });
});
builder.Services.AddMemoryCache();

// 5. Your Application Services
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IBikeService, BikeService>();
builder.Services.AddScoped<IDealerService, DealerService>();
builder.Services.AddScoped<IDealerMasterService, DealerMasterService>();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IUserContextService, UserContextService>();
builder.Services.AddScoped<IDealerOrderService, DealerOrderService>();
builder.Services.AddScoped<IForecastingService, ForecastingService>();

builder.Services.AddAuthorization(options =>
{
    AuthorizationPolicies.Configure(options);
});


builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new DateOnlyJsonConverter());
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
        options.JsonSerializerOptions.MaxDepth = 64;
    });
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "BikeDealer API", Version = "v1" });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "JWT Authorization header using the Bearer scheme."
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// IMPORTANT: CORS middleware must come before Authentication/Authorization.
app.UseCors(MyAllowSpecificOrigins);

// Order matters: Authentication BEFORE Authorization
app.UseAuthentication();
app.UseAuthorization();

// Custom middleware to set user context for database queries
app.Use(async (context, next) =>
{
    var userContext = context.RequestServices.GetService<IUserContextService>();
    var db = context.RequestServices.GetService<BikeDealerContext>();

    if (userContext != null && db != null)
    {
        db.CurrentManufacturerId = userContext.ManufacturerId;
        db.CurrentUserId = userContext.UserId;
    }

    await next();
});


app.MapControllers();

// Seed the database on startup
using (var scope = app.Services.CreateScope())
{
    var authService = scope.ServiceProvider.GetRequiredService<IAuthService>();
    await authService.EnsureSeedDataAsync();
}

app.Run();

