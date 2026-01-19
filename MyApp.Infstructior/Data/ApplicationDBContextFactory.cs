using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Hotel.Infstructior.Data
{
    public class ApplicationDBContextFactory
        : IDesignTimeDbContextFactory<ApplicationDBContext>
    {
        public ApplicationDBContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<ApplicationDBContext>();

            optionsBuilder.UseSqlServer(
                "Data Source=(localdb)\\ProjectModels;Initial Catalog=HotelDB;Integrated Security=True;Connect Timeout=30;Encrypt=True;");

            return new ApplicationDBContext(optionsBuilder.Options);
        }
    }
}
