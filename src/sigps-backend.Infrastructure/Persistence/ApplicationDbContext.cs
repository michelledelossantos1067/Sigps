using Microsoft.EntityFrameworkCore;
namespace sigps_backend.Infrastructure.Persistence;
public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext>option) : base (option){

    }

}