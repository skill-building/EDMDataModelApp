using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using EDMDataModelApp.Model;

namespace EDMDataModelApp.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<Role> Roles { get; private set; }
        public ObservableCollection<Person> Persons { get; private set; }
        private Role selectedRole;
        private Person selectedPerson;
        private string newRoleName;
        private string firstName, lastName;
        private DateTime birthday = DateTime.Today;
        private Role selectedNewPersonRole;

        public Role SelectedRole { get { return selectedRole; } set { selectedRole = value; OnChanged("SelectedRole"); } }
        public Person SelectedPerson { get { return selectedPerson; } set { selectedPerson = value; OnChanged("SelectedPerson"); } }
        public string NewRoleName { get { return newRoleName; } set { newRoleName = value; OnChanged("NewRoleName"); } }
        public string FirstName { get { return firstName; } set { firstName = value; OnChanged("FirstName"); } }
        public string LastName { get { return lastName; } set { lastName = value; OnChanged("LastName"); } }
        public DateTime Birthday { get { return birthday; } set { birthday = value; OnChanged("Birthday"); } }
        public Role SelectedNewPersonRole { get { return selectedNewPersonRole; } set { selectedNewPersonRole = value; OnChanged("SelectedNewPersonRole"); } }

        public ICommand AddRoleCommand { get; private set; }
        public ICommand DeleteRoleCommand { get; private set; }
        public ICommand SaveRoleCommand { get; private set; }
        public ICommand AddPersonCommand { get; private set; }
        public ICommand DeletePersonCommand { get; private set; }
        public ICommand SavePersonCommand { get; private set; }
        public ICommand RefreshCommand { get; private set; }

        public MainViewModel()
        {
            Roles = new ObservableCollection<Role>();
            Persons = new ObservableCollection<Person>();
            AddRoleCommand = new RelayCommand(_ => AddRole());
            DeleteRoleCommand = new RelayCommand(_ => DeleteRole(), _ => SelectedRole != null);
            SaveRoleCommand = new RelayCommand(_ => SaveRole(), _ => SelectedRole != null);
            AddPersonCommand = new RelayCommand(_ => AddPerson());
            DeletePersonCommand = new RelayCommand(_ => DeletePerson(), _ => SelectedPerson != null);
            SavePersonCommand = new RelayCommand(_ => SavePerson(), _ => SelectedPerson != null);
            RefreshCommand = new RelayCommand(_ => LoadAll());
            LoadAll();
        }

        public void LoadAll()
        {
            try
            {
                using (var db = new CompanyEntities())
                {
                    Roles.Clear();
                    foreach (var role in db.Roles.OrderBy(r => r.NameRole).ToList()) Roles.Add(role);
                    Persons.Clear();
                    foreach (var person in db.Persons.Include("Role").OrderBy(p => p.LastName).ThenBy(p => p.FirstName).ToList()) Persons.Add(person);
                }
            }
            catch (Exception ex) { MessageBox.Show("Could not load database. Check LocalDB and Entity Framework.\n\n" + ex.Message, "Database error", MessageBoxButton.OK, MessageBoxImage.Error); }
        }

        private void AddRole()
        {
            var name = (NewRoleName ?? "").Trim();
            if (name.Length == 0) { MessageBox.Show("Enter a position name."); return; }
            try { using (var db = new CompanyEntities()) { db.Roles.Add(new Role { NameRole = name }); db.SaveChanges(); } NewRoleName = ""; LoadAll(); }
            catch (Exception ex) { ShowError(ex); }
        }
        private void SaveRole()
        {
            if (SelectedRole == null) return;
            try { using (var db = new CompanyEntities()) { var item = db.Roles.Find(SelectedRole.Id); if (item == null) return; item.NameRole = SelectedRole.NameRole; db.SaveChanges(); } LoadAll(); }
            catch (Exception ex) { ShowError(ex); }
        }
        private void DeleteRole()
        {
            if (SelectedRole == null) return;
            if (MessageBox.Show("Delete this position? It cannot be deleted while employees use it.", "Confirm", MessageBoxButton.YesNo) != MessageBoxResult.Yes) return;
            try { using (var db = new CompanyEntities()) { var item = db.Roles.Find(SelectedRole.Id); if (item != null) { db.Roles.Remove(item); db.SaveChanges(); } } LoadAll(); }
            catch (Exception ex) { MessageBox.Show("The position may be assigned to employees. Reassign or delete those employees first.\n\n" + ex.Message, "Cannot delete", MessageBoxButton.OK, MessageBoxImage.Warning); }
        }
        private void AddPerson()
        {
            if (string.IsNullOrWhiteSpace(FirstName) || string.IsNullOrWhiteSpace(LastName) || SelectedNewPersonRole == null)
            { MessageBox.Show("Enter first name, last name, and choose a position."); return; }
            try
            {
                using (var db = new CompanyEntities())
                {
                    db.Persons.Add(new Person { FirstName = FirstName.Trim(), LastName = LastName.Trim(), Birthday = Birthday.Date, RoleId = SelectedNewPersonRole.Id });
                    db.SaveChanges();
                }
                FirstName = ""; LastName = ""; Birthday = DateTime.Today; LoadAll();
            }
            catch (Exception ex) { ShowError(ex); }
        }
        private void SavePerson()
        {
            if (SelectedPerson == null) return;
            try
            {
                using (var db = new CompanyEntities())
                {
                    var item = db.Persons.Find(SelectedPerson.Id);
                    if (item == null) return;
                    item.FirstName = SelectedPerson.FirstName;
                    item.LastName = SelectedPerson.LastName;
                    item.Birthday = SelectedPerson.Birthday;
                    item.RoleId = SelectedPerson.RoleId;
                    db.SaveChanges();
                }
                LoadAll();
            }
            catch (Exception ex) { ShowError(ex); }
        }
        private void DeletePerson()
        {
            if (SelectedPerson == null) return;
            if (MessageBox.Show("Delete selected employee?", "Confirm", MessageBoxButton.YesNo) != MessageBoxResult.Yes) return;
            try { using (var db = new CompanyEntities()) { var item = db.Persons.Find(SelectedPerson.Id); if (item != null) { db.Persons.Remove(item); db.SaveChanges(); } } LoadAll(); }
            catch (Exception ex) { ShowError(ex); }
        }
        private static void ShowError(Exception ex) { MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error); }
        public event PropertyChangedEventHandler PropertyChanged;
        private void OnChanged(string name) { PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name)); }
    }
}
