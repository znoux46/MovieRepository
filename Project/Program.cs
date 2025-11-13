using Microsoft.EntityFrameworkCore;
using Project.Data;
using Project.Repositories;
using Project.Services;
using Project.Validators;
using FluentValidation;
using FluentValidation.AspNetCore;
using System.Text.Json.Serialization;
using System.Data.Common;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
        options.JsonSerializerOptions.WriteIndented = true;
    });

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Movie Management API",
        Version = "v1",
        Description = "API for managing movies with name, description, and image"
    });
});

// Database
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(connectionString));

// Repositories
builder.Services.AddScoped<IMovieRepository, MovieRepository>();

// Services
builder.Services.AddScoped<IMovieService, MovieService>();
builder.Services.AddHttpClient();

// Image Upload Service - Using Cloudinary
builder.Services.AddScoped<IImageUploadService, CloudinaryService>();

// AutoMapper
builder.Services.AddAutoMapper(typeof(Program));

// FluentValidation
builder.Services.AddValidatorsFromAssemblyContaining<CreateMovieDtoValidator>();
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddFluentValidationClientsideAdapters();

// CORS
var allowedOrigins = new List<string>();

// Read from configuration (appsettings.json)
var configOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>();
if (configOrigins != null)
{
    allowedOrigins.AddRange(configOrigins);
}

// Read from environment variables (for production deployment)
// Format: Cors__AllowedOrigins__0, Cors__AllowedOrigins__1, etc.
var envIndex = 0;
while (true)
{
    var envOrigin = builder.Configuration[$"Cors:AllowedOrigins:{envIndex}"];
    if (string.IsNullOrEmpty(envOrigin))
    {
        // Also check alternative format: Cors__AllowedOrigins__0
        envOrigin = builder.Configuration[$"Cors__AllowedOrigins__{envIndex}"];
        if (string.IsNullOrEmpty(envOrigin))
            break;
    }
    if (!allowedOrigins.Contains(envOrigin))
    {
        allowedOrigins.Add(envOrigin);
    }
    envIndex++;
}

// Default to localhost if no origins configured
if (allowedOrigins.Count == 0)
{
    allowedOrigins.Add("http://localhost:3000");
}

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins(allowedOrigins.ToArray())
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
// Enable Swagger for both Development and Production
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Movie Management API v1");
});

// Only use HTTPS redirection in production
if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseCors("AllowFrontend");

app.UseAuthorization();

app.MapControllers();

// Ensure database is created and migrate schema
using (var scope = app.Services.CreateScope())
{
    try
    {
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
        logger.LogInformation("Checking database connection...");
        dbContext.Database.EnsureCreated();
        
        // Add Genre and Rating columns if they don't exist
        try
        {
            // Check if Genre column exists using raw connection
            var connection = dbContext.Database.GetDbConnection();
            var wasOpen = connection.State == System.Data.ConnectionState.Open;
            if (!wasOpen) await connection.OpenAsync();
            
            bool genreExists = false;
            try
            {
                using var command = connection.CreateCommand();
                command.CommandText = @"
                    SELECT COUNT(*) 
                    FROM information_schema.columns 
                    WHERE table_name = 'Movies' AND column_name = 'Genre';
                ";
                var count = Convert.ToInt32(await command.ExecuteScalarAsync());
                genreExists = count > 0;
            }
            finally
            {
                if (!wasOpen) await connection.CloseAsync();
            }
            
            if (!genreExists)
            {
                logger.LogInformation("Adding Genre and Rating columns to Movies table...");
                await dbContext.Database.ExecuteSqlRawAsync(@"
                    ALTER TABLE ""Movies"" 
                    ADD COLUMN IF NOT EXISTS ""Genre"" VARCHAR(100) NULL,
                    ADD COLUMN IF NOT EXISTS ""Rating"" INTEGER NULL;
                ");
                
                // Add constraint (PostgreSQL doesn't support IF NOT EXISTS for constraints, so we'll try-catch)
                try
                {
                    await dbContext.Database.ExecuteSqlRawAsync(@"
                        ALTER TABLE ""Movies""
                        ADD CONSTRAINT ""CK_Movies_Rating_Range"" 
                        CHECK (""Rating"" IS NULL OR (""Rating"" >= 1 AND ""Rating"" <= 5));
                    ");
                }
                catch
                {
                    // Constraint may already exist, ignore
                }
                
                logger.LogInformation("Successfully added Genre and Rating columns.");
            }
        }
        catch (Exception migrationEx)
        {
            logger.LogWarning(migrationEx, "Could not add Genre/Rating columns. They may already exist.");
        }
        
        logger.LogInformation("Database ready.");
    }
    catch (Exception ex)
    {
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Failed to create or connect to database. Please check your connection string.");
    }
}

app.Run();
