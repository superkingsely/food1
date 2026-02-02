

using FoodEase.Extensions;
using Service.Automapper;
using Microsoft.AspNetCore.Mvc.Versioning;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Microsoft.EntityFrameworkCore;
using Hangfire;
using Hangfire.PostgreSql;
using Serilog;
//using WatchDog;
//using WatchDog.src.Models;
using Microsoft.Extensions.Options;
//using WatchDog.src.Enums;
using FirebaseAdmin;
using Google.Apis.Auth.OAuth2;
using Serilog.Events;
using Serilog.Sinks.Kafka;
using Serilog.Formatting.Json;
using Confluent.Kafka;
using Microsoft.OpenApi.Models;
using System.Reflection;
// using System.Net.WebSockets;
// using System.Net;
// using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.ConfigureRepositoryManager();
builder.Services.ConfigureServiceManager();
builder.Services.ConfigureAuthentication(builder.Configuration);

// Configure Hangfire
var connectionString = builder.Configuration.GetConnectionString("postgresConnection");
builder.Services.AddHangfire(configuration => configuration.UsePostgreSqlStorage(connectionString));

            var options = new BackgroundJobServerOptions { WorkerCount = /*Environment.ProcessorCount * 1*/ 2 };
            builder.Services.AddHangfireServer(x => x.WorkerCount = options.WorkerCount);

//  if (FirebaseApp.DefaultInstance == null)
//     {

        
//         FirebaseApp.Create(new AppOptions()
//         {
//             // Credential = GoogleCredential.FromFile("path/to/your/firebase-adminsdk.json"),
            
            
//         });
//     }

//Configure WatchDog
// builder.Services.AddWatchDogServices( options =>
// {
//     options.IsAutoClear = true; 
//     options.ClearTimeSchedule = WatchDogAutoClearScheduleEnum.Weekly;
//     options.SetExternalDbConnString = connectionString;
//     options.DbDriverOption = WatchDogDbDriverEnum.PostgreSql;
// }

// );

// builder.Services.AddDbContext<DbContext>(options =>
//         options.UseSqlServer(connectionString, sqlOptions =>
//         {  
//             sqlOptions.CommandTimeout(30);   // How long before query timeout
//             sqlOptions.EnableRetryOnFailure(
//                 maxRetryCount: 3,           // Retry failed connections 3 times
//                 maxRetryDelay: TimeSpan.FromSeconds(5),  // Wait 5 seconds between retries
//                 errorNumbersToAdd: null);    // Default SQL Server errors to retry
//         }));



// Log.Logger = new LoggerConfiguration()
//     .MinimumLevel.Information()
//     .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
//     .Enrich.FromLogContext()
//     .WriteTo.Console()
//     .WriteTo.Kafka(
//                         bootstrapServers: "localhost:9092", // Your Kafka broker(s)
//                         topic: "logs",
//                         formatter: new JsonFormatter());
//     .WriteTo.File("Logs/app-.txt", 
//         rollingInterval: RollingInterval.Day,
//         outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {Message:lj}{NewLine}{Exception}")
    
//     .CreateLogger();

// builder.Host.UseSerilog((context, configuration) =>
// {
//     configuration 
//     .MinimumLevel.Information()
//     .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
//     .MinimumLevel.Override("System", LogEventLevel.Warning)
//     .WriteTo.Console()
//         .WriteTo.Kafka(
//             bootstrapServers: "155.133.26.106:9092",
//             topic: "FoodEase Logs",
//             formatter: new JsonFormatter())
//         .WriteTo.Seq("https://seq-log.food-ease.io") 
//         .Enrich.FromLogContext()
//         .Enrich.WithMachineName()
//         .Enrich.WithEnvironmentName()
//         // .WriteTo.File("Logs/app-.txt", 
//         //  rollingInterval: RollingInterval.Day,
//         //  outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {Message:lj}{NewLine}{Exception}")
//         .ReadFrom.Configuration(context.Configuration);


// });

Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Information()
                .Enrich.FromLogContext()
                .Enrich.WithProcessId()
                .Enrich.WithMachineName()
                .Enrich.WithEnvironmentName()
                .Enrich.WithProcessName()
                .Enrich.WithProperty("ProjectName", "FoodEase")
                .WriteTo.Console()
                .WriteTo.Seq(
                serverUrl: "https://seq-log.food-ease.io")
                // .WriteTo.Kafka(
                //     bootstrapServers: "155.133.26.106:9092",
                //     topic: "abc-logs",
                //     securityProtocol: SecurityProtocol.Plaintext,
                //     saslMechanism: SaslMechanism.Plain,
                //     batchSizeLimit: 50,
                //     period: 2,
                //     formatter: new JsonFormatter(renderMessage: true))
                .CreateLogger();


builder.Services.ConfigureAppSetting(builder.Configuration);

builder.Services.ConfigureAuthorization();

//builder.Services.AddSignalR();
builder.Services.AddHostedService<StockJobs>();
builder.Services.AddHostedService<EmbedlyPayoutJobs>();

