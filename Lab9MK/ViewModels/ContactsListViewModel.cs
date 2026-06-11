using Lab9MK.Data;
using Lab9MK.Models;
using Lab9MK.Services;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;


namespace Lab9MK.ViewModels
{

    public class ContactsListViewModel : ObservableObject
    {

        private readonly IDbContextFactory<PhoneBookDbDeys2307g1Context> _contextFactory;
        public ObservableCollection<Contact> Contacts { get; set; }

        

        private readonly IDialogService _dialogService;

        private string _name = "";
        public string Name
        {
            get => _name;
            set => Set(ref _name, value);
        }

        private string _phone = "";
        public string Phone
        {
            get => _phone;
            set => Set(ref _phone, value);
        }

        private Contact? _selectedContact;
        public Contact? SelectedContact
        {
            get => _selectedContact;
            set => Set(ref _selectedContact, value);
        }

        public RelayCommand AddCommand { get; }
        public RelayCommand DeleteCommand { get; }

        public RelayCommand UpdateCommand { get; }

        public RelayCommand EditCommand { get; }


        public ContactsListViewModel(
            IDbContextFactory<PhoneBookDbDeys2307g1Context> contextFactory,
            IDialogService dialogService)
        {
            _contextFactory = contextFactory;
            _dialogService = dialogService;

            LoadContacts();

            AddCommand = new RelayCommand(Add, CanAdd);
            DeleteCommand = new RelayCommand(Delete, CanDelete);
            EditCommand = new RelayCommand(Edit, CanDelete);
            UpdateCommand = new RelayCommand(Update, CanDelete);
        }

        private void Add()
        {
            try
            {
                using var context = _contextFactory.CreateDbContext();

                var contact = new Contact(Name, Phone);

                context.Contacts.Add(contact);

                context.SaveChanges();

                LoadContacts();

                Name = "";
                Phone = "";

                _dialogService.ShowInfo("Контакт добавлен");
            }
            catch
            {
                _dialogService.ShowError("Ошибка");
            }
        }

        private void LoadContacts()
        {
            using var context = _contextFactory.CreateDbContext();

            Contacts = new ObservableCollection<Contact>(
                context.Contacts.ToList());

            OnPropertyChanged(nameof(Contacts));
        }
        private void Edit()
        {
            if (SelectedContact == null)
                return;

            Name = SelectedContact.Name;
            Phone = SelectedContact.Phone;
        }

        private bool CanAdd()
        {
            return !string.IsNullOrWhiteSpace(Name)
                && !string.IsNullOrWhiteSpace(Phone);
        }

        private void Delete()
        {
            if (SelectedContact == null)
                return;

            if (!_dialogService.ShowConfirmation("Удалить контакт?"))
                return;

            try
            {
                using var context = _contextFactory.CreateDbContext();

                var contact = context.Contacts.Find(SelectedContact.Id);

                if (contact != null)
                {
                    context.Contacts.Remove(contact);

                    context.SaveChanges();
                }

                LoadContacts();
            }
            catch
            {
                _dialogService.ShowError("Ошибка удаления");
            }
        }

        private void Update()
        {
            if (SelectedContact == null)
                return;

            try
            {
                using var context = _contextFactory.CreateDbContext();

                var contactToUpdate =
                    context.Contacts.Find(SelectedContact.Id);

                if (contactToUpdate != null)
                {
                    contactToUpdate.Name = Name;
                    contactToUpdate.Phone = Phone;

                    context.SaveChanges();
                }

                LoadContacts();

                _dialogService.ShowInfo("Контакт обновлён");
            }
            catch (Exception ex)
            {
                _dialogService.ShowError(ex.Message);
            }
        }

        private bool CanDelete()
        {
            return SelectedContact != null;
        }
    }
}