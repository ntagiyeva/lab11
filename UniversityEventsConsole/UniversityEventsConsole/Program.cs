using System.Globalization;
using System.Text;
using UniversityEventsConsole;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

var logger = new FileLogger("events-log.txt");
var manager = new EventManager(logger);

bool isRunning = true;

while (isRunning)
{
    Console.WriteLine("\n=== Universitet Tədbirlərinin İdarə Edilməsi ===");
    Console.WriteLine("1. Yeni tədbir əlavə et");
    Console.WriteLine("2. Bütün tədbirləri göstər");
    Console.WriteLine("3. ID-yə görə tədbir tap");
    Console.WriteLine("4. Çıxış");
    Console.Write("Seçiminiz (1-4): ");

    string choice = Console.ReadLine()?.Trim() ?? string.Empty;

    switch (choice)
    {
        case "1":
            AddEventMenu(manager, logger);
            break;
        case "2":
            ListEventsMenu(manager, logger);
            break;
        case "3":
            FindEventMenu(manager, logger);
            break;
        case "4":
            isRunning = false;
            Console.WriteLine("Proqramdan çıxılır...");
            break;
        default:
            Console.WriteLine("Yanlış seçim! Zəhmət olmasa 1 ilə 4 arasında rəqəm daxil edin.");
            break;
    }
}

static void AddEventMenu(EventManager manager, FileLogger logger)
{
    try
    {
        Console.Write("Tədbirin adı: ");
        string name = Console.ReadLine() ?? string.Empty;

        Console.Write("Tədbirin tarixi (məsələn: 2026-12-20): ");
        string dateInput = Console.ReadLine() ?? string.Empty;

        string[] formats = { "yyyy-MM-dd", "dd.MM.yyyy", "dd/MM/yyyy" };
        bool isValidDate = DateTime.TryParseExact(
            dateInput.Trim(),
            formats,
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out DateTime eventDate);

        if (!isValidDate)
        {
            throw new InvalidEventException("Tarix formatı yanlışdır (nümunə: 2026-12-20).");
        }

        Console.Write("Maksimum iştirakçı sayı: ");
        string participantsInput = Console.ReadLine() ?? string.Empty;

        if (!int.TryParse(participantsInput.Trim(), out int maxParticipants))
        {
            throw new InvalidEventException("İştirakçı sayı tam ədəd olmalıdır.");
        }

        Event created = manager.AddEvent(name, eventDate, maxParticipants);
        Console.WriteLine($"Uğurlu! Tədbir əlavə olundu -> {created}");
    }
    catch (InvalidEventException ex)
    {
        Console.WriteLine($"Xəta: {ex.Message}");
        logger.LogError("Add Event", ex.Message);
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Gözlənilməz xəta baş verdi: {ex.Message}");
        logger.LogError("Add Event", ex.Message);
    }
    finally
    {
        Console.WriteLine("--- Tədbir əlavəetmə əməliyyatı başa çatdı ---");
    }
}

static void ListEventsMenu(EventManager manager, FileLogger logger)
{
    try
    {
        List<Event> events = manager.GetAllEvents();

        if (events.Count == 0)
        {
            Console.WriteLine("Hazırda qeydiyyatda olan tədbir yoxdur.");
            return;
        }

        Console.WriteLine("\n--- Tədbirlərin Siyahısı ---");
        foreach (Event ev in events)
        {
            Console.WriteLine(ev);
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Xəta: {ex.Message}");
        logger.LogError("List Events", ex.Message);
    }
    finally
    {
        Console.WriteLine("--- Siyahı əməliyyatı başa çatdı ---");
    }
}

static void FindEventMenu(EventManager manager, FileLogger logger)
{
    try
    {
        Console.Write("Axtarılan tədbirin ID-si: ");
        string input = Console.ReadLine() ?? string.Empty;

        // Rəqəm daxil edilmədikdə FormatException yaranır
        int id = int.Parse(input.Trim());

        Event found = manager.FindEventById(id);
        Console.WriteLine($"Tapılan tədbir -> {found}");
    }
    catch (FormatException)
    {
        Console.WriteLine("Xəta: ID yalnız rəqəm olmalıdır!");
        logger.LogError("Find Event", "Invalid ID format");
    }
    catch (KeyNotFoundException ex)
    {
        Console.WriteLine("Xəta: Tədbir tapılmadı.");
        logger.LogError("Find Event", ex.Message);
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Gözlənilməz xəta: {ex.Message}");
        logger.LogError("Find Event", ex.Message);
    }
    finally
    {
        Console.WriteLine("--- Axtarış əməliyyatı başa çatdı ---");
    }
}
