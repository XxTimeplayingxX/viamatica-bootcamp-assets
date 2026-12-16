var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddHttpClient<SupabaseService>(client => {
    client.BaseAddress = new Uri(builder.Configuration["Supabase:Url"]!.TrimEnd('/') + "/rest/v1/");
    client.Timeout = TimeSpan.FromSeconds(20);
}).ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler { AllowAutoRedirect = false });
builder.Services.AddCors(options => options.AddPolicy("Angular", policy =>
    policy.WithOrigins("http://localhost:4200").WithMethods("GET").WithHeaders("Authorization")));
var app = builder.Build();
app.UseRouting();
if (app.Configuration.GetValue<bool>("CorsEnabled")) app.UseCors("Angular");
app.MapControllers();
app.Run();