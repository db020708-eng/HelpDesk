using HelpDesk.Models;
using HelpDesk.Services;

namespace HelpDesk.UI;

public class ConsoleMenu
{
    private readonly HelpDeskService _service;

    public ConsoleMenu(HelpDeskService service)
    {
        _service = service;
    }

    public void Run()
    {
        while (true)
        {
            PrintMenu();
            Console.Write("Выберите пункт: ");
            var choice = Console.ReadLine()?.Trim();

            Console.WriteLine();
            switch (choice)
            {
                case "1": CreateTicket(); break;
                case "2": PrintTickets(_service.Tickets); break;
                case "3": UpdateTicket(); break;
                case "4": CloseTicket(); break;
                case "5": FindTicketById(); break;
                case "6": AddExecutor(); break;
                case "7": PrintExecutors(); break;
                case "8": AssignExecutor(); break;
                case "9": ReassignExecutor(); break;
                case "10": ShowExecutorTickets(); break;
                case "11": SetPriority("Задание приоритета"); break;
                case "12": SetPriority("Изменение приоритета"); break;
                case "13": PrintTickets(_service.GetTicketsSortedByPriority()); break;
                case "14": FilterOpenByPriority(); break;
                case "15": PrintTickets(_service.GetUrgentTickets()); break;
                case "16": AddComment(); break;
                case "17": ShowComments(); break;
                case "18": SetDueDate("Задание срока выполнения"); break;
                case "19": SetDueDate("Изменение срока выполнения"); break;
                case "20": PrintTickets(_service.GetOverdueOpenTickets()); break;
                case "21": ShowCountsByStatus(); break;
                case "22": ShowClosedByExecutors(); break;
                case "23": ShowTicketsByPeriod(); break;
                case "24": SaveData(); break;
                case "25": LoadData(); break;
                case "0":
                    SaveData();
                    return;
                default:
                    Console.WriteLine("Неверный пункт меню.");
                    break;
            }
            Console.WriteLine();
        }
    }

    private static void PrintMenu()
    {
        Console.WriteLine("=== HelpDesk: Учёт заявок ===");
        Console.WriteLine("1.  Создать заявку");
        Console.WriteLine("2.  Показать все заявки");
        Console.WriteLine("3.  Изменить содержимое заявки");
        Console.WriteLine("4.  Закрыть заявку");
        Console.WriteLine("5.  Найти заявку по ID");
        Console.WriteLine("6.  Добавить исполнителя");
        Console.WriteLine("7.  Показать исполнителей");
        Console.WriteLine("8.  Назначить исполнителя на заявку");
        Console.WriteLine("9.  Переназначить исполнителя");
        Console.WriteLine("10. Показать заявки исполнителя");
        Console.WriteLine("11. Задать приоритет заявки");
        Console.WriteLine("12. Изменить приоритет заявки");
        Console.WriteLine("13. Отсортировать заявки по приоритету");
        Console.WriteLine("14. Фильтровать открытые по приоритету");
        Console.WriteLine("15. Показать срочные заявки");
        Console.WriteLine("16. Добавить комментарий к заявке");
        Console.WriteLine("17. Показать комментарии заявки");
        Console.WriteLine("18. Задать срок выполнения");
        Console.WriteLine("19. Изменить срок выполнения");
        Console.WriteLine("20. Показать просроченные открытые заявки");
        Console.WriteLine("21. Отчёт: число заявок по статусам");
        Console.WriteLine("22. Отчёт: закрытые заявки по исполнителям");
        Console.WriteLine("23. Отчёт: заявки за период");
        Console.WriteLine("24. Сохранить данные в JSON");
        Console.WriteLine("25. Загрузить данные из JSON");
        Console.WriteLine("0.  Сохранить и выйти");
    }

    private void CreateTicket()
    {
        var title = ReadNonEmptyString("Тема: ");
        var description = ReadNonEmptyString("Описание: ");
        var priority = ReadPriority();
        var ticket = _service.CreateTicket(title, description, priority);
        Console.WriteLine($"Создана заявка #{ticket.Id}.");
    }

