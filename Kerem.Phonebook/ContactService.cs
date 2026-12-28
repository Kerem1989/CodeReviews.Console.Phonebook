using Spectre.Console;

namespace Kerem.Phonebook;

public class ContactService
{
    private readonly ContactController _controller;

    public ContactService(ContactController controller)
    {
        _controller = controller;
    }

    public void UpdateContact()
    {
        var contact = GetContactOptionInput();
        var name = AnsiConsole.Ask<string>("New name?");
        contact.Name = name;
        var email = AnsiConsole.Ask<string>("New email?");
        contact.Email = email;
        var phone = AnsiConsole.Ask<string>("New phone number?");
        contact.Phone = phone;
        _controller.UpdateContact(contact);
    }

    public void DeleteContact()
    {
        var contact = GetContactOptionInput();
        _controller.RemoveContact(contact);
    }
    public Contact GetContactOptionInput()
    {
        var contacts = _controller.GetContacts();
        var contractArray = contacts.Select(c => c.Name).ToArray();
        var option = AnsiConsole.Prompt(new SelectionPrompt<string>()
            .Title("Choose Contact")
            .AddChoices(contractArray));
        var id = contacts.Single(c => c.Name == option).Id;
        var contact = _controller.GetContactById(id);
        return contact;
    }
}