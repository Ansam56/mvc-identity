using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using mvc_session7.Models;

namespace mvc_session7.Data
{
    public class ApplicationDbContext : IdentityDbContext <ApplicationUser>//  عبارة عن dbContext مضافة عليه ال identity
                                                                           // هي بايديفولت ايدينتتي يوزر بس احنا لازم نعملها زي الباقي ApplicationUser
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
    }
}
