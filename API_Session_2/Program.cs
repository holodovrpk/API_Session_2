namespace API_Session_2
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Сервер строго на 127.0.0.1:5005
            builder.WebHost.UseUrls("http://127.0.0.1:5005");

            // Add services to the container.

            builder.Services.AddControllers();




            var app = builder.Build();

            // Локальные новости (15 штук, короткие — ~5 слов)
            var news = new[]
            {
                    new { Date = "2026-01-03", Text = "Рост франшиз вендинговых автоматов" },
                    new { Date = "2026-01-04", Text = "Новые локации для вендинга" },
                    new { Date = "2026-01-05", Text = "Франчайзи увеличили выручку автоматов" },
                    new { Date = "2026-01-06", Text = "Вендинг с безналичной оплатой" },
                    new { Date = "2026-01-07", Text = "Франшизы автоматов выходят в регионы" },
                    new { Date = "2026-01-08", Text = "Снижение стартовых вложений франшизы" },
                    new { Date = "2026-01-09", Text = "Автоматы с популярными напитками" },
                    new { Date = "2026-01-10", Text = "Рост спроса на вендинг" },
                    new { Date = "2026-01-11", Text = "Франчайзи открыли новые точки" },
                    new { Date = "2026-01-12", Text = "Вендинг в бизнес центрах" },
                    new { Date = "2026-01-13", Text = "Поддержка партнеров франшизы" },
                    new { Date = "2026-01-14", Text = "Обновление оборудования автоматов" },
                    new { Date = "2026-01-15", Text = "Единые закупки для франчайзи" },
                    new { Date = "2026-01-16", Text = "Рост сети торговых автоматов" },
                    new { Date = "2026-01-17", Text = "Новые стандарты вендинга" }
                };

            app.MapGet("/api/news", () =>
            {
                // Выбираем 4 случайные новости
                var result = news
                    .OrderBy(_ => Random.Shared.Next())
                    .Take(4)
                    .ToArray();

                return Results.Json(result);
            });


            app.MapControllers();

            app.Run();
        }
    }
}
