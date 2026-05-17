namespace ASOIU_Homework_3;

/// <summary>
/// Настройка служб и HTTP-конвейера ASP.NET MVC приложения.
/// </summary>
public class Startup
{
    /// <summary>
    /// Регистрирует службы приложения.
    /// </summary>
    /// <param name="services">Коллекция служб приложения.</param>
    public void ConfigureServices(IServiceCollection services)
    {
        services.AddControllersWithViews();
    }

    /// <summary>
    /// Настраивает обработку HTTP-запросов.
    /// </summary>
    /// <param name="app">Построитель конвейера приложения.</param>
    /// <param name="env">Информация об окружении приложения.</param>
    public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
    {
        if (!env.IsDevelopment())
        {
            app.UseExceptionHandler("/Home/Error");
            app.UseHsts();
        }

        app.UseStaticFiles();
        app.UseRouting();
        app.UseAuthorization();

        app.UseEndpoints(endpoints =>
        {
            endpoints.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");
        });
    }
}
