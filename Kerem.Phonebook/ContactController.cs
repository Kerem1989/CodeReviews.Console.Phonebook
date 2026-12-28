using Spectre.Console;

namespace Kerem.Phonebook;

public class ContactController
{
    private readonly ContactContext Context;

    public ContactController(ContactContext context)
    {
        Context = context;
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
        Context.Contacts.Add(contact);
        Context.SaveChanges();
    }

    public void RemoveContact(Contact contact)
    {
        Context.Contacts.Remove(contact);
        Context.SaveChanges();
    }

    public void UpdateContact(Contact contact)
    {
        Context.Update(contact);
        Context.SaveChanges();
    }

    public Contact GetContactById(int id)
    {
        var contact = Context.Contacts.FirstOrDefault(c => c.Id == id);
        return contact;
    }

    public List<Contact> GetContacts()
    {
        var contacts = Context.Contacts.ToList();
        return contacts;
    }

    public static void ShowContact(Contact contact)
    {
        var panel = new Panel(
            $"Id: {contact.Id} " +
            $"Name: {contact.Name} " +
            $"Email: {contact.Email} " +
            $"Phone Number: {contact.Phone}");
        panel.Header = new PanelHeader("Contact Info");
        panel.Padding = new Padding(2, 2, 2, 2);
        AnsiConsole.Write(panel);
        Console.WriteLine("Please press any key to continue...");
        Console.ReadLine();
        Console.Clear();
    }
}