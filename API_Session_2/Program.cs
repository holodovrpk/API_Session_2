using System.Text.Json.Serialization;

namespace API_Session_2
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.WebHost.UseUrls("http://127.0.0.1:5005");

            var app = builder.Build();

            // -------------------- /api/news (как у тебя было) --------------------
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
                var result = news
                    .OrderBy(_ => Random.Shared.Next())
                    .Take(4)
                    .ToArray();

                return Results.Json(result);
            });

            // -------------------- /api/vm (НОВЫЙ endpoint) --------------------

            // 1) Список автоматов (номер + адрес)
            var machinesInfo = new[]
            {
    "SN-2025-0001\nМосква, ТЦ 'Сити', 1 этаж",
    "SN-2025-0002\nМосква, БЦ 'Орион', холл",
    "SN-2025-0003\nСанкт-Петербург, метро Площадь",
    "SN-2025-0004\nЗагреб, офисный центр A",
    "SN-2025-0005\nЗагреб, университет",
    "SN-2025-0006\nБерлин, вокзал Hbf",
    "SN-2025-0007\nРим, аэропорт T3",
    "SN-2025-0008\nМилан, ТЦ 'Centro'",
    "SN-2025-0009\nШанхай, кампус 1",
    "SN-2025-0010\nМосква, спортзал 'Fit'",
    "SN-2025-0011\nСПб, БЦ 'Нева'",
    "SN-2025-0012\nЗагреб, ТЦ 'Arena'",
    "SN-2025-0013\nБерлин, кампус Uni",
    "SN-2025-0014\nРим, музей",
    "SN-2025-0015\nШанхай, ТЦ 'Pudong'",
};

            // 2) Провайдеры (пути к файлам)
            var providers = new[]
            {
    "Images/t2.jpg",
    "Images/mts.jpg",
    "Images/megafon.jpg",
    "Images/beeline.jpg"
};

            // 7) Статусы
            var statuses = new[]
            {
    "Вышел из строя",
    "Работает",
    "На обслуживании"
};

            app.MapGet("/api/vm", () =>
            {
                // Берем 8 случайных автоматов без повторов
                var selectedInfo = machinesInfo
                    .OrderBy(_ => Random.Shared.Next())
                    .Take(10)
                    .ToArray();

                var result = selectedInfo.Select(info => new VendingMachineDto
                {
                    Info = info, // "Номер + адрес"
                    Provider = providers[Random.Shared.Next(providers.Length)],
                    NetworkLoad = Random.Shared.Next(1, 101), // 1..100
                    Money = MakeRandomMoney(100.00m, 50000.00m), // 100.00..50000.00
                    LastEvent = MakeRandomDateTimeInJan2026(),
                    Status = statuses[Random.Shared.Next(statuses.Length)]
                }).ToArray();

                return Results.Json(result);
            });

            app.Run();

        }


        public sealed class VendingMachineDto
        {
            [JsonPropertyName("infoVm")]
            public string Info { get; set; } = "";

            [JsonPropertyName("provider")]
            public string Provider { get; set; } = "";

            [JsonPropertyName("networkLoad")]
            public int NetworkLoad { get; set; }

            [JsonPropertyName("money")]
            public decimal Money { get; set; }

            [JsonPropertyName("lastEvent")]
            public DateTime LastEvent { get; set; }

            [JsonPropertyName("status")]
            public string Status { get; set; } = "";
        }

        static decimal MakeRandomMoney(decimal min, decimal max)
        {
            // Random.Shared.NextDouble() => [0..1)
            var value = min + (decimal)Random.Shared.NextDouble() * (max - min);
            return Math.Round(value, 2, MidpointRounding.AwayFromZero);
        }

        static DateTime MakeRandomDateTimeInJan2026()
        {
            int day = Random.Shared.Next(1, 32);     // 1..31
            int hour = Random.Shared.Next(0, 24);    // 0..23
            int minute = Random.Shared.Next(0, 60);  // 0..59
            int second = Random.Shared.Next(0, 60);  // 0..59

            return new DateTime(2026, 1, day, hour, minute, second, DateTimeKind.Local);
        }

    }
}
