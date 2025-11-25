using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Server.IISIntegration; // ✅ Use IISDefaults here
using Microsoft.IdentityModel.Tokens;
using System.Text;
using ZainEMPProtal.Data;
using ZainEMPProtal.Models.SkillGapAnalysis;
using ZainEMPProtal.Services;

var builder = WebApplication.CreateBuilder(args);

// -------------------- Database Connections --------------------
builder.Services.AddScoped<IDbConnectionFactory>(provider =>
    new SqlConnectionFactory(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IZainFlowDbConnectionFactory>(provider =>
    new ZainFlowDbConnectionFactory(builder.Configuration.GetConnectionString("ZainWFProd")));

builder.Services.AddScoped<IRoadmapTeamRepository, RoadmapTeamRepository>();
builder.Services.AddScoped<IMeetingItemRepository, MeetingItemRepository>();
builder.Services.AddScoped<IMeetingFileRepository, MeetingFileRepository>();
builder.Services.AddScoped<IOnCallRepository, OnCallRepository>();
builder.Services.AddScoped<IOnCallService, OnCallService>();
// Register Services
builder.Services.AddScoped<IFileService, FileService>();

// -------------------- Authentication (JWT only, Windows via IIS) --------------------
builder.Services.AddAuthentication()
    .AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, options =>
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

// -------------------- Authorization Policies --------------------
builder.Services.AddAuthorization(options =>
{
    // ✅ Default: JWT only
    options.DefaultPolicy = new Microsoft.AspNetCore.Authorization.AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .AddAuthenticationSchemes(JwtBearerDefaults.AuthenticationScheme)
        .Build();

    // ✅ Windows only (IIS)
    options.AddPolicy("WindowsOnly", policy =>
    {
        policy.RequireAuthenticatedUser()
              .AddAuthenticationSchemes(IISDefaults.AuthenticationScheme); // ✅ Use IIS scheme
    });

    // ✅ Either JWT or Windows
    options.AddPolicy("JwtOrWindows", policy =>
    {
        policy.RequireAuthenticatedUser()
              .AddAuthenticationSchemes(JwtBearerDefaults.AuthenticationScheme, IISDefaults.AuthenticationScheme);
    });
});

// -------------------- Business Services --------------------
builder.Services.AddHttpClient<IAuthService, AuthService>();
builder.Services.AddScoped<IPermissionService, PermissionService>();
builder.Services.AddScoped<IEmployeeService, EmployeeService>();
builder.Services.AddScoped<ISkillGapRepository, SkillGapRepository>();
builder.Services.AddScoped<ISkillGapService, SkillGapService>();

// -------------------- CORS --------------------
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp", policy =>
    {
        policy.WithOrigins(
                "http://localhost:3000",
                "https://localhost:3000",
                "https://localhost:5174",
                "http://localhost:5173",
                "https://internalservices.jo.zain.com"
            )
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials(); // ✅ Important for Windows Auth
    });
});

// -------------------- Controllers + Swagger --------------------
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// ✅ UPDATED: Enhanced Swagger configuration with file upload support
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Zain EMP Portal API",
        Version = "v1",
        Description = "API for Zain Employee Portal with file upload capabilities"
    });

    // Security definitions (existing JWT and Windows auth)
    c.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Example: 'Bearer {token}'",
        Name = "Authorization",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
        Scheme = "bearer"
    });

    c.AddSecurityDefinition("Windows", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Description = "Windows Authentication (via IIS)",
        Name = "Windows",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
        Scheme = "negotiate"
    });

    c.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });

    // ✅ NEW: Custom operation filter for file uploads
    c.OperationFilter<FileUploadOperationFilter>();

    // ✅ NEW: Support for multipart/form-data and file uploads
    c.MapType<IFormFile>(() => new Microsoft.OpenApi.Models.OpenApiSchema
    {
        Type = "string",
        Format = "binary",
        Description = "File upload"
    });

    // ✅ NEW: Support for multiple file uploads
    c.MapType<IFormFile[]>(() => new Microsoft.OpenApi.Models.OpenApiSchema
    {
        Type = "array",
        Items = new Microsoft.OpenApi.Models.OpenApiSchema
        {
            Type = "string",
            Format = "binary"
        },
        Description = "Multiple file uploads"
    });

    // ✅ NEW: Support for IEnumerable<IFormFile>
    c.MapType<IEnumerable<IFormFile>>(() => new Microsoft.OpenApi.Models.OpenApiSchema
    {
        Type = "array",
        Items = new Microsoft.OpenApi.Models.OpenApiSchema
        {
            Type = "string",
            Format = "binary"
        },
        Description = "Multiple file uploads"
    });

    // ✅ NEW: Enable XML comments if you have them
    // var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    // var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    // if (File.Exists(xmlPath))
    // {
    //     c.IncludeXmlComments(xmlPath);
    // }
});

var app = builder.Build();

// -------------------- Middleware --------------------
// ✅ UPDATED: Always use Swagger in this setup (remove environment check if you want it in production too)
//if (app.Environment.IsDevelopment())
//{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Zain EMP Portal API v1");
        c.OAuthClientId("swagger");
        c.OAuthAppName("Zain EMP Portal API");
        c.RoutePrefix = "swagger"; // Swagger will be available at /swagger

        // ✅ NEW: Enable file upload in Swagger UI
        c.DefaultModelsExpandDepth(-1); // Hide models section
        //c.DocExpansion(Swashbuckle.AspNetCore.SwaggerUI.DocExpansion.None); // Collapse all sections by default
        c.DisplayRequestDuration(); // Show request duration
    });
//}

 

app.UseHttpsRedirection();
app.UseCors("AllowReactApp");
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();