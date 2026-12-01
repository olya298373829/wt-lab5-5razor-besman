using Microsoft.EntityFrameworkCore;
using wt_lab8_8razor_postgresql_besman.Data;

var builder = WebApplication.CreateBuilder(args);

// 1. Получаем строку подключения
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// 2. Добавляем Razor Pages
builder.Services.AddRazorPages();

// 3. Подключаем базу данных PostgreSQL
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

var app = builder.Build();

// 4. Автоматически применяем миграции при запуске (очень важно для Render!)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}

// Настройка HTTP-конвейера
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapRazorPages();

// 5. Настройка порта для Docker и Render (как на вашем скриншоте из п. 8.2)
var port = Environment.GetEnvironmentVariable("PORT") ?? "10000";
app.Run($"http://0.0.0.0:{port}");