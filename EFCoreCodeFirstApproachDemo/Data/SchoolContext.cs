namespace EFCoreCodeFirstApproachDemo.Data
{
    using EFCoreCodeFirstApproachDemo.Models;
    using Microsoft.EntityFrameworkCore;
    using DbContext = Microsoft.EntityFrameworkCore.DbContext;

    public class SchoolContext : DbContext
    {
        public SchoolContext(DbContextOptions<SchoolContext> options) : base(options) { }

        public Microsoft.EntityFrameworkCore.DbSet<Student> Students { get; set; }
    }
}
