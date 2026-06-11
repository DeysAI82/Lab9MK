using Lab9MK.Data;
using Lab9MK.Models;
using Microsoft.EntityFrameworkCore;

namespace Lab9MK.ViewModels
{
    public class ContactEditViewModel : ObservableObject
    {
        private readonly IDbContextFactory<PhoneBookDbDeys2307g1Context> _factory;

        private readonly Contact _contact;

        public string Name
        {
            get => _contact.Name;
            set
            {
                _contact.Name = value;
                OnPropertyChanged();
            }
        }

        public string Phone
        {
            get => _contact.Phone;
            set
            {
                _contact.Phone = value;
                OnPropertyChanged();
            }
        }

        public RelayCommand SaveCommand { get; }

        public ContactEditViewModel(
            Contact contact,
            IDbContextFactory<PhoneBookDbDeys2307g1Context> factory)
        {
            _contact = contact;
            _factory = factory;

            SaveCommand = new RelayCommand(Save);
        }

        private void Save()
        {
            using var context = _factory.CreateDbContext();

            var contactToUpdate =
                context.Contacts.Find(_contact.Id);

            if (contactToUpdate != null)
            {
                contactToUpdate.Name = Name;
                contactToUpdate.Phone = Phone;

                context.SaveChanges();
            }
        }
    }
}