using Spectre.Console;

namespace Kerem.Phonebook;

public static class UserInterface
{
    static internal void ShowProductTable(List<Contact> contacts)
    {
        var table = new Table();
        table.AddColumn(new TableColumn("Id"));
        table.AddColumn(new TableColumn("Name"));
        table.AddColumn(new TableColumn("Email"));
        table.AddColumn(new TableColumn("Phone"));

        foreach (var contact in contacts)
        {
            table.AddRow(contact.Id.ToString(), contact.Name, contact.Email, contact.Phone);
        }
        
        AnsiConsole.Write(table);
        Console.WriteLine("Please press any key to continue...");
        Console.ReadLine();
        Console.Clear();
    }
}