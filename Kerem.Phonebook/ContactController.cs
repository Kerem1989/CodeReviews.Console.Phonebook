using Spectre.Console;
using SQLitePCL;

namespace Kerem.Phonebook;

public class ContactController
{
    public readonly ContactContext _context;

    public ContactController(ContactContext context)
    {
        _context = context;
    }
    public void AddContact()
    {
        Contact contact = new Contact();
        var name = AnsiConsole.Ask<string>("What is your name?");
        contact.Name = name;
        var email = AnsiConsole.Ask<string>("What is your email?");
        contact.Email = email;
        var phone = AnsiConsole.Ask<string>("What is your phone number?");
        contact.Phone = phone;
        _context.Contacts.Add(contact);
        _context.SaveChanges();
    }

    public static void RemoveContact()
    {
        throw new NotImplementedException();
    }

    public static void UpdateContact()
    {
        throw new NotImplementedException();
    }

    public static void GetContactById()
    {
        throw new NotImplementedException();
    }

    public static void GetContacts()
    {
        throw new NotImplementedException();
    }
}