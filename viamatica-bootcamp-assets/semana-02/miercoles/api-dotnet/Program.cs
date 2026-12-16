var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options => {
    options.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme {
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
        Scheme = "bearer", BearerFormat = "JWT",
        Description = "Pega solamente el access_token de Postman"
    });
    options.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement {
        [new Microsoft.OpenApi.Models.OpenApiSecurityScheme {
            Reference = new Microsoft.OpenApi.Models.OpenApiReference {
                Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme, Id = "Bearer"
            }
        }] = Array.Empty<string>()
    });
});
builder.Services.AddHttpClient<SupabaseService>(client => {
    client.BaseAddress = new Uri(builder.Configuration["Supabase:Url"]!.TrimEnd('/') + "/rest/v1/");
    client.Timeout = TimeSpan.FromSeconds(20);
}).ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler { AllowAutoRedirect = false });
builder.Services.AddCors(options => options.AddPolicy("Angular", policy =>
    policy.WithOrigins("http://localhost:4200").WithMethods("GET").WithHeaders("Authorization")));
var app = builder.Build();
app.UseRouting();
app.UseSwagger();
app.UseSwaggerUI();
if (app.Configuration.GetValue<bool>("CorsEnabled")) app.UseCors("Angular");
app.MapControllers();
app.Run();