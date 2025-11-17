using FileUploader.Api.Controllers;
using FileUploader.Infrastructure.Services.ServiceExtension;


var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.

        builder.Services.AddControllers();
builder.Services.AddSwaggerGen();
        // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
        builder.Services.AddOpenApi();
builder.Services.RegisterServices(builder.Configuration);
        builder.Services.AddScoped<ApiKeyAttribute>();
        var app = builder.Build();
       
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.UseSwagger();
                app.UseSwaggerUI();
            }
        //app.UseMiddleware<ApiMiddleWare>();
        app.UseHttpsRedirection();
        app.UseAuthentication();
        app.UseAuthorization();
        app.UseHangFireService();
        app.MapControllers();

        app.Run();
