var builder = WebApplication.CreateBuilder(args);

#region Register with IoC Container
builder.AddApplicationServices();
builder.AddInfrastructureServices();
builder.AddApiServices(); // OpenAPI
#endregion

var app = builder.Build();

// API 문서는 개발 환경에서만 노출
if (app.Environment.IsDevelopment())
{
	app.MapOpenApi(); // /openapi/v1.json
	app.UseSwaggerUI(o => o.SwaggerEndpoint("/openapi/v1.json", "v1")); // /swagger
}

app.MapGet("/", () => "OK");

app.Run();
