namespace UniversityEventsConsole;

public class Event
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime EventDate { get; set; }
    public int MaxParticipants { get; set; }

    public override string ToString()
    {
        return $"ID: {Id} | Ad: {Name} | Tarix: {EventDate:yyyy-MM-dd} | Maks. İştirakçı: {MaxParticipants}";
    }
}
