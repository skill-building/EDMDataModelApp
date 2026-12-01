using System;
namespace EDMDataModelApp.Model
{
    /// <summary>Employee entity.</summary>
    public class Person
    {
        public int Id { get; set; }
        public int RoleId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime Birthday { get; set; }
        public virtual Role Role { get; set; }
        public string FullName { get { return (FirstName + " " + LastName).Trim(); } }
    }
}
