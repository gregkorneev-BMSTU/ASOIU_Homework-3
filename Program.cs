using ASOIU_Homework_3.Data;
using ASOIU_Homework_3;
using Microsoft.AspNetCore.Hosting;

Console.WriteLine("Запуск приложения...");

{
    using var context = new AppDbContext();
    Console.WriteLine("Инициализация базы данных...");
    DbInitializer.Initialize(context);
    Console.WriteLine("База данных готова.");
}

var url = GetUrl(args);
Console.WriteLine($"Адрес приложения: {url}");

#pragma warning disable ASPDEPR004, ASPDEPR008
new WebHostBuilder()
    .UseKestrel()
    .UseContentRoot(Directory.GetCurrentDirectory())
    .UseWebRoot("wwwroot")
    .UseUrls(url)
    .UseStartup<Startup>()
    .Build()
    .Run();
#pragma warning restore ASPDEPR004, ASPDEPR008

static string GetUrl(string[] args)
{
    var urlIndex = Array.IndexOf(args, "--urls");
    if (urlIndex >= 0 && urlIndex + 1 < args.Length)
    {
        return args[urlIndex + 1];
    }

    return "http://127.0.0.1:5088";
}
