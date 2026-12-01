using System.Collections.Generic;
namespace EDMDataModelApp.Model
{
    /// <summary>Employee position (Role).</summary>
    public class Role
    {
        public int Id { get; set; }
        public string NameRole { get; set; }
        public virtual ICollection<Person> Persons { get; set; }
        public Role() { Persons = new HashSet<Person>(); }
        public override string ToString() { return NameRole; }
    }
}
