
// ============================================
// API/Program.cs
// ============================================
using CleanArchitectureStructure.API.Middlewares;
using CleanArchitectureStructure.Application.Common.Behaviours;
using CleanArchitectureStructure.Application.Features.Products.Commands.CreateProduct;
using CleanArchitectureStructure.Infrastructure;
using FluentValidation;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// Swagger
//builder.Services.AddSwaggerGen(c =>
//{
//    c.SwaggerDoc("v1", new OpenApiInfo
//    {
//        Title = "Enterprise API",
//        Version = "v1",
//        Description = "Clean Architecture API with CQRS"
//    });

//    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
//    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
//    c.IncludeXmlComments(xmlPath);
//});

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// Application Layer
//builder.Services.AddApplication();

// Infrastructure Layer
builder.Services.AddInfrastructure(builder.Configuration);

// MediatR
builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssembly(typeof(Program).Assembly);
    cfg.AddOpenBehavior(typeof(ValidationBehaviour<,>));
    cfg.AddOpenBehavior(typeof(PerformanceBehaviour<,>));
    //cfg.AddOpenBehavior(typeof(CachingBehaviour<,>));
});

// FluentValidation
builder.Services.AddValidatorsFromAssemblyContaining<CreateProductCommandValidator>();

// Response Caching
builder.Services.AddResponseCaching();

// Health Checks
//builder.Services.AddHealthChecks()
//    .AddSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"), name: "sql-server")
//    .AddMongoDb(builder.Configuration.GetConnectionString("MongoDb"), name: "mongodb")
//    .AddRedis(builder.Configuration.GetConnectionString("Redis"), name: "redis");

// Logging
//builder.Host.UseSerilog((context, config) =>
//{
//    config.ReadFrom.Configuration(context.Configuration)
//          .Enrich.FromLogContext()
//          .WriteTo.Console()
//          .WriteTo.File("logs/log-.txt", rollingInterval: RollingInterval.Day);
//});

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseHttpsRedirection();

app.UseCors("AllowAll");

app.UseResponseCaching();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.MapHealthChecks("/health");

// Configure Hangfire
//app.UseHangfireDashboard("/hangfire");

//// Schedule recurring jobs
//RecurringJob.AddOrUpdate<SyncReadModelJob>(
//    "sync-products",
//    job => job.SyncProductsAsync(),
//    "*/5 * * * *"); // Every 5 minutes

app.Run();
