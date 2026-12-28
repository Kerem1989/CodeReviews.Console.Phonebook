using Kerem.Phonebook;
using Spectre.Console;

ContactContext context = new ContactContext();
ContactController controller = new ContactController(context);
ContactService contactService = new ContactService(controller);
var option = AnsiConsole.Prompt(new SelectionPrompt<MenuOptions>().Title("What would you like to do?")
    .AddChoices(MenuOptions.AddContact, MenuOptions.RemoveContact, MenuOptions.UpdateContact, MenuOptions.ViewContact,
        MenuOptions.ViewAllContacts, MenuOptions.Quit));

var isAppRunning = true;

while (isAppRunning)
{
    switch (option)
    {
        case MenuOptions.AddContact:
            controller.AddContact();
            break;
        case MenuOptions.RemoveContact:
            contactService.DeleteContact();
            break;
        case MenuOptions.UpdateContact:
            contactService.UpdateContact();
            break;
        case MenuOptions.ViewContact:
            var contact = contactService.GetContactOptionInput();
            ContactController.ShowContact(contact);
            break;
        case MenuOptions.ViewAllContacts:
            var contacts = controller.GetContacts();
            UserInterface.ShowProductTable(contacts);
            break;
        case MenuOptions.Quit:
            isAppRunning = false;
            break;
    }

}

enum MenuOptions
{
    AddContact,
    RemoveContact,  
    UpdateContact,
    ViewContact,
    ViewAllContacts,
    Quit
}