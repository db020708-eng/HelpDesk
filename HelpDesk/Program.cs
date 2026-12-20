using System.Text;
using HelpDesk.Services;
using HelpDesk.UI;

namespace HelpDesk;

internal class Program
{
    static void Main(string[] args)
    {
        Console.InputEncoding = Encoding.UTF8;
        Console.OutputEncoding = Encoding.UTF8;

        var dataPath = Path.Combine(AppContext.BaseDirectory, "helpdesk_data.json");
        var storage = new JsonStorage(dataPath);
        var service = new HelpDeskService(storage);

        var (_, loadMessage) = service.LoadData();
        Console.WriteLine(loadMessage);
        Console.WriteLine();

        var menu = new ConsoleMenu(service);
        menu.Run();
    }
}
