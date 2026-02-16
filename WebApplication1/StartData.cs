using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using WebApplication1.Models;

public static class StartData
{
	public static void Initialize(AppDbContext context, IWebHostEnvironment env)
	{
		context.Database.EnsureCreated();

		if (context.ServiceTypes.Any() || context.Clients.Any() || context.Masters.Any())
			return;

		// === Типы услуг (6) ===
		var serviceTypes = new ServiceType[]
		{
			new ServiceType { Name = "Массаж" },
			new ServiceType { Name = "Парикмахерские услуги" },
			new ServiceType { Name = "Косметология" },
			new ServiceType { Name = "Маникюр и педикюр" },
			new ServiceType { Name = "Эпиляция" },
			new ServiceType { Name = "Визаж" }
		};

		context.ServiceTypes.AddRange(serviceTypes);
		context.SaveChanges();

		// === Клиенты (6) ===
		var clients = new[]
		{
			("client1", "+79001112233", "Иванова Анна Сергеевна"),
			("client2", "+79004445566", "Петров Дмитрий Александрович"),
			("client3", "+79007778899", "Сидорова Мария Игоревна"),
			("client4", "+79012223344", "Козлов Артём Владимирович"),
			("client5", "+79015556677", "Новикова Екатерина Павловна"),
			("client6", "+79018889900", "Морозов Игорь Станиславович")
		}.Select((x, i) => new Client
		{
			Login = x.Item1,
			PasswordHash = BCrypt.Net.BCrypt.HashPassword("password123"),
			Phone = x.Item2,
			FullName = x.Item3
		}).ToArray();

		context.Clients.AddRange(clients);
		context.SaveChanges();

		var firstNames = new[]
{
	"Анна", "Елена", "Мария", "Ольга", "Наталья", "Ирина", "Татьяна", "Светлана", "Юлия", "Ксения",
	"Дмитрий", "Алексей", "Сергей", "Андрей", "Иван", "Михаил", "Артём", "Павел", "Николай", "Владимир"
};

		var lastNamesFemale = new[]
		{
	"Иванова", "Смирнова", "Кузнецова", "Попова", "Васильева", "Петрова", "Соколова", "Михайлова", "Фёдорова", "Морозова",
	"Волкова", "Алексеева", "Лебедева", "Семёнова", "Ермакова", "Никитина", "Степанова", "Гордеева", "Осипова", "Белова"
};

		var lastNamesMale = new[]
		{
	"Иванов", "Смирнов", "Кузнецов", "Попов", "Васильев", "Петров", "Соколов", "Михайлов", "Фёдоров", "Морозов",
	"Волков", "Алексеев", "Лебедев", "Семёнов", "Ермаков", "Никитин", "Степанов", "Гордеев", "Осипов", "Белов"
};

		var regions = new[] { "Москва", "Санкт-Петербург", "Новосибирск", "Екатеринбург", "Казань", "Нижний Новгород", "Челябинск", "Самара", "Омск", "Ростов-на-Дону" };
		var specializations = new[]
		{
	"Лечебный массаж", "Мужские стрижки", "Уход за кожей", "Гель-лак", "Шугаринг", "Свадебный макияж",
	"Антицеллюлитный массаж", "Окрашивание волос", "Пилинги", "Аппаратный маникюр", "Восковая эпиляция", "Коррекция бровей"
};
		var educations = new[]
		{
	"Московская академия косметологии",
	"Санкт-Петербургская школа стиля",
	"Новосибирский институт красоты",
	"Казанский колледж сервиса",
	"Российская академия массажа",
	"Международная школа визажа"
};
		var experiences = new[] { "3 года", "5 лет", "7 лет", "10 лет", "2 года", "4 года", "6 лет", "8 лет" };

		var masters = new Master[30];
		var random = new Random(42); // фиксированный seed для воспроизводимости

		for (int i = 0; i < 30; i++)
		{
			bool isFemale = i % 2 == 0; // чередуем пол для разнообразия
			string firstName = firstNames[random.Next(firstNames.Length)];

			// Определяем, подходит ли имя по полу (упрощённо: женские имена — первые 10)
			if (Array.IndexOf(firstNames, firstName) < 10)
				isFemale = true;
			else
				isFemale = false;

			string lastName = isFemale
				? lastNamesFemale[random.Next(lastNamesFemale.Length)]
				: lastNamesMale[random.Next(lastNamesMale.Length)];

			string fullName = $"{firstName} {lastName}";

			int regionIndex = i % regions.Length;
			int specIndex = i % specializations.Length;
			int eduIndex = i % educations.Length;
			int expIndex = i % experiences.Length;

			masters[i] = new Master
			{
				Login = $"master{i + 1}",
				PasswordHash = BCrypt.Net.BCrypt.HashPassword($"pass{i + 1}"),
				FullName = fullName,
				Phone = $"+7910{i:D7}",
				Region = regions[regionIndex],
				Rating = Math.Round(4.0m + (decimal)random.NextDouble() * 1.0m, 1),
				Specialization = specializations[specIndex],
				Education = educations[eduIndex],
				Experience = experiences[expIndex],
				Description = $"Профессиональный мастер с опытом {experiences[expIndex].ToLower()}. Специализация: {specializations[specIndex].ToLower()}."
			};
		}

		context.Masters.AddRange(masters);
		context.SaveChanges();


		// === Услуги мастеров (минимум 6 на мастера → 180+) ===
		var masterServices = new List<MasterService>();
		var serviceNames = new Dictionary<int, string[]>
		{
			[0] = new[] { "Расслабляющий массаж спины", "Антицеллюлитный массаж", "Лимфодренаж", "Массаж головы", "Тайский массаж", "Спортивный массаж", "Массаж стоп" },
			[1] = new[] { "Мужская стрижка", "Женская стрижка", "Окрашивание", "Мелирование", "Укладка", "Кератиновое выпрямление", "Борода и усы" },
			[2] = new[] { "Чистка лица", "Пилинг", "Мезотерапия", "RF-лифтинг", "Биоревитализация", "Уход за кожей", "Акне-терапия" },
			[3] = new[] { "Маникюр", "Педикюр", "Гель-лак", "Наращивание", "SPA-уход", "Дизайн ногтей", "Аппаратный маникюр" },
			[4] = new[] { "Шугаринг", "Восковая эпиляция", "Электроэпиляция", "Лазерная эпиляция", "Бикини-зона", "Подмышки", "Ноги полностью" },
			[5] = new[] { "Свадебный макияж", "Вечерний макияж", "Коррекция бровей", "Перманентный макияж", "Макияж для фотосессии", "Контуринг", "Макияж с нуля" }
		};

		var costs = new[] { 800m, 1200m, 1500m, 1800m, 2200m, 2500m, 3000m, 3500m, 4000m, 4500m };
		var durations = new[] { 30, 45, 60, 75, 90, 120 };

		foreach (var master in masters)
		{
			int baseTypeIndex = master.Id % 6;
			for (int j = 0; j < 7; j++) // 7 услуг на мастера
			{
				int nameIndex = j % serviceNames[baseTypeIndex].Length;
				int costIndex = (master.Id + j) % costs.Length;
				int durIndex = (master.Id + j) % durations.Length;

				masterServices.Add(new MasterService
				{
					MasterId = master.Id,
					ServiceTypeId = serviceTypes[baseTypeIndex].Id,
					Name = serviceNames[baseTypeIndex][nameIndex],
					Description = $"Профессиональная услуга от мастера {master.FullName}.",
					Cost = costs[costIndex],
					DurationMinutes = durations[durIndex]
				});
			}
		}

		context.MasterServices.AddRange(masterServices);
		context.SaveChanges();

		// === Бронирования (2–8 на клиента → всего 30) ===
		var bookings = new List<Booking>();
		var statuses = new[] { "pending", "confirmed", "completed", "cancelled" };

		foreach (var client in clients)
		{
			int bookingCount = random.Next(2, 9); // от 2 до 8
			for (int i = 0; i < bookingCount; i++)
			{
				var service = masterServices[random.Next(masterServices.Count)];
				string status = statuses[random.Next(statuses.Length)];
				DateTime createdAt = DateTime.UtcNow.AddDays(-random.Next(0, 30));

				bookings.Add(new Booking
				{
					ClientId = client.Id,
					MasterServiceId = service.Id,
					Status = status,
					CreatedAt = createdAt
				});
			}
		}

		context.Bookings.AddRange(bookings);
		context.SaveChanges();

		// === Отзывы (50) — только для completed бронирований ===
		var completedBookings = bookings.Where(b => b.Status == "completed").Take(50).ToList();
		if (completedBookings.Count < 50)
		{
			// Если не хватает completed — создадим недостающие
			var missing = 50 - completedBookings.Count;
			var candidates = bookings.Where(b => b.Status != "completed").Take(missing).ToList();
			foreach (var b in candidates)
			{
				b.Status = "completed";
				completedBookings.Add(b);
			}
			context.SaveChanges();
		}

		var reviews = new List<Review>();
		var comments = new[]
		{
			"Отлично! Очень рекомендую.",
			"Профессионально и аккуратно.",
			"Понравилось всё, обязательно вернусь!",
			"Мастер внимательный и опытный.",
			"Цена соответствует качеству.",
			"Немного задержались, но результат того стоил.",
			"Быстро и качественно.",
			"Уютная атмосфера и приятный сервис.",
			"Спасибо за заботу и внимание!",
			"Лучший мастер в городе!"
		};

		for (int i = 0; i < 50; i++)
		{
			var booking = completedBookings[i % completedBookings.Count];
			var service = masterServices.First(ms => ms.Id == booking.MasterServiceId);
			int rating = random.Next(4, 6); // 4 или 5
			string comment = comments[random.Next(comments.Length)];

			reviews.Add(new Review
			{
				ClientId = booking.ClientId,
				MasterId = service.MasterId,
				MasterServiceId = service.Id,
				Date = booking.CreatedAt.AddDays(1), // отзыв после брони
				Comment = comment,
				Rating = rating
			});
		}

		context.Reviews.AddRange(reviews);
		context.SaveChanges();
	}
}