    private void UpdateTicket()
    {
        var id = ReadInt("ID заявки: ");
        if (_service.FindTicketById(id) is null)
        {
            Console.WriteLine("Заявка с таким ID не найдена.");
            return;
        }

        var title = ReadNonEmptyString("Новая тема: ");
        var description = ReadNonEmptyString("Новое описание: ");
        Console.WriteLine(_service.UpdateTicketContent(id, title, description)
            ? $"Заявка #{id} обновлена."
            : "Заявка с таким ID не найдена.");
    }

    private void CloseTicket()
    {
        var id = ReadInt("ID заявки: ");
        var (_, message) = _service.CloseTicket(id);
        Console.WriteLine(message);
    }

    private void FindTicketById()
    {
        var id = ReadInt("ID заявки: ");
        var ticket = _service.FindTicketById(id);
        if (ticket is null)
        {
            Console.WriteLine("Заявка с таким ID не найдена.");
            return;
        }
        PrintTicketDetails(ticket);
    }

    private void AddExecutor()
    {
        var name = ReadNonEmptyString("Имя исполнителя: ");
        var role = ReadNonEmptyString("Должность/роль: ");
        var executor = _service.AddExecutor(name, role);
        Console.WriteLine($"Добавлен исполнитель #{executor.Id}: {executor.Name}.");
    }

    private void PrintExecutors()
    {
        if (_service.Executors.Count == 0)
        {
            Console.WriteLine("Список исполнителей пуст.");
            return;
        }

        foreach (var e in _service.Executors)
            Console.WriteLine($"ID: {e.Id} | {e.Name} | {e.Role}");
    }

    private void AssignExecutor()
    {
        var ticketId = ReadInt("ID заявки: ");
        var executorId = ReadInt("ID исполнителя: ");
        var (_, message) = _service.AssignExecutor(ticketId, executorId);
        Console.WriteLine(message);
    }

    private void ReassignExecutor()
    {
        var ticketId = ReadInt("ID заявки: ");
        var executorId = ReadInt("Новый ID исполнителя: ");
        var (_, message) = _service.ReassignExecutor(ticketId, executorId);
        Console.WriteLine(message);
    }

    private void ShowExecutorTickets()
    {
        var executorId = ReadInt("ID исполнителя: ");
        var (success, items) = _service.GetTicketsByExecutor(executorId);
        if (!success)
        {
            Console.WriteLine("Исполнитель с таким ID не найден.");
            return;
        }
        PrintTickets(items);
    }

    private void SetPriority(string header)
    {
        Console.WriteLine(header);
        var ticketId = ReadInt("ID заявки: ");
        if (_service.FindTicketById(ticketId) is null)
        {
            Console.WriteLine("Заявка с таким ID не найдена.");
            return;
        }

        var priority = ReadPriority();
        _service.SetPriority(ticketId, priority);
        Console.WriteLine($"Для заявки #{ticketId} установлен приоритет: {FormatPriority(priority)}.");
    }

    private void FilterOpenByPriority()
    {
        var priority = ReadPriority();
        PrintTickets(_service.GetOpenTicketsByPriority(priority));
    }

    private void AddComment()
    {
        var ticketId = ReadInt("ID заявки: ");
        if (_service.FindTicketById(ticketId) is null)
        {
            Console.WriteLine("Заявка с таким ID не найдена.");
            return;
        }

        var text = ReadNonEmptyString("Текст комментария: ");
        _service.AddComment(ticketId, text);
        Console.WriteLine("Комментарий добавлен.");
    }

    private void ShowComments()
    {
        var ticketId = ReadInt("ID заявки: ");
        var ticket = _service.FindTicketById(ticketId);
        if (ticket is null)
        {
            Console.WriteLine("Заявка с таким ID не найдена.");
            return;
        }

        if (ticket.Comments.Count == 0)
        {
            Console.WriteLine("Комментариев нет.");
            return;
        }

        foreach (var c in ticket.Comments)
            Console.WriteLine($"[{c.CreatedAt:dd.MM.yyyy HH:mm}] {c.Text}");
    }

    private void SetDueDate(string header)
    {
        Console.WriteLine(header);
        var ticketId = ReadInt("ID заявки: ");
        if (_service.FindTicketById(ticketId) is null)
        {
            Console.WriteLine("Заявка с таким ID не найдена.");
            return;
        }

        var dueDate = ReadDate("Срок (дд.мм.гггг или гггг-мм-дд): ");
        _service.SetDueDate(ticketId, dueDate);
        Console.WriteLine($"Для заявки #{ticketId} установлен срок: {dueDate:dd.MM.yyyy}.");
    }

