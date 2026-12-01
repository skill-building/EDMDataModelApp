using System.Data.Entity;
namespace EDMDataModelApp.Model
{
    public class CompanyEntities : DbContext
    {
        public CompanyEntities() : base("name=CompanyEntities") { }
        public virtual DbSet<Role> Roles { get; set; }
        public virtual DbSet<Person> Persons { get; set; }
    }
}
