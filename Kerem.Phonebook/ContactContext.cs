using Microsoft.EntityFrameworkCore;

namespace Kerem.Phonebook;

public class ContactContext : DbContext
{
    public DbSet<Contact> Contacts { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) => optionsBuilder.UseSqlite($"data source=contacts.db");
}