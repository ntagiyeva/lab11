namespace UniversityEventsConsole;

public class EventManager
{
    private readonly List<Event> _events = new();
    private readonly FileLogger _logger;
    private int _nextId = 1;

    public EventManager(FileLogger logger)
    {
        _logger = logger;
    }

    public Event AddEvent(string name, DateTime eventDate, int maxParticipants)
    {
        ValidateEvent(name, eventDate, maxParticipants);

        var newEvent = new Event
        {
            Id = _nextId++,
            Name = name.Trim(),
            EventDate = eventDate,
            MaxParticipants = maxParticipants
        };

        _events.Add(newEvent);
        _logger.LogSuccess("Add Event");
        return newEvent;
    }

    public List<Event> GetAllEvents()
    {
        _logger.LogSuccess("List Events");
        return _events;
    }

    public Event FindEventById(int id)
    {
        Event? found = _events.FirstOrDefault(e => e.Id == id);
        if (found == null)
        {
            throw new KeyNotFoundException("Event not found");
        }

        _logger.LogSuccess("Find Event");
        return found;
    }

    private static void ValidateEvent(string name, DateTime eventDate, int maxParticipants)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new InvalidEventException("Tədbirin adı boş ola bilməz.");
        }

        if (maxParticipants <= 0)
        {
            throw new InvalidEventException("Maksimum iştirakçı sayı 0-dan böyük olmalıdır.");
        }

        if (eventDate.Date < DateTime.Today)
        {
            throw new InvalidEventException("Tədbirin tarixi keçmiş tarix ola bilməz.");
        }
    }
}