builder.Services.ConfigureDefaultIdentity();

builder.Services.AddApiVersionedExplorerExtension();

builder.Services.AddApiVersioningExtension();

builder.Services.ConfigureSwagger();

builder.Services.AddHttpContextAccessor();
builder.Services.AddSignalR();

builder.Services.ConfigurePostgresContext(builder.Configuration);
builder.Services.ConfigureOptions<ConfigureSwaggerOptions>();

builder.Services.AddControllers()
    .AddApplicationPart(typeof(FoodEase.Presentation.AssemblyReference)
    .Assembly);

builder.Services.Configure<SwaggerLoginOptions>(
    builder.Configuration.GetSection("SwaggerLogin"));

    builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(1);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
                options.Cookie.Name = "FoodEase.Session";
            });
//builder.Services.AddSession();
// builder.Services.AddControllers()
//     .AddApplicationPart(typeof(FoodEase.Presentation.AssemblyReference)
//     .Assembly);


// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddHttpClient();
// builder.Services.AddSwaggerGen(c => 
// {
//     // Define Basic Auth (X-Basic-Authorization)
//     c.AddSecurityDefinition("Basic", new OpenApiSecurityScheme
//     {
//         Name = "X-Basic-Authorization",
//         Type = SecuritySchemeType.ApiKey,
//         In = ParameterLocation.Header,
//         Scheme = "basic",
//         Description = "Basic Authentication using X-Basic-Authorization header. Format: Basic <base64-encoded-username:password>"
//     });

//      // Apply security requirements to operations
//     c.AddSecurityRequirement(new OpenApiSecurityRequirement
//     {
//         {
//             new OpenApiSecurityScheme
//             {
//                 Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Basic" }
//             },
//             new string[] { }
//         }
//         // {
//         //     new OpenApiSecurityScheme
//         //     {
//         //         Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
//         //     },
//         //     new string[] { }
//         // }
//     });
// });
builder.Host.UseSerilog();
builder.Services.AddMemoryCache();

builder.Services.AddDistributedMemoryCache();

// builder.Services.AddDistributedMemoryCache(); 

            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromHours(1);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });

//builder.Logging.AddFile("Logs/app-{Date}.txt"); 


builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowSignalR", policy =>
    {
        policy.WithOrigins("http://localhost:7286", "https://staging-api.food-ease.io/", "https://api.food-ease.io/", "null")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});



AutoMapperConfig.RegisterAutoMapper(builder.Services);

var app = builder.Build();

app.UseMiddleware<LoggingMiddleware>();

app.UseSession();
app.UseMiddleware<SwaggerLoginMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "FoodEase API V1");
    });
}

// Enable static files for the API login page
app.UseStaticFiles();

//app.UseSwaggerAuthentication();

//app.UseSession();
app.UseRouting();

// Map the Order hub for websocket
app.MapHub<OrderHub>("/orderhub");

// Configure the HTTP request pipeline.
// if (app.Environment.IsDevelopment())
// {
//     app.UseSwagger();
//     //app.UseSwaggerUI();
//     app.UseSwaggerUI(c => {
//     c.SwaggerEndpoint("/swagger/v1/swagger.json", "FoodEase API V1");
//     c.RoutePrefix = string.Empty;

//     // Replace the index.html with our custom login page
//     c.IndexStream = () => {
//         var assembly = Assembly.GetExecutingAssembly();
//         return File.OpenRead("SwaggerIndex.html");
//     };
// });
// }

//app.UseCors("AllowSignalR");


app.UseCors(option => option.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
//app.UseCors(option => option.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());


app.UseHsts();
app.UseHangfireDashboard();

//app.UseSerilogRequestLogging();

//inject watchdog into api middleware
//app.UseWatchDogExceptionLogger();

// app.UseWatchDog(options => 
// {
//    options.WatchPagePassword = "Fusion@123";
//    options.WatchPageUsername = "FoodEase";
// });

//app.UseHttpsRedirection();

//app.UseAuthorization();

app.UseAuthentication();

app.UseDeveloperExceptionPage();

IApiVersionDescriptionProvider provider = app.Services.GetRequiredService<IApiVersionDescriptionProvider>();


app.UseSwagger();
// app.UseSwaggerUI(options =>
// {
//     foreach (var description in provider.ApiVersionDescriptions)
//     {
//         options.SwaggerEndpoint($"/swagger/{description.GroupName}/swagger.json", description.GroupName.ToUpperInvariant());
//     }
// });

app.UseSwaggerUI(options =>
{
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "FoodEase API V1");
        c.RoutePrefix = "swagger";
        
        // if (app.Environment.IsProduction())
        // {
        //     c.DefaultModelsExpandDepth(-1); // Hide schemas section in production
        //     c.DocExpansion(Swashbuckle.AspNetCore.SwaggerUI.DocExpansion.None); // Collapse operations
        // }
    });
    
});


app.UseHttpsRedirection();
app.UseAuthorization();

app.MapControllers();

app.Run();