    private void ShowCountsByStatus()
    {
        var (openCount, closedCount) = _service.GetCountsByStatus();
        Console.WriteLine($"Открытые: {openCount}");
        Console.WriteLine($"Закрытые: {closedCount}");
        Console.WriteLine($"Всего: {openCount + closedCount}");
    }

    private void ShowClosedByExecutors()
    {
        var stats = _service.GetClosedCountByExecutors();
        if (stats.Count == 0)
        {
            Console.WriteLine("Исполнителей нет.");
            return;
        }

        foreach (var (executor, count) in stats)
            Console.WriteLine($"{executor.Name} (ID {executor.Id}): {count}");
    }

    private void ShowTicketsByPeriod()
    {
        var from = ReadDate("Дата начала (дд.мм.гггг или гггг-мм-дд): ");
        var to = ReadDate("Дата окончания (дд.мм.гггг или гггг-мм-дд): ");
        if (to.Date < from.Date)
        {
            Console.WriteLine("Дата окончания не может быть раньше даты начала.");
            return;
        }

        PrintTickets(_service.GetTicketsByPeriod(from, to));
    }

    private void SaveData()
    {
        var (_, message) = _service.SaveData();
        Console.WriteLine(message);
    }

    private void LoadData()
    {
        var (_, message) = _service.LoadData();
        Console.WriteLine(message);
    }

    private void PrintTickets(List<Ticket> tickets)
    {
        if (tickets.Count == 0)
        {
            Console.WriteLine("Заявки не найдены.");
            return;
        }

        foreach (var t in tickets)
            PrintTicketDetails(t);
    }

    private void PrintTicketDetails(Ticket t)
    {
        var executor = t.ExecutorId.HasValue ? _service.FindExecutorById(t.ExecutorId.Value) : null;
        var executorText = executor is not null ? $"{executor.Name} (ID {executor.Id})" : "не назначен";
        var dueText = t.DueDate.HasValue ? t.DueDate.Value.ToString("dd.MM.yyyy") : "не задан";
        Console.WriteLine($"ID: {t.Id} | {t.Title} | Статус: {FormatStatus(t.Status)} | Приоритет: {FormatPriority(t.Priority)}");
        Console.WriteLine($"  Описание: {t.Description}");
        Console.WriteLine($"  Исполнитель: {executorText} | Создана: {t.CreatedAt:dd.MM.yyyy HH:mm} | Срок: {dueText} | Комментариев: {t.Comments.Count}");
    }

    private static int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            var input = Console.ReadLine();
            if (int.TryParse(input, out var value))
                return value;

            Console.WriteLine("Введите корректное целое число.");
        }
    }

    private static string ReadNonEmptyString(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            var input = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input))
                return input.Trim();

            Console.WriteLine("Поле не может быть пустым.");
        }
    }

    private static DateTime ReadDate(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            var input = Console.ReadLine();
            if (DateTime.TryParse(input, out var date))
                return date.Date;

            Console.WriteLine("Введите корректную дату.");
        }
    }

    private static TicketPriority ReadPriority()
    {
        while (true)
        {
            Console.Write("Приоритет (1 - Низкий, 2 - Средний, 3 - Высокий, 4 - Критический): ");
            var input = Console.ReadLine();
            if (int.TryParse(input, out var value) && Enum.IsDefined(typeof(TicketPriority), value))
                return (TicketPriority)value;

            Console.WriteLine("Введите число от 1 до 4.");
        }
    }

    private static string FormatStatus(TicketStatus status) => status switch
    {
        TicketStatus.Open => "Открыта",
        TicketStatus.Closed => "Закрыта",
        _ => status.ToString()
    };

    private static string FormatPriority(TicketPriority priority) => priority switch
    {
        TicketPriority.Low => "Низкий",
        TicketPriority.Medium => "Средний",
        TicketPriority.High => "Высокий",
        TicketPriority.Critical => "Критический",
        _ => priority.ToString()
    };
}
