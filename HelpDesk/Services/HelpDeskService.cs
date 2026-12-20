using HelpDesk.Models;

namespace HelpDesk.Services;

public class HelpDeskService
{
    private readonly JsonStorage _storage;
    private int _nextTicketId = 1;
    private int _nextExecutorId = 1;

    public List<Ticket> Tickets { get; private set; } = new();
    public List<Executor> Executors { get; private set; } = new();

    public HelpDeskService(JsonStorage storage)
    {
        _storage = storage;
    }

    public Ticket CreateTicket(string title, string description, TicketPriority priority = TicketPriority.Medium)
    {
        var ticket = new Ticket
        {
            Id = _nextTicketId++,
            Title = title.Trim(),
            Description = description.Trim(),
            Priority = priority,
            Status = TicketStatus.Open,
            CreatedAt = DateTime.Now
        };
        Tickets.Add(ticket);
        return ticket;
    }

    public Ticket? FindTicketById(int id) => Tickets.FirstOrDefault(t => t.Id == id);

    public bool UpdateTicketContent(int id, string newTitle, string newDescription)
    {
        var ticket = FindTicketById(id);
        if (ticket is null)
            return false;

        ticket.Title = newTitle.Trim();
        ticket.Description = newDescription.Trim();
        return true;
    }

    public (bool Success, string Message) CloseTicket(int id)
    {
        var ticket = FindTicketById(id);
        if (ticket is null)
            return (false, "Заявка с таким ID не найдена.");

        if (ticket.Status == TicketStatus.Closed)
            return (false, "Заявка уже закрыта.");

        ticket.Status = TicketStatus.Closed;
        ticket.ClosedAt = DateTime.Now;
        return (true, $"Заявка #{id} закрыта.");
    }

    public Executor AddExecutor(string name, string role)
    {
        var executor = new Executor
        {
            Id = _nextExecutorId++,
            Name = name.Trim(),
            Role = role.Trim()
        };
        Executors.Add(executor);
        return executor;
    }

    public Executor? FindExecutorById(int id) => Executors.FirstOrDefault(e => e.Id == id);

    public (bool Success, string Message) AssignExecutor(int ticketId, int executorId)
    {
        var ticket = FindTicketById(ticketId);
        if (ticket is null)
            return (false, "Заявка с таким ID не найдена.");

        var executor = FindExecutorById(executorId);
        if (executor is null)
            return (false, "Исполнитель с таким ID не найден.");

        if (ticket.ExecutorId.HasValue)
            return (false, "На заявку уже назначен исполнитель. Используйте переназначение.");

        ticket.ExecutorId = executor.Id;
        return (true, $"Исполнитель {executor.Name} назначен на заявку #{ticketId}.");
    }

    public (bool Success, string Message) ReassignExecutor(int ticketId, int newExecutorId)
    {
        var ticket = FindTicketById(ticketId);
        if (ticket is null)
            return (false, "Заявка с таким ID не найдена.");

        var executor = FindExecutorById(newExecutorId);
        if (executor is null)
            return (false, "Исполнитель с таким ID не найден.");

        ticket.ExecutorId = executor.Id;
        return (true, $"Заявка #{ticketId} переназначена на {executor.Name}.");
    }

    public (bool Success, List<Ticket> Items) GetTicketsByExecutor(int executorId)
    {
        if (FindExecutorById(executorId) is null)
            return (false, new List<Ticket>());

        return (true, Tickets.Where(t => t.ExecutorId == executorId).ToList());
    }

    public bool SetPriority(int ticketId, TicketPriority priority)
    {
        var ticket = FindTicketById(ticketId);
        if (ticket is null)
            return false;

        ticket.Priority = priority;
        return true;
    }

    public List<Ticket> GetTicketsSortedByPriority()
    {
        return Tickets
            .OrderByDescending(t => t.Priority)
            .ThenBy(t => t.Id)
            .ToList();
    }

    public List<Ticket> GetOpenTicketsByPriority(TicketPriority priority)
    {
        return Tickets
            .Where(t => t.Status == TicketStatus.Open && t.Priority == priority)
            .OrderBy(t => t.Id)
            .ToList();
    }

    public List<Ticket> GetUrgentTickets()
    {
        return Tickets
            .Where(t => t.Status == TicketStatus.Open && t.Priority >= TicketPriority.High)
            .OrderByDescending(t => t.Priority)
            .ThenBy(t => t.Id)
            .ToList();
    }

    public bool AddComment(int ticketId, string text)
    {
        var ticket = FindTicketById(ticketId);
        if (ticket is null)
            return false;

        ticket.Comments.Add(new Comment
        {
            Text = text.Trim(),
            CreatedAt = DateTime.Now
        });
        return true;
    }

    public bool SetDueDate(int ticketId, DateTime dueDate)
    {
        var ticket = FindTicketById(ticketId);
        if (ticket is null)
            return false;

        ticket.DueDate = dueDate.Date;
        return true;
    }

    public List<Ticket> GetOverdueOpenTickets()
    {
        var today = DateTime.Today;
        return Tickets
            .Where(t => t.Status == TicketStatus.Open && t.DueDate.HasValue && t.DueDate.Value.Date < today)
            .OrderBy(t => t.DueDate)
            .ToList();
    }

    public (int OpenCount, int ClosedCount) GetCountsByStatus()
    {
        var openCount = Tickets.Count(t => t.Status == TicketStatus.Open);
        var closedCount = Tickets.Count(t => t.Status == TicketStatus.Closed);
        return (openCount, closedCount);
    }

    public List<(Executor Executor, int ClosedCount)> GetClosedCountByExecutors()
    {
        return Executors
            .Select(e => (e, Tickets.Count(t => t.ExecutorId == e.Id && t.Status == TicketStatus.Closed)))
            .ToList();
    }

    public List<Ticket> GetTicketsByPeriod(DateTime from, DateTime to)
    {
        var start = from.Date;
        var end = to.Date;
        return Tickets
            .Where(t => t.CreatedAt.Date >= start && t.CreatedAt.Date <= end)
            .OrderBy(t => t.CreatedAt)
            .ToList();
    }

    public (bool Success, string Message) SaveData()
    {
        try
        {
            var data = new HelpDeskData
            {
                Tickets = Tickets,
                Executors = Executors
            };
            _storage.Save(data);
            return (true, $"Данные сохранены в {_storage.FilePath}");
        }
        catch (Exception ex)
        {
            return (false, $"Ошибка сохранения: {ex.Message}");
        }
    }

    public (bool Success, string Message) LoadData()
    {
        try
        {
            var data = _storage.Load();
            Tickets = data.Tickets ?? new List<Ticket>();
            Executors = data.Executors ?? new List<Executor>();

            var validExecutorIds = Executors.Select(e => e.Id).ToHashSet();
            foreach (var ticket in Tickets)
            {
                if (ticket.ExecutorId.HasValue && !validExecutorIds.Contains(ticket.ExecutorId.Value))
                    ticket.ExecutorId = null;

                ticket.Comments ??= new List<Comment>();
            }

            _nextTicketId = Tickets.Count > 0 ? Tickets.Max(t => t.Id) + 1 : 1;
            _nextExecutorId = Executors.Count > 0 ? Executors.Max(e => e.Id) + 1 : 1;

            return (true, $"Загружено заявок: {Tickets.Count}, исполнителей: {Executors.Count}.");
        }
        catch (Exception ex)
        {
            return (false, $"Ошибка загрузки данных: {ex.Message}");
        }
    }
}
