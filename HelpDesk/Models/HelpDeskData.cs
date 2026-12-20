namespace HelpDesk.Models;

public class HelpDeskData
{
    public List<Ticket> Tickets { get; set; } = new();
    public List<Executor> Executors { get; set; } = new();
}
