using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using RentSaned.Models;

namespace RentSaned.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext(options)
{
    public DbSet<Equipment> Equipment { get; set; } = default!;
    public DbSet<Customer> Customer { get; set; } = default!;
}
