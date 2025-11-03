using ContentCreator.Models;
using Serilog;
using Serilog.Extensions.Logging;
using Serilog.Formatting.Compact;

namespace ContentCreator
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Information()
                .ReadFrom.Configuration(builder.Configuration) 
                .WriteTo.File(
                    new CompactJsonFormatter(),
                    "logs/runs.jsonl",
                    rollingInterval: RollingInterval.Day,
                    shared: true)
                .CreateLogger();

            builder.Logging.ClearProviders();
            builder.Logging.AddProvider(new SerilogLoggerProvider(Log.Logger, dispose: false));

            builder.Services.AddScoped<Services.LlmService>();
            builder.Services.AddScoped<Services.ModerationService>();
            builder.Services.AddScoped<Services.LoggingService>();
            builder.Services.AddScoped<Services.PromptTemplateService>();


            builder.Services.AddAuthorization();

            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            builder.Services.Configure<OpenAISettings>(
                builder.Configuration.GetSection("OpenAI"));

            var app = builder.Build();

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();

            app.MapControllers();
            app.Run();
        }
    }
}